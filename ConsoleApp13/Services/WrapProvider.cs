using ConsoleApp13.Interfaces;
using ConsoleApp13.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Services;
internal class WrapProvider(IWrapShelf shelf) : IWrapProvider
{
	public KebabType TakeWrap()
	{
		shelf.TakingWrap();

		return new KebabType("pita");
	}
}
