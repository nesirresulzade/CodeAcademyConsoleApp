using ShopApp.Application.Constants;
using ShopApp.Application.Services;
using ShopApp.Application.Interfaces.Services;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp.Controllers;

internal sealed class ProductController(IProductService service, ICategoryService categories)
{
    public void Execute(MenuOption operation)
    {
        switch (operation)
        {
            case MenuOption.CreateProduct:
                var product = service.CreateProduct(ConsoleInput.Read("Ad", name => service.ValidateName(name)),
                    ConsoleInput.ReadInteger("Say", ShopValidation.Count), ConsoleInput.ReadPrice(), ConsoleInput.ReadInteger("Kateqoriya Id", categories.GetCategoryById).Id);
                Table.ShowProducts([product]);
                break;
            case MenuOption.UpdateProduct:
                var existing = ConsoleInput.ReadInteger("Məhsul Id", service.GetProductById);
                string name = ConsoleInput.ReadName(existing.Name, value => service.ValidateName(value, existing.Id));
                service.UpdateProduct(existing.Id, name,
                    ConsoleInput.ReadInteger("Say", ShopValidation.Count), ConsoleInput.ReadPrice(), ConsoleInput.ReadInteger("Kateqoriya Id", categories.GetCategoryById).Id);
                Console.WriteLine("Məhsul yeniləndi.");
                break;
            case MenuOption.DeleteProductById:
                ConsoleInput.ReadIdAndExecute("Məhsul Id", service.DeleteProductById);
                Console.WriteLine("Məhsul silindi.");
                break;
            case MenuOption.GetProductById:
                Table.ShowProducts([ConsoleInput.ReadInteger("Məhsul Id", service.GetProductById)]);
                break;
            case MenuOption.SearchProductsByName:
                Table.ShowProducts(service.SearchProductsByName(ConsoleInput.Read("Axtarış", text => ShopValidation.RequiredText(text, Messages.EmptySearchText))), "Uyğun məhsul tapılmadı.");
                break;
            case MenuOption.FilterProductsByCategoryName:
                Table.ShowProducts(service.FilterProductsByCategoryName(ConsoleInput.Read("Kateqoriya adı", text => ShopValidation.RequiredText(text, Messages.EmptyCategoryName))), "Uyğun məhsul tapılmadı.");
                break;
            case MenuOption.SortProductsByPrice:
                Table.ShowProducts(service.SortProductsByPrice());
                break;
            case MenuOption.GetAllProducts:
                Table.ShowProducts(service.GetAllProducts());
                break;
        }
    }
}
