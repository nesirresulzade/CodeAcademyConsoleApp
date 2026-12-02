using ShopApp.ConsoleApp.UI.Constants;

namespace ShopApp.ConsoleApp.UI.Components
{
    public static class Header
    {
        public static void Show(string title)
        {
            Console.WriteLine(ConsoleColors.Primary);

            Console.WriteLine(new string('━', 50));

            Console.WriteLine("                    SHOPAPP");

            Console.WriteLine(
                $"{ConsoleColors.Secondary}{title}"
            );

            Console.WriteLine(
                $"{ConsoleColors.Primary}" +
                $"{new string('━', 50)}"
            );

            Console.WriteLine(ConsoleColors.Reset);
        }
    }
}