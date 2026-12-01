

namespace ShopApp.Application.Extensions
{
    public static class StringExtensions
    {
        public static bool IsBlank(this string? value)
        {
            return string.IsNullOrWhiteSpace(value);
        }
    }
}
