using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Shipments;

public class GetShipmentBatchAction : IAction
{
    public async static Task RunActionAsync(InPostCourierProvider provider)
    {
        var parcelId = InPostConsoleUtils.ReadParcelId();
        if (parcelId is null) return;

        if (!int.TryParse(parcelId, out var parcelIdAsInt))
        {
            ConsoleUtils.PrintError("Invalid parcel Id.");
            return;
        }

        var request = new GetShipmentBatchRequest
        {
            Id = parcelIdAsInt
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Parcel Id", parcelId);
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Shipments.GetShipmentBatchAsync(request);

        System.Console.WriteLine();

        if (response.IsSuccess)
        {
            ConsoleUtils.PrintSectionLine("Response");

            ConsoleUtils.PrintStep("Href", response.Value.Href);
            ConsoleUtils.PrintStep("Id", response.Value.Id.ToString());
            ConsoleUtils.PrintStep("Status", response.Value.Status);

            for (int i = 0; i < response.Value.Shipments.Count; ++i)
            {
                ConsoleUtils.PrintSectionLine($"Shipment no. {i+1}");

                var shipment = response.Value.Shipments[i];

                ConsoleUtils.PrintStep("Href", shipment.Href);
                ConsoleUtils.PrintStep("Id", shipment.Id.ToString());
                ConsoleUtils.PrintStep("Status", shipment.Status);
                ConsoleUtils.PrintStep("Tracking number", shipment.TrackingNumber ?? "null");
            }

            System.Console.WriteLine();
            ConsoleUtils.PrintOk("Batch parcel downloaded successfully.");
        }
        else
        {
            ConsoleUtils.PrintErrors(response.Errors);
        }

        System.Console.WriteLine();
    }
}
