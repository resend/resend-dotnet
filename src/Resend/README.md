resend
==========================================================================

[![CI](https://github.com/resend/resend-dotnet/workflows/CI/badge.svg)](https://github.com/resend/resend-dotnet/actions)
[![NuGet](https://img.shields.io/nuget/vpre/resend.svg?label=NuGet)](https://www.nuget.org/packages/Resend/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)

.NET client for [Resend](https://resend.com), an email API, written in C#.


Functionality
--------------------------------------------------------------------------

The `ResendClient` supports the following objects (and methods):

* Email (Send, Batch, Retrieve, Reschedule, Cancel, Attachment List, Attachment Retrieve)
* Receiving (List, Retrieve, Attachment List, Attachment Retrieve)
* Domain (List, Add, Retrieve, Update, Verify, Delete, Connect Link Retrieve)
* API key (List, Create, Delete)
* Broadcast (List, Add, Retrieve, Update, Send, Schedule, Duplicate, Delete)
* Audience (List, Add, Retrieve, Delete)
* Contact (List, Add, Retrieve, Update, Delete)
* Segment (List, Create, Retrieve, Update, Delete, Contact List)
* Topics (List, Create, Retrieve, Update, Delete)
* Templates (List, Create, Retrieve, Update, Delete, Publish, Duplicate)
* Webhooks (List, Create, Retrieve, Update, Delete, Rotate Signing Secret, Event List, Event Retrieve, Event Replay, Event Attempt List)


Installing via NuGet
--------------------------------------------------------------------------

Package is published in the [NuGet](https://www.nuget.org/packages/Resend/) gallery.

From the command-line:

```
> dotnet add package Resend
```

From within Visual Studio using Package Manager Console:

```
PM> Install-Package Resend
```

The package targets .NET 8 and .NET 10. Apps on .NET 9 use the .NET 8 build.


Getting started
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


Send an email using the injected `IResend` instance:

```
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
        message.Subject = "Hello!";
        message.HtmlBody = "<div><strong>Greetings<strong> 👋🏻 from .NET</div>";

        await _resend.EmailSendAsync( message );
    }
}
```
