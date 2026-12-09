using ShopApp.Application.Helpers;
using ShopApp.ConsoleApp.Helpers;
using ShopApp.Application.Services;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp.Controllers;

internal sealed class ProductController(IProductService service, ICategoryService categories)
{
    public void Execute(MenuOption operation)
    {
        var all = service.GetAllProducts();
        Table.ShowProducts(all);
        if (operation == MenuOption.GetAllProducts || (all.Count == 0 && operation != MenuOption.CreateProduct))
            return;

        if (operation is MenuOption.CreateProduct or MenuOption.UpdateProduct or MenuOption.FilterProductsByCategoryName)
            Table.ShowCategories(categories.GetAllCategories());

        switch (operation)
        {
            case MenuOption.CreateProduct:
                var product = service.CreateProduct(ConsoleInput.Read("Ad", name => service.ValidateName(name)),
                    ConsoleInput.ReadInteger("Say", ShopValidation.Count), ConsoleInput.ReadPrice(), ConsoleInput.ReadInteger("Kateqoriya Id", categories.GetCategoryById).Id);
                Table.ShowProducts([product]);
                Console.WriteLine($"Məhsul «{product.Name}» uğurla yaradıldı (Id {product.Id}).");
                break;
            case MenuOption.UpdateProduct:
                var existing = ConsoleInput.ReadInteger("Məhsul Id", service.GetProductById);
                string name = ConsoleInput.ReadName(existing.Name, value => service.ValidateName(value, existing.Id));
                int count = ConsoleInput.ReadInteger("Say", ShopValidation.Count, existing.Count);
                decimal price = ConsoleInput.ReadPrice(existing.Price);
                var category = ConsoleInput.ReadInteger("Kateqoriya Id", categories.GetCategoryById, existing.Category.Id);
                service.UpdateProduct(existing.Id, name, count, price, category.Id);
                Console.WriteLine("Məhsul uğurla yeniləndi.");
                break;
            case MenuOption.DeleteProductById:
                ConsoleInput.ReadIdAndExecute("Məhsul Id", service.DeleteProductById);
                Console.WriteLine("Məhsul uğurla silindi.");
                break;
            case MenuOption.GetProductById:
                Table.ShowProducts([ConsoleInput.ReadInteger("Məhsul Id", service.GetProductById)]);
                break;
            case MenuOption.SearchProductsByName:
                string searchText = ConsoleInput.Read("Axtarış", text => text);
                Table.ShowProducts(string.IsNullOrWhiteSpace(searchText)
                    ? service.GetAllProducts()
                    : service.SearchProductsByName(searchText), "Uyğun məhsul tapılmadı.");
                break;
            case MenuOption.FilterProductsByCategoryName:
                Table.ShowProducts(service.FilterProductsByCategoryName(ConsoleInput.Read("Kateqoriya adı", ShopValidation.CategoryName)), "Uyğun məhsul tapılmadı.");
                break;
            case MenuOption.SortProductsByPrice:
                Table.ShowProducts(service.SortProductsByPrice(ConsoleInput.ReadDescending("ucuzdan bahaya", "bahadan ucuza")));
                break;
        }
    }
}
