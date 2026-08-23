using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Common;
using CourierHub.InPost.Client.Models.Common.Requests;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Parcels;

internal class CreateParcelAction
{
    public static async Task RunAsync(InPostCourierProvider provider)
    {
        var request = new CreateParcelRequest
        {
            Sender = new Peer
            {
                Name = "Name1",
                FirstName = "Jan",
                LastName = "Kowalski",
                Email = "jan.kowalski@example.com",
                Phone = "+48500111222",
                CompanyName = "Nadawca Sp. z o.o.",
                Address = new Address
                {
                    Street = "Prosta",
                    BuildingNumber = "10",
                    ApartmentNumber = "5",
                    City = "Warszawa",
                    PostCode = "00-850",
                    CountryCode = "PL"
                }
            },
            Receiver = new Peer
            {
                Name = "Name2",
                FirstName = "Anna",
                LastName = "Nowak",
                Email = "anna.nowak@example.com",
                Phone = "+48600777888",
                CompanyName = "Odbiorca S.A.",
                Address = new Address
                {
                    Street = "Długa",
                    BuildingNumber = "22",
                    ApartmentNumber = "14",
                    City = "Kraków",
                    PostCode = "31-146",
                    CountryCode = "PL"
                }
            },
            Parcels =
            [
                new Parcel
                {
                    Dimensions = new Dimension
                    {
                        Length = 30m,
                        Width  = 20m,
                        Height = 15m,
                        Unit   = "mm"
                    },
                    Weight = new Weight
                    {
                        Amount = 2.5m,
                        Unit   = "kg"
                    }
                }
            ],
            Insurance = new InsuranceRequest { Amount = 500m, Currency = "PLN" },
            Cod = new CashOnDeliveryRequest { Amount = 199.99m, Currency = "PLN" },
            Service = "inpost_courier_standard"
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Service", request.Service);
        ConsoleUtils.PrintStep("Sender", $"{request.Sender.FirstName} {request.Sender.LastName} — {request.Sender.Address.Street} {request.Sender.Address.BuildingNumber}/{request.Sender.Address.ApartmentNumber}, {request.Sender.Address.PostCode} {request.Sender.Address.City}");
        ConsoleUtils.PrintStep("Receiver", $"{request.Receiver.FirstName} {request.Receiver.LastName} — {request.Receiver.Address.Street} {request.Receiver.Address.BuildingNumber}/{request.Receiver.Address.ApartmentNumber}, {request.Receiver.Address.PostCode} {request.Receiver.Address.City}");

        for (int i = 0; i < request.Parcels.Count; i++)
        {
            var parcel = request.Parcels[i];

            if (parcel.Dimensions is not null && parcel.Weight is not null)
                ConsoleUtils.PrintStep($"Parcel {i + 1}", $"Dimensions: {parcel.Dimensions.Length}x{parcel.Dimensions.Width}x{parcel.Dimensions.Height} {parcel.Dimensions.Unit}, Weight: {parcel.Weight.Amount} {parcel.Weight.Unit}, Non-standard: {parcel.IsNonStandard}");

            if (parcel.Template is not null)
                ConsoleUtils.PrintStep($"Parcel {i + 1}", $"Template: {parcel.Template}");
        }

        ConsoleUtils.PrintStep("Insurance", $"{request.Insurance.Amount} {request.Insurance.Currency}");
        ConsoleUtils.PrintStep("COD", $"{request.Cod.Amount} {request.Cod.Currency}");
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Parcels.CreateParcelAsync(request);

        System.Console.WriteLine();

        if (response.IsSuccess)
        {
            ConsoleUtils.PrintSectionLine("Response");
            ConsoleUtils.PrintStep("Parcel ID", response.Value.Id.ToString());
            System.Console.WriteLine();
            ConsoleUtils.PrintOk("Parcel created successfully.");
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
            ConsoleUtils.PrintError("Failed to create parcel.");
        }

        System.Console.WriteLine();
    }
}
