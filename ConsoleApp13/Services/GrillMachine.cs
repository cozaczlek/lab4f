using ConsoleApp13.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConsoleApp13.Services;

public class GrillMachine(ILogger<GrillMachine> logger) : IGrillMachine
{
	public void CutMeat()
	{
		logger.LogInformation("Meat cuted.");
	}
}