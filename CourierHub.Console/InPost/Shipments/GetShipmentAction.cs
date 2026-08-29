using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Shipments;

public class GetShipmentAction : IAction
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

        var request = new GetShipmentsRequest()
        {
            Ids = [shipmentIdAsInt]
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Shipment ID", shipmentId);
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Shipments.GetShipmentsAsync(request);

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
                ConsoleUtils.PrintStep("Offer Id", response.Value.Items[0].SelectedOffer?.Id.ToString() ?? "null");
                ConsoleUtils.PrintStep("Reference", response.Value.Items[0].Reference ?? "null");
                ConsoleUtils.PrintStep("Comments", response.Value.Items[0].Comments ?? "null");
                ConsoleUtils.PrintStep("Mpk", response.Value.Items[0].Mpk ?? "null");

                for (int i = 0; i < response.Value.Items[0].Parcels.Count; i++)
                {
                    ConsoleUtils.PrintSectionLine($"Parcel no. {i+1}");

                    var parcel = response.Value.Items[0].Parcels[i];

                    ConsoleUtils.PrintStep("Id", parcel.IdentifyNumber);
                    ConsoleUtils.PrintStep("Tracking number", parcel.TrackingNumber ?? "null");

                    if (parcel.Dimensions is not null && parcel.Weight is not null)
                        ConsoleUtils.PrintStep($"Parcel {i + 1}", $"Dimensions: {parcel.Dimensions.Length}x{parcel.Dimensions.Width}x{parcel.Dimensions.Height} {parcel.Dimensions.Unit}, Weight: {parcel.Weight.Amount} {parcel.Weight.Unit}");

                    if (parcel.Template is not null)
                        ConsoleUtils.PrintStep($"Parcel {i + 1}", $"Template: {parcel.Template}");
                }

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
