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
                    Title = "API key permissions",
                    Description = "This check hasn't run yet.",
                    Criteria = "Every API key needs the least access it uses.",
                    Findings = new List<SecurityCheckFinding>(),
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
        {
            return NotFound( new ErrorResponse()
            {
                StatusCode = (int) HttpStatusCode.NotFound,
                ErrorType = ErrorType.NotFound,
                Message = "Security check not found",
            } );
        }

        return Check( id );
    }


    /// <summary />
    [HttpPost]
    [Route( "security-checks/recheck" )]
    public ActionResult<SecurityCheckRecheckResult> SecurityCheckRecheck()
    {
        _logger.LogDebug( "SecurityCheckRecheck" );

        return Accepted( new SecurityCheckRecheckResult() { Object = "security_check_recheck" } );
    }


    private static SecurityCheck Check( string id )
    {
        return new SecurityCheck()
        {
            Object = "security_check",
            Id = id,
            Severity = SecurityCheckSeverity.High,
            Status = SecurityCheckStatus.Failed,
            Title = "Resend client versions",
            Description = "Some requests use an old Resend SDK or CLI.",
            Criteria = "Every SDK and CLI version needs to be current.",
            DashboardUrl = "https://resend.com/settings/security",
            MomentEvaluated = DateTime.UtcNow,
            MomentStatusChanged = DateTime.UtcNow,
            FindingCount = 1,
            Findings = new List<SecurityCheckFinding>()
            {
                new SecurityCheckFinding()
                {
                    Object = "sdk_version",
                    Id = "resend-node@3.2.0",
                    Name = "resend-node 3.2.0",
                    LatestVersion = "6.48.0",
                    ApiKeyNames = new List<string>() { "ci-deploy" },
                    CallerCount = 3,
                },
            },
        };
    }
}
