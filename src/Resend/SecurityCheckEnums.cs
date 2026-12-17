using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// How much a security check counts toward the security score.
/// </summary>
[JsonConverter( typeof( JsonStringEnumValueConverter<SecurityCheckSeverity> ) )]
public enum SecurityCheckSeverity
{
    /// <summary />
    [JsonStringValue( "high" )]
    High,

    /// <summary />
    [JsonStringValue( "medium" )]
    Medium,

    /// <summary />
    [JsonStringValue( "low" )]
    Low,
}


/// <summary>
/// Outcome of the latest run of a security check.
/// </summary>
[JsonConverter( typeof( JsonStringEnumValueConverter<SecurityCheckStatus> ) )]
public enum SecurityCheckStatus
{
    /// <summary />
    [JsonStringValue( "passed" )]
    Passed,

    /// <summary />
    [JsonStringValue( "failed" )]
    Failed,

    /// <summary>
    /// The check has not run yet, or could not reach a result.
    /// </summary>
    [JsonStringValue( "unknown" )]
    Unknown,
}


/// <summary>
/// Known security check identifiers. The API can add more, so
/// <see cref="SecurityCheck.Id"/> stays a string.
/// </summary>
public static class SecurityCheckId
{
    /// <summary />
    public const string TeamMfaRequired = "team.mfa_required";

    /// <summary />
    public const string TeamOwnerRatio = "team.owner_ratio";

    /// <summary />
    public const string MembersMfaEnabled = "members.mfa_enabled";

    /// <summary />
    public const string MembersRecentlySignedIn = "members.recently_signed_in";

    /// <summary />
    public const string ApiKeysRecentlyUsed = "api_keys.recently_used";

    /// <summary />
    public const string ApiKeysLeastPrivilege = "api_keys.least_privilege";

    /// <summary />
    public const string OAuthGrantsRecentlyUsed = "oauth_grants.recently_used";

    /// <summary />
    public const string SdksUpToDate = "sdks.up_to_date";
}


/// <summary>
/// Response from requesting a recheck of every security check.
/// </summary>
public class SecurityCheckRecheckResult
{
    /// <summary>
    /// Object type discriminator.
    /// </summary>
    [JsonPropertyName( "object" )]
    public string Object { get; set; } = default!;
}
