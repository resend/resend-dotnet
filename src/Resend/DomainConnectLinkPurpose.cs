using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// What a Domain Connect link sets up.
/// </summary>
[JsonConverter( typeof( JsonStringEnumValueConverter<DomainConnectLinkPurpose> ) )]
public enum DomainConnectLinkPurpose
{
    /// <summary>
    /// Adds the domain's DNS records.
    /// </summary>
    [JsonStringValue( "mail" )]
    Mail,

    /// <summary>
    /// Allows the SSL certificate for the domain's tracking subdomain.
    /// </summary>
    [JsonStringValue( "tracking" )]
    Tracking,
}
