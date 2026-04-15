using System;
using System.Collections.Generic;
using System.Linq;
using UniversitetSystem.Models;

namespace UniversitetSystem.Services
{
	public class KursService
	{
		private readonly List<Kurs> _kurs = new();

		public bool OpprettKurs(string kode, string navn, int studiepoeng, int maksPlasser, Ansatt? faglaerer = null) 
		{
			if (string.IsNullOrWhiteSpace(kode) || string.IsNullOrWhiteSpace(navn))
			{
				Console.WriteLine("Kurskode og kursnavn må fylles ut.");
				return false;
			}

			if (studiepoeng <= 0 || maksPlasser <= 0)
			{
				Console.WriteLine("Studiepoeng og maks plasser må være større enn 0.");
				return false;
			}

			if (_kurs.Any(k => k.Kode.Equals(kode, StringComparison.OrdinalIgnoreCase) ||
							   k.Navn.Equals(navn, StringComparison.OrdinalIgnoreCase)))
			{
				Console.WriteLine("Kurs med samme kode eller navn finnes allerede.");
				return false;
			}

			var nyttKurs = new Kurs(kode, navn, studiepoeng, maksPlasser);

			if (faglaerer != null)
			{
				nyttKurs.SettFaglaerer(faglaerer);
			}

			_kurs.Add(nyttKurs);
			Console.WriteLine("Kurs opprettet.");
			return true;
		} 
		// metode for å melde på student til kurs, sjekker om kurset finnes, og om studenten kan meldes på. Hvis fullt eller alltede meldt på, returneres false.

		public bool MeldStudentPaKurs(Student student, string kurskode)
		{
			var kurs = FinnKurs(kurskode);

			if (kurs == null)
			{
				Console.WriteLine("Kurs finnes ikke.");
				return false;
			}

			if (!kurs.MeldPa(student))
			{
				Console.WriteLine("Studenten kunne ikke meldes på. Kurset kan være fullt eller studenten er allerede meldt på.");
				return false;
			}

			Console.WriteLine("Student meldt på kurs.");
			return true;
		} // metode for å meldte av student fra kurs, sjekker om kurset finnes og om student er meldt på. Hvis ikke, returneres false.

		public bool MeldAvKurs(Student student, string kurskode)
		{
			var kurs = FinnKurs(kurskode);

			if (kurs == null)
			{
				Console.WriteLine("Kurs finnes ikke.");
				return false;
			}

			if (!kurs.MeldAv(student))
			{
				Console.WriteLine("Studenten er ikke meldt på dette kurset.");
				return false;
			}

			Console.WriteLine("Student meldt av kurs.");
			return true;
		} // metode for å skrive ut alle kurs med detaljer, inkludert kurskode, navn, studiepoeng, antall deltakere og maks plasser.

		public void PrintAlleKurs()
		{
			if (!_kurs.Any())
			{
				Console.WriteLine("Ingen kurs er registrert.");
				return;
			}

			foreach (var kurs in _kurs)
			{
				Console.WriteLine($"{kurs.Kode} | {kurs.Navn} | {kurs.Studiepoeng} stp | {kurs.Deltakere.Count}/{kurs.MaksPlasser} plasser");

				if (kurs.Faglaerer != null)
				{
					Console.WriteLine($"Faglærer: {kurs.Faglaerer.Navn}");
				}

				if (!kurs.Deltakere.Any())
				{
					Console.WriteLine("  - Ingen deltakere");
				}
				else
				{
					foreach (var student in kurs.Deltakere)
					{
						Console.WriteLine($"  - {student.Navn} ({student.StudentID})");
					}
				}

				Console.WriteLine();
			}
		} // metode for å søke etter kurs basert på kurskode eller navn, skriver ut detaljer for alle kurs og matcher søkhet. Om ingen kurs matcher, printes melding om at ingen kurs funnet.

