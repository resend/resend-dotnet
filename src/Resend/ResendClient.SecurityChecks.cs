using Resend.Payloads;

namespace Resend;

public partial class ResendClient
{
    /// <inheritdoc />
    public Task<ResendResponse<List<SecurityCheck>>> SecurityCheckListAsync( CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Get, "/security-checks" );

        return Execute<ListOf<SecurityCheck>, List<SecurityCheck>>( req, ( x ) => x.Data, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<SecurityCheck>> SecurityCheckRetrieveAsync( string securityCheckId, CancellationToken cancellationToken = default )
    {
        if ( string.IsNullOrEmpty( securityCheckId ) )
            throw new ArgumentException( "Security check identifier is required", nameof( securityCheckId ) );

        var req = new HttpRequestMessage( HttpMethod.Get, $"/security-checks/{Uri.EscapeDataString( securityCheckId )}" );

        return Execute<SecurityCheck, SecurityCheck>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<SecurityCheckRecheckResult>> SecurityCheckRecheckAsync( CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Post, "/security-checks/recheck" );

        return Execute<SecurityCheckRecheckResult, SecurityCheckRecheckResult>( req, ( x ) => x, cancellationToken );
    }
}
