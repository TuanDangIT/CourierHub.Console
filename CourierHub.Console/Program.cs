using CourierHub.Console.InPost;
using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var providers = new CourierProviders(config);

ConsoleUtils.PrintBanner();

while (true)
{
    try
    {
        ConsoleUtils.PrintMenuHeader("Select courier provider");
        ConsoleUtils.PrintMenuItem("1", "InPost");
        ConsoleUtils.PrintMenuItem("2", "DPD", "coming soon");
        ConsoleUtils.PrintMenuItem("0", "Exit");

        switch (ConsoleUtils.ReadChoice())
        {
            case "1": await InPostMenu.RunMenuAsync(providers.InPost); break;
            case "2": ConsoleUtils.PrintComingSoon(); break;
            case "0":
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  Goodbye.");
                Console.ResetColor();
                Console.WriteLine();
                return;
            default:
                ConsoleUtils.PrintError("Unknown option. Please select a valid action.");
                break;
        }

        Console.WriteLine();
    }
    catch (Exception ex)
    {
        ConsoleUtils.PrintError($"An unexpected error occurred: {ex.Message}");
        Console.WriteLine();
    }
}