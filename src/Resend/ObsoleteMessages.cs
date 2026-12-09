namespace Resend;

/// <summary>
/// Messages for <see cref="ObsoleteAttribute" /> on list methods which will
/// require a limit.
/// </summary>
internal static class ObsoleteMessages
{
    private const string Requires = " without `limit` is deprecated. From March 9, 2027 the API requires `limit` and returns an error without it. Pass a PaginatedQuery with Limit (1-100), or use ";
    private const string See = " to fetch every item. See https://resend.com/docs/api-reference/pagination";

    /// <summary />
    public const string DomainList = "Calling DomainListAsync" + Requires + "DomainListAllAsync" + See;

    /// <summary />
    public const string ApiKeyList = "Calling ApiKeyListAsync" + Requires + "ApiKeyListAllAsync" + See;

    /// <summary />
    public const string AudienceList = "Use Segments instead. Calling AudienceListAsync" + Requires + "AudienceListAllAsync" + See;

    /// <summary />
    public const string BroadcastList = "Calling BroadcastListAsync" + Requires + "BroadcastListAllAsync" + See;
}
