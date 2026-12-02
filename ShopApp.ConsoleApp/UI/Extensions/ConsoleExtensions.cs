using ShopApp.ConsoleApp.UI.Constants;

namespace ShopApp.ConsoleApp.UI.Extensions;

public static class ConsoleExtensions
{
    public static string WithColor(this string text, string color)
    {
        return $"{color}{text}{ConsoleColors.Reset}";
    }
}
