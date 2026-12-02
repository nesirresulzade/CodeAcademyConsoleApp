using ShopApp.ConsoleApp.UI.Constants;

namespace ShopApp.ConsoleApp.UI.Animations
{
    public static class WelcomeAnimation
    {
        public static void Show()
        {
            Console.Clear();

            string logo = @"
 ____  _   _  ___  ____   _    ____  ____
/ ___|| | | |/ _ \|  _ \ / \  |  _ \|  _ \
\___ \| |_| | | | | |_) / _ \ | |_) | |_) |
 ___) |  _  | |_| |  __/ ___ \|  __/|  __/
|____/|_| |_|\___/|_| /_/   \_\_|   |_|
";

            Console.WriteLine(
                $"{ConsoleColors.Primary}{logo}{ConsoleColors.Reset}"
            );

            string message = "Welcome to ShopApp!";

            Console.Write(ConsoleColors.Secondary);

            foreach (char letter in message)
            {
                Console.Write(letter);
                Thread.Sleep(90);
            }

            Console.WriteLine(ConsoleColors.Reset);

            Thread.Sleep(500);
        }
    }
}