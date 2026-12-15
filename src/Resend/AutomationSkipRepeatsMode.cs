using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// How a <c>skip_repeats</c> automation step blocks contacts that already went through it.
/// </summary>
[JsonConverter( typeof( JsonStringEnumValueConverter<AutomationSkipRepeatsMode> ) )]
public enum AutomationSkipRepeatsMode
{
    /// <summary>
    /// Let the contact through once. The block lasts until the contact stops reaching
    /// the step for 180 days; each blocked arrival renews it.
    /// </summary>
    [JsonStringValue( "always" )]
    Always,

    /// <summary>
    /// Let the contact through once per <see cref="AutomationSkipRepeatsConfig.Duration"/> window.
    /// </summary>
    [JsonStringValue( "for" )]
    For,
}
