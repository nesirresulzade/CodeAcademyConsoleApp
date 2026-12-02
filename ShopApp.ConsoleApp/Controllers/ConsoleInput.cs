using System.Globalization;
using ShopApp.Application.Exceptions;

namespace ShopApp.ConsoleApp.Controllers;

internal static class ConsoleInput
{
    public static T Read<T>(string prompt, Func<string, T> validate)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string value = Console.ReadLine() ?? throw new EndOfStreamException();
            if (value == "/cancel") throw new OperationCanceledException();
            try
            {
                return validate(value);
            }
            catch (Exception error) when (error is BusinessException or FormatException)
            {
                Console.WriteLine($"{error.Message} Yenidən daxil edin (menyu üçün /cancel).");
            }
        }
    }

    public static T ReadInteger<T>(string prompt, Func<int, T> validate) =>
        Read(prompt, text => int.TryParse(text, out int value)
            ? validate(value)
            : throw new FormatException($"{prompt} tam ədəd olmalıdır."));

    public static decimal ReadPrice() => Read("Qiymət", text =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.CurrentCulture, out decimal value)
            ? ShopApp.Application.Services.ShopValidation.Price(value)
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
