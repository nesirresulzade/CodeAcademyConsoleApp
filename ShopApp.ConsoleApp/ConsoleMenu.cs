using ShopApp.Application.Exceptions;
using ShopApp.ConsoleApp.Controllers;
using ShopApp.ConsoleApp.Helpers;
using ShopApp.ConsoleApp.UI.Animations;
using ShopApp.ConsoleApp.UI.Components;

namespace ShopApp.ConsoleApp;

internal sealed class ConsoleMenu(CategoryController categories, ProductController products)
{
    public void Run()
    {
        if (Console.IsInputRedirected) Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        if (!Console.IsInputRedirected && !Console.IsOutputRedirected)
        {
            WelcomeAnimation.Show();
            LoadingAnimation.Show("Loading ShopApp");
            LoadingAnimation.ShowProgress();
            Console.Clear();
        }

        bool captureShortcuts = !Console.IsInputRedirected;
        bool originalControlC = captureShortcuts && Console.TreatControlCAsInput;
        try
        {
            if (captureShortcuts) Console.TreatControlCAsInput = true;
            RunMenu();
        }
        finally
        {
            if (captureShortcuts) Console.TreatControlCAsInput = originalControlC;
        }
    }

    private void RunMenu()
    {
        using var topLine = TopLineAnimation.Start();
        while (true)
        {
            bool hasCategories = categories.HasCategories;
            Menu.Show(hasCategories);
            try
            {
                var operation = ConsoleInput.ReadInteger("Əməliyyatı seçin", number =>
                {
                    var option = (MenuOption)number;
                    if (!Enum.IsDefined(option) || (!hasCategories && option >= MenuOption.CreateProduct))
                        throw new FormatException("Menyuda göstərilən əməliyyat nömrələrindən birini daxil edin.");
                    return option;
                });

                if (operation == MenuOption.Exit) return;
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
