using ConsoleApp13.Interfaces;
using ConsoleApp13.Models;

namespace ConsoleApp13.Services;
public class KebabRestaurant(IKebabGrill grill, IDispenser dispenser, ICuttingBoard board, IWrapProvider provider) : IKebabRestaurant
{
	public Kebab GetKebab(string kebabName)
	{
		var meat = grill.TakeMeat();
		var sauce = dispenser.GetSauce();
		var salad = board.TakeSalad();
		var type = provider.TakeWrap();
		return new Kebab(kebabName, meat, type, salad, sauce);
	}
}
