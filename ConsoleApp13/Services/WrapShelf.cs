using ConsoleApp13.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Services;
internal class WrapShelf(ILogger<WrapShelf> logger) : IWrapShelf
{
	public void TakingWrap()
	{
		logger.LogInformation("Taking wrap.");
	}
}
