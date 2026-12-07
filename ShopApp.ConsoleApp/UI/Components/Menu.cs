using ShopApp.ConsoleApp.UI.Constants;
using ShopApp.ConsoleApp.UI.Extensions;

namespace ShopApp.ConsoleApp.UI.Components
{
    public static class Menu
    {
        public static void Show(bool hasCategories)
        {
            Header.Show("MAIN MENU");

            Console.WriteLine("CATEGORY MANAGEMENT".WithColor(ConsoleColors.Primary));

            Console.WriteLine($"{(int)MenuOption.CreateCategory:D2}. Create category");
            Console.WriteLine($"{(int)MenuOption.UpdateCategory:D2}. Update category");
            Console.WriteLine($"{(int)MenuOption.DeleteCategoryById:D2}. Delete category by ID");
            Console.WriteLine($"{(int)MenuOption.GetCategoryById:D2}. Get category by ID");
            Console.WriteLine($"{(int)MenuOption.SortCategoriesByName:D2}. Sort categories by name");
            Console.WriteLine($"{(int)MenuOption.SearchCategoriesByName:D2}. Search categories by name");
            Console.WriteLine($"{(int)MenuOption.GetAllCategories:D2}. Get all categories");

            Console.WriteLine();

            if (hasCategories)
            {
                Console.WriteLine("PRODUCT MANAGEMENT".WithColor(ConsoleColors.Secondary));

                Console.WriteLine($"{(int)MenuOption.CreateProduct:D2}. Create product");
                Console.WriteLine($"{(int)MenuOption.UpdateProduct:D2}. Update product");
                Console.WriteLine($"{(int)MenuOption.DeleteProductById:D2}. Delete product by ID");
                Console.WriteLine($"{(int)MenuOption.GetProductById:D2}. Get product by ID");
                Console.WriteLine($"{(int)MenuOption.SearchProductsByName:D2}. Search products by name");
                Console.WriteLine($"{(int)MenuOption.FilterProductsByCategoryName:D2}. Filter products by category");
                Console.WriteLine($"{(int)MenuOption.SortProductsByPrice:D2}. Sort products by price");
                Console.WriteLine($"{(int)MenuOption.GetAllProducts:D2}. Get all products");
            }

            Console.WriteLine();

            Console.WriteLine($"{(int)MenuOption.Exit:D2}. Exit application".WithColor(ConsoleColors.Error));

            Console.WriteLine();

            Console.WriteLine("Əməliyyat zamanı menyuya qayıtmaq üçün Esc düyməsini basın.");
            Console.Write("Select operation: ".WithColor(ConsoleColors.Success));
        }
    }
}