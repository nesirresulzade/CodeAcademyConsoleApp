using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Extensions;

namespace ShopApp.Application.Helpers;

public static class ShopValidation
{
    public static string RequiredText(string value, string message)
    {
        if (value.IsBlank()) throw new BusinessException(message);
        if (value.Any(c => !char.IsAsciiLetterOrDigit(c) && c != ' '))
            throw new BusinessException(Messages.InvalidTextCharacters);
        return value.Trim();
    }

    public static string CategoryName(string value)
    {
        string name = RequiredText(value, Messages.EmptyCategoryName);
        if (name.Any(char.IsDigit))
            throw new BusinessException("Kateqoriya adında rəqəm ola bilməz.");
        return name;
    }

    public static string ProductName(string value) => RequiredText(value, Messages.EmptyProductName);

    public static int Count(int value) => value >= 0 ? value : throw new BusinessException(Messages.NegativeProductCount);

    public static decimal Price(decimal value) => value >= 0 ? value : throw new BusinessException(Messages.NegativeProductPrice);
}
