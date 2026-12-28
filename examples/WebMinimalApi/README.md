.NET SDK: ASP.NET - Minimal API
=====================================================================

This example shows how to send emails from an ASP.NET Minimal API
application.


How to run
---------------------------------------------------------------------

1. Set `RESEND_API_KEY` to your [Resend API key](https://resend.com/api-keys) in your environment.
2. Edit the `From` and `To` in the `Program.cs` as necessary.
3. Run the console app with `dotnet run`.
4. Make a `POST` request to `http://localhost:5001/email/send`
