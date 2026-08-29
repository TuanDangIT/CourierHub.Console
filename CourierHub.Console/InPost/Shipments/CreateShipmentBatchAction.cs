using CourierHub.Console.Shared;
using CourierHub.Console.Utils;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Common;
using CourierHub.InPost.Client.Models.Common.Requests;
using CourierHub.InPost.Client.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourierHub.Console.InPost.Shipments;

public class CreateShipmentBatchAction : IAction
{
    public static async Task RunActionAsync(InPostCourierProvider provider)
    {
        var shipments = new List<BatchShipmentRequest>
        {
            new BatchShipmentRequest()
            {
                Id = "shipment 1",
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
            },
            new BatchShipmentRequest()
            {
                Id = "shipment 2",
                Sender = new Peer
                {
                    Name = "Name2",
                    FirstName = "Tomek",
                    LastName = "Kowalski",
                    Email = "tomek.kowalski@example.com",
                    Phone = "+48500111444",
                    Address = new Address
                    {
                        Street = "Przejazd",
                        BuildingNumber = "10",
                        ApartmentNumber = "5",
                        City = "Warszawa",
                        PostCode = "00-222",
                        CountryCode = "PL"
                    }
                },
                Receiver = new Peer
                {
                    Name = "Name5",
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
            }
        };

        var request = new CreateShipmentBatchRequest()
        { 
            Shipments = shipments 
        };

        ConsoleUtils.PrintSectionLine("Request payload");
        ConsoleUtils.PrintStep("Provider", "InPost (sandbox)");
        ConsoleUtils.PrintStep("Count", request.Shipments.Count.ToString());
        ConsoleUtils.PrintStep("Shipment Ids", string.Join(", ", request.Shipments.Select(s => s.Id)));
        System.Console.WriteLine();

        ConsoleUtils.PrintSectionLine("Sending request");

        var response = await provider.Shipments.CreateShipmentBatchAsync(request);

        System.Console.WriteLine();

        if (response.IsSuccess)
        {
            ConsoleUtils.PrintSectionLine("Response");
            ConsoleUtils.PrintStep("Batch Id", response.Value.Id.ToString());
            System.Console.WriteLine();
            ConsoleUtils.PrintOk("Batch parcel created successfully.");
        }
        else
        {
            ConsoleUtils.PrintErrors(response.Errors);
        }

        System.Console.WriteLine();
    }
}
