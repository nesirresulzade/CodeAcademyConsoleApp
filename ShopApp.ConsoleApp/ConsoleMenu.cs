using ShopApp.Application.Exceptions;
using ShopApp.ConsoleApp.Controllers;
using ShopApp.ConsoleApp.UI.Animations;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp;

internal sealed class ConsoleMenu(CategoryController categories, ProductController products)
{
    public void Run()
    {
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        if (!Console.IsInputRedirected && !Console.IsOutputRedirected)
        {
            WelcomeAnimation.Show();
            LoadingAnimation.Show("Loading ShopApp");
            LoadingAnimation.ShowProgress();
            Console.Clear();
        }

        using var topLine = TopLineAnimation.Start();
        while (true)
        {
            bool hasCategories = categories.HasCategories;
            Menu.Show(hasCategories);
            string? input = Console.ReadLine();
            if (input is null) return;
            if (!int.TryParse(input, out int number) || !Enum.IsDefined((MenuOption)number) ||
                (!hasCategories && number >= (int)MenuOption.CreateProduct))
            {
                Console.WriteLine("Menyuda göstərilən əməliyyat nömrələrindən birini daxil edin.");
                continue;
            }

            var operation = (MenuOption)number;
            if (operation == MenuOption.Exit) return;
            try
            {
                if (operation <= MenuOption.GetAllCategories)
                    categories.Execute(operation);
                else
                    products.Execute(operation);
            }
            catch (BusinessException error)
            {
                Console.WriteLine(error.Message);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Əməliyyat ləğv edildi.");
            }
            catch (EndOfStreamException)
            {
                return;
            }
        }
    }
}
