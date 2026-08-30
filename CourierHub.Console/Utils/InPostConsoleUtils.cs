using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.Utils;

public class InPostConsoleUtils
{
    public static string? ReadShipmentId()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.Write("  Shipment Id: ");
        System.Console.ResetColor();

        var input = System.Console.ReadLine()?.Trim();
        System.Console.WriteLine();

        if (!string.IsNullOrEmpty(input))
            return input;

        ConsoleUtils.PrintError("Shipment Id cannot be empty.");
        System.Console.WriteLine();

        return null;
    }

    public static string? ReadOfferId()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.Write("  Offer Id: ");
        System.Console.ResetColor();

        var input = System.Console.ReadLine()?.Trim();
        System.Console.WriteLine();

        if (!string.IsNullOrEmpty(input))
            return input;

        ConsoleUtils.PrintError("Offer Id cannot be empty.");
        System.Console.WriteLine();

        return null;
    }

    public static string? ReadParcelId()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.Write("  Parcel Id: ");
        System.Console.ResetColor();

        var input = System.Console.ReadLine()?.Trim();
        System.Console.WriteLine();

        if (!string.IsNullOrEmpty(input))
            return input;

        ConsoleUtils.PrintError("Parcel Id cannot be empty.");
        System.Console.WriteLine();

        return null;
    }

    public static string? ReadBatchId()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.Write("  Batch Id: ");
        System.Console.ResetColor();

        var input = System.Console.ReadLine()?.Trim();
        System.Console.WriteLine();

        if (!string.IsNullOrEmpty(input))
            return input;

        ConsoleUtils.PrintError("Batch Id cannot be empty.");
        System.Console.WriteLine();

        return null;
    }

    public static (string Page, string PerPage)? ReadPageDetails()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.Write("  Page: ");

        var page = System.Console.ReadLine()?.Trim();
        System.Console.WriteLine();

        System.Console.Write("  Per Page: ");
        System.Console.ResetColor();

        var perPage = System.Console.ReadLine()?.Trim();
        System.Console.WriteLine();

        if (!string.IsNullOrEmpty(page) && !string.IsNullOrEmpty(perPage))
            return (page, perPage);

        ConsoleUtils.PrintError("Page and Per Page cannot be empty. Try again or press Ctrl+C to cancel.");
        System.Console.WriteLine();

        return null;
    }
}
