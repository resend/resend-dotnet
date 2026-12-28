using Resend;

var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
var resend = ResendClient.Create( apiKey );


/*
 * 
 */
try
{
    var resp = await resend.EmailSendAsync( new EmailMessage()
    {
        From = "onboarding@resend.dev",
        To = "delivered@resend.dev",
        Subject = "Hello from Console",
        HtmlBody = "<p>Email using <strong>Resend .NET SDK</strong></p>",
    } );

    Console.WriteLine( "Id={0}", resp.Content );
}
catch ( ResendException ex )
{
    Console.Error.WriteLine( "err: {0} - {1}", ex.ErrorType, ex.Message );
}
