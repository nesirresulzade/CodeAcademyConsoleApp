using System.Globalization;
using System.Text;
using ShopApp.Application.Helpers;
using ShopApp.Application.Exceptions;

namespace ShopApp.ConsoleApp.Helpers;

internal static class ConsoleInput
{
    public static T Read<T>(string prompt, Func<string, T> validate)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string value = ReadLine();

            try
            {
                return validate(value);
            }
            catch (Exception error) when (error is BusinessException or FormatException)
            {
                Console.WriteLine($"{error.Message} Yenidən daxil edin (menyu üçün Esc).");
            }
        }
    }

    private static string ReadLine()
    {
        if (Console.IsInputRedirected)
        {
            string line = Console.ReadLine() ?? throw new EndOfStreamException();
            if (line.Contains('\u001b')) throw new OperationCanceledException();
            return line;
        }

        var input = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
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
                    if (!char.IsControl(key.KeyChar))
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
        });

    public static T ReadInteger<T>(string prompt, Func<int, T> validate) =>
        Read(prompt, text => int.TryParse(text, out int value)
            ? validate(value)
            : throw new FormatException($"{prompt} tam ədəd olmalıdır."));

    public static decimal ReadPrice() => Read("Qiymət", text =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.CurrentCulture, out decimal value)
            ? ShopValidation.Price(value)
            : throw new FormatException("Qiymət ədəd olmalıdır."));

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
