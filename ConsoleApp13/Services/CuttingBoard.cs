using ConsoleApp13.Interfaces;
using ConsoleApp13.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Services;
internal class CuttingBoard(IRefigerator board) : ICuttingBoard
{
	public Salad TakeSalad()
	{
		board.CutVegetables();

		return new Salad("cabbage, tomato, cucumber");
	}
}
