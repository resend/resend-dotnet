using Resend;
using WorkerService;


/*
 * 
 */
var builder = Host.CreateApplicationBuilder( args );

var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
builder.Services.AddResend( apiKey );

builder.Services.Configure<EmailWorkerOptions>( builder.Configuration.GetSection( "EmailWorker" ) );
builder.Services.AddHostedService<EmailWorker>();


/*
 * 
 */
var host = builder.Build();

await host.RunAsync();
