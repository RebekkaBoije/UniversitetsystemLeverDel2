using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversitetSystem.Models
{
	public class Kurs
	{
		public string Kode { get; }
		public string Navn { get; }
		public int Studiepoeng { get; }
		public int MaksPlasser { get; }
		public Ansatt? Faglaerer { get; private set; }
		public List<Student> Deltakere { get; } = new();
		public List<string> Pensum { get; } = new();
		// kegenskaper for kurs
		public Kurs(string kode, string navn, int studiepoeng, int maksPlasser)
		{
			Kode = kode;
			Navn = navn;
			Studiepoeng = studiepoeng;
			MaksPlasser = maksPlasser;
		} // konstruktør for å opprette kurs, setter alle nødvendige verdier

		public bool ErFullt => Deltakere.Count >= MaksPlasser;
		public int LedigePlasser => MaksPlasser - Deltakere.Count;

		public void SettFaglaerer(Ansatt ansatt)
		{
			Faglaerer = ansatt;
		} // metode for å tildele en ansatt som faglærer for kurset

		public bool MeldPa(Student student)
		{
			if (ErFullt) return false;
			if (Deltakere.Any(s => s.StudentID == student.StudentID)) return false;

			Deltakere.Add(student);
			student.MeldPaKurs(Kode);
			return true;
		} // metode for å melde på en student, sjekker først om kurset er fullt eller om studenten allerede er meldt på 

		public bool MeldAv(Student student)
		{
			var funnet = Deltakere.FirstOrDefault(s => s.StudentID == student.StudentID);
			if (funnet == null) return false;

			Deltakere.Remove(funnet);
			student.MeldAvKurs(Kode);
			return true;
		} // metode for å melde av en student
	}
}
