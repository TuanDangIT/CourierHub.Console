using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Parcels;

public class InPostParcelsMenu : IMenu
{
    public static async Task RunMenuAsync(InPostCourierProvider provider)
    {
        while (true)
        {
            ConsoleUtils.PrintMenuHeader("InPost › Parcels");
            ConsoleUtils.PrintMenuItem("1", "Create parcel");
            ConsoleUtils.PrintMenuItem("2", "Get label (PDF)");
            ConsoleUtils.PrintMenuItem("3", "Pay for parcel", "coming soon");
            ConsoleUtils.PrintMenuItem("4", "List parcels");
            ConsoleUtils.PrintMenuItem("5", "Get parcel");
            ConsoleUtils.PrintMenuItem("6", "Create parcel batch");
            ConsoleUtils.PrintMenuItem("7", "Get parcel batch", "coming soon");
            ConsoleUtils.PrintMenuItem("0", "Back");

            switch (ConsoleUtils.ReadChoice())
            {
                case "1": await CreateParcelAction.RunActionAsync(provider); break;
                case "2": await GetLabelAction.RunActionAsync(provider); break;
                case "3": ConsoleUtils.PrintComingSoon(); break;
                case "4": await ListParcelsAction.RunActionAsync(provider); break;
                case "5": await GetParcelAction.RunActionAsync(provider); break;
                case "6": await CreateBatchParcelAction.RunActionAsync(provider); break;
                case "7": await GetParcelBatchAction.RunActionAsync(provider); break;
                case "0": return;
                default: ConsoleUtils.PrintError("Unknown option."); break;
            }

            System.Console.WriteLine();
        }
    }
}