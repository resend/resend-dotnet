using System.Net;
using System.Text;

namespace Resend.Tests;

/// <summary>
/// Tests over the requests issued by the event send methods, against a handler which records
/// instead of answering like the API.
/// </summary>
public class EventRequestTests
{
    private readonly RecordingHandler _handler;
    private readonly IResend _resend;


    /// <summary />
    public EventRequestTests()
    {
        _handler = new RecordingHandler();

        var opt = new ResendClientOptions()
        {
            ApiToken = "re_test_123",
        };

        _resend = ResendClient.Create( opt, new HttpClient( _handler ) );
    }


    /// <summary />
    [Fact]
    public async Task EventSend_Key_Header()
    {
        await _resend.EventSendAsync( "order/123", new EventSendData()
        {
            Event = "order.created",
            Email = "user@example.com",
        } );

        var req = Assert.Single( _handler.Requests );
        Assert.Equal( HttpMethod.Post, req.Method );
        Assert.Equal( "/events/send", req.RequestUri!.AbsolutePath );
        Assert.Equal( "order/123", req.Headers.GetValues( "Idempotency-Key" ).Single() );
    }


    /// <summary />
    [Fact]
    public async Task EventSend_NoKey_NoHeader()
    {
        await _resend.EventSendAsync( new EventSendData()
        {
            Event = "order.created",
            Email = "user@example.com",
        } );

        var req = Assert.Single( _handler.Requests );
        Assert.False( req.Headers.Contains( "Idempotency-Key" ) );
    }


    /// <summary />
    private class RecordingHandler : HttpMessageHandler
    {
        /// <summary />
        public List<HttpRequestMessage> Requests { get; } = new();


        /// <inheritdoc />
        protected override Task<HttpResponseMessage> SendAsync( HttpRequestMessage request, CancellationToken cancellationToken )
        {
            Requests.Add( request );

            var resp = new HttpResponseMessage( HttpStatusCode.Accepted );
            resp.Content = new StringContent( """{"object":"event","event":"order.created"}""", Encoding.UTF8, "application/json" );

            return Task.FromResult( resp );
        }
    }
}
