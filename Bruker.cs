using System;
using System.Collections.Generic;
using System.Linq;
using UniversitetSystem.Models;

namespace UniversitetSystem.Models
{
	public abstract class Bruker : IHentInfo // Alle brukere henter info på samme måte
	{
		public string Brukernavn { get; }
		public string PassordHash { get; private set; }
		public string Navn { get; protected set; }
		public string Epost { get; protected set; }

		protected Bruker(string brukernavn, string passordHash, string navn, string epost) // Konstruktør setter alle verdiene når en bruker opprettes
		{
			Brukernavn = brukernavn;
			PassordHash = passordHash; // Kan kun endres gjennom OppdaterPassordHash-metoden
			Navn = navn;
			Epost = epost;
		}
		 
		public void OppdaterPassordHash(string nyHash) // Enestå måten å endre passordet på, beskytter mot at det tilfeldig endres av andre deler av koden
		{
			PassordHash = nyHash;
		}

		public abstract string Rolle { get; } 
		public abstract string HentInfo();
	} // alle underklasser må implementere Rolle og HentInfo

	public class Student : Bruker
	{
		public string StudentID { get; }
		public List<string> PamelteKurskoder { get; } = new();
		public List<Karakter> Karakterer { get; } = new();

		public Student(string brukernavn, string passordHash, string studentId, string navn, string epost)
			: base(brukernavn, passordHash, navn, epost)
		{
			StudentID = studentId;
		} // Student har unik StudentID + de egenskapene som alle brukere har
		 
		public override string Rolle => "Student";

		public void MeldPaKurs(string kurskode)
		{
			if (!PamelteKurskoder.Contains(kurskode, StringComparer.OrdinalIgnoreCase))
			{
				PamelteKurskoder.Add(kurskode);
			}
		} // Legger til kurskode i listen over påmeldte kurs

		public void MeldAvKurs(string kurskode)
		{
			var funnet = PamelteKurskoder.FirstOrDefault(k =>
				k.Equals(kurskode, StringComparison.OrdinalIgnoreCase));

			if (funnet != null)
			{
				PamelteKurskoder.Remove(funnet);
			}
		} // Fjerner kurskode fra listen over påmeldte kurs

		public void SettKarakter(string kurskode, string verdi)
		{
			var eksisterende = Karakterer.FirstOrDefault(k =>
				k.Kurskode.Equals(kurskode, StringComparison.OrdinalIgnoreCase));

			if (eksisterende != null)
			{
				Karakterer.Remove(eksisterende);
			}

			Karakterer.Add(new Karakter(kurskode, verdi));
		} // Legger til eller oppdaterer karakter for et kurs

		public string? HentKarakterForKurs(string kurskode)
		{
			return Karakterer
				.FirstOrDefault(k => k.Kurskode.Equals(kurskode, StringComparison.OrdinalIgnoreCase))
				?.Verdi;
		}

		public override string HentInfo()
		{
			return $"[Student] {StudentID} | {Navn} | {Epost}";
		}
	} // Student har metoder for å melde seg på og av kurs, og for å sette og hente karakterer

	public class Utvekslingsstudent : Student
	{
		public string Hjemuniversitet { get; }
		public string Land { get; }
		public DateTime PeriodeFra { get; }
		public DateTime PeriodeTil { get; }

		public Utvekslingsstudent(
			string brukernavn,
			string passordHash,
			string studentId,
			string navn,
			string epost,
			string hjemuniversitet,
			string land,
			DateTime periodeFra,
			DateTime periodeTil)
			: base(brukernavn, passordHash, studentId, navn, epost)
		{
			Hjemuniversitet = hjemuniversitet;
			Land = land;
			PeriodeFra = periodeFra;
			PeriodeTil = periodeTil;
		} // Utvekslingsstudent har alle egenskapene og metodene til Student + informasjon om hjemuniversitet, land og utvekslingsperiode

		public override string Rolle => "Utvekslingsstudent";

		public override string HentInfo()
		{
			return $"[Utvekslingsstudent] {StudentID} | {Navn} | {Hjemuniversitet} | {Land} | {PeriodeFra:dd.MM.yyyy}-{PeriodeTil:dd.MM.yyyy}";
		}
	} // Utvekslingsstudent er en spesiel type student med ekstra infromasjon

	public enum AnsattRolle
	{
		Faglaerer,
		Bibliotekar,
		Administrasjon
	} // Enum for å definere ulike ansattroller, gjør det enkelt å håndtere forskjellige typer ansatte i koden

	public class Ansatt : Bruker
	{
		public string AnsattID { get; }
		public string Stilling { get; }
		public string Avdeling { get; }
		public AnsattRolle RolleType { get; }

		public Ansatt(
			string brukernavn,
			string passordHash,
			string ansattId,
			string navn,
			string epost,
			string stilling,
			string avdeling,
			AnsattRolle rolleType)
			: base(brukernavn, passordHash, navn, epost)
		{
			AnsattID = ansattId;
			Stilling = stilling;
			Avdeling = avdeling;
			RolleType = rolleType;
		} // Ansatt har unik AnsattID+ de egenskapene som alle brukere har + informasjon om stilling, avdeling og ansattrolle

		public override string Rolle => RolleType.ToString();

		public override string HentInfo()
		{
			return $"[Ansatt] {AnsattID} | {Navn} | {Stilling} | {Avdeling}";
		}
	}
}
