using System.Text.Json;
using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// A step in an automation graph for create and update requests.
/// </summary>
public class AutomationStepData
{
    /// <summary>
    /// Unique reference for this step, used by <see cref="AutomationEdge.From"/> and <see cref="AutomationEdge.To"/>.
    /// </summary>
    [JsonPropertyName( "key" )]
    public string Ref { get; set; } = default!;

    /// <summary>
    /// Step type (for example <c>trigger</c>, <c>send_email</c>, <c>delay</c>, <c>skip_repeats</c>, <c>topic_update</c>).
    /// </summary>
    [JsonPropertyName( "type" )]
    public string Type { get; set; } = default!;

    /// <summary>
    /// Step configuration; shape depends on <see cref="Type"/>.
    /// </summary>
    [JsonPropertyName( "config" )]
    public JsonElement Config { get; set; }


    /// <summary>
    /// Creates a <c>skip_repeats</c> step, which lets each contact through only once
    /// (or once per window). It has a single outgoing <c>default</c> connection.
    /// </summary>
    /// <param name="ref">Step reference.</param>
    /// <param name="config">Skip configuration.</param>
    public static AutomationStepData SkipRepeats( string @ref, AutomationSkipRepeatsConfig config )
    {
        return new AutomationStepData()
        {
            Ref = @ref,
            Type = AutomationSkipRepeatsConfig.StepType,
            Config = config.ToJsonElement(),
        };
    }


    /// <summary>
    /// Creates a <c>topic_update</c> step, which sets the contact's subscription
    /// for one topic. It has a single outgoing <c>default</c> connection.
    /// </summary>
    /// <param name="ref">Step reference.</param>
    /// <param name="config">Topic and subscription.</param>
    public static AutomationStepData TopicUpdate( string @ref, AutomationTopicUpdateConfig config )
    {
        return new AutomationStepData()
        {
            Ref = @ref,
            Type = AutomationTopicUpdateConfig.StepType,
            Config = config.ToJsonElement(),
        };
    }
}
