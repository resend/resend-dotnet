using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// Domain Connect links for a domain.
/// </summary>
public class DomainConnectLinkResult
{
    /// <summary>
    /// Object type discriminator.
    /// </summary>
    [JsonPropertyName( "object" )]
    public string Object { get; set; } = default!;

    /// <summary>
    /// Whether Domain Connect can set up the domain at its DNS provider.
    /// </summary>
    [JsonPropertyName( "supported" )]
    public bool Supported { get; set; }

    /// <summary>
    /// Name of the domain's DNS provider. Only present when <see cref="Supported"/> is <c>true</c>.
    /// </summary>
    [JsonPropertyName( "dns_provider" )]
    [JsonIgnore( Condition = JsonIgnoreCondition.WhenWritingNull )]
    public string? DnsProvider { get; set; }

    /// <summary>
    /// Domain Connect links. Only present when <see cref="Supported"/> is <c>true</c>.
    /// </summary>
    [JsonPropertyName( "links" )]
    [JsonIgnore( Condition = JsonIgnoreCondition.WhenWritingNull )]
    public List<DomainConnectLink>? Links { get; set; }
}
