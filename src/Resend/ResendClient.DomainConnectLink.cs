namespace Resend;

public partial class ResendClient
{
    /// <inheritdoc />
    public Task<ResendResponse<DomainConnectLinkResult>> DomainConnectLinkRetrieveAsync( Guid domainId, CancellationToken cancellationToken = default )
    {
        var path = $"/domains/{domainId}/connect-link";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<DomainConnectLinkResult, DomainConnectLinkResult>( req, ( x ) => x, cancellationToken );
    }
}
