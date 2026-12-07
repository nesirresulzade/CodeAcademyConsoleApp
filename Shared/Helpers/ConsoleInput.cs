using System.Globalization;
using System.Text;
using ShopApp.Application.Helpers;
using ShopApp.Application.Exceptions;

namespace ShopApp.ConsoleApp.Helpers;

internal static class ConsoleInput
{
    public static T Read<T>(string prompt, Func<string, T> validate) =>
        Read(prompt, validate, c => char.IsLetterOrDigit(c) || c == ' ');

    private static T Read<T>(string prompt, Func<string, T> validate, Func<char, bool> allowed)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            try
            {
                return validate(ReadLine(allowed));
            }
            catch (Exception error) when (error is BusinessException or FormatException)
            {
                Console.WriteLine($"{error.Message} Yenidən daxil edin (menyu üçün Esc).");
            }
        }
    }

    private static string ReadLine(Func<char, bool> allowed)
    {
        if (Console.IsInputRedirected)
        {
            string line = Console.ReadLine() ?? throw new EndOfStreamException();
            if (line == "\u001b") throw new OperationCanceledException();
            if (!line.All(allowed)) throw new FormatException("Bu sahədə icazə verilməyən simvol var.");
            return line;
        }

        var input = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if ((key.Modifiers & (ConsoleModifiers.Control | ConsoleModifiers.Alt)) != 0)
                continue;

            switch (key.Key)
            {
                case ConsoleKey.Escape:
                    Console.WriteLine();
                    throw new OperationCanceledException();
                case ConsoleKey.Enter:
                    Console.WriteLine();
                    return input.ToString();
                case ConsoleKey.Backspace when input.Length > 0:
                    input.Length--;
                    Console.Write("\b \b");
                    break;
                default:
                    if (allowed(key.KeyChar))
                    {
                        input.Append(key.KeyChar);
                        Console.Write(key.KeyChar);
                    }
                    break;
            }
        }
    }

    public static bool ReadDescending(string ascending, string descending) =>
        Read($"Sıralama qaydasını seçin (1 — {ascending}, 2 — {descending})", text => text.Trim() switch
        {
            "1" => false,
            "2" => true,
            _ => throw new FormatException("1 və ya 2 daxil edin.")
        }, char.IsAsciiDigit);

    public static T ReadInteger<T>(string prompt, Func<int, T> validate) =>
        Read(prompt, text => int.TryParse(text, out int value)
            ? validate(value)
            : throw new FormatException($"{prompt} tam ədəd olmalıdır."), char.IsAsciiDigit);

    public static decimal ReadPrice() => Read("Qiymət", text =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
            CultureInfo.CurrentCulture, out decimal value)
            ? ShopValidation.Price(value)
            : throw new FormatException("Qiymət ədəd olmalıdır."),
        c => char.IsAsciiDigit(c) || CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator.Contains(c));

    public static string ReadName(string current, Func<string, string> validate) =>
        Read($"Yeni ad (Enter ilə «{current}» saxlanılır)", text => text.Length == 0 ? current : validate(text));

    public static void ReadIdAndExecute(string prompt, Action<int> action)
    {
        ReadInteger(prompt, id =>
        {
            action(id);
            return id;
        });
    }
}
