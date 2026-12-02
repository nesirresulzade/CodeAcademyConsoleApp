using ShopApp.Application.Constants;
using ShopApp.Application.Services;
using ShopApp.Application.Interfaces.Services;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp.Controllers;

internal sealed class CategoryController(ICategoryService service)
{
    public void Execute(int operation)
    {
        switch (operation)
        {
            case 1:
                var category = service.CreateCategory(ConsoleInput.Read("Ad", ShopValidation.CategoryName));
                Table.ShowCategories([category]);
                break;
            case 2:
                var existing = ConsoleInput.ReadInteger("Kateqoriya Id", service.GetCategoryById);
                string name = ConsoleInput.ReadName(existing.Name, ShopValidation.CategoryName);
                service.UpdateCategory(existing.Id, name);
                Console.WriteLine("Kateqoriya yeniləndi.");
                break;
            case 3:
                ConsoleInput.ReadIdAndExecute("Kateqoriya Id", service.DeleteCategoryById);
                Console.WriteLine("Kateqoriya silindi.");
                break;
            case 4:
                Table.ShowCategories([ConsoleInput.ReadInteger("Kateqoriya Id", service.GetCategoryById)]);
                break;
            case 5:
                Table.ShowCategories(service.SortCategoriesByName());
                break;
            case 6:
                Table.ShowCategories(service.SearchCategoriesByName(ConsoleInput.Read("Axtarış", text => ShopValidation.RequiredText(text, Messages.EmptySearchText))), "Uyğun kateqoriya tapılmadı.");
                break;
            case 7:
                Table.ShowCategories(service.GetAllCategories());
                break;
        }
    }
}
