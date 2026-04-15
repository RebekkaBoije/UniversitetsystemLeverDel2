using System;
using System.Collections.Generic;
using System.Text;

namespace UniversitetSystem.Models
{
	public interface IHentInfo
	{
		string HentInfo();
	}
} // IHentinfo interface krever at alle klasser som implementerer det må ha en HentInfo-metode som returnerer en string.
// Brukes for å hente ut informasjon på en standard måte. 
