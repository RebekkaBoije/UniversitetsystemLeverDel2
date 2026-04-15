using System;
using System.Collections.Generic;
using System.Linq;
using UniversitetSystem.Models;

namespace UniversitetSystem.Services
{
	public class BibliotekService
	{
		private readonly List<Bok> _boker = new();
		private readonly List<Laan> _laanHistorikk = new();

		public void RegistrerBok(string id, string tittel, string forfatter, int ar, int antall)
		{
			if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(tittel) || string.IsNullOrWhiteSpace(forfatter))
			{
				Console.WriteLine("ID, tittel og forfatter må fylles ut.");
				return;
			}

			if (antall <= 0)
			{
				Console.WriteLine("Antall eksemplarer må være større enn 0.");
				return;
			}

			if (_boker.Any(b => b.ID.Equals(id, StringComparison.OrdinalIgnoreCase)))
			{
				Console.WriteLine("Bok med denne ID-en finnes allerede.");
				return;
			}

			_boker.Add(new Bok(id, tittel, forfatter, ar, antall));
			Console.WriteLine($"Bok '{tittel}' registrert.");
		} // Hent en bok basert på ID. Returnerer null hvis ikke funnet. 

		public Bok? HentBok(string bokID)
		{
			return _boker.FirstOrDefault(b => b.ID.Equals(bokID, StringComparison.OrdinalIgnoreCase));
		} // Søk på bok basert på ID, tittel eller forfatter.

		public void SokBok(string sokeTekst)
		{
			var resultat = _boker.Where(b =>
				b.ID.Contains(sokeTekst, StringComparison.OrdinalIgnoreCase) ||
				b.Tittel.Contains(sokeTekst, StringComparison.OrdinalIgnoreCase) ||
				b.Forfatter.Contains(sokeTekst, StringComparison.OrdinalIgnoreCase))
				.ToList();

			if (!resultat.Any())
			{
				Console.WriteLine($"Ingen bøker ble funnet for '{sokeTekst}'.");
				return;
			}

			foreach (var bok in resultat)
			{
				Console.WriteLine($"[{bok.ID}] {bok.Tittel} av {bok.Forfatter} | Tilgjengelig: {bok.TilgjengeligeEksemplarer}/{bok.AntallEksemplarer}");
			}
		} // Lån ut en bok til en bruker. Sjekker om boken er tilgjengelig for lån. Oppdaterer lånehistorikken.

		public void LaanUtBok(string bokID, Bruker bruker)
		{
			var bok = HentBok(bokID);

			if (bok == null)
			{
				Console.WriteLine("Bok ikke funnet.");
				return;
			}

			if (!bok.ErTilgjengelig)
			{
				Console.WriteLine("Ingen eksemplarer tilgjengelig.");
				return;
			}

			bok.RediserTilgjengelig();
			var laan = new Laan(bok, bruker);
			_laanHistorikk.Add(laan);

			Console.WriteLine($"'{bok.Tittel}' lånt ut til {bruker.Navn}. Lån-ID: {laan.LaanID}");
		} // returnerer bok basert på låneID. Oppdaterer lånehistorikk og tilgjengelighet.

		public void ReturnerBok(string laanID)
		{
			var laan = _laanHistorikk.FirstOrDefault(l =>
				l.LaanID.Equals(laanID, StringComparison.OrdinalIgnoreCase) && l.ErAktivt);

			if (laan == null)
			{
				Console.WriteLine("Aktivt lån ble ikke funnet.");
				return;
			}

			laan.ReturDato = DateTime.Now;
			laan.Bok.OkTilgjengelig();
			Console.WriteLine($"'{laan.Bok.Tittel}' returnert.");
		} // Viser alle aktive lån med lånID, boktittel, låntaker og låndato.

		public void VisAktiveLaan()
		{
			var aktive = _laanHistorikk.Where(l => l.ErAktivt).ToList();

			if (!aktive.Any())
			{
				Console.WriteLine("Ingen aktive lån.");
				return;
			}

			foreach (var laan in aktive)
			{
				Console.WriteLine($"Lån-ID: {laan.LaanID} | {laan.Bok.Tittel} | {laan.Bruker.Navn} | Lånt: {laan.LaanDato:dd.MM.yyyy}");
			}
		} // Viser til all lånehistorikk, både aktive og returnerte lån

		public void VisHistorikk()
		{
			if (!_laanHistorikk.Any())
			{
				Console.WriteLine("Ingen lånehistorikk.");
				return;
			}

			foreach (var laan in _laanHistorikk)
			{
				string status = laan.ErAktivt ? "Aktivt" : $"Returnert: {laan.ReturDato:dd.MM.yyyy}";
				Console.WriteLine($"Lån-ID: {laan.LaanID} | {laan.Bok.Tittel} | {laan.Bruker.Navn} | {status}");
			}
		} // Metode for å fylle biblioteket med noen bøker ved oppstart (for testing)

		public void SeedData()
		{
			RegistrerBok("B001", "C# Introduction", "Ola Nordmann", 2022, 3);
			RegistrerBok("B002", "Objektorientert programmering", "Lars Helleland", 2021, 2);
			RegistrerBok("B003", "Data Structures", "Anna Smith", 2020, 1);
		} // SeedData for å legge inn noen bøker i bibllioteket ved oppstart (for testing)
	}
}