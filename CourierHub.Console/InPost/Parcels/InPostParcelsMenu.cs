using CourierHub.Console.Utils;
using CourierHub.InPost;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Parcels;

internal class InPostParcelsMenu
{
    public static async Task RunAsync(InPostCourierProvider provider)
    {
        while (true)
        {
            ConsoleUtils.PrintMenuHeader("InPost › Parcels");
            ConsoleUtils.PrintMenuItem("1", "Create parcel");
            ConsoleUtils.PrintMenuItem("2", "Get label (PDF)");
            ConsoleUtils.PrintMenuItem("3", "Pay for parcel", "coming soon");
            ConsoleUtils.PrintMenuItem("4", "List parcels", "coming soon");
            ConsoleUtils.PrintMenuItem("5", "Create batch parcels", "coming soon");
            ConsoleUtils.PrintMenuItem("6", "List batch parcels", "coming soon");
            ConsoleUtils.PrintMenuItem("0", "Back");

            switch (ConsoleUtils.ReadChoice())
            {
                case "1": await CreateParcelAction.RunAsync(provider); break;
                case "2": await GetLabelAction.RunAsync(provider); break;
                case "3":
                case "4":
                case "5":
                case "6": ConsoleUtils.PrintComingSoon(); break;
                case "0": return;
                default: ConsoleUtils.PrintError("Unknown option."); break;
            }

            System.Console.WriteLine();
        }
    }
}