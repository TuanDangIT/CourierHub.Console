using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Requests;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Shipments;

public class PayForShipmentAction : IAction
{
    public async static Task RunActionAsync(InPostCourierProvider provider)
    {
        var shipmentId = InPostConsoleUtils.ReadShipmentId();
        if (shipmentId is null) return;

        var offerId = InPostConsoleUtils.ReadOfferId();
        if (offerId is null) return;

        if (!int.TryParse(offerId, out var offerIdAsInt))
        {
            ConsoleUtils.PrintError("Offer Id is invalid.");
            return;
        }

        var request = new PayForShipmentRequest()
        {
            OfferId = offerIdAsInt
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Shipment Id", shipmentId);
        ConsoleUtils.PrintStep("Offer Id", offerId);
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Shipments.PayForShipmentAsync(shipmentId, request);

        if (response.IsSuccess)
        {
            ConsoleUtils.PrintSectionLine("Response");

            ConsoleUtils.PrintStep("Href", response.Value.Href);
            ConsoleUtils.PrintStep("Id", response.Value.Id.ToString());
            ConsoleUtils.PrintStep("Tracking number", response.Value.TrackingNumber ?? "null");
            ConsoleUtils.PrintStep("Reference", response.Value.Reference ?? "null");
            ConsoleUtils.PrintStep("Selected offer", response.Value.SelectedOffer?.Service.Name ?? "null");

            for (int i = 0; i < response.Value.Parcels.Count; ++i)
            {
                ConsoleUtils.PrintSectionLine($"Parcel no. {i + 1}");

                var parcel = response.Value.Parcels[i];

                ConsoleUtils.PrintStep("Href", parcel.TrackingNumber ?? "null");

                if (parcel.Dimensions is not null && parcel.Weight is not null)
                    ConsoleUtils.PrintStep($"Parcel {i + 1}", $"Dimensions: {parcel.Dimensions.Length}x{parcel.Dimensions.Width}x{parcel.Dimensions.Height} {parcel.Dimensions.Unit}, Weight: {parcel.Weight.Amount} {parcel.Weight.Unit}");

                if (parcel.Template is not null)
                    ConsoleUtils.PrintStep($"Parcel {i + 1}", $"Template: {parcel.Template}");
            }

            System.Console.WriteLine();
            ConsoleUtils.PrintOk("Shipment paid successfully.");
        }
        else
        {
            ConsoleUtils.PrintErrors(response.Errors);
        }

        System.Console.WriteLine();
    }
}
