using ConsoleApp13.Interfaces;
using ConsoleApp13.Models;
using ConsoleApp13.Services;
using NSubstitute;

namespace TestProject2;

public class UnitTest1
{
	[Fact]
	public void Test1()
	{
		//Tworzy udawane klasy
		var board = Substitute.For<ICuttingBoard>();
		var dispeser = Substitute.For<IDispenser>();
		var grill = Substitute.For<IKebabGrill>();
		var wrapProvider = Substitute.For<IWrapProvider>();

		//Tworzy zachowanie dla udawanych klas
		board.TakeSalad().Returns(new Salad("cucumber"));
		dispeser.GetSauce().Returns(new Sauce("spice", "mild"));
		grill.TakeMeat().Returns(new Meat("Lamb"));
		wrapProvider.TakeWrap().Returns(new KebabType("in bu³ka"));

		var restaurant = new KebabRestaurant(grill, dispeser, board, wrapProvider);

		var kebab = restaurant.GetKebab("Mid");

		//Testowanie czy poprawnie wytworezy³ siê kebab
		Assert.NotNull(kebab);
		Assert.Equal("Mid", kebab.Name);
		Assert.Equal("in bu³ka", kebab.KebabType.type);
	}
}