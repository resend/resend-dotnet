using Resend;

namespace RenderLiquid;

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

        builder.Services.AddControllers();

        // Liquid

        // Resend
        var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
        builder.Services.AddResend( apiKey );


        /*
         * 
         */
        var app = builder.Build();

        app.UseStaticFiles();
        app.MapControllers();


        /*
         * 
         */
        app.Run();
    }
}
