using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Shipments;

public class InPostShipmentsMenu : IMenu
{
    public static async Task RunMenuAsync(InPostCourierProvider provider)
    {
        while (true)
        {
            ConsoleUtils.PrintMenuHeader("InPost › Shipments");
            ConsoleUtils.PrintMenuItem("1", "Create shipment");
            ConsoleUtils.PrintMenuItem("2", "Create shipment as draft");
            ConsoleUtils.PrintMenuItem("3", "List shipments");
            ConsoleUtils.PrintMenuItem("4", "Get shipment");
            ConsoleUtils.PrintMenuItem("5", "Pay for shipment");
            ConsoleUtils.PrintMenuItem("6", "Get label (PDF)");
            ConsoleUtils.PrintMenuItem("7", "Create shipment batch");
            ConsoleUtils.PrintMenuItem("8", "Get shipment batch");
            ConsoleUtils.PrintMenuItem("0", "Back");

            switch (ConsoleUtils.ReadChoice())
            {
                case "1": await CreateShipmentAction.RunActionAsync(provider); break;
                case "2": await CreateShipmentAsOfferAction.RunActionAsync(provider); break;
                case "3": await ListShipmentsAction.RunActionAsync(provider); break;
                case "4": await GetShipmentAction.RunActionAsync(provider); break;
                case "5": await PayForShipmentAction.RunActionAsync(provider); break;
                case "6": await GetLabelAction.RunActionAsync(provider); break;
                case "7": await CreateShipmentBatchAction.RunActionAsync(provider); break;
                case "8": await GetShipmentBatchAction.RunActionAsync(provider); break;
                case "0": return;
                default: ConsoleUtils.PrintError("Unknown option."); break;
            }

            System.Console.WriteLine();
        }
    }
}