using Resend.Payloads;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;

namespace Resend.Tests;

/// <summary />
public class DomainTests
{
    /// <summary />
    [Fact]
    public void DomainAddData_serializes_capabilities_and_tls()
    {
        var data = new DomainAddData()
        {
            DomainName = "example.com",
            TlsMode = TlsMode.Enforced,
            Capabilities = new DomainCapabilities()
            {
                Sending = "enabled",
                Receiving = "disabled",
            },
        };

        var json = JsonSerializer.Serialize( data );
        Assert.Contains( "\"tls\":\"enforced\"", json );
        Assert.Contains( "\"capabilities\"", json );
        Assert.Contains( "\"sending\":\"enabled\"", json );
    }


    /// <summary />
    [Fact]
    public void DomainAddData_serializes_tracking_fields()
    {
        var data = new DomainAddData()
        {
            DomainName = "example.com",
            ClickTracking = true,
            TrackingSubdomain = "links",
        };

        var json = JsonSerializer.Serialize( data );
        Assert.Contains( "\"click_tracking\":true", json );
        Assert.Contains( "\"tracking_subdomain\":\"links\"", json );
        Assert.DoesNotContain( "open_tracking", json );
    }


    /// <summary />
    [Fact]
    public void DomainForgeEnableRequest_serializes_custom_return_path()
    {
        var data = new DomainForgeEnableRequest()
        {
            CustomReturnPath = "outbound",
        };

        Assert.Equal( "{\"custom_return_path\":\"outbound\"}", JsonSerializer.Serialize( data ) );
        Assert.Equal( "{}", JsonSerializer.Serialize( new DomainForgeEnableRequest() ) );
    }


    /// <summary />
    [Fact]
    public void DomainVerifyRequest_serializes_forge_scope()
    {
        var data = new DomainVerifyRequest()
        {
            Scope = new List<DomainVerificationScope>() { DomainVerificationScope.Forge },
        };

        var json = JsonSerializer.Serialize( data );
        Assert.Equal( "{\"scope\":[\"forge\"]}", json );
    }


    /// <summary />
    [Fact]
    public void Domain_deserializes_tracking_and_capabilities()
    {
        const string json = """
            {
              "id": "d91cd9bd-1176-453e-8fc1-35364d380206",
              "name": "example.com",
              "status": "not_started",
              "created_at": "2023-04-26 20:21:26.347412+00",
              "region": "us-east-1",
              "open_tracking": true,
              "click_tracking": false,
              "tracking_subdomain": "links",
              "capabilities": {
                "sending": "enabled",
                "receiving": "disabled"
              },
              "records": []
            }
            """;

        var domain = JsonSerializer.Deserialize<Domain>( json );
        Assert.NotNull( domain );
        Assert.Equal( "links", domain!.TrackingSubdomain );
        Assert.True( domain.OpenTracking );
        Assert.False( domain.ClickTracking );
        Assert.NotNull( domain.Capabilities );
        Assert.Equal( "enabled", domain.Capabilities!.Sending );
        Assert.Equal( "disabled", domain.Capabilities.Receiving );
    }


    /// <summary />
    [Fact]
    public void Domain_deserializes_tracking_caa_record()
    {
        const string json = """
            {
              "id": "d91cd9bd-1176-453e-8fc1-35364d380206",
              "name": "example.com",
              "status": "not_started",
              "created_at": "2023-04-26 20:21:26.347412+00",
              "region": "us-east-1",
              "open_tracking": true,
              "click_tracking": true,
              "tracking_subdomain": "links",
              "records": [
                {
                  "record": "Tracking",
                  "name": "links.example.com",
                  "value": "links1.resend-dns.com",
                  "type": "CNAME",
                  "ttl": "Auto",
                  "status": "not_started"
                },
                {
                  "record": "TrackingCAA",
                  "name": "",
                  "value": "0 issue \"amazon.com\"",
                  "type": "CAA",
                  "ttl": "Auto",
                  "status": "verified"
                }
              ]
            }
            """;

        var domain = JsonSerializer.Deserialize<Domain>( json );
        Assert.NotNull( domain );
        Assert.NotNull( domain!.Records );
        Assert.Equal( 2, domain.Records!.Count );

        var trackingCaa = domain.Records.Single( r => r.Record == "TrackingCAA" );
        Assert.Equal( "", trackingCaa.Name );
        Assert.Equal( "0 issue \"amazon.com\"", trackingCaa.Value );
        Assert.Equal( "CAA", trackingCaa.RecordType );
        Assert.Equal( "Auto", trackingCaa.TimeToLive );
        Assert.Equal( DomainRecordStatus.Verified, trackingCaa.Status );
    }


    /// <summary />
    [Fact]
    public void Domain_deserializes_partially_verified_status()
    {
        const string json = """
            {
              "id": "fd61172c-cafc-40f5-b049-b45947779a29",
              "name": "resend.com",
              "status": "partially_verified",
              "created_at": "2023-06-21 06:10:36.144+00",
              "region": "us-east-1",
              "click_tracking": true,
              "tracking_subdomain": "track",
              "capabilities": {
                "sending": "enabled",
                "receiving": "disabled"
              },
              "records": []
            }
            """;

        var domain = JsonSerializer.Deserialize<Domain>( json );
        Assert.NotNull( domain );
        Assert.Equal( DomainStatus.PartiallyVerified, domain!.Status );
    }


    /// <summary />
    [Fact]
    public void Domain_deserializes_partially_failed_status()
    {
        const string json = """
            {
              "id": "fd61172c-cafc-40f5-b049-b45947779a29",
              "name": "resend.com",
              "status": "partially_failed",
              "created_at": "2023-06-21 06:10:36.144+00",
              "region": "us-east-1",
              "capabilities": {
                "sending": "enabled",
                "receiving": "enabled"
              },
              "records": []
            }
            """;

        var domain = JsonSerializer.Deserialize<Domain>( json );
        Assert.NotNull( domain );
        Assert.Equal( DomainStatus.PartiallyFailed, domain!.Status );
    }


    /// <summary />
    [Fact]
    public void Domain_deserializes_temporary_failure_status()
    {
        const string json = """
            {
              "id": "fd61172c-cafc-40f5-b049-b45947779a29",
              "name": "resend.com",
              "status": "temporary_failure",
              "created_at": "2023-06-21 06:10:36.144+00",
              "region": "us-east-1",
              "capabilities": {
                "sending": "enabled",
                "receiving": "enabled"
              },
              "records": []
            }
            """;

        var domain = JsonSerializer.Deserialize<Domain>( json );
        Assert.NotNull( domain );
        Assert.Equal( DomainStatus.TemporaryFailure, domain!.Status );
    }


    /// <summary />
    [Fact]
    public void DomainUpdateData_serializes_tracking_subdomain()
    {
        var data = new DomainUpdateData()
        {
            TrackClicks = true,
            TrackOpen = false,
            TrackingSubdomain = "links",
        };

        var json = JsonSerializer.Serialize( data );
        Assert.Contains( "\"tracking_subdomain\":\"links\"", json );
    }


    /// <summary />
    [Fact]
    public async Task JsonContent_Create_omits_null_tracking_subdomain_on_update()
    {
        var data = new DomainUpdateData()
        {
            TrackClicks = true,
            TrackOpen = true,
            TrackingSubdomain = null,
        };

        using var content = JsonContent.Create( data );
        var json = await content.ReadAsStringAsync();
        Assert.DoesNotContain( "tracking_subdomain", json );
    }
}
