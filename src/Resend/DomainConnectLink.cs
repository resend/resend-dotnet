using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// Link that opens the domain's DNS provider to approve the records Resend needs.
/// </summary>
public class DomainConnectLink
{
    /// <summary>
    /// What the link sets up.
    /// </summary>
    [JsonPropertyName( "purpose" )]
    public DomainConnectLinkPurpose Purpose { get; set; }

    /// <summary>
    /// URL that opens the DNS provider to approve the records.
    /// </summary>
    [JsonPropertyName( "url" )]
    public string Url { get; set; } = default!;
}
