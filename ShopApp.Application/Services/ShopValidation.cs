using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;

namespace ShopApp.Application.Services;

public static class ShopValidation
{
    public static string RequiredText(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new BusinessException(message);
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
