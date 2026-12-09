using Microsoft.AspNetCore.WebUtilities;
using System.Runtime.CompilerServices;

namespace Resend;

public partial class ResendClient
{
    /// <summary>
    /// Default page size used by the <c>ListAll</c> methods.
    /// </summary>
    private const int ListAllDefaultLimit = 100;


    /// <inheritdoc />
    public IAsyncEnumerable<Domain> DomainListAllAsync( int? limit = null, CancellationToken cancellationToken = default )
    {
        return ListAll<Domain>( DomainListAsync, ( x ) => x.Id, limit, cancellationToken );
    }


    /// <inheritdoc />
    public IAsyncEnumerable<ApiKey> ApiKeyListAllAsync( int? limit = null, CancellationToken cancellationToken = default )
    {
        return ListAll<ApiKey>( ApiKeyListAsync, ( x ) => x.Id, limit, cancellationToken );
    }


    /// <inheritdoc />
    [Obsolete( "Use Segments instead" )]
    public IAsyncEnumerable<Audience> AudienceListAllAsync( int? limit = null, CancellationToken cancellationToken = default )
    {
        return ListAll<Audience>( AudienceListAsync, ( x ) => x.Id, limit, cancellationToken );
    }


    /// <inheritdoc />
    public IAsyncEnumerable<Broadcast> BroadcastListAllAsync( int? limit = null, CancellationToken cancellationToken = default )
    {
        return ListAll<Broadcast>( BroadcastListAsync, ( x ) => x.Id, limit, cancellationToken );
    }


    /// <inheritdoc />
    public IAsyncEnumerable<Segment> SegmentListAllAsync( int? limit = null, CancellationToken cancellationToken = default )
    {
        return ListAll<Segment>( ( q, ct ) => SegmentListAsync( q, ct ), ( x ) => x.Id, limit, cancellationToken );
    }


    /// <inheritdoc />
    public IAsyncEnumerable<Contact> SegmentListAllContactsAsync( Guid segmentId, int? limit = null, CancellationToken cancellationToken = default )
    {
        return ListAll<Contact>( ( q, ct ) => SegmentListContactsAsync( segmentId, q, ct ), ( x ) => x.Id, limit, cancellationToken );
    }


    /// <summary>
    /// Iterates over every item of a cursor paginated list, requesting the next
    /// page after the last item of the previous one, until there are no more.
    /// </summary>
    /// <exception cref="ResendException">
    /// Thrown if any page request fails, even when the client is configured
    /// not to throw, since an iterator cannot return the error.
    /// </exception>
    private static async IAsyncEnumerable<T> ListAll<T>(
        Func<PaginatedQuery, CancellationToken, Task<ResendResponse<PaginatedResult<T>>>> fetch,
        Func<T, Guid> idOf,
        int? limit,
        [EnumeratorCancellation] CancellationToken cancellationToken )
    {
        var query = new PaginatedQuery()
        {
            Limit = limit ?? ListAllDefaultLimit,
        };

        while ( true )
        {
            var resp = await fetch( query, cancellationToken ).ConfigureAwait( false );

            if ( resp.Success == false )
                throw resp.Exception!;

            var page = resp.Content;

            foreach ( var item in page.Data )
                yield return item;

            if ( page.HasMore == false || page.Data.Count == 0 )
                yield break;

            query = new PaginatedQuery()
            {
                Limit = query.Limit,
                After = idOf( page.Data[ page.Data.Count - 1 ] ).ToString(),
            };
        }
    }


    /// <summary>
    /// Appends the pagination query (if any) to the given URL.
    /// </summary>
    private static string PaginatedUrl( string baseUrl, PaginatedQuery? query )
    {
        if ( query == null )
            return baseUrl;

        var qs = new Dictionary<string, string?>();

        if ( query.Limit.HasValue == true )
            qs.Add( "limit", query.Limit.Value.ToString() );

        if ( query.Before != null )
            qs.Add( "before", query.Before );

        if ( query.After != null )
            qs.Add( "after", query.After );

        return QueryHelpers.AddQueryString( baseUrl, qs );
    }
}
