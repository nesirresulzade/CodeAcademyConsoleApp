using ShopApp.Application.Constants;
using ShopApp.Application.Services;
using ShopApp.Application.Interfaces.Services;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp.Controllers;

internal sealed class ProductController(IProductService service, ICategoryService categories)
{
    public void Execute(int operation)
    {
        switch (operation)
        {
            case 8:
                var product = service.CreateProduct(ConsoleInput.Read("Ad", ShopValidation.ProductName),
                    ConsoleInput.ReadInteger("Say", ShopValidation.Count), ConsoleInput.ReadPrice(), ConsoleInput.ReadInteger("Kateqoriya Id", categories.GetCategoryById).Id);
                Table.ShowProducts([product]);
                break;
            case 9:
                var existing = ConsoleInput.ReadInteger("Məhsul Id", service.GetProductById);
                string name = ConsoleInput.ReadName(existing.Name, ShopValidation.ProductName);
                service.UpdateProduct(existing.Id, name,
                    ConsoleInput.ReadInteger("Say", ShopValidation.Count), ConsoleInput.ReadPrice(), ConsoleInput.ReadInteger("Kateqoriya Id", categories.GetCategoryById).Id);
                Console.WriteLine("Məhsul yeniləndi.");
                break;
            case 10:
                ConsoleInput.ReadIdAndExecute("Məhsul Id", service.DeleteProductById);
                Console.WriteLine("Məhsul silindi.");
                break;
            case 11:
                Table.ShowProducts([ConsoleInput.ReadInteger("Məhsul Id", service.GetProductById)]);
                break;
            case 12:
                Table.ShowProducts(service.SearchProductsByName(ConsoleInput.Read("Axtarış", text => ShopValidation.RequiredText(text, Messages.EmptySearchText))), "Uyğun məhsul tapılmadı.");
                break;
            case 13:
                Table.ShowProducts(service.FilterProductsByCategoryName(ConsoleInput.Read("Kateqoriya adı", text => ShopValidation.RequiredText(text, Messages.EmptyCategoryName))), "Uyğun məhsul tapılmadı.");
                break;
            case 14:
                Table.ShowProducts(service.SortProductsByPrice());
                break;
            case 15:
                Table.ShowProducts(service.GetAllProducts());
                break;
        }
    }
}
