using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Shipments;

public class GetLabelAction : IAction
{
    private const string LabelsFolder = "Labels";

    public static async Task RunActionAsync(InPostCourierProvider provider)
    {
        var shipmentId = InPostConsoleUtils.ReadShipmentId();
        if (shipmentId is null) return;

        var request = new GetLabelRequest
        {
            ShipmentId = shipmentId
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Shipment Id", request.ShipmentId);
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Shipments.GetLabelAsync(request);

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
            ConsoleUtils.PrintErrors(response.Errors);
        }

        System.Console.WriteLine();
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