using System;
using System.Collections.Generic;
using System.Text;

namespace UniversitetSystem.Models
{
	public class Karakter
	{
		public string Kurskode { get; }
		public string Verdi { get; }

		public Karakter(string kurskode, string verdi)
		{
			Kurskode = kurskode;
			Verdi = verdi;
		}
	}
} // Karakter-klassen knytter karakter til et spesifikt kurskode.
  // Den holder oversikt over hvilken karakter en student fikk i et kurs
