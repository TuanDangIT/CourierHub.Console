using CourierHub.Core.Http;
using CourierHub.InPost;
using CourierHub.InPost.Configurations;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using CourierHub.Dpd;
using CourierHub.Dpd.Configurations;

namespace CourierHub.Console.Shared;

internal sealed class CourierProviders
{
    public InPostCourierProvider InPost { get; }
    public DpdCourierProvider Dpd { get; }

    public CourierProviders(IConfiguration config)
    {
        InPost = CreateInPost(config);
        Dpd = CreateDpd(config);
    }

    private static InPostCourierProvider CreateInPost(IConfiguration config)
    {
        var options = config.GetSection("InPost").Get<InPostOptions>()
            ?? throw new InvalidOperationException("InPost configuration is missing.");
        var httpClient = CourierHubHttpClientFactory.CreateHttpClient(options.BaseUrl);
        return new InPostCourierProvider(httpClient, options);
    }

    private static DpdCourierProvider CreateDpd(IConfiguration config)
    {
        var options = config.GetSection("Dpd").Get<DpdOptions>()
            ?? throw new InvalidOperationException("DPD configuration is missing.");
        var httpClient = CourierHubHttpClientFactory.CreateHttpClient(options.BaseUrl);
        return new DpdCourierProvider(httpClient, options);
    }
}