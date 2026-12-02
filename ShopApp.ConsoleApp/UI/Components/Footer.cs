using ShopApp.ConsoleApp.UI.Constants;

namespace ShopApp.ConsoleApp.UI.Components
{
    public static class Footer
    {
        public static void Show()
        {
            Console.WriteLine(ConsoleColors.Muted);

            Console.WriteLine(new string('─', 50));

            Console.WriteLine(
                $"ShopApp v1.0.0 | {DateTime.Now:dd.MM.yyyy}"
            );

            Console.WriteLine(ConsoleColors.Reset);
        }

        public static void WaitForKey()
        {
            Console.WriteLine(
                $"{ConsoleColors.Warning}" +
                "Press any key to continue..." +
                $"{ConsoleColors.Reset}"
            );

            Console.ReadKey(true);
        }
    }
}