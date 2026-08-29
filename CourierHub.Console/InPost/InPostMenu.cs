using CourierHub.Console.InPost.Shipments;
using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.Core.Http;
using CourierHub.InPost;
using CourierHub.InPost.Configurations;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost;

public class InPostMenu : IMenu
{
    public static async Task RunMenuAsync(InPostCourierProvider inPostCourierProvider)
    {
        while (true)
        {
            ConsoleUtils.PrintMenuHeader("InPost › Select category");
            ConsoleUtils.PrintMenuItem("1", "Shipments");
            ConsoleUtils.PrintMenuItem("2", "Points", "coming soon");
            ConsoleUtils.PrintMenuItem("0", "Back");

            switch (ConsoleUtils.ReadChoice())
            {
                case "1": await InPostShipmentsMenu.RunMenuAsync(inPostCourierProvider); break;
                case "2":
                case "3": ConsoleUtils.PrintComingSoon(); break;
                case "0": return;
                default: ConsoleUtils.PrintError("Unknown option."); break;
            }

            System.Console.WriteLine();
        }
    }
}