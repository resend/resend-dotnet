using System.Net;
using System.Text;

namespace Resend.Tests;

/// <summary>
/// Tests over the paginated list methods: the overloads without a query, the
/// overloads with a query, and the <c>ListAll</c> auto-pagers.
/// </summary>
public class ListAllTests
{
    private readonly QueueHandler _handler;
    private readonly IResend _resend;


    /// <summary />
    public ListAllTests()
    {
        _handler = new QueueHandler();

        var opt = new ResendClientOptions()
        {
            ApiToken = "re_test_123",
        };

        _resend = ResendClient.Create( opt, new HttpClient( _handler ) );
    }


    /// <summary />
    [Fact]
    public async Task ListWithoutQuery_SendsNoLimit()
    {
        _handler.Enqueue( """{"object":"list","data":[]}""" );

        var resp = await _resend.DomainListAsync();

        Assert.True( resp.Success );
        var req = Assert.Single( _handler.Requests );
        Assert.Equal( "/domains", req.RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task ListWithQuery_SendsLimitAndCursor()
    {
        var after = Guid.NewGuid().ToString();
        _handler.Enqueue( """{"object":"list","has_more":true,"data":[]}""" );

        var resp = await _resend.BroadcastListAsync( new PaginatedQuery() { Limit = 10, After = after } );

        Assert.True( resp.Success );
        Assert.True( resp.Content.HasMore );
        var req = Assert.Single( _handler.Requests );
        Assert.Equal( $"/broadcasts?limit=10&after={after}", req.RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task DomainListAll_WalksPages()
    {
        var ids = Enumerable.Range( 0, 5 ).Select( _ => Guid.NewGuid() ).ToArray();
        _handler.Enqueue( Page( true, ids[ 0 ], ids[ 1 ] ) );
        _handler.Enqueue( Page( true, ids[ 2 ], ids[ 3 ] ) );
        _handler.Enqueue( Page( false, ids[ 4 ] ) );

        var seen = new List<Guid>();

        await foreach ( var domain in _resend.DomainListAllAsync( 2 ) )
            seen.Add( domain.Id );

        Assert.Equal( ids, seen );
        Assert.Equal( 3, _handler.Requests.Count );
        Assert.Equal( "/domains?limit=2", _handler.Requests[ 0 ].RequestUri!.PathAndQuery );
        Assert.Equal( $"/domains?limit=2&after={ids[ 1 ]}", _handler.Requests[ 1 ].RequestUri!.PathAndQuery );
        Assert.Equal( $"/domains?limit=2&after={ids[ 3 ]}", _handler.Requests[ 2 ].RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task SegmentListAllContacts_DefaultsTo100_StopsWithoutMore()
    {
        var segmentId = Guid.NewGuid();
        var contactId = Guid.NewGuid();
        _handler.Enqueue( Page( false, contactId ) );

        var seen = new List<Guid>();

        await foreach ( var contact in _resend.SegmentListAllContactsAsync( segmentId ) )
            seen.Add( contact.Id );

        Assert.Equal( new[] { contactId }, seen );
        var req = Assert.Single( _handler.Requests );
        Assert.Equal( $"/segments/{segmentId}/contacts?limit=100", req.RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task ApiKeyListAll_PassesAfter()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid() };
        _handler.Enqueue( Page( true, ids[ 0 ] ) );
        _handler.Enqueue( Page( false, ids[ 1 ] ) );

        var seen = new List<Guid>();

        await foreach ( var key in _resend.ApiKeyListAllAsync( 1 ) )
            seen.Add( key.Id );

        Assert.Equal( ids, seen );
        Assert.Equal( $"/api-keys?limit=1&after={ids[ 0 ]}", _handler.Requests[ 1 ].RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task AudienceListAll_WalksPages()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid() };
        _handler.Enqueue( Page( true, ids[ 0 ] ) );
        _handler.Enqueue( Page( false, ids[ 1 ] ) );

        var seen = new List<Guid>();

#pragma warning disable CS0618
        await foreach ( var audience in _resend.AudienceListAllAsync( 1 ) )
            seen.Add( audience.Id );
#pragma warning restore CS0618

        Assert.Equal( ids, seen );
        Assert.Equal( "/audiences?limit=1", _handler.Requests[ 0 ].RequestUri!.PathAndQuery );
        Assert.Equal( $"/audiences?limit=1&after={ids[ 0 ]}", _handler.Requests[ 1 ].RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task BroadcastListAll_WalksPages()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid() };
        _handler.Enqueue( Page( true, ids[ 0 ] ) );
        _handler.Enqueue( Page( false, ids[ 1 ] ) );

        var seen = new List<Guid>();

        await foreach ( var broadcast in _resend.BroadcastListAllAsync( 1 ) )
            seen.Add( broadcast.Id );

        Assert.Equal( ids, seen );
        Assert.Equal( "/broadcasts?limit=1", _handler.Requests[ 0 ].RequestUri!.PathAndQuery );
        Assert.Equal( $"/broadcasts?limit=1&after={ids[ 0 ]}", _handler.Requests[ 1 ].RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task SegmentListAll_WalksPages()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid() };
        _handler.Enqueue( Page( true, ids[ 0 ] ) );
        _handler.Enqueue( Page( false, ids[ 1 ] ) );

        var seen = new List<Guid>();

        await foreach ( var segment in _resend.SegmentListAllAsync( 1 ) )
            seen.Add( segment.Id );

        Assert.Equal( ids, seen );
        Assert.Equal( "/segments?limit=1", _handler.Requests[ 0 ].RequestUri!.PathAndQuery );
        Assert.Equal( $"/segments?limit=1&after={ids[ 0 ]}", _handler.Requests[ 1 ].RequestUri!.PathAndQuery );
    }


    /// <summary />
    [Fact]
    public async Task SegmentListAll_OnError_ThrowsEvenWhenClientDoesNot()
    {
        _handler.Enqueue( """{"statusCode":422,"name":"validation_error","message":"Invalid limit"}""", HttpStatusCode.UnprocessableEntity );

        var resend = ResendClient.Create( new ResendClientOptions()
        {
            ApiToken = "re_test_123",
            ThrowExceptions = false,
        }, new HttpClient( _handler ) );

        var ex = await Assert.ThrowsAsync<ResendException>( async () =>
        {
            await foreach ( var _ in resend.SegmentListAllAsync() )
            {
            }
        } );

        Assert.Equal( ErrorType.ValidationError, ex.ErrorType );
    }


    /// <summary />
    private static string Page( bool hasMore, params Guid[] ids )
    {
        var items = string.Join( ",", ids.Select( id => $$"""{"id":"{{id}}"}""" ) );

        return $$"""{"object":"list","has_more":{{( hasMore ? "true" : "false" )}},"data":[{{items}}]}""";
    }


    /// <summary />
    private class QueueHandler : HttpMessageHandler
    {
        private readonly Queue<(string Body, HttpStatusCode Status)> _responses = new();

        /// <summary />
        public List<HttpRequestMessage> Requests { get; } = new();


        /// <summary />
        public void Enqueue( string body, HttpStatusCode status = HttpStatusCode.OK )
        {
            _responses.Enqueue( (body, status) );
        }


        /// <inheritdoc />
        protected override Task<HttpResponseMessage> SendAsync( HttpRequestMessage request, CancellationToken cancellationToken )
        {
            Requests.Add( request );

            var (body, status) = _responses.Dequeue();

            var resp = new HttpResponseMessage( status );
            resp.Content = new StringContent( body, Encoding.UTF8, "application/json" );

            return Task.FromResult( resp );
        }
    }
}
