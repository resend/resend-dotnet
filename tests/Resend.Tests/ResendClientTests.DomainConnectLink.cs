using System.Net;

namespace Resend.Tests;

/// <summary />
public partial class ResendClientTests
{
    /// <summary />
    [Fact]
    public async Task DomainConnectLinkRetrieve()
    {
        var resp = await _resend.DomainConnectLinkRetrieveAsync( Guid.NewGuid() );

        Assert.NotNull( resp );
        Assert.True( resp.Success );
        Assert.NotNull( resp.Content );
        Assert.Equal( "connect_link", resp.Content.Object );
        Assert.True( resp.Content.Supported );
        Assert.Equal( "cloudflare", resp.Content.DnsProvider );
        Assert.NotNull( resp.Content.Links );
        Assert.Single( resp.Content.Links! );
        Assert.Equal( DomainConnectLinkPurpose.Mail, resp.Content.Links![ 0 ].Purpose );
        Assert.StartsWith( "https://", resp.Content.Links[ 0 ].Url );
    }


    /// <summary />
    [Fact]
    public async Task DomainConnectLinkRetrieveNotFound()
    {
        var ex = await Assert.ThrowsAsync<ResendException>( () => _resend.DomainConnectLinkRetrieveAsync( Guid.Empty ) );

        Assert.Equal( HttpStatusCode.NotFound, ex.StatusCode );
        Assert.Equal( ErrorType.NotFound, ex.ErrorType );
    }
}
