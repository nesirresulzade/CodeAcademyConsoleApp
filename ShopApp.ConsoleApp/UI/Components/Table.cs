using ShopApp.ConsoleApp.UI.Constants;
using ShopApp.Domain.Models;

namespace ShopApp.ConsoleApp.UI.Components
{
    public static class Table
    {
        public static void ShowCategories(
            List<Category> categories, string emptyMessage = "Kateqoriya siyahisi bosdur!")
        {
            if (categories.Count == 0)
            {
                Console.WriteLine(
                    $"{ConsoleColors.Warning}" +
                    emptyMessage +
                    $"{ConsoleColors.Reset}"
                );

                return;
            }

            Console.WriteLine(ConsoleColors.Primary);

            Console.WriteLine(new string('─', 65));

            Console.WriteLine(
                $"{"ID",-5} {"Name",-25} {"Created Date",-20}"
            );

            Console.WriteLine(new string('─', 65));
            Console.WriteLine(ConsoleColors.Reset);

            foreach (Category category in categories)
            {
                Console.WriteLine(
                    $"{category.Id,-5} " +
                    $"{category.Name,-25} " +
                    $"{category.CreatedDate:dd.MM.yyyy}"
                );
            }

            Console.WriteLine(new string('─', 65));

            Console.WriteLine(
                $"Total categories: {categories.Count}"
            );
        }

        public static void ShowProducts(
            List<Product> products, string emptyMessage = "Mehsul siyahisi bosdur!")
        {
            if (products.Count == 0)
            {
                Console.WriteLine(
                    $"{ConsoleColors.Warning}" +
                    emptyMessage +
                    $"{ConsoleColors.Reset}"
                );

                return;
            }

            Console.WriteLine(ConsoleColors.Primary);

            Console.WriteLine(new string('─', 85));

            Console.WriteLine(
                $"{"ID",-5} {"Name",-20} {"Count",-8} " +
                $"{"Price",-15} {"Category",-20} Created Date"
            );

            Console.WriteLine(new string('─', 85));
            Console.WriteLine(ConsoleColors.Reset);

            foreach (Product product in products)
            {
                string countColor = product.Count == 0
                    ? ConsoleColors.Error
                    : ConsoleColors.Success;

                Console.Write(
                    $"{product.Id,-5} " +
                    $"{product.Name,-20} "
                );

                Console.Write(
                    $"{countColor}{product.Count,-8}" +
                    $"{ConsoleColors.Reset} "
                );

                Console.WriteLine(
                    $"{product.Price,-15:F2} " +
                    $"{product.Category.Name,-20} {product.CreatedDate:dd.MM.yyyy}"
                );
            }

            Console.WriteLine(new string('─', 85));

            Console.WriteLine(
                $"Total products: {products.Count}"
            );
        }
    }
}
