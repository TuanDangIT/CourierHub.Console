using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Parcels;

internal class GetLabelAction
{
    private const string LabelsFolder = "Labels";

    public static async Task RunAsync(InPostCourierProvider provider)
    {
        var shipmentId = ReadShipmentId();
        if (shipmentId is null) return;

        var request = new GetLabelRequest
        {
            ShipmentId = shipmentId
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Shipment ID", request.ShipmentId);
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Parcels.GetLabelAsync(request);

        System.Console.WriteLine();

        if (response.IsSuccess)
        {
            var outputPath = SaveLabel(request.ShipmentId, response.Value);

            ConsoleUtils.PrintSectionLine("Response");
            ConsoleUtils.PrintStep("File", $"{request.ShipmentId}.pdf");
            ConsoleUtils.PrintStep("Size", $"{response.Value.Length:N0} bytes");
            ConsoleUtils.PrintStep("Saved", outputPath);
            System.Console.WriteLine();
            ConsoleUtils.PrintOk("Label downloaded successfully.");
        }
        else
        {
            ConsoleUtils.PrintSectionLine("Error");
            for (int i = 0; i < response.Errors.Count; i++)
            {
                var e = response.Errors[i];
                ConsoleUtils.PrintStep("Title", e.Title);
                ConsoleUtils.PrintStep("Code", e.Code);
                ConsoleUtils.PrintStep("Description", e.Description);
                if (i < response.Errors.Count - 1) System.Console.WriteLine();
            }
            System.Console.WriteLine();
            ConsoleUtils.PrintError("Failed to download label.");
        }

        System.Console.WriteLine();
    }

    private static string? ReadShipmentId()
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

    private static string SaveLabel(string shipmentId, byte[] pdfBytes)
    {
        var binDir = AppContext.BaseDirectory;
        var projectDir = Path.GetFullPath(Path.Combine(binDir, "..", "..", ".."));
        var labelsDir = Path.Combine(projectDir, LabelsFolder);

        Directory.CreateDirectory(labelsDir);
        var filePath = Path.Combine(labelsDir, $"{shipmentId}.pdf");
        File.WriteAllBytes(filePath, pdfBytes);
        return filePath;
    }
}