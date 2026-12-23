using Resend;

namespace RenderRazor;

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
        builder.Services.AddRazorPages();

        // Resend
        var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
        builder.Services.AddResend( apiKey );


        /*
         * 
         */
        var app = builder.Build();

        app.UseStaticFiles();
        app.MapRazorPages();
        app.MapControllers();


        /*
         * 
         */
        app.Run();
    }
}
