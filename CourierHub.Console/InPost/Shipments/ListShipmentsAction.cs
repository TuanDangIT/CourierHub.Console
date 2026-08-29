using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Shipments;

public class ListShipmentsAction : IAction
{
    public static async Task RunActionAsync(InPostCourierProvider provider)
    {
        var pageDetails = InPostConsoleUtils.ReadPageDetails();
        if (pageDetails is null) return;

        if (int.TryParse(pageDetails.Value.Page, out int page) == false || page <= 0)
        {
            ConsoleUtils.PrintError("Invalid page number. Please enter a positive integer.");
            return;
        }

        if (int.TryParse(pageDetails.Value.PerPage, out int perPage) == false || perPage <= 0)
        {
            ConsoleUtils.PrintError("Invalid per page number. Please enter a positive integer.");
            return;
        }

        var request = new GetShipmentsRequest()
        {
            Page = page,
            PerPage = perPage
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Page", page.ToString());
        ConsoleUtils.PrintStep("Per Page", perPage.ToString());
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Shipments.GetShipmentsAsync(request);

        if (response.IsSuccess)
        {
            ConsoleUtils.PrintSectionLine("Response");

            ConsoleUtils.PrintStep("Href", response.Value.Href);
            ConsoleUtils.PrintStep("Count", response.Value.Count.ToString());
            ConsoleUtils.PrintStep("Page", response.Value.Page.ToString());
            ConsoleUtils.PrintStep("Per page", response.Value.PerPage.ToString());

            for (int i = 0; i < response.Value.Items.Count; ++i)
            {
                ConsoleUtils.PrintSectionLine($"Shipment no. {i+1}");

                var item = response.Value.Items[i];

                ConsoleUtils.PrintStep("Href", item.Href);
                ConsoleUtils.PrintStep("Id", item.Id.ToString());
                ConsoleUtils.PrintStep("Tracking number", item.TrackingNumber ?? "null");
                ConsoleUtils.PrintStep("Service", item.Service);
            }

            System.Console.WriteLine();
            ConsoleUtils.PrintOk("Parcels downloaded successfully.");
        }
        else
        {
            ConsoleUtils.PrintErrors(response.Errors);
        }

        System.Console.WriteLine();
    }
}
