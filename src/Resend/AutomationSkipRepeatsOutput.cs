using System.Text.Json;
using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// Output of a <c>skip_repeats</c> run step that stopped the run, as found in
/// <see cref="AutomationRunStep.Output"/> when the step status is <c>skipped</c>.
/// </summary>
public class AutomationSkipRepeatsOutput
{
    /// <summary>
    /// Whether the run was stopped.
    /// </summary>
    [JsonPropertyName( "skipped" )]
    public bool Skipped { get; set; }

    /// <summary>
    /// Skip reason; <c>skip_repeats</c>.
    /// </summary>
    [JsonPropertyName( "reason" )]
    public string Reason { get; set; } = default!;

    /// <summary>
    /// Identifier of the earlier run that let the contact through.
    /// </summary>
    [JsonPropertyName( "blocking_run_id" )]
    public Guid BlockingRunId { get; set; }

    /// <summary>
    /// Contact identifier, when available.
    /// </summary>
    [JsonPropertyName( "contact_id" )]
    [JsonIgnore( Condition = JsonIgnoreCondition.WhenWritingNull )]
    public Guid? ContactId { get; set; }


    /// <summary>
    /// Deserializes the output of a skip repeats run step.
    /// </summary>
    public static AutomationSkipRepeatsOutput FromJsonElement( JsonElement output )
    {
        return output.Deserialize<AutomationSkipRepeatsOutput>()
            ?? throw new JsonException( "Expected skip_repeats step output" );
    }
}
