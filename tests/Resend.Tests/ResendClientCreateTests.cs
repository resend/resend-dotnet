using Microsoft.Extensions.DependencyInjection;

namespace Resend.Tests;

public class ResendClientCreateTests : IDisposable
{
    private readonly string? _originalApiKey = Environment.GetEnvironmentVariable( "RESEND_API_KEY" );


    public void Dispose()
    {
        Environment.SetEnvironmentVariable( "RESEND_API_KEY", _originalApiKey );
    }


    [Fact]
    public void Create_WithApiToken_Succeeds()
    {
        Environment.SetEnvironmentVariable( "RESEND_API_KEY", null );

        var client = ResendClient.Create( "re_test_123" );

        Assert.NotNull( client );
    }


    [Fact]
    public void Create_WithoutApiToken_UsesEnvVar()
    {
        Environment.SetEnvironmentVariable( "RESEND_API_KEY", "re_env_123" );

        Assert.NotNull( ResendClient.Create() );
        Assert.NotNull( ResendClient.Create( " " ) );
    }


    [Fact]
    public void Create_WithOptions_NoApiToken_EnvVarFallback_Succeeds()
    {
        Environment.SetEnvironmentVariable( "RESEND_API_KEY", "re_env_123" );

        using var http = new HttpClient();
        ResendClient.Create( new ResendClientOptions(), http );

        Assert.Equal( "re_env_123", http.DefaultRequestHeaders.Authorization?.Parameter );
    }


    [Theory]
    [InlineData( null )]
    [InlineData( "" )]
    [InlineData( " " )]
    public void Create_MissingApiKey_ThrowsInvalidOperationException( string? apiKey )
    {
        Environment.SetEnvironmentVariable( "RESEND_API_KEY", apiKey );

        var ex = Assert.Throws<InvalidOperationException>( () => ResendClient.Create() );
        var explicitKey = Assert.Throws<InvalidOperationException>( () => ResendClient.Create( apiKey ) );

        Assert.Contains( "RESEND_API_KEY", ex.Message );
        Assert.DoesNotContain( "re_", ex.Message );
        Assert.Equal( ex.Message, explicitKey.Message );
    }


    [Theory]
    [InlineData( null, typeof( ArgumentNullException ) )]
    [InlineData( "", typeof( ArgumentException ) )]
    [InlineData( " ", typeof( ArgumentException ) )]
    public void AddResend_MissingApiKey_ThrowsAtRegistration( string? apiKey, Type exceptionType )
    {
        var services = new ServiceCollection();

        var ex = Assert.Throws( exceptionType, () => services.AddResend( apiKey ) );

        Assert.Contains( "RESEND_API_KEY", ex.Message );
    }
}
