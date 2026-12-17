using System.Net;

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
        Assert.NotNull( failed.MomentEvaluated );
        Assert.Equal( "6.48.0", failed.Findings[ 0 ].LatestVersion );
        Assert.Equal( 3, failed.Findings[ 0 ].CallerCount );

        var unknown = resp.Content[ 1 ];
        Assert.Equal( SecurityCheckStatus.Unknown, unknown.Status );
        Assert.Null( unknown.DashboardUrl );
        Assert.Null( unknown.MomentEvaluated );
        Assert.Empty( unknown.Findings );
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
    public async Task SecurityCheckRecheck()
    {
        var resp = await _resend.SecurityCheckRecheckAsync();

        Assert.NotNull( resp );
        Assert.NotNull( resp.Content );
        Assert.Equal( "security_check_recheck", resp.Content.Object );
    }
}
