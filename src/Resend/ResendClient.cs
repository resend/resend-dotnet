using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Resend.Payloads;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;

namespace Resend;

/// <summary>
/// Resend client implementation.
/// </summary>
public partial class ResendClient : IResend
{
    private readonly bool _throw;
    private readonly HttpClient _http;

    /// <summary>
    /// HTTP header name, for idempotency key.
    /// </summary>
    private const string IdempotencyKey = "Idempotency-Key";

    internal const string MissingApiKeyMessage = "Missing API key. Set the RESEND_API_KEY environment variable.";


    /// <summary>
    /// Initializes a new instance of ResendClient client.
    /// </summary>
    /// <param name="options">
    /// Configuration options.
    /// </param>
    /// <param name="httpClient">
    /// HTTP client instance.
    /// </param>
    public ResendClient( IOptionsSnapshot<ResendClientOptions> options, HttpClient httpClient )
    {
        /*
         * Authentication
         */
        var opt = options.Value;

        var apiToken = ResolveApiToken( opt.ApiToken );

        httpClient.BaseAddress = new Uri( opt.ApiUrl );
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue( "Bearer", apiToken );


        /*
         * Ask for JSON responses. Not necessary atm, since Resend always/only
         * answers in JSON -- but good for future proofing.
         */
        httpClient.DefaultRequestHeaders.Accept.Add( new MediaTypeWithQualityHeaderValue( "application/json" ) );


        /*
         * Identification
         */
        var productValue = new ProductInfoHeaderValue( "resend-sdk", Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0" );
        var dotnetValue = new ProductInfoHeaderValue( "dotnet", Environment.Version.ToString() );

        httpClient.DefaultRequestHeaders.UserAgent.Add( productValue );
        httpClient.DefaultRequestHeaders.UserAgent.Add( dotnetValue );

        _http = httpClient;
        _throw = options.Value.ThrowExceptions;
    }


    /// <inheritdoc />
    public Task<ResendResponse<Guid>> EmailSendAsync( EmailMessage email, CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Post, "/emails" );
        req.Content = JsonContent.Create( email );

        return Execute<ObjectId, Guid>( req, ( x ) => x.Id, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<Guid>> EmailSendAsync( string idempotencyKey, EmailMessage email, CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Post, "/emails" );
        req.Content = JsonContent.Create( email );
        req.Headers.Add( IdempotencyKey, idempotencyKey );

        return Execute<ObjectId, Guid>( req, ( x ) => x.Id, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<EmailReceipt>> EmailRetrieveAsync( Guid emailId, CancellationToken cancellationToken = default )
    {
        var path = $"/emails/{emailId}";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<EmailReceipt, EmailReceipt>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<PaginatedResult<EmailReceipt>>> EmailListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default )
    {
        var baseUrl = "/emails";
        var url = baseUrl;

        if ( query != null )
        {
            var qs = new Dictionary<string, string?>();

            if ( query.Limit.HasValue == true )
                qs.Add( "limit", query.Limit.Value.ToString() );

            if ( query.Before != null )
                qs.Add( "before", query.Before );

            if ( query.After != null )
                qs.Add( "after", query.After );

            url = QueryHelpers.AddQueryString( baseUrl, qs );
        }

        var req = new HttpRequestMessage( HttpMethod.Get, url );

        return Execute<PaginatedResult<EmailReceipt>, PaginatedResult<EmailReceipt>>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<List<Guid>>> EmailBatchAsync( IEnumerable<EmailMessage> emails, CancellationToken cancellationToken = default )
    {
        var path = $"/emails/batch";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( emails );
        req.Headers.Add( "x-batch-validation", "strict" );

        return Execute<ListOf<ObjectId>, List<Guid>>( req, ( x ) => x.Data.Select( y => y.Id ).ToList(), cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<List<Guid>>> EmailBatchAsync( string idempotencyKey, IEnumerable<EmailMessage> emails, CancellationToken cancellationToken = default )
    {
        var path = $"/emails/batch";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( emails );
        req.Headers.Add( IdempotencyKey, idempotencyKey );
        req.Headers.Add( "x-batch-validation", "strict" );

        return Execute<ListOf<ObjectId>, List<Guid>>( req, ( x ) => x.Data.Select( y => y.Id ).ToList(), cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<EmailBatchResponse>> EmailBatchAsync( IEnumerable<EmailMessage> emails, EmailBatchValidationMode validationMode, CancellationToken cancellationToken = default )
    {
        var mode = validationMode switch
        {
            EmailBatchValidationMode.Strict => "strict",
            EmailBatchValidationMode.Permissive => "permissive",
            _ => throw new NotImplementedException( $"Validation mode {validationMode} is not implemented" )
        };

        var path = $"/emails/batch";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( emails );
        req.Headers.Add( "x-batch-validation", mode );

        return Execute<EmailBatchResponse, EmailBatchResponse>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<EmailBatchResponse>> EmailBatchAsync( string idempotencyKey, IEnumerable<EmailMessage> emails, EmailBatchValidationMode validationMode, CancellationToken cancellationToken = default )
    {
        var mode = validationMode switch
        {
            EmailBatchValidationMode.Strict => "strict",
            EmailBatchValidationMode.Permissive => "permissive",
            _ => throw new NotImplementedException( $"Validation mode {validationMode} is not implemented" )
        };

        var path = $"/emails/batch";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( emails );
        req.Headers.Add( IdempotencyKey, idempotencyKey );
        req.Headers.Add( "x-batch-validation", mode );

        return Execute<EmailBatchResponse, EmailBatchResponse>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse> EmailRescheduleAsync( Guid emailId, DateTimeOrHuman rescheduleFor, CancellationToken cancellationToken = default )
    {
        var path = $"/emails/{emailId}";
        var req = new HttpRequestMessage( HttpMethod.Patch, path );
        req.Content = JsonContent.Create( new EmailRescheduleRequest()
        {
            MomentSchedule = rescheduleFor,
        } );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse> EmailCancelAsync( Guid emailId, CancellationToken cancellationToken = default )
    {
        var path = $"emails/{emailId}/cancel";
        var req = new HttpRequestMessage( HttpMethod.Post, path );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<EmailShareResult>> EmailShareAsync( Guid emailId, string? expiresIn = null, CancellationToken cancellationToken = default )
    {
        var path = $"emails/{emailId}/share";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( new EmailShareRequest()
        {
            ExpiresIn = expiresIn,
        } );

        return Execute<EmailShareResult, EmailShareResult>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<EmailMetrics>> EmailMetricsAsync( EmailMetricsQuery? query = null, CancellationToken cancellationToken = default )
    {
        var baseUrl = "/emails/metrics";
        var url = baseUrl;

        if ( query != null )
        {
            var qs = new Dictionary<string, string?>();

            if ( query.StartDate.HasValue == true )
                qs.Add( "start_date", ToUtcQueryValue( query.StartDate.Value ) );

            if ( query.EndDate.HasValue == true )
                qs.Add( "end_date", ToUtcQueryValue( query.EndDate.Value ) );

            if ( query.Timezone != null )
                qs.Add( "timezone", query.Timezone );

            if ( query.Granularity.HasValue == true )
                qs.Add( "granularity", JsonStringEnumValue<MetricsGranularity>.Of( query.Granularity.Value ) );

            if ( query.Metrics?.Count > 0 )
                qs.Add( "metrics", string.Join( ",", query.Metrics.Select( x => JsonStringEnumValue<MetricType>.Of( x ) ) ) );

            if ( query.Dimensions?.Count > 0 )
                qs.Add( "dimensions", string.Join( ",", query.Dimensions.Select( x => JsonStringEnumValue<MetricDimension>.Of( x ) ) ) );

            if ( query.DomainId?.Count > 0 )
                qs.Add( "domain_id", string.Join( ",", query.DomainId ) );

            if ( query.EmailId?.Count > 0 )
                qs.Add( "email_id", string.Join( ",", query.EmailId ) );

            if ( query.BroadcastId?.Count > 0 )
                qs.Add( "broadcast_id", string.Join( ",", query.BroadcastId ) );

            url = QueryHelpers.AddQueryString( baseUrl, qs );
        }

        var req = new HttpRequestMessage( HttpMethod.Get, url );

        return Execute<EmailMetrics, EmailMetrics>( req, ( x ) => x, cancellationToken );
    }

    private static string ToUtcQueryValue( DateTime value )
    {
        var utc = value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind( value, DateTimeKind.Utc ) : value.ToUniversalTime();
        return utc.ToString( "o" );
    }


    /// <inheritdoc />
    public Task<ResendResponse<Domain>> DomainAddAsync( string domainName, DeliveryRegion? region = null, CancellationToken cancellationToken = default )
    {
        var path = $"/domains";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( new DomainAddData()
        {
            DomainName = domainName,
            Region = region,
        } );

        return Execute<Domain, Domain>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<Domain>> DomainAddAsync( DomainAddData data, CancellationToken cancellationToken = default )
    {
        var path = $"/domains";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( data );

        return Execute<Domain, Domain>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<Domain>> DomainRetrieveAsync( Guid domainId, CancellationToken cancellationToken = default )
    {
        var path = $"/domains/{domainId}";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<Domain, Domain>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse> DomainUpdateAsync( Guid domainId, DomainUpdateData data, CancellationToken cancellationToken = default )
    {
        var path = $"/domains/{domainId}";
        var req = new HttpRequestMessage( HttpMethod.Patch, path );
        req.Content = JsonContent.Create( data );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse> DomainVerifyAsync( Guid domainId, CancellationToken cancellationToken = default )
    {
        var path = $"/domains/{domainId}/verify";
        var req = new HttpRequestMessage( HttpMethod.Post, path );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse> DomainVerifyAsync( Guid domainId, IEnumerable<DomainVerificationScope> scope, CancellationToken cancellationToken = default )
    {
        var path = $"/domains/{domainId}/verify";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( new DomainVerifyRequest()
        {
            Scope = scope.ToList(),
        } );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<List<Domain>>> DomainListAsync( CancellationToken cancellationToken = default )
    {
        var path = $"/domains";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<ListOf<Domain>, List<Domain>>( req, ( x ) => x.Data, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<PaginatedResult<Domain>>> DomainListAsync( PaginatedQuery query, CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Get, PaginatedUrl( "/domains", query ) );

        return Execute<PaginatedResult<Domain>, PaginatedResult<Domain>>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse> DomainDeleteAsync( Guid domainId, CancellationToken cancellationToken = default )
    {
        var path = $"/domains/{domainId}";
        var req = new HttpRequestMessage( HttpMethod.Delete, path );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<ApiKeyData>> ApiKeyCreateAsync( string keyName, Permission? permission = null, Guid? domainId = null, CancellationToken cancellationToken = default )
    {
        var path = $"/api-keys";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( new ApiKeyCreateRequest()
        {
            Name = keyName,
            Permission = permission,
            DomainId = domainId,
        } );

        return Execute<ApiKeyData, ApiKeyData>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<Guid>> ApiKeyUpdateAsync( Guid apiKeyId, string name, CancellationToken cancellationToken = default )
    {
        var path = $"/api-keys/{apiKeyId}";
        var req = new HttpRequestMessage( HttpMethod.Patch, path );
        req.Content = JsonContent.Create( new ApiKeyUpdateRequest()
        {
            Name = name,
        } );

        return Execute<ObjectId, Guid>( req, ( x ) => x.Id, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<List<ApiKey>>> ApiKeyListAsync( CancellationToken cancellationToken = default )
    {
        var path = $"/api-keys";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<ListOf<ApiKey>, List<ApiKey>>( req, ( x ) => x.Data, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse<PaginatedResult<ApiKey>>> ApiKeyListAsync( PaginatedQuery query, CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Get, PaginatedUrl( "/api-keys", query ) );

        return Execute<PaginatedResult<ApiKey>, PaginatedResult<ApiKey>>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc />
    public Task<ResendResponse> ApiKeyDeleteAsync( Guid apiKeyId, CancellationToken cancellationToken = default )
    {
        var path = $"/api-keys/{apiKeyId}";
        var req = new HttpRequestMessage( HttpMethod.Delete, path );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<Guid>> AudienceAddAsync( string name, CancellationToken cancellationToken = default )
    {
        var path = $"/audiences";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( new AudienceAddRequest()
        {
            Name = name
        } );

        return Execute<ObjectId, Guid>( req, ( x ) => x.Id, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<Audience>> AudienceRetrieveAsync( Guid audienceId, CancellationToken cancellationToken = default )
    {
        var path = $"/audiences/{audienceId}";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<Audience, Audience>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse> AudienceDeleteAsync( Guid audienceId, CancellationToken cancellationToken = default )
    {
        var path = $"/audiences/{audienceId}";
        var req = new HttpRequestMessage( HttpMethod.Delete, path );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<List<Audience>>> AudienceListAsync( CancellationToken cancellationToken = default )
    {
        var path = $"/audiences";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<ListOf<Audience>, List<Audience>>( req, ( x ) => x.Data, cancellationToken );
    }


    /// <inheritdoc/>
    [Obsolete( "Use Segments instead" )]
    public Task<ResendResponse<PaginatedResult<Audience>>> AudienceListAsync( PaginatedQuery query, CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Get, PaginatedUrl( "/audiences", query ) );

        return Execute<PaginatedResult<Audience>, PaginatedResult<Audience>>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<Guid>> BroadcastAddAsync( BroadcastData data, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( data );

        return Execute<ObjectId, Guid>( req, ( x ) => x.Id, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<Broadcast>> BroadcastRetrieveAsync( Guid broadcastId, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts/{broadcastId}";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<Broadcast, Broadcast>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse> BroadcastUpdateAsync( Guid broadcastId, BroadcastUpdateData data, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts/{broadcastId}";
        var req = new HttpRequestMessage( HttpMethod.Patch, path );
        req.Content = JsonContent.Create( data );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse> BroadcastSendAsync( Guid broadcastId, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts/{broadcastId}/send";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( new BroadcastScheduleRequest()
        {
        } );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse> BroadcastScheduleAsync( Guid broadcastId, DateTime scheduleFor, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts/{broadcastId}/send";
        var req = new HttpRequestMessage( HttpMethod.Post, path );
        req.Content = JsonContent.Create( new BroadcastScheduleRequest()
        {
            MomentSchedule = scheduleFor,
        } );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse> BroadcastCancelAsync( Guid broadcastId, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts/{broadcastId}/cancel";
        var req = new HttpRequestMessage( HttpMethod.Post, path );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<Guid>> BroadcastDuplicateAsync( Guid broadcastId, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts/{broadcastId}/duplicate";
        var req = new HttpRequestMessage( HttpMethod.Post, path );

        return Execute<ObjectId, Guid>( req, ( x ) => x.Id, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<List<Broadcast>>> BroadcastListAsync( CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts";
        var req = new HttpRequestMessage( HttpMethod.Get, path );

        return Execute<ListOf<Broadcast>, List<Broadcast>>( req, ( x ) => x.Data, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<PaginatedResult<Broadcast>>> BroadcastListAsync( PaginatedQuery query, CancellationToken cancellationToken = default )
    {
        var req = new HttpRequestMessage( HttpMethod.Get, PaginatedUrl( "/broadcasts", query ) );

        return Execute<PaginatedResult<Broadcast>, PaginatedResult<Broadcast>>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<PaginatedResult<BroadcastRecipient>>> BroadcastListRecipientsAsync( Guid broadcastId, BroadcastRecipientEventType type, BroadcastListRecipientsQuery? query = null, CancellationToken cancellationToken = default )
    {
        var baseUrl = $"/broadcasts/{broadcastId}/recipients";

        var qs = new Dictionary<string, string?>()
        {
            { "type", JsonStringEnumValue<BroadcastRecipientEventType>.Of( type ) },
        };

        if ( query != null )
        {
            if ( query.Limit.HasValue == true )
                qs.Add( "limit", query.Limit.Value.ToString() );

            if ( query.Before != null )
                qs.Add( "before", query.Before );

            if ( query.After != null )
                qs.Add( "after", query.After );

            if ( query.Email != null )
                qs.Add( "email", query.Email );

            if ( query.BounceType.HasValue == true )
            {
                if ( type != BroadcastRecipientEventType.Bounced )
                    throw new ArgumentException( "BounceType can only be set when type is Bounced.", nameof( query ) );

                qs.Add( "bounce_type", JsonStringEnumValue<BroadcastRecipientBounceType>.Of( query.BounceType.Value ) );
            }
        }

        var url = QueryHelpers.AddQueryString( baseUrl, qs );

        var req = new HttpRequestMessage( HttpMethod.Get, url );

        return Execute<PaginatedResult<BroadcastRecipient>, PaginatedResult<BroadcastRecipient>>( req, ( x ) => x, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse> BroadcastDeleteAsync( Guid broadcastId, CancellationToken cancellationToken = default )
    {
        var path = $"/broadcasts/{broadcastId}";
        var req = new HttpRequestMessage( HttpMethod.Delete, path );

        return Execute( req, cancellationToken );
    }


    /// <inheritdoc/>
    public Task<ResendResponse<PaginatedResult<BroadcastClickedLink>>> BroadcastClickedLinksAsync( Guid broadcastId, PaginatedQuery? query = null, CancellationToken cancellationToken = default )
    {
        var baseUrl = $"/broadcasts/{broadcastId}/clicked-links";
        var url = baseUrl;

        if ( query != null )
        {
            var qs = new Dictionary<string, string?>();

            if ( query.Limit.HasValue == true )
                qs.Add( "limit", query.Limit.Value.ToString() );

            if ( query.Before != null )
                qs.Add( "before", query.Before );

            if ( query.After != null )
                qs.Add( "after", query.After );

            url = QueryHelpers.AddQueryString( baseUrl, qs );
        }

        var req = new HttpRequestMessage( HttpMethod.Get, url );

        return Execute<PaginatedResult<BroadcastClickedLink>, PaginatedResult<BroadcastClickedLink>>( req, ( x ) => x, cancellationToken );
    }


    /// <summary />
    private async Task<ResendResponse> Execute( HttpRequestMessage req, CancellationToken cancellationToken )
    {
        /*
         * 
         */
        HttpResponseMessage resp;

        try
        {
            resp = await _http.SendAsync( req, HttpCompletionOption.ResponseContentRead, cancellationToken ).ConfigureAwait( false );
        }
        catch ( TaskCanceledException )
        {
            throw;
        }
        catch ( Exception ex )
        {
            ResendException oex = new ResendException( null, ErrorType.HttpSendFailed, ex.Message, ex );

            if ( _throw == true )
                throw oex;

            return new ResendResponse( oex, null );
        }


        /*
         * 
         */
        var rrl = FromHeaders( resp.Headers );


        /*
         * Following block is the same as Habdle<T1, T2>, but the response isn't <T2>.
         */
        if ( resp.IsSuccessStatusCode == false )
        {
            ErrorResponse? err;

            try
            {
                err = await resp.Content.ReadFromJsonAsync<ErrorResponse>( cancellationToken ).ConfigureAwait( false );
            }
            catch ( Exception iex )
            {
                ResendException oex = new ResendException( resp.StatusCode, ErrorType.Deserialization, "Failed deserializing error response", iex, rrl );

                if ( _throw == true )
                    throw oex;

                return new ResendResponse( oex, rrl );
            }

            ResendException ex;

            if ( err == null )
                ex = new ResendException( resp.StatusCode, ErrorType.MissingResponse, "Missing error response", rrl );
            else
                ex = new ResendException( (HttpStatusCode) err.StatusCode, err.ErrorType, err.Message, rrl );

            if ( _throw == true )
                throw ex;

            return new ResendResponse( ex, rrl );
        }


        /*
         * 
         */
        return new ResendResponse( rrl );
    }


    /// <summary />
    private async Task<ResendResponse<T2>> Execute<T1, T2>( HttpRequestMessage req,
        Func<T1, T2> map,
        CancellationToken cancellationToken )
    {
        /*
         * 
         */
        HttpResponseMessage resp;

        try
        {
            resp = await _http.SendAsync( req, HttpCompletionOption.ResponseContentRead, cancellationToken ).ConfigureAwait( false );
        }
        catch ( TaskCanceledException )
        {
            throw;
        }
        catch ( Exception ex )
        {
            ResendException oex = new ResendException( null, ErrorType.HttpSendFailed, ex.Message, ex );

            if ( _throw == true )
                throw oex;

            return new ResendResponse<T2>( oex, null );
        }


        /*
         * 
         */
        var rrl = FromHeaders( resp.Headers );


        /*
         * 
         */
        if ( resp.IsSuccessStatusCode == false )
        {
            ErrorResponse? err;

            try
            {
                err = await resp.Content.ReadFromJsonAsync<ErrorResponse>( cancellationToken ).ConfigureAwait( false );
            }
            catch ( TaskCanceledException )
            {
                throw;
            }
            catch ( Exception iex )
            {
                ResendException oex = new ResendException( resp.StatusCode, ErrorType.Deserialization, "Failed deserializing error response", iex, rrl );

                if ( _throw == true )
                    throw oex;

                return new ResendResponse<T2>( oex, rrl );
            }

            ResendException ex;

            if ( err == null )
                ex = new ResendException( resp.StatusCode, ErrorType.MissingResponse, "Missing error response", rrl );
            else
                ex = new ResendException( (HttpStatusCode) err.StatusCode, err.ErrorType, err.Message, rrl );

            if ( _throw == true )
                throw ex;

            return new ResendResponse<T2>( ex, rrl );
        }


        /*
         * 
         */
        T1? obj;

        try
        {
            obj = await resp.Content.ReadFromJsonAsync<T1>( cancellationToken ).ConfigureAwait( false );
        }
        catch ( TaskCanceledException )
        {
            throw;
        }
        catch ( Exception ex )
        {
            ResendException oex = new ResendException( HttpStatusCode.UnprocessableContent, ErrorType.Deserialization, "Failed deserializing response", ex, rrl );

            if ( _throw == true )
                throw oex;

            return new ResendResponse<T2>( oex, rrl );
        }


        /*
         * 
         */
        if ( obj == null )
        {
            var ex = new ResendException( resp.StatusCode, ErrorType.MissingResponse, "Missing response", rrl );

            if ( _throw )
                throw ex;

            return new ResendResponse<T2>( ex, rrl );
        }


        /*
         * Map T1 --> T2
         */
        T2 res;

        try
        {
            res = map( obj );
        }
        catch ( Exception ex )
        {
            var oex = new ResendException( resp.StatusCode, ErrorType.MissingResponse, "Failed to map response", ex, rrl );

            if ( _throw )
                throw oex;

            return new ResendResponse<T2>( oex, rrl );
        }


        /*
         * Ok
         */
        return new ResendResponse<T2>( res, rrl );
    }


    /// <summary />
    private ResendRateLimit FromHeaders( HttpResponseHeaders headers )
    {
        var rrl = new ResendRateLimit();
        rrl.Policy = Header2<string>( headers, "ratelimit-policy" );
        rrl.Limit = Header<int>( headers, "ratelimit-limit" );
        rrl.Remaining = Header<int>( headers, "ratelimit-remaining" );
        rrl.Reset = Header<int>( headers, "ratelimit-reset" );
        rrl.RetryAfter = Header<int>( headers, "retry-after" );

        return rrl;
    }


    /// <summary />
    private T? Header<T>( HttpResponseHeaders headers, string name )
        where T : struct
    {
        if ( headers.Contains( name ) == false )
            return default;

        var v = headers.GetValues( name ).First();

        return (T) Convert.ChangeType( v, typeof( T ) );
    }


    /// <summary />
    private T? Header2<T>( HttpResponseHeaders headers, string name )
        where T : class
    {
        if ( headers.Contains( name ) == false )
            return null;

        var v = headers.GetValues( name ).First();

        return (T) Convert.ChangeType( v, typeof( T ) );
    }


    private static string? ResolveApiToken( string? apiToken )
    {
        return string.IsNullOrWhiteSpace( apiToken )
            ? Environment.GetEnvironmentVariable( "RESEND_API_KEY" )
            : apiToken;
    }


    /// <summary>
    /// Creates an instance of Resend client with the given client
    /// options.
    /// </summary>
    /// <param name="options">Resend client options.</param>
    /// <param name="http">HTTP client instance.</param>
    /// <returns>Instance of Resend client.</returns>
    /// <remarks>
    /// Utility method for examples/one-off apps. For most use-cases it is
    /// preferable to use dependency injection to configure/inject `IResend`
    /// instances.
    /// </remarks>
    public static IResend Create( ResendClientOptions options, HttpClient? http = null )
    {
        var snap = new OptionsSnapshot<ResendClientOptions>( options );

        return new ResendClient( snap, http ?? new HttpClient() );
    }


    /// <summary>
    /// Creates an instance of Resend with the given API token.
    /// </summary>
    /// <param name="apiToken">API key. If missing or blank, uses RESEND_API_KEY.</param>
    /// <returns>Instance of Resend client.</returns>
    /// <remarks>
    /// Utility method for examples/one-off apps. For most use-cases it is
    /// preferable to use dependency injection to configure/inject `IResend`
    /// instances.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Thrown when neither the argument nor RESEND_API_KEY provides an API key.
    /// </exception>
    public static IResend Create( string? apiToken )
    {
        apiToken = ResolveApiToken( apiToken );

        if ( string.IsNullOrWhiteSpace( apiToken ) )
            throw new InvalidOperationException( MissingApiKeyMessage );

        var opt = new ResendClientOptions();
        opt.ApiToken = apiToken;

        return Create( opt );
    }


    /// <summary>
    /// Creates an instance of Resend using the RESEND_API_KEY environment variable.
    /// </summary>
    /// <returns>Instance of Resend client.</returns>
    /// <remarks>
    /// Utility method for examples/one-off apps. Requires the RESEND_API_KEY
    /// environment variable to be set. For most use-cases it is preferable to use
    /// dependency injection to configure/inject `IResend` instances.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Thrown when RESEND_API_KEY environment variable is not set.
    /// </exception>
    public static IResend Create()
    {
        return Create( apiToken: null );
    }
}