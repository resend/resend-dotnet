using Hangfire;
using Hangfire.Storage.SQLite;
using Resend;

namespace AsyncHangfire;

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

        // Hangfire
        builder.Services.AddHangfire( cfg =>
        {
            cfg.SetDataCompatibilityLevel( CompatibilityLevel.Version_180 );
            cfg.UseSimpleAssemblyNameTypeSerializer();
            cfg.UseRecommendedSerializerSettings();
            cfg.UseSQLiteStorage( "z-jobs.db" );
        } );
        builder.Services.AddHangfireServer();

        // Resend
        var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
        builder.Services.AddResend( apiKey );


        /*
         * 
         */
        var app = builder.Build();

        app.UseAuthorization();

        app.UseHangfireDashboard( "/jobs", new DashboardOptions()
        {
            DashboardTitle = "Async Hangfire",
            DarkModeEnabled = true,
            DefaultRecordsPerPage = 20,
        } );
        app.MapControllers();


        /*
         * 
         */
        app.Run();
    }
}