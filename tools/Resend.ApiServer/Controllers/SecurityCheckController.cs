using Microsoft.AspNetCore.Mvc;
using Resend.Payloads;
using System.Net;

namespace Resend.ApiServer.Controllers;

/// <summary />
[ApiController]
public class SecurityCheckController : ControllerBase
{
    private readonly ILogger<SecurityCheckController> _logger;


    /// <summary />
    public SecurityCheckController( ILogger<SecurityCheckController> logger )
    {
        _logger = logger;
    }


    /// <summary />
    [HttpGet]
    [Route( "security-checks" )]
    public ListOf<SecurityCheck> SecurityCheckList()
    {
        _logger.LogDebug( "SecurityCheckList" );

        return new ListOf<SecurityCheck>()
        {
            Data = new List<SecurityCheck>()
            {
                Check( SecurityCheckId.SdksUpToDate ),
                new SecurityCheck()
                {
                    Object = "security_check",
                    Id = SecurityCheckId.ApiKeysLeastPrivilege,
                    Severity = SecurityCheckSeverity.Medium,
                    Status = SecurityCheckStatus.Unknown,
                    Name = "API key permissions",
                    Description = "This check hasn't run yet.",
                    Criteria = "Every API key needs the least access it uses.",
                },
            },
        };
    }


    /// <summary />
    [HttpGet]
    [Route( "security-checks/{id}" )]
    public ActionResult<SecurityCheck> SecurityCheckRetrieve( [FromRoute] string id )
    {
        _logger.LogDebug( "SecurityCheckRetrieve" );

        if ( typeof( SecurityCheckId ).GetFields().All( f => (string?) f.GetValue( null ) != id ) )
            return CheckNotFound();

        return Check( id );
    }


    /// <summary />
    [HttpGet]
    [Route( "security-checks/{id}/findings" )]
    public ActionResult<ListOf<SecurityCheckFinding>> SecurityCheckFindingList( [FromRoute] string id )
    {
        _logger.LogDebug( "SecurityCheckFindingList" );

        var findings = new List<SecurityCheckFinding>();

        switch ( id )
        {
            case SecurityCheckId.TeamMfaRequired:
            case SecurityCheckId.TeamOwnerRatio:
                break;

            case SecurityCheckId.MembersMfaEnabled:
            case SecurityCheckId.MembersRecentlySignedIn:
                return StatusCode( (int) HttpStatusCode.Forbidden, new ErrorResponse()
                {
                    StatusCode = (int) HttpStatusCode.Forbidden,
                    ErrorType = ErrorType.ValidationError,
                    Message = "Member findings aren't available through the API. View them in the dashboard, at the check's dashboard_url.",
                } );

            case SecurityCheckId.ApiKeysRecentlyUsed:
            case SecurityCheckId.ApiKeysLeastPrivilege:
                findings.Add( new SecurityCheckFinding()
                {
                    Object = "api_key",
                    Id = "4f1c2b9e-0ce1-4ea6-ab68-afcd6dc2e794",
                    Name = "ci-deploy",
                } );
                break;

            case SecurityCheckId.OAuthGrantsRecentlyUsed:
                findings.Add( new SecurityCheckFinding()
                {
                    Object = "oauth_grant",
                    Id = "7d3e9b21-5a4c-4f60-9e8d-2b1c0a9f8e7d",
                    Name = "Resend CLI",
                } );
                break;

            case SecurityCheckId.SdksUpToDate:
                findings.Add( new SecurityCheckFinding()
                {
                    Object = "sdk_version",
                    Id = "resend-node@5.1.0",
                    Name = "Node.js SDK 5.1.0",
                    LatestVersion = "6.48.0",
                    ApiKeyNames = new List<string>() { "billing-worker" },
                    CallerCount = 1,
                } );
                break;

            default:
                return CheckNotFound();
        }

        return new ListOf<SecurityCheckFinding>() { Data = findings };
    }


    /// <summary />
    [HttpPost]
    [Route( "security-checks/recheck" )]
    public ActionResult<SecurityCheckRecheckResult> SecurityCheckRecheck()
    {
        _logger.LogDebug( "SecurityCheckRecheck" );

        return Accepted( new SecurityCheckRecheckResult() { Object = "security_check_recheck" } );
    }


    private NotFoundObjectResult CheckNotFound()
    {
        return NotFound( new ErrorResponse()
        {
            StatusCode = (int) HttpStatusCode.NotFound,
            ErrorType = ErrorType.NotFound,
            Message = "Security check not found",
        } );
    }


    private static SecurityCheck Check( string id )
    {
        return new SecurityCheck()
        {
            Object = "security_check",
            Id = id,
            Severity = SecurityCheckSeverity.High,
            Status = SecurityCheckStatus.Failed,
            Name = "Resend client versions",
            Description = "Some requests use an old Resend SDK or CLI.",
            Criteria = "Every SDK and CLI version needs to be current.",
            DashboardUrl = "https://resend.com/settings/security",
            MomentUpdated = DateTime.UtcNow,
            MomentStatusChanged = DateTime.UtcNow,
            FindingCount = 1,
        };
    }
}
