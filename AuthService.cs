using UniversitetSystem.Models;
using UniversitetSystem.Services;

namespace UniversitetSystem.Services
{
	public class AuthService
	{
		private readonly BrukerService _brukerService;

		public AuthService(BrukerService brukerService)
		{
			_brukerService = brukerService;
		}
		public bool LoggInn(string brukernavn, string passord, out Bruker? bruker)
		{
			bruker = _brukerService.FinnBrukernavn(brukernavn);

			if (bruker == null)
			{
				return false;
			}

			return bruker.PassordHash == passord;
		}
	}
} // Håndterer innlogging ved å sjekke om brukernavn finnes og om passordet stemmer. Finnes bruker basert på brukernavn.