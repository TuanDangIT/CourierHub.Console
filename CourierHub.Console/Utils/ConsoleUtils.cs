using CourierHub.Core.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.Utils;

public class ConsoleUtils
{
    public static void PrintBanner()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkMagenta;
        System.Console.WriteLine(@"
   ██████╗ ██████╗ ██╗   ██╗██████╗ ██╗███████╗██████╗ ██╗  ██╗██╗   ██╗██████╗
  ██╔════╝██╔═══██╗██║   ██║██╔══██╗██║██╔════╝██╔══██╗██║  ██║██║   ██║██╔══██╗
  ██║     ██║   ██║██║   ██║██████╔╝██║█████╗  ██████╔╝███████║██║   ██║██████╔╝
  ██║     ██║   ██║██║   ██║██╔══██╗██║██╔══╝  ██╔══██╗██╔══██║██║   ██║██╔══██╗
  ╚██████╗╚██████╔╝╚██████╔╝██║  ██║██║███████╗██║  ██║██║  ██║╚██████╔╝██████╔╝
   ╚═════╝ ╚═════╝  ╚═════╝ ╚═╝  ╚═╝╚═╝╚══════╝╚═╝  ╚═╝╚═╝  ╚═╝ ╚═════╝ ╚═════╝");
        System.Console.ResetColor();

        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.WriteLine("  ─────────────────────────────────────────────────────────────────────────────");
        System.Console.ResetColor();

        System.Console.ForegroundColor = ConsoleColor.Gray;
        System.Console.Write("  A concept demo of the ");
        System.Console.ForegroundColor = ConsoleColor.White;
        System.Console.Write("CourierHub");
        System.Console.ForegroundColor = ConsoleColor.Gray;
        System.Console.WriteLine(" library — a unified .NET SDK that");
        System.Console.WriteLine("  streamlines integration with courier APIs like InPost, DPD,");
        System.Console.WriteLine("  and DHL behind a single, consistent interface.");
        System.Console.ResetColor();

        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.WriteLine("  ─────────────────────────────────────────────────────────────────────────────");
        System.Console.WriteLine();
        System.Console.ResetColor();
    }

    public static void PrintMenuItem(string number, string label, string hint = "")
    {
        System.Console.ForegroundColor = ConsoleColor.DarkMagenta;
        System.Console.Write($"  [{number}]");
        System.Console.ResetColor();
        System.Console.ForegroundColor = ConsoleColor.White;
        System.Console.Write($"  {label,-28}");
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.WriteLine(hint);
        System.Console.ResetColor();
    }

    public static void PrintMenuHeader(string title)
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.WriteLine($"  {title}:");
        System.Console.WriteLine();
        System.Console.ResetColor();
    }

    public static void PrintPrompt()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkMagenta;
        System.Console.Write("  › ");
        System.Console.ForegroundColor = ConsoleColor.Gray;
        System.Console.Write("Select action: ");
        System.Console.ResetColor();
    }

    public static void PrintStep(string label, string value)
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.Write($"  ▸ {label, -20}");
        System.Console.ForegroundColor = ConsoleColor.Cyan;
        System.Console.WriteLine(value);
        System.Console.ResetColor();
    }

    public static void PrintSectionLine(string title)
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        var pad = new string('─', 48 - Math.Min(title.Length, 47));
        System.Console.WriteLine($"  ── {title} {pad}");
        System.Console.ResetColor();
    }

    public static void PrintOk(string message)
    {
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine($"  ✓ {message}");
        System.Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine($"  ✗ {message}");
        System.Console.ResetColor();
    }

    public static void PrintComingSoon()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkYellow;
        System.Console.WriteLine("  This operation is not yet implemented in the demo.");
        System.Console.ResetColor();
    }

    public static string? ReadChoice()
    {
        PrintPrompt();
        var choice = System.Console.ReadLine()?.Trim();
        System.Console.WriteLine();
        return choice;
    }

    public static void PrintErrors(IReadOnlyList<Error> errors)
    {
        PrintSectionLine("Error");
        for (int i = 0; i < errors.Count; i++)
        {
            var error = errors[i];
            if (error.Title is not null) PrintStep("Title", error.Title);
            PrintStep("Code", error.Code);
            if (error.Description is not null) PrintStep("Description", error.Description);
            if (i < errors.Count - 1) System.Console.WriteLine();
        }
        System.Console.WriteLine();
        PrintError("Operation failed.");
    }
}
