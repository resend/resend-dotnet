using System.Text.Json;
using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// Configuration of a <c>topic_update</c> automation step, which sets the contact's
/// subscription for one topic to <c>opt_in</c> or <c>opt_out</c>.
/// </summary>
public class AutomationTopicUpdateConfig
{
    /// <summary>
    /// Value of <see cref="AutomationStepData.Type"/> and <see cref="AutomationStep.Type"/>
    /// for a topic update step.
    /// </summary>
    public const string StepType = "topic_update";


    /// <summary>
    /// Topic identifier.
    /// </summary>
    [JsonPropertyName( "topic_id" )]
    public Guid TopicId { get; set; }

    /// <summary>
    /// Subscription to store for <see cref="TopicId"/>.
    /// </summary>
    [JsonPropertyName( "subscription" )]
    public SubscriptionType Subscription { get; set; }


    /// <summary>
    /// Opts the contact in or out of one topic.
    /// </summary>
    /// <param name="topicId">Topic identifier.</param>
    /// <param name="subscription"><c>opt_in</c> or <c>opt_out</c>.</param>
    public static AutomationTopicUpdateConfig Create( Guid topicId, SubscriptionType subscription )
    {
        if ( topicId == Guid.Empty )
            throw new ArgumentException( "Topic id is required", nameof( topicId ) );

        if ( Enum.IsDefined( subscription ) == false )
            throw new ArgumentException( "Subscription must be opt_in or opt_out", nameof( subscription ) );

        return new AutomationTopicUpdateConfig()
        {
            TopicId = topicId,
            Subscription = subscription,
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
    /// Deserializes the configuration of a topic update step, as found in
    /// <see cref="AutomationStep.Config"/>.
    /// </summary>
    public static AutomationTopicUpdateConfig FromJsonElement( JsonElement config )
    {
        AutomationTopicUpdateConfig? parsed = config.Deserialize<AutomationTopicUpdateConfig>();

        if ( parsed == null )
            throw new JsonException( "Expected topic_update step configuration" );

        if ( parsed.TopicId == Guid.Empty )
            throw new JsonException( "Expected topic_id" );

        if ( Enum.IsDefined( parsed.Subscription ) == false )
            throw new JsonException( "Expected subscription" );

        return parsed;
    }
}
