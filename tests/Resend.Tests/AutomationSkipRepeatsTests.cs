using System.Text.Json;

namespace Resend.Tests;

/// <summary />
public class AutomationSkipRepeatsTests
{
    /// <summary />
    [Fact]
    public void SkipRepeats_always_serializes_without_duration()
    {
        var step = AutomationStepData.SkipRepeats( "once", AutomationSkipRepeatsConfig.Always() );

        var json = JsonSerializer.Serialize( step );

        Assert.Equal( """{"key":"once","type":"skip_repeats","config":{"skip":"always"}}""", json );
    }


    /// <summary />
    [Fact]
    public void SkipRepeats_for_serializes_with_duration()
    {
        var step = AutomationStepData.SkipRepeats( "once", AutomationSkipRepeatsConfig.For( "30 days" ) );

        var json = JsonSerializer.Serialize( step );

        Assert.Equal( """{"key":"once","type":"skip_repeats","config":{"skip":"for","duration":"30 days"}}""", json );
    }


    /// <summary />
    [Theory]
    [InlineData( "" )]
    [InlineData( " " )]
    public void SkipRepeats_for_requires_duration( string duration )
    {
        Assert.Throws<ArgumentException>( () => AutomationSkipRepeatsConfig.For( duration ) );
    }


    /// <summary />
    [Fact]
    public void SkipRepeats_config_deserializes_always()
    {
        var config = AutomationSkipRepeatsConfig.FromJsonElement( JsonDocument.Parse( """{"skip":"always"}""" ).RootElement );

        Assert.Equal( AutomationSkipRepeatsMode.Always, config.Skip );
        Assert.Null( config.Duration );
    }


    /// <summary />
    [Fact]
    public void SkipRepeats_config_deserializes_for()
    {
        var config = AutomationSkipRepeatsConfig.FromJsonElement( JsonDocument.Parse( """{"skip":"for","duration":"7 days"}""" ).RootElement );

        Assert.Equal( AutomationSkipRepeatsMode.For, config.Skip );
        Assert.Equal( "7 days", config.Duration );
    }


    /// <summary />
    [Fact]
    public void SkipRepeats_config_rejects_unknown_mode()
    {
        Assert.Throws<JsonException>( () => AutomationSkipRepeatsConfig.FromJsonElement( JsonDocument.Parse( """{"skip":"never"}""" ).RootElement ) );
    }


    /// <summary />
    [Fact]
    public void SkipRepeats_run_step_output_deserializes()
    {
        const string json = """
            {
              "key": "once",
              "type": "skip_repeats",
              "status": "skipped",
              "started_at": "2025-10-01 12:00:00.000000+00",
              "completed_at": "2025-10-01 12:00:00.000000+00",
              "output": {
                "skipped": true,
                "reason": "skip_repeats",
                "blocking_run_id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
                "contact_id": "e169aa45-1ecf-4183-9955-b1499d5701d3"
              },
              "created_at": "2025-10-01 12:00:00.000000+00"
            }
            """;

        var step = JsonSerializer.Deserialize<AutomationRunStep>( json );

        Assert.NotNull( step );
        Assert.Equal( AutomationSkipRepeatsConfig.StepType, step!.Type );
        Assert.Equal( "skipped", step.Status );
        Assert.NotNull( step.Output );

        var output = AutomationSkipRepeatsOutput.FromJsonElement( step.Output!.Value );

        Assert.True( output.Skipped );
        Assert.Equal( "skip_repeats", output.Reason );
        Assert.Equal( Guid.Parse( "a1b2c3d4-e5f6-7890-abcd-ef1234567890" ), output.BlockingRunId );
        Assert.Equal( Guid.Parse( "e169aa45-1ecf-4183-9955-b1499d5701d3" ), output.ContactId );
    }


    /// <summary />
    [Fact]
    public void SkipRepeats_run_step_output_without_contact_id()
    {
        var output = AutomationSkipRepeatsOutput.FromJsonElement( JsonDocument.Parse( """
            {"skipped":true,"reason":"skip_repeats","blocking_run_id":"a1b2c3d4-e5f6-7890-abcd-ef1234567890"}
            """ ).RootElement );

        Assert.True( output.Skipped );
        Assert.Null( output.ContactId );
    }
}
