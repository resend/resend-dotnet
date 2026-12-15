using System.Text.Json;
using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// Configuration of a <c>skip_repeats</c> automation step, which lets each contact
/// through the step only once (or once per window).
/// </summary>
public class AutomationSkipRepeatsConfig
{
    /// <summary>
    /// Value of <see cref="AutomationStepData.Type"/> and <see cref="AutomationStep.Type"/>
    /// for a skip repeats step.
    /// </summary>
    public const string StepType = "skip_repeats";


    /// <summary>
    /// Skip mode.
    /// </summary>
    [JsonPropertyName( "skip" )]
    public AutomationSkipRepeatsMode Skip { get; set; }

    /// <summary>
    /// Human-readable window length (for example <c>1 hour</c>, <c>7 days</c>, <c>4 weeks</c>),
    /// between 1 hour and 90 days. Required when <see cref="Skip"/> is
    /// <see cref="AutomationSkipRepeatsMode.For"/>, and must be omitted otherwise.
    /// </summary>
    [JsonPropertyName( "duration" )]
    [JsonIgnore( Condition = JsonIgnoreCondition.WhenWritingNull )]
    public string? Duration { get; set; }


    /// <summary>
    /// Let the contact through the step once.
    /// </summary>
    public static AutomationSkipRepeatsConfig Always()
    {
        return new AutomationSkipRepeatsConfig()
        {
            Skip = AutomationSkipRepeatsMode.Always,
        };
    }


    /// <summary>
    /// Let the contact through the step once per window of <paramref name="duration"/>.
    /// </summary>
    /// <param name="duration">Human-readable duration, for example <c>7 days</c>.</param>
    public static AutomationSkipRepeatsConfig For( string duration )
    {
        if ( string.IsNullOrWhiteSpace( duration ) == true )
            throw new ArgumentException( "Duration is required", nameof( duration ) );

        return new AutomationSkipRepeatsConfig()
        {
            Skip = AutomationSkipRepeatsMode.For,
            Duration = duration,
        };
    }


    /// <summary>
    /// Serializes this configuration, for use as <see cref="AutomationStepData.Config"/>.
    /// </summary>
    public JsonElement ToJsonElement()
    {
        return JsonSerializer.SerializeToElement( this );
    }


    /// <summary>
    /// Deserializes the configuration of a skip repeats step, as found in
    /// <see cref="AutomationStep.Config"/>.
    /// </summary>
    public static AutomationSkipRepeatsConfig FromJsonElement( JsonElement config )
    {
        return config.Deserialize<AutomationSkipRepeatsConfig>()
            ?? throw new JsonException( "Expected skip_repeats step configuration" );
    }
}
