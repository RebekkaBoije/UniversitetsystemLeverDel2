using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using UniversitetSystem.Models;
using UniversitetSystem.Services;

namespace UniversitetSystem.Models
{
	public class Laan
	{
		public string LaanID { get; set; }
		public Bok Bok { get; set; }
		public Bruker Bruker { get; set; }
		public DateTime LaanDato { get; set; }
		public DateTime? ReturDato { get; set; }

		public bool ErAktivt => ReturDato == null;

		public Laan(Bok bok, Bruker bruker)
		{
			LaanID = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
			Bok = bok;
			Bruker = bruker;
			LaanDato = DateTime.Now;
		}
	}
} // lån-klasse som representerer et lån av en bok, inneholder informasjon om hvilken bok, hvilken bruker, når lånet startet og når det ble registrert. 