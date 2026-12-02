namespace ShopApp.ConsoleApp.UI.Animations;

internal sealed class TopLineAnimation : IDisposable
{
    private readonly object gate = new();
    private readonly Timer timer;
    private int offset;
    private bool disposed;

    // Two horizontal samples per Braille cell keep the entire trace on one terminal row.
    private static readonly string heartbeat = BuildHeartbeat();

    private static string BuildHeartbeat()
    {
        int[] heights = [2, 2, 1, 1, 2, 2, 2, 3, 0, 3, 2, 2, 2, 1, 1, 1, 2, 2];
        int[] leftDots = [1, 2, 4, 64];
        int[] rightDots = [8, 16, 32, 128];
        var cells = new char[20];
        int previous = 2;
        for (int cell = 0; cell < cells.Length; cell++)
        {
            int dots = 0;
            for (int half = 0; half < 2; half++)
            {
                int sample = cell * 2 + half;
                int height = sample < heights.Length ? heights[sample] : 2;
                var column = half == 0 ? leftDots : rightDots;
                for (int row = Math.Min(previous, height); row <= Math.Max(previous, height); row++)
                    dots |= column[row];
                previous = height;
            }
            cells[cell] = (char)(0x2800 + dots);
        }
        return new string(cells);
    }

    private TopLineAnimation()
    {
        Console.Write("\u001b[2;r\u001b[2;1H");
        Draw(null);
        timer = new Timer(Draw, null, 60, 60);
    }

    public static TopLineAnimation? Start() =>
        Console.IsInputRedirected || Console.IsOutputRedirected || Console.WindowHeight < 3
            ? null : new TopLineAnimation();

    private void Draw(object? state)
    {
        lock (gate)
        {
            if (disposed) return;
            int width = Console.WindowWidth;
            if (width < 1) return;

            var trace = new char[width];
            for (int i = 0; i < width; i++)
                trace[i] = heartbeat[(i + offset) % heartbeat.Length];

            // Restore the typing cursor and its color after drawing the trace.
            Console.Write("\u001b7\u001b[1;1H\u001b[96m" + new string(trace) + "\u001b8");
            offset = (offset + 1) % heartbeat.Length;
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            disposed = true;
            timer.Dispose();
            Console.Write("\u001b7\u001b[r\u001b[H\u001b[2K\u001b8");
        }
    }
}
