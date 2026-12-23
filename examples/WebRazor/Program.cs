using Resend;

namespace WebRazor
{
    public class Program
    {
        public static void Main( string[] args )
        {
            /*
             * 
             */
            var builder = WebApplication.CreateBuilder( args );

            builder.Services.AddRazorPages();

            var apiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );
            builder.Services.AddResend( apiKey );


            /*
             * Configure the HTTP request pipeline.
             */
            var app = builder.Build();

            if ( app.Environment.IsDevelopment() == false )
            {
                app.UseExceptionHandler( "/Error" );
                //app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.MapRazorPages();


            /*
             * 
             */
            app.Run();
        }
    }
}
