using Resend;

var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
var resend = ResendClient.Create( apiKey );


/*
 * Warning: iCalendar content must be sent as text.
 */
var inviteText = File.ReadAllText( "invite.ics" );


/*
 * 
 */
try
{
    var email = new EmailMessage()
    {
        From = "onboarding@resend.dev",
        To = "delivered@resend.dev",
        Subject = "Hello from Console",
        HtmlBody = "<p>Email using <strong>Resend .NET SDK</strong></p>",
        Attachments = [
            new EmailAttachment()
            {
                Filename = "invite.ics",
                ContentType = "text/calendar",
                Content = inviteText,
            },
        ],
    };

    var resp = await resend.EmailSendAsync( email );

    Console.WriteLine( "Id={0}", resp.Content );
}
catch ( ResendException ex )
{
    Console.Error.WriteLine( "err: {0} - {1}", ex.ErrorType, ex.Message );
}
