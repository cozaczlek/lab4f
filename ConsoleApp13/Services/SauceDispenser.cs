using ConsoleApp13.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Services;
internal class SauceDispenser(ILogger<SauceDispenser> logger) : ISauceDispenser
{
	public void DispenseSauce()
	{
		logger.LogInformation("Putting sauce to the kebab.");
	}
}
