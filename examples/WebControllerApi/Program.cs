using Resend;

namespace WebControllerApi;

/// <summary />
public class Program
{
    /// <summary />
    public static void Main( string[] args )
    {
        /*
         * 
         */
        var builder = WebApplication.CreateBuilder( args );

        builder.Services.AddAuthorization();
        builder.Services.AddControllers();

        // Resend
        var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
        builder.Services.AddResend( apiKey );


        /*
         * 
         */
        var app = builder.Build();

        app.UseAuthorization();
        app.MapControllers();


        /*
         * 
         */
        app.Run();
    }
}