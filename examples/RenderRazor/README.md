.NET SDK: Render Razor
=====================================================================

This example shows how to send emails, by using [Razor](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor?view=aspnetcore-10.0)
as the rendering engine.


How to run
---------------------------------------------------------------------

1. Set `RESEND_API_KEY` to your [Resend API key](https://resend.com/api-keys) in your environment.
2. Edit the initial values of `From` and `To` in `Controllers/EmailController.cs` as necessary.
3. Run the web app with `dotnet run`.
4. Open browser at `http://localhost:5005/email/render` to render an email
5. Open browser at `http://localhost:5005/email/send` to send rendered email


References
---------------------------------------------------------------------

* [Generate HTML Email from Razor View Page with a Strongly Typed Model](https://stackoverflow.com/questions/78085196/generate-html-email-from-razor-view-page-with-a-strongly-typed-model)
* [Render Razor components outside of ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-components-outside-of-aspnetcore?view=aspnetcore-10.0)
