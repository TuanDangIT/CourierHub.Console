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

        var request = new GetParcelsRequest()
        {
            Ids = [int.Parse(shipmentId)]
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Shipment ID", shipmentId);
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Parcels.GetParcelsAsync(request);

        if (response.IsSuccess)
        {
            ConsoleUtils.PrintSectionLine("Response");
            ConsoleUtils.PrintStep("Href", response.Value.Items[0].Href);
            ConsoleUtils.PrintStep("Id", response.Value.Items[0].Id.ToString());
            ConsoleUtils.PrintStep("Status", response.Value.Items[0].Status);
            if (response.Value.Items[0].TrackingNumber is not null) ConsoleUtils.PrintStep("Tracking number", response.Value.Items[0].TrackingNumber!);
            ConsoleUtils.PrintStep("Service", response.Value.Items[0].Service);
            if (response.Value.Items[0].Reference is not null)  ConsoleUtils.PrintStep("Reference", response.Value.Items[0].Reference!);
            if (response.Value.Items[0].Comments is not null)  ConsoleUtils.PrintStep("Comments", response.Value.Items[0].Comments!);
            if (response.Value.Items[0].Mpk is not null)  ConsoleUtils.PrintStep("Mpk", response.Value.Items[0].Mpk!);
            System.Console.WriteLine();
            ConsoleUtils.PrintOk("Parcel downloaded successfully.");
        }
        else
        {
            ConsoleUtils.PrintErrors(response.Errors);
        }

        System.Console.WriteLine();
    }
}
