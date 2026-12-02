using ShopApp.ConsoleApp.UI.Constants;

namespace ShopApp.ConsoleApp.UI.Animations
{
    public static class LoadingAnimation
    {
        public static void Show(string message)
        {
            char[] frames = { '|', '/', '-', '\\' };

            for (int i = 0; i < 20; i++)
            {
                Console.Write(
                    $"\r{ConsoleColors.Primary}" +
                    $"{frames[i % frames.Length]} {message}" +
                    $"{ConsoleColors.Reset}"
                );

                Thread.Sleep(100);
            }

            Console.WriteLine(
                $"\r{ConsoleColors.Success}[READY] {message}" +
                $"{ConsoleColors.Reset}"
            );
        }

        public static void ShowProgress()
        {
            for (int i = 0; i <= 100; i += 5)
            {
                int completed = i / 5;
                int remaining = 20 - completed;

                string progressBar =
                    new string('█', completed) +
                    new string('░', remaining);

                Console.Write(
                    $"\r{ConsoleColors.Success}" +
                    $"[{progressBar}] {i,3}%" +
                    $"{ConsoleColors.Reset}"
                );

                Thread.Sleep(50);
            }

            Console.WriteLine();
        }
    }
}