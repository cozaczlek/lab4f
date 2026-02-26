using ConsoleApp13.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Services;
internal class Refigerator(ILogger<Refigerator> logger) : IRefigerator
{
	public void CutVegetables()
	{
		logger.LogInformation("Cut vegetables on the board.");
	}
}
