using ConsoleApp13.Models;

namespace ConsoleApp13.Interfaces;
internal interface IKebabRestaurant
{
	Kebab GetKebab(string kebabName);
}