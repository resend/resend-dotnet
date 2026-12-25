using System.Net;
using System.Text;

namespace Resend.Tests;

/// <summary>
/// Tests over the paginated list methods: the overloads without a query and
/// the overloads with a query.
/// </summary>
public class PaginationTests
{
    private readonly QueueHandler _handler;
    private readonly IResend _resend;


    /// <summary />
    public PaginationTests()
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
