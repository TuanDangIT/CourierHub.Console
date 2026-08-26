using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Parcels;

public class GetParcelAction : IAction
{
    public static async Task RunActionAsync(InPostCourierProvider provider)
    {
        var shipmentId = InPostConsoleUtils.ReadShipmentId();
        if (shipmentId is null) return;

        if (!int.TryParse(shipmentId, out int shipmentIdAsInt))
        {
            ConsoleUtils.PrintError("Shipment must be of type integer.");
            return;
        }

        var request = new GetParcelsRequest()
        {
            Ids = [shipmentIdAsInt]
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Shipment ID", shipmentId);
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Parcels.GetParcelsAsync(request);

        if (response.IsSuccess)
        {
            if (response.Value.Items.Count > 0)
            {
                ConsoleUtils.PrintSectionLine("Response");
                ConsoleUtils.PrintStep("Href", response.Value.Items[0].Href);
                ConsoleUtils.PrintStep("Id", response.Value.Items[0].Id.ToString());
                ConsoleUtils.PrintStep("Status", response.Value.Items[0].Status);
                ConsoleUtils.PrintStep("Tracking number", response.Value.Items[0].TrackingNumber ?? "null");
                ConsoleUtils.PrintStep("Service", response.Value.Items[0].Service);
                ConsoleUtils.PrintStep("Reference", response.Value.Items[0].Reference ?? "null");
                ConsoleUtils.PrintStep("Comments", response.Value.Items[0].Comments ?? "null");
                ConsoleUtils.PrintStep("Mpk", response.Value.Items[0].Mpk ?? "null");
                System.Console.WriteLine();
                ConsoleUtils.PrintOk("Parcel downloaded successfully.");
            }
            else
            {
                ConsoleUtils.PrintError("Shipment was not found.");
            }
        }
        else
        {
            ConsoleUtils.PrintErrors(response.Errors);
        }

        System.Console.WriteLine();
    }
}
