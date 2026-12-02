using ShopApp.ConsoleApp.UI.Constants;

namespace ShopApp.ConsoleApp.UI.Components
{
    public static class Menu
    {
        public static void Show()
        {
            Header.Show("MAIN MENU");

            Console.WriteLine(
                $"{ConsoleColors.Primary}" +
                "CATEGORY MANAGEMENT" +
                $"{ConsoleColors.Reset}"
            );

            Console.WriteLine("01. Create category");
            Console.WriteLine("02. Update category");
            Console.WriteLine("03. Delete category by ID");
            Console.WriteLine("04. Get category by ID");
            Console.WriteLine("05. Sort categories by name");
            Console.WriteLine("06. Search categories by name");
            Console.WriteLine("07. Get all categories");

            Console.WriteLine();

            Console.WriteLine(
                $"{ConsoleColors.Secondary}" +
                "PRODUCT MANAGEMENT" +
                $"{ConsoleColors.Reset}"
            );

            Console.WriteLine("08. Create product");
            Console.WriteLine("09. Update product");
            Console.WriteLine("10. Delete product by ID");
            Console.WriteLine("11. Get product by ID");
            Console.WriteLine("12. Search products by name");
            Console.WriteLine("13. Filter products by category");
            Console.WriteLine("14. Sort products by price");
            Console.WriteLine("15. Get all products");

            Console.WriteLine();

            Console.WriteLine(
                $"{ConsoleColors.Error}" +
                "00. Exit application" +
                $"{ConsoleColors.Reset}"
            );

            Console.WriteLine();

            Console.Write(
                $"{ConsoleColors.Success}" +
                "Select operation: " +
                $"{ConsoleColors.Reset}"
            );
        }
    }
}