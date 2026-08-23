using CourierHub.Console.InPost.Parcels;
using CourierHub.Console.Utils;
using CourierHub.Core.Http;
using CourierHub.InPost;
using CourierHub.InPost.Configurations;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost;

internal class InPostMenu
{
    public static async Task RunAsync(InPostCourierProvider inPostCourierProvider)
    {
        while (true)
        {
            ConsoleUtils.PrintMenuHeader("InPost › Select category");
            ConsoleUtils.PrintMenuItem("1", "Parcels");
            ConsoleUtils.PrintMenuItem("2", "Shipments", "coming soon");
            ConsoleUtils.PrintMenuItem("3", "Points", "coming soon");
            ConsoleUtils.PrintMenuItem("0", "Back");

            switch (ConsoleUtils.ReadChoice())
            {
                case "1": await InPostParcelsMenu.RunAsync(inPostCourierProvider); break;
                case "2":
                case "3": ConsoleUtils.PrintComingSoon(); break;
                case "0": return;
                default: ConsoleUtils.PrintError("Unknown option."); break;
            }

            System.Console.WriteLine();
        }
    }
}