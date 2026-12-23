Resend .NET SDK
==========================================================================

[![CI](https://github.com/resend/resend-dotnet/workflows/CI/badge.svg)](https://github.com/resend/resend-dotnet/actions)
[![NuGet](https://img.shields.io/nuget/vpre/resend.svg?label=NuGet)](https://www.nuget.org/packages/Resend/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)

.NET library for the Resend API.


Install
--------------------------------------------------------------------------

```
> dotnet add package Resend
```

```
PM> Install-Package Resend
```

The packages target .NET 8, .NET 10 and .NET 11. Apps on .NET 9 use the .NET 8 build.


Examples
--------------------------------------------------------------------------

Send email with:

* [ASP.NET - Minimal API](https://github.com/resend/resend-dotnet/tree/master/examples/WebMinimalApi) - Send email from an API
* [ASP.NET - Razor](https://github.com/resend/resend-dotnet/tree/master/examples/WebRazor) - Send email from a Razor web application
* [Console app](https://github.com/resend/resend-dotnet/tree/master/examples/ConsoleNoDi) - Send email from console app (without dependency injection)
* [Worker Service](https://github.com/resend/resend-dotnet/tree/master/examples/WorkerService) - Send email from a background worker service
* [Async - Hangfire](https://github.com/resend/resend-dotnet/tree/master/examples/AsyncHangfire) - Send email as a background job using [Hangfire](https://www.hangfire.io/)
* [Async - Temporal](https://github.com/resend/resend-dotnet/tree/master/examples/AsyncTemporal) - Send email in durable workflow using [Temporal](https://temporal.io/)
* [Render - Razor](https://github.com/resend/resend-dotnet/tree/master/examples/RenderRazor) - Render an HTML body using Razor views
* [Render - Liquid](https://github.com/resend/resend-dotnet/tree/master/examples/RenderLiquid) - Render an HTML body using [Fluid](https://github.com/sebastienros/fluid), a [Liquid](https://shopify.github.io/liquid/) template language


Setup
--------------------------------------------------------------------------

[Create an API key](https://resend.com/api-keys) and set `RESEND_API_KEY` in your
[server environment](https://resend.com/docs/create-an-api-key#use-the-api-key-in-your-code)
before starting your app. Keep the key out of source code.

For scripts and console apps, read the key before creating the client:

```csharp
using Resend;

var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
if ( string.IsNullOrWhiteSpace( apiKey ) )
    throw new InvalidOperationException( "Set RESEND_API_KEY." );

IResend resend = ResendClient.Create( apiKey );
```

For dependency injection, register `IResend` at startup:

```csharp
using Resend;

var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
if ( string.IsNullOrWhiteSpace( apiKey ) )
    throw new InvalidOperationException( "Set RESEND_API_KEY." );

builder.Services.AddResend( apiKey );
```

You can then use the injected `IResend` instance to send emails.


Usage
--------------------------------------------------------------------------

Send your first email:

```csharp
using Resend;

public class FeatureImplementation
{
    private readonly IResend _resend;


    public FeatureImplementation( IResend resend )
    {
        _resend = resend;
    }


    public async Task Execute()
    {
        var message = new EmailMessage();
        message.From = "onboarding@resend.dev";
        message.To.Add( "delivered@resend.dev" );
        message.Subject = "hello world";
        message.TextBody = "it works!";

        await _resend.EmailSendAsync( message );
    }
}
```


Send email using HTML
--------------------------------------------------------------------------

Send an email custom HTML content:

```csharp
using Resend;

public class FeatureImplementation
{
    private readonly IResend _resend;


    public FeatureImplementation( IResend resend )
    {
        _resend = resend;
    }


    public async Task Execute()
    {
        var message = new EmailMessage();
        message.From = "onboarding@resend.dev";
        message.To.Add( "delivered@resend.dev" );
        message.Subject = "hello world";
        message.HtmlBody = "<strong>it works!</strong>";

        await _resend.EmailSendAsync( message );
    }
}
```


License
--------------------------------------------------------------------------

MIT License
