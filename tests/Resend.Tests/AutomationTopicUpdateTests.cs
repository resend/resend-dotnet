using System.Text.Json;

namespace Resend.Tests;

/// <summary />
public class AutomationTopicUpdateTests
{
    private static readonly Guid TopicId = Guid.Parse( "b6d24b8e-af0b-4c3c-be0c-359bbd97381e" );


    /// <summary />
    [Fact]
    public void TopicUpdate_opt_in_serializes_topic_and_subscription()
    {
        var step = AutomationStepData.TopicUpdate(
            "topics",
            AutomationTopicUpdateConfig.Create( TopicId, SubscriptionType.OptIn ) );

        var json = JsonSerializer.Serialize( step );

        Assert.Equal(
            """{"key":"topics","type":"topic_update","config":{"topic_id":"b6d24b8e-af0b-4c3c-be0c-359bbd97381e","subscription":"opt_in"}}""",
            json );
    }


    /// <summary />
    [Fact]
    public void TopicUpdate_opt_out_serializes_topic_and_subscription()
    {
        var step = AutomationStepData.TopicUpdate(
            "topics",
            AutomationTopicUpdateConfig.Create( TopicId, SubscriptionType.OptOut ) );

        var json = JsonSerializer.Serialize( step );

        Assert.Equal(
            """{"key":"topics","type":"topic_update","config":{"topic_id":"b6d24b8e-af0b-4c3c-be0c-359bbd97381e","subscription":"opt_out"}}""",
            json );
    }


    /// <summary />
    [Fact]
    public void TopicUpdate_create_requires_topic_id()
    {
        Assert.Throws<ArgumentException>( () => AutomationTopicUpdateConfig.Create( Guid.Empty, SubscriptionType.OptIn ) );
    }


    /// <summary />
    [Fact]
    public void TopicUpdate_create_rejects_undefined_subscription()
    {
        Assert.Throws<ArgumentException>( () => AutomationTopicUpdateConfig.Create( TopicId, (SubscriptionType) 0 ) );
    }


    /// <summary />
    [Theory]
    [InlineData( "opt_in", SubscriptionType.OptIn )]
    [InlineData( "opt_out", SubscriptionType.OptOut )]
    public void TopicUpdate_config_deserializes( string subscription, SubscriptionType expected )
    {
        var config = AutomationTopicUpdateConfig.FromJsonElement( JsonDocument.Parse(
            $$"""{"topic_id":"b6d24b8e-af0b-4c3c-be0c-359bbd97381e","subscription":"{{subscription}}"}""" ).RootElement );

        Assert.Equal( TopicId, config.TopicId );
        Assert.Equal( expected, config.Subscription );
    }


    /// <summary />
    [Fact]
    public void TopicUpdate_config_rejects_unknown_subscription()
    {
        Assert.Throws<JsonException>( () => AutomationTopicUpdateConfig.FromJsonElement( JsonDocument.Parse(
            """{"topic_id":"b6d24b8e-af0b-4c3c-be0c-359bbd97381e","subscription":"never"}""" ).RootElement ) );
    }


    /// <summary />
    [Fact]
    public void TopicUpdate_config_requires_topic_id()
    {
        Assert.Throws<JsonException>( () => AutomationTopicUpdateConfig.FromJsonElement( JsonDocument.Parse(
            """{"subscription":"opt_in"}""" ).RootElement ) );
    }


    /// <summary />
    [Fact]
    public void TopicUpdate_config_requires_subscription()
    {
        Assert.Throws<JsonException>( () => AutomationTopicUpdateConfig.FromJsonElement( JsonDocument.Parse(
            """{"topic_id":"b6d24b8e-af0b-4c3c-be0c-359bbd97381e"}""" ).RootElement ) );
    }
}
