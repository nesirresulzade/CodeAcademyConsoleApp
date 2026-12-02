using ShopApp.ConsoleApp.UI.Constants;

namespace ShopApp.ConsoleApp.UI.Animations
{
    public static class SideAnimation
    {
        private static readonly string[][] frames =
        {
            new string[]
            {
                "    +------+",
                "   /      /|",
                "  +------+ |",
                "  |      | |",
                "  |      |/",
                "  +------+"
            },

            new string[]
            {
                "  +------+",
                @"  |\      \",
                "  | +------+",
                "  | |      |",
                @"   \|      |",
                "    +------+"
            }
        };

        public static void Show(int left, int top)
        {
            const int frameWidth = 14;

            if (Console.IsOutputRedirected ||
                left < 0 || top < 0 ||
                left + frameWidth >= Console.WindowWidth ||
                top + 6 > Console.WindowHeight)
            {
                return;
            }

            int originalLeft = Console.CursorLeft;
            int originalTop = Console.CursorTop;

            try
            {
                for (int i = 0; i < 8; i++)
                {
                    string[] frame = frames[i % frames.Length];

                    for (int j = 0; j < frame.Length; j++)
                    {
                        Console.SetCursorPosition(left, top + j);

                        Console.Write(
                            $"{ConsoleColors.Secondary}" +
                            $"{frame[j].PadRight(frameWidth)}" +
                            $"{ConsoleColors.Reset}"
                        );
                    }

                    Thread.Sleep(300);
                }
            }
            finally
            {
                Console.SetCursorPosition(originalLeft, originalTop);
            }
        }
    }
}