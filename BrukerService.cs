using System;
using System.Collections.Generic;
using System.Linq;
using UniversitetSystem.Models;


namespace UniversitetSystem.Services
{
	public class BrukerService
	{
		private readonly List<Bruker> _brukere = new();

		public bool RegistrerBruker(Bruker bruker)
		{
			if (_brukere.Any(b => b.Brukernavn.Equals(bruker.Brukernavn, StringComparison.OrdinalIgnoreCase)))
			{
				return false;
			}

			_brukere.Add(bruker);
			return true;
		} // returnerer false hvis brukernavn allerede finnes

		public Bruker? FinnBrukernavn(string brukernavn)
		{
			return _brukere.FirstOrDefault(b =>
				b.Brukernavn.Equals(brukernavn, StringComparison.OrdinalIgnoreCase));
		} // finn bruker basert på brukernavn

		public Student? FinnStudent(string studentId)
		{
			return _brukere.OfType<Student>()
				.FirstOrDefault(s => s.StudentID.Equals(studentId, StringComparison.OrdinalIgnoreCase));
		} // finn student basert på studentID

		public Ansatt? FinnAnsatt(string ansattId)
		{
			return _brukere.OfType<Ansatt>()
				.FirstOrDefault(a => a.AnsattID.Equals(ansattId, StringComparison.OrdinalIgnoreCase));
		} // finn ansatt basert på ansattID

		public IEnumerable<Bruker> HentAlle()
		{
			return _brukere;
		} // hent alle brukere i systemet 

		public void ListAlleBrukere()
		{
			if (!_brukere.Any())
			{
				Console.WriteLine("Ingen brukere registrert.");
				return;
			}

			foreach (var bruker in _brukere)
			{
				Console.WriteLine(bruker.HentInfo());
			}
		}// skriver ut info for alle brukere i systemet

		public void SeedData()
		{
			RegistrerBruker(new Student(
				"hansn",
				"1234",
				"S001",
				"Hans Nordmann",
				"hansn@student.uni.no"));

			RegistrerBruker(new Student(
				"karih",
				"1234",
				"S002",
				"Kari Hansen",
				"karih@student.uni.no"));

			RegistrerBruker(new Utvekslingsstudent(
				"ashleyj",
				"1234",
				"S003",
				"Ashely Johnson",
				"ashelyj@student.uni.no",
				"University of Barcelona",
				"Spain",
				new DateTime(2025, 1, 15),
				new DateTime(2025, 6, 15)));

			RegistrerBruker(new Ansatt(
				"markusd",
				"1234",
				"A001",
				"Markus Daland",
				"markus@uni.no",
				"Foreleser",
				"Objektorientert Programmering",
				AnsattRolle.Faglaerer));

			RegistrerBruker(new Ansatt(
				"lisas",
				"1234",
				"A002",
				"Lisa Stordalen",
				"lisa@uni.no",
				"Bibliotekar",
				"Bibliotek",
				AnsattRolle.Bibliotekar));

			RegistrerBruker(new Ansatt(
				"hannaa",
				"1234",
				"A003",
				"Hanna Andersen",
				"hannaa@uni.no",
				"Administrasjon",
				"Studieadministrasjon",
				AnsattRolle.Administrasjon));
		}// seeData for å legge inn noen brukere i systemet ved oppstart (for testing)
	} // Brukerservice håndterer alt innenfor brukere, registrering, søk og visning av brukere.
}
