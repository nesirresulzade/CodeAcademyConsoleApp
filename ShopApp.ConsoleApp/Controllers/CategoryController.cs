using ShopApp.Application.Constants;
using ShopApp.Application.Services;
using ShopApp.Application.Interfaces.Services;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp.Controllers;

internal sealed class CategoryController(ICategoryService service)
{
    public void Execute(MenuOption operation)
    {
        switch (operation)
        {
            case MenuOption.CreateCategory:
                var category = service.CreateCategory(ConsoleInput.Read("Ad", name => service.ValidateName(name)));
                Table.ShowCategories([category]);
                break;
            case MenuOption.UpdateCategory:
                var existing = ConsoleInput.ReadInteger("Kateqoriya Id", service.GetCategoryById);
                string name = ConsoleInput.ReadName(existing.Name, value => service.ValidateName(value, existing.Id));
                service.UpdateCategory(existing.Id, name);
                Console.WriteLine("Kateqoriya yeniləndi.");
                break;
            case MenuOption.DeleteCategoryById:
                ConsoleInput.ReadIdAndExecute("Kateqoriya Id", service.DeleteCategoryById);
                Console.WriteLine("Kateqoriya silindi.");
                break;
            case MenuOption.GetCategoryById:
                Table.ShowCategories([ConsoleInput.ReadInteger("Kateqoriya Id", service.GetCategoryById)]);
                break;
            case MenuOption.SortCategoriesByName:
                Table.ShowCategories(service.SortCategoriesByName());
                break;
            case MenuOption.SearchCategoriesByName:
                Table.ShowCategories(service.SearchCategoriesByName(ConsoleInput.Read("Axtarış", text => ShopValidation.RequiredText(text, Messages.EmptySearchText))), "Uyğun kateqoriya tapılmadı.");
                break;
            case MenuOption.GetAllCategories:
                Table.ShowCategories(service.GetAllCategories());
                break;
        }
    }
}
