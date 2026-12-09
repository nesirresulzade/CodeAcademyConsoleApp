using ShopApp.ConsoleApp.Helpers;
using ShopApp.Application.Services;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp.Controllers;

internal sealed class CategoryController(ICategoryService service)
{
    public bool HasCategories => service.GetAllCategories().Count > 0;

    public void Execute(MenuOption operation)
    {
        var all = service.GetAllCategories();
        Table.ShowCategories(all);
        if (operation == MenuOption.GetAllCategories || (all.Count == 0 && operation != MenuOption.CreateCategory))
            return;

        switch (operation)
        {
            case MenuOption.CreateCategory:
                var category = service.CreateCategory(ConsoleInput.Read("Ad", name => service.ValidateName(name)));
                Table.ShowCategories([category]);
                Console.WriteLine($"Kateqoriya «{category.Name}» uğurla yaradıldı (Id {category.Id}).");
                break;
            case MenuOption.UpdateCategory:
                var existing = ConsoleInput.ReadInteger("Kateqoriya Id", service.GetCategoryById);
                string name = ConsoleInput.ReadName(existing.Name, value => service.ValidateName(value, existing.Id));
                service.UpdateCategory(existing.Id, name);
                Console.WriteLine("Kateqoriya uğurla yeniləndi.");
                break;
            case MenuOption.DeleteCategoryById:
                ConsoleInput.ReadIdAndExecute("Kateqoriya Id", service.DeleteCategoryById);
                Console.WriteLine("Kateqoriya uğurla silindi.");
                break;
            case MenuOption.GetCategoryById:
                Table.ShowCategories([ConsoleInput.ReadInteger("Kateqoriya Id", service.GetCategoryById)]);
                break;
            case MenuOption.SortCategoriesByName:
                Table.ShowCategories(service.SortCategoriesByName(ConsoleInput.ReadDescending("A-dan Z-yə", "Z-dən A-ya")));
                break;
            case MenuOption.SearchCategoriesByName:
                string searchText = ConsoleInput.Read("Axtarış", text => text);
                Table.ShowCategories(string.IsNullOrWhiteSpace(searchText)
                    ? service.GetAllCategories()
                    : service.SearchCategoriesByName(searchText), "Uyğun kateqoriya tapılmadı.");
                break;
        }
    }
}
