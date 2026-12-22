using System.Net;
using System.Text;

namespace Resend.Tests;

/// <summary />
public partial class ResendClientTests
{
    /// <summary />
    [Fact]
    public async Task SecurityCheckList()
    {
        var resp = await _resend.SecurityCheckListAsync();

        Assert.NotNull( resp );
        Assert.NotNull( resp.Content );
        Assert.Equal( 2, resp.Content.Count );

        var failed = resp.Content[ 0 ];
        Assert.Equal( SecurityCheckId.SdksUpToDate, failed.Id );
        Assert.Equal( SecurityCheckStatus.Failed, failed.Status );
        Assert.Equal( "Resend client versions", failed.Name );
        Assert.NotNull( failed.MomentUpdated );
        Assert.Equal( 1, failed.FindingCount );

        var unknown = resp.Content[ 1 ];
        Assert.Equal( SecurityCheckStatus.Unknown, unknown.Status );
        Assert.Null( unknown.DashboardUrl );
        Assert.Null( unknown.MomentUpdated );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckRetrieve()
    {
        var resp = await _resend.SecurityCheckRetrieveAsync( SecurityCheckId.ApiKeysRecentlyUsed );

        Assert.NotNull( resp );
        Assert.NotNull( resp.Content );
        Assert.Equal( SecurityCheckId.ApiKeysRecentlyUsed, resp.Content.Id );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckRetrieveEmptyId()
    {
        await Assert.ThrowsAsync<ArgumentException>( () => _resend.SecurityCheckRetrieveAsync( " " ) );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckRetrieveNotFound()
    {
        var ex = await Assert.ThrowsAsync<ResendException>( () => _resend.SecurityCheckRetrieveAsync( "nope" ) );

        Assert.Equal( HttpStatusCode.NotFound, ex.StatusCode );
        Assert.Equal( ErrorType.NotFound, ex.ErrorType );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckFindingList()
    {
        var handler = new SecurityCheckRecordingHandler( """{"object":"list","has_more":false,"data":[{"object":"api_key","id":"4f1c2b9e-0ce1-4ea6-ab68-afcd6dc2e794","name":"ci-deploy"}]}""" );
        var resend = ResendClient.Create( new ResendClientOptions() { ApiToken = "re_test_123" }, new HttpClient( handler ) );

        var resp = await resend.SecurityCheckFindingListAsync( SecurityCheckId.ApiKeysRecentlyUsed );

        var req = Assert.Single( handler.Requests );
        Assert.Equal( HttpMethod.Get, req.Method );
        Assert.Equal( "/security-checks/api_keys.recently_used/findings", req.RequestUri!.PathAndQuery );

        var finding = Assert.Single( resp.Content );
        Assert.Equal( "api_key", finding.Object );
        Assert.Equal( "4f1c2b9e-0ce1-4ea6-ab68-afcd6dc2e794", finding.Id );
        Assert.Equal( "ci-deploy", finding.Name );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckFindingListSdkVersion()
    {
        var resp = await _resend.SecurityCheckFindingListAsync( SecurityCheckId.SdksUpToDate );

        var finding = Assert.Single( resp.Content );
        Assert.Equal( "sdk_version", finding.Object );
        Assert.Equal( "resend-node@5.1.0", finding.Id );
        Assert.Equal( "6.48.0", finding.LatestVersion );
        Assert.Equal( [ "billing-worker" ], finding.ApiKeyNames );
        Assert.Equal( 1, finding.CallerCount );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckFindingListSdkVersionNulls()
    {
        var handler = new SecurityCheckRecordingHandler( """{"object":"list","has_more":false,"data":[{"object":"sdk_version","id":"resend-node@5.1.0","name":"Node.js SDK 5.1.0","latest_version":null,"api_key_names":null,"caller_count":null}]}""" );
        var resend = ResendClient.Create( new ResendClientOptions() { ApiToken = "re_test_123" }, new HttpClient( handler ) );

        var resp = await resend.SecurityCheckFindingListAsync( SecurityCheckId.SdksUpToDate );

        var finding = Assert.Single( resp.Content );
        Assert.Null( finding.LatestVersion );
        Assert.Null( finding.ApiKeyNames );
        Assert.Null( finding.CallerCount );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckFindingListEmptyId()
    {
        await Assert.ThrowsAsync<ArgumentException>( () => _resend.SecurityCheckFindingListAsync( " " ) );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckFindingListMembersForbidden()
    {
        var ex = await Assert.ThrowsAsync<ResendException>( () => _resend.SecurityCheckFindingListAsync( SecurityCheckId.MembersMfaEnabled ) );

        Assert.Equal( HttpStatusCode.Forbidden, ex.StatusCode );
        Assert.Equal( ErrorType.ValidationError, ex.ErrorType );
    }


    /// <summary />
    [Fact]
    public async Task SecurityCheckRecheck()
    {
        var resp = await _resend.SecurityCheckRecheckAsync();

        Assert.NotNull( resp );
        Assert.NotNull( resp.Content );
        Assert.Equal( "security_check_recheck", resp.Content.Object );
    }


    /// <summary />
    private class SecurityCheckRecordingHandler( string body ) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = new();


        protected override Task<HttpResponseMessage> SendAsync( HttpRequestMessage request, CancellationToken cancellationToken )
        {
            Requests.Add( request );

            var resp = new HttpResponseMessage( HttpStatusCode.OK );
            resp.Content = new StringContent( body, Encoding.UTF8, "application/json" );

            return Task.FromResult( resp );
        }
    }
}
