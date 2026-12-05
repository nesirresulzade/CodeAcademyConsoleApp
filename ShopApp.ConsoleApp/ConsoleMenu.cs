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
            Menu.Show();
            string? input = Console.ReadLine();
            if (input is null) return;
            if (!int.TryParse(input, out int number) || !Enum.IsDefined((MenuOption)number))
            {
                Console.WriteLine("0–15 arasında əməliyyat nömrəsi daxil edin.");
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
