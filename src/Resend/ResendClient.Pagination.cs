using Microsoft.AspNetCore.WebUtilities;

namespace Resend;

public partial class ResendClient
{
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
