.NET SDK: ASP.NET - Controller API
=====================================================================

This example shows how to send emails from an ASP.NET application
using controllers.


How to run
---------------------------------------------------------------------

1. Set `RESEND_API_KEY` to your [Resend API key](https://resend.com/api-keys) in your environment.
2. Edit the `From` and `To` in `Controllers/EmailController.cs` as necessary.
3. Run the console app with `dotnet run`.
4. Make a `GET` request to `http://localhost:5000/email/send`