		public void SokKurs(string sokeTekst)
		{
			var resultat = _kurs.Where(k =>
				k.Kode.Contains(sokeTekst, StringComparison.OrdinalIgnoreCase) ||
				k.Navn.Contains(sokeTekst, StringComparison.OrdinalIgnoreCase))
				.ToList();

			if (!resultat.Any())
			{
				Console.WriteLine($"Ingen kurs funnet for '{sokeTekst}'.");
				return;
			}

			foreach (var k in resultat)
			{
				Console.WriteLine($"{k.Kode} | {k.Navn} | {k.Studiepoeng} stp | Ledige plasser: {k.LedigePlasser}");
			}
		} // metode for å finne kurs basert på kurskode, returnerer kursobjektet hvis funnet, ellers null.

		public Kurs? FinnKurs(string kurskode)
		{
			return _kurs.FirstOrDefault(k =>
				k.Kode.Equals(kurskode, StringComparison.OrdinalIgnoreCase));
		}

		public List<Kurs> HentAlleKurs()
		{
			return _kurs;
		} // registrerer pensum for et kurs, sjekker om kurset finnes og om pensumboken allerede er registrert. hvis ikke, legges boken til i kursets pensumliste.

		public bool RegistrerPensum(string kurskode, string bokTittel)
		{
			var kurs = FinnKurs(kurskode);

			if (kurs == null)
			{
				Console.WriteLine("Kurs finnes ikke.");
				return false;
			}

			if (string.IsNullOrWhiteSpace(bokTittel))
			{
				Console.WriteLine("Pensum kan ikke være tomt.");
				return false;
			}

			if (kurs.Pensum.Any(p => p.Equals(bokTittel, StringComparison.OrdinalIgnoreCase)))
			{
				Console.WriteLine("Pensumboken finnes allerede.");
				return false;
			}

			kurs.Pensum.Add(bokTittel);
			Console.WriteLine("Pensum registrert.");
			return true;
		} // viser pensum for et kurs, sjekker om kurset finnes og skiver ut alle pensumbøker. Hvis 0 bøker er registrert, printes melding 

		public void VisPensumForKurs(string kurskode)
		{
			var kurs = FinnKurs(kurskode);

			if (kurs == null)
			{
				Console.WriteLine("Kurs finnes ikke.");
				return;
			}

			Console.WriteLine($"Pensum for {kurs.Kode} - {kurs.Navn}:");

			if (!kurs.Pensum.Any())
			{
				Console.WriteLine("Ingen pensum registrert.");
				return;
			}

			foreach (var bok in kurs.Pensum)
			{
				Console.WriteLine($"- {bok}");
			}
		} // setter faglærer på kurs, sjekker om kurset finnes og tilordner 

		public bool SettFaglaererPaKurs(string kurskode, Ansatt ansatt)
		{
			var kurs = FinnKurs(kurskode);

			if (kurs == null)
			{
				Console.WriteLine("Kurs finnes ikke.");
				return false;
			}

			kurs.SettFaglaerer(ansatt);
			Console.WriteLine("Faglærer satt på kurs.");
			return true;
		} // sjekker ansatt er faglærer for kurset og at studenten er meldt på, før karakter settes.

		public bool SettKarakter(Ansatt ansatt, Student student, string kurskode, string verdi)
		{
			var kurs = FinnKurs(kurskode);

			if (kurs == null)
			{
				Console.WriteLine("Kurs finnes ikke.");
				return false;
			}

			if (kurs.Faglaerer == null || kurs.Faglaerer.AnsattID != ansatt.AnsattID)
			{
				Console.WriteLine("Du kan bare sette karakter i kurs du underviser.");
				return false;
			}

			if (!kurs.Deltakere.Any(s => s.StudentID == student.StudentID))
			{
				Console.WriteLine("Studenten er ikke meldt på dette kurset.");
				return false;
			}

			student.SettKarakter(kurskode, verdi);
			Console.WriteLine("Karakter registrert.");
			return true;
		}  // hente karakter for student i kurs, sjekker om kurset finnes og om studenten er meldt på. 
	}
}
