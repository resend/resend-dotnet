using System.Text.Json;

namespace Resend.Tests;

/// <summary />
public class DomainConnectLinkTests
{
    /// <summary />
    [Fact]
    public void DomainConnectLinkResult_deserializes_supported_payload()
    {
        const string json = """
            {
              "object": "connect_link",
              "supported": true,
              "dns_provider": "cloudflare",
              "links": [
                {
                  "purpose": "mail",
                  "url": "https://dash.cloudflare.com/domainconnect/v2/domainTemplates/providers/resend.com/services/mail-send-and-receive-hybrid/apply?domain=example.com"
                },
                {
                  "purpose": "tracking",
                  "url": "https://dash.cloudflare.com/domainconnect/v2/domainTemplates/providers/resend.com/services/tracking/apply?domain=example.com"
                }
              ]
            }
            """;

        var result = JsonSerializer.Deserialize<DomainConnectLinkResult>( json );

        Assert.NotNull( result );
        Assert.Equal( "connect_link", result!.Object );
        Assert.True( result.Supported );
        Assert.Equal( "cloudflare", result.DnsProvider );

        Assert.NotNull( result.Links );
        Assert.Equal( 2, result.Links!.Count );
        Assert.Equal( DomainConnectLinkPurpose.Mail, result.Links[ 0 ].Purpose );
        Assert.Equal( "https://dash.cloudflare.com/domainconnect/v2/domainTemplates/providers/resend.com/services/mail-send-and-receive-hybrid/apply?domain=example.com", result.Links[ 0 ].Url );
        Assert.Equal( DomainConnectLinkPurpose.Tracking, result.Links[ 1 ].Purpose );
    }


    /// <summary />
    [Fact]
    public void DomainConnectLinkResult_deserializes_unsupported_payload()
    {
        const string json = """
            {
              "object": "connect_link",
              "supported": false
            }
            """;

        var result = JsonSerializer.Deserialize<DomainConnectLinkResult>( json );

        Assert.NotNull( result );
        Assert.False( result!.Supported );
        Assert.Null( result.DnsProvider );
        Assert.Null( result.Links );
    }
}
