using ConsoleApp13.Interfaces;
using ConsoleApp13.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Services;
public class KebabGrill(IGrillMachine machine) : IKebabGrill
{
	public Meat TakeMeat()
	{
		machine.CutMeat();

		return new Meat("Chicken");
	}
}
