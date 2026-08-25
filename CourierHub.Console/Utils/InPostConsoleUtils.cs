using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.Utils;

public class InPostConsoleUtils
{
    public static string? ReadShipmentId()
    {
        while (true)
        {
            System.Console.ForegroundColor = ConsoleColor.DarkGray;
            System.Console.Write("  Shipment ID: ");
            System.Console.ResetColor();

            var input = System.Console.ReadLine()?.Trim();
            System.Console.WriteLine();

            if (!string.IsNullOrEmpty(input))
                return input;

            ConsoleUtils.PrintError("Shipment ID cannot be empty. Try again or press Ctrl+C to cancel.");
            System.Console.WriteLine();
        }
    }
}
