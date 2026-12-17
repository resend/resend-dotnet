using System.Text.Json.Serialization;

namespace Resend;

/// <summary>
/// One security check run against the team.
/// </summary>
/// <see href="https://resend.com/docs/api-reference/security-checks/retrieve-security-check" />
public class SecurityCheck
{
    /// <summary>
    /// Object type discriminator.
    /// </summary>
    [JsonPropertyName( "object" )]
    public string Object { get; set; } = default!;

    /// <summary>
    /// Security check identifier, such as <c>api_keys.recently_used</c>. See
    /// <see cref="SecurityCheckId"/> for the known values.
    /// </summary>
    [JsonPropertyName( "id" )]
    public string Id { get; set; } = default!;

    /// <summary>
    /// How much the check counts toward the security score.
    /// </summary>
    [JsonPropertyName( "severity" )]
    public SecurityCheckSeverity Severity { get; set; }

    /// <summary>
    /// Outcome of the latest run.
    /// </summary>
    [JsonPropertyName( "status" )]
    public SecurityCheckStatus Status { get; set; }

    /// <summary>
    /// Name of the check.
    /// </summary>
    [JsonPropertyName( "title" )]
    public string Title { get; set; } = default!;

    /// <summary>
    /// What the latest run found.
    /// </summary>
    [JsonPropertyName( "description" )]
    public string Description { get; set; } = default!;

    /// <summary>
    /// What the team needs for the check to pass.
    /// </summary>
    [JsonPropertyName( "criteria" )]
    public string Criteria { get; set; } = default!;

    /// <summary>
    /// Dashboard page where the findings can be fixed.
    /// </summary>
    [JsonPropertyName( "dashboard_url" )]
    public string? DashboardUrl { get; set; }

    /// <summary>
    /// Moment of the latest run, or null when the check has not run yet.
    /// </summary>
    [JsonPropertyName( "evaluated_at" )]
    [JsonConverter( typeof( JsonUtcDateTimeConverter ) )]
    public DateTime? MomentEvaluated { get; set; }

    /// <summary>
    /// Moment the status last changed, or null when the check has not run yet.
    /// </summary>
    [JsonPropertyName( "status_changed_at" )]
    [JsonConverter( typeof( JsonUtcDateTimeConverter ) )]
    public DateTime? MomentStatusChanged { get; set; }

    /// <summary>
    /// Total number of findings, which can be larger than <see cref="Findings"/>.
    /// </summary>
    [JsonPropertyName( "finding_count" )]
    public int FindingCount { get; set; }

    /// <summary>
    /// Things that make the check fail.
    /// </summary>
    [JsonPropertyName( "findings" )]
    public List<SecurityCheckFinding> Findings { get; set; } = default!;
}


/// <summary>
/// One thing that makes a security check fail.
/// </summary>
public class SecurityCheckFinding
{
    /// <summary>
    /// Finding type: <c>api_key</c>, <c>oauth_grant</c> or <c>sdk_version</c>.
    /// </summary>
    [JsonPropertyName( "object" )]
    public string Object { get; set; } = default!;

    /// <summary>
    /// Identifier of the API key, OAuth grant, or SDK version, such as
    /// <c>resend-node@3.2.0</c>.
    /// </summary>
    [JsonPropertyName( "id" )]
    public string Id { get; set; } = default!;

    /// <summary>
    /// Display name.
    /// </summary>
    [JsonPropertyName( "name" )]
    public string Name { get; set; } = default!;

    /// <summary>
    /// Latest release of the SDK. Only on <c>sdk_version</c> findings.
    /// </summary>
    [JsonPropertyName( "latest_version" )]
    [JsonIgnore( Condition = JsonIgnoreCondition.WhenWritingNull )]
    public string? LatestVersion { get; set; }

    /// <summary>
    /// Up to 10 API keys that sent requests with the SDK version. Only on
    /// <c>sdk_version</c> findings.
    /// </summary>
    [JsonPropertyName( "api_key_names" )]
    [JsonIgnore( Condition = JsonIgnoreCondition.WhenWritingNull )]
    public List<string>? ApiKeyNames { get; set; }

    /// <summary>
    /// Number of API keys, apps and Vercel OIDC identities that sent requests with the
    /// SDK version. Only on <c>sdk_version</c> findings.
    /// </summary>
    [JsonPropertyName( "caller_count" )]
    [JsonIgnore( Condition = JsonIgnoreCondition.WhenWritingNull )]
    public int? CallerCount { get; set; }
}
