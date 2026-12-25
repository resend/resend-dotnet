namespace Resend;

/// <summary>
/// Resend client.
/// </summary>
public interface IResend
{
    #region Email (Sending)

    /// <summary>
    /// Send an email.
    /// </summary>
    /// <param name="email">
    /// Email.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Email identifier.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/send-email"/>
    Task<ResendResponse<Guid>> EmailSendAsync( EmailMessage email, CancellationToken cancellationToken = default );

    /// <summary>
    /// Send an email using idempotency key, such that retries do not yield duplicate
    /// submissions.
    /// </summary>
    /// <param name="idempotencyKey">
    /// Idempotency key.
    /// </param>
    /// <param name="email">
    /// Email.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Email identifier.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/send-email"/>
    Task<ResendResponse<Guid>> EmailSendAsync( string idempotencyKey, EmailMessage email, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves the email receipt for the given email.
    /// </summary>
    /// <param name="emailId">
    /// Email identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Email receipt.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/retrieve-email"/>
    Task<ResendResponse<EmailReceipt>> EmailRetrieveAsync( Guid emailId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists a page of email receipts.
    /// </summary>
    /// <param name="query">
    /// Pagination query.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// List of email receipts.
    /// </returns>
    Task<ResendResponse<PaginatedResult<EmailReceipt>>> EmailListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Send a batch of emails, if and only if all messages are valid.
    /// </summary>
    /// <param name="emails">
    /// List of emails.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// List of email identifiers.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/send-batch-emails"/>
    Task<ResendResponse<List<Guid>>> EmailBatchAsync( IEnumerable<EmailMessage> emails, CancellationToken cancellationToken = default );

    /// <summary>
    /// Send a batch of emails using idempotency key, such that retries do not yield
    /// duplicate submissions. Emails are only send if and only if all messages are
    /// valid.
    /// </summary>
    /// <param name="idempotencyKey">
    /// Idempotency key.
    /// </param>
    /// <param name="emails">
    /// List of emails.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// List of email identifiers.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/send-batch-emails"/>
    Task<ResendResponse<List<Guid>>> EmailBatchAsync( string idempotencyKey, IEnumerable<EmailMessage> emails, CancellationToken cancellationToken = default );

    /// <summary>
    /// Send a batch of emails.
    /// </summary>
    /// <param name="emails">
    /// List of emails.
    /// </param>
    /// <param name="validationMode">
    /// Validation mode.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// List of email identifiers.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/send-batch-emails"/>
    Task<ResendResponse<EmailBatchResponse>> EmailBatchAsync( IEnumerable<EmailMessage> emails, EmailBatchValidationMode validationMode, CancellationToken cancellationToken = default );

    /// <summary>
    /// Send a batch of emails.
    /// </summary>
    /// <param name="idempotencyKey">
    /// Idempotency key.
    /// </param>
    /// <param name="emails">
    /// List of emails.
    /// </param>
    /// <param name="validationMode">
    /// Validation mode.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// List of email identifiers.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/send-batch-emails"/>
    Task<ResendResponse<EmailBatchResponse>> EmailBatchAsync( string idempotencyKey, IEnumerable<EmailMessage> emails, EmailBatchValidationMode validationMode, CancellationToken cancellationToken = default );

    /// <summary>
    /// Reschedule an email.
    /// </summary>
    /// <param name="emailId">
    /// Email identifier.
    /// </param>
    /// <param name="rescheduleFor">
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <see href="https://www.resend.com/docs/api-reference/emails/update-email"/>
    Task<ResendResponse> EmailRescheduleAsync( Guid emailId, DateTimeOrHuman rescheduleFor, CancellationToken cancellationToken = default );

    /// <summary>
    /// Cancel a scheduled email.
    /// </summary>
    /// <param name="emailId">
    /// Email identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <see href="https://www.resend.com/docs/api-reference/emails/cancel-email"/>
    Task<ResendResponse> EmailCancelAsync( Guid emailId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Creates a shareable link for a sent or received email.
    /// </summary>
    /// <param name="emailId">
    /// Email identifier.
    /// </param>
    /// <param name="expiresIn">
    /// How long the shareable link remains valid, as a human-readable duration (for example
    /// <c>"10m"</c>, <c>"2 hours"</c>, <c>"1 day"</c> or <c>"1h 30m"</c>). Defaults to
    /// <c>"48h"</c> and is capped at 48 hours.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Shareable link result.
    /// </returns>
    /// <see href="https://www.resend.com/docs/api-reference/emails/share-email"/>
    Task<ResendResponse<EmailShareResult>> EmailShareAsync( Guid emailId, string? expiresIn = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves aggregate email metrics (delivery, engagement, bounce, etc.) for a reporting
    /// period, optionally broken down by one or more dimensions.
    /// </summary>
    /// <param name="query">
    /// Metrics query.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Email metrics.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/emails/get-metrics"/>
    Task<ResendResponse<EmailMetrics>> EmailMetricsAsync( EmailMetricsQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists email attachments from a sent email.
    /// </summary>
    /// <param name="emailId">Sent email identifier.</param>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of attachments.</returns>
    Task<ResendResponse<PaginatedResult<SentEmailAttachment>>> EmailAttachmentListAsync( Guid emailId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves an email attachment of a sent email.
    /// </summary>
    /// <param name="emailId">Sent email identifier.</param>
    /// <param name="attachmentId">Sent email attachment identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Email attachment.</returns>
    Task<ResendResponse<SentEmailAttachment>> EmailAttachmentRetrieveAsync( Guid emailId, Guid attachmentId, CancellationToken cancellationToken = default );

    #endregion

    #region Domains

    /// <summary>
    /// Retrieve a list of domains for the authenticated user.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/list-domains"/>
    /// <remarks>
    /// From March 9, 2027, without a limit this returns only the first 20 items.
    /// Use the overload that takes a <see cref="PaginatedQuery" /> and page with
    /// <see cref="PaginatedQuery.After" />.
    /// </remarks>
    Task<ResendResponse<List<Domain>>> DomainListAsync( CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a page of domains for the authenticated user.
    /// </summary>
    /// <param name="query">
    /// Pagination query. Set <see cref="PaginatedQuery.Limit" /> (1-100).
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Page of domains.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/list-domains"/>
    Task<ResendResponse<PaginatedResult<Domain>>> DomainListAsync( PaginatedQuery query, CancellationToken cancellationToken = default );

    /// <summary>
    /// Create a (sender) domain.
    /// </summary>
    /// <param name="domainName">
    /// Domain DNS name.
    /// </param>
    /// <param name="region">
    /// Delivery region.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/create-domain"/>
    Task<ResendResponse<Domain>> DomainAddAsync( string domainName, DeliveryRegion? region = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Create a (sender) domain.
    /// </summary>
    /// <param name="data">
    /// Domain name.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/create-domain"/>
    Task<ResendResponse<Domain>> DomainAddAsync( DomainAddData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a domain.
    /// </summary>
    /// <param name="domainId">
    /// Domain identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/get-domain"/>
    Task<ResendResponse<Domain>> DomainRetrieveAsync( Guid domainId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Update an existing domain.
    /// </summary>
    /// <param name="domainId">
    /// Domain identifier.
    /// </param>
    /// <param name="data">
    /// Updated domain information.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/update-domain"/>
    Task<ResendResponse> DomainUpdateAsync( Guid domainId, DomainUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Verify an existing domain.
    /// </summary>
    /// <param name="domainId">
    /// Domain identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/verify-domain"/>
    Task<ResendResponse> DomainVerifyAsync( Guid domainId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Verify specific records of an existing domain.
    /// </summary>
    /// <param name="domainId">
    /// Domain identifier.
    /// </param>
    /// <param name="scope">
    /// Records to check. Pass <see cref="DomainVerificationScope.Forge"/> to verify
    /// only the Forge record and leave the other records untouched. Requires Forge
    /// to be enabled on the domain.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/verify-domain"/>
    Task<ResendResponse> DomainVerifyAsync( Guid domainId, IEnumerable<DomainVerificationScope> scope, CancellationToken cancellationToken = default );

    /// <summary>
    /// Remove an existing domain.
    /// </summary>
    /// <param name="domainId">
    /// Domain identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/delete-domain"/>
    Task<ResendResponse> DomainDeleteAsync( Guid domainId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Claim a domain that is already verified by another team.
    /// </summary>
    /// <param name="domainName">
    /// Name of the domain to claim.
    /// </param>
    /// <param name="region">
    /// Delivery region.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain claim.
    /// </returns>
    /// <remarks>
    /// Use this when creating a domain fails because the domain is already verified by
    /// another team. Resend creates a placeholder domain on your team and returns a claim
    /// with a TXT record to add to your DNS.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/domains/claim-domain"/>
    Task<ResendResponse<DomainClaim>> DomainClaimAsync( string domainName, DeliveryRegion? region = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Claim a domain that is already verified by another team.
    /// </summary>
    /// <param name="data">
    /// Claim information.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain claim.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/claim-domain"/>
    Task<ResendResponse<DomainClaim>> DomainClaimAsync( DomainClaimData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve the latest claim for a domain.
    /// </summary>
    /// <param name="domainId">
    /// Placeholder domain identifier returned when the claim was created.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain claim.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/domains/get-domain-claim"/>
    Task<ResendResponse<DomainClaim>> DomainClaimRetrieveAsync( Guid domainId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Trigger DNS verification for a domain claim.
    /// </summary>
    /// <param name="domainId">
    /// Placeholder domain identifier returned when the claim was created.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain claim.
    /// </returns>
    /// <remarks>
    /// Starts an asynchronous verification process. Add the TXT record returned by
    /// <see cref="DomainClaimAsync(DomainClaimData, CancellationToken)"/> before calling this,
    /// then poll <see cref="DomainClaimRetrieveAsync(Guid, CancellationToken)"/> to follow the status.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/domains/verify-domain-claim"/>
    Task<ResendResponse<DomainClaim>> DomainClaimVerifyAsync( Guid domainId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Enable Forge on an existing domain.
    /// </summary>
    /// <param name="domainId">
    /// Domain identifier.
    /// </param>
    /// <param name="customReturnPath">
    /// Overrides the default value of `Return-Path`. When omitted, the API picks
    /// a free label. Set once, it cannot be changed afterwards.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain.
    /// </returns>
    /// <remarks>
    /// Idempotent on the API side: enabling an already-migrated domain returns
    /// its current state.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/domains/enable-forge"/>
    Task<ResendResponse<Domain>> DomainForgeEnableAsync( Guid domainId, string? customReturnPath = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves the Domain Connect links for a domain.
    /// </summary>
    /// <param name="domainId">
    /// Domain identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Domain Connect links.
    /// </returns>
    /// <remarks>
    /// Each link opens the domain's DNS provider, where the domain owner signs in
    /// and approves the records Resend needs. When Domain Connect cannot set up the
    /// domain at its DNS provider, <see cref="DomainConnectLinkResult.Supported"/>
    /// is <c>false</c> and there are no links.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/domains/get-domain-connect-link"/>
    Task<ResendResponse<DomainConnectLinkResult>> DomainConnectLinkRetrieveAsync( Guid domainId, CancellationToken cancellationToken = default );

    #endregion

    #region Api Keys

    /// <summary>
    /// Lists all defined API keys.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>List of API keys</returns>
    /// <see href="https://resend.com/docs/api-reference/api-keys/list-api-keys"/>
    /// <remarks>
    /// From March 9, 2027, without a limit this returns only the first 20 items.
    /// Use the overload that takes a <see cref="PaginatedQuery" /> and page with
    /// <see cref="PaginatedQuery.After" />.
    /// </remarks>
    Task<ResendResponse<List<ApiKey>>> ApiKeyListAsync( CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists a page of API keys.
    /// </summary>
    /// <param name="query">
    /// Pagination query. Set <see cref="PaginatedQuery.Limit" /> (1-100).
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>Page of API keys.</returns>
    /// <see href="https://resend.com/docs/api-reference/api-keys/list-api-keys"/>
    Task<ResendResponse<PaginatedResult<ApiKey>>> ApiKeyListAsync( PaginatedQuery query, CancellationToken cancellationToken = default );

    /// <summary>
    /// Add a new API key to authenticate communications with Resend.
    /// </summary>
    /// <param name="keyName">
    /// Name of the API key.
    /// </param>
    /// <param name="permission">
    /// Permissions that apply to the API key.
    /// </param>
    /// <param name="domainId">
    /// Restrict an API key to send emails only from a specific domain. Only used when
    /// the permission is FullAccess.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// API key data. The token is only available during creation!
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/api-keys/create-api-key"/>
    Task<ResendResponse<ApiKeyData>> ApiKeyCreateAsync( string keyName, Permission? permission = null, Guid? domainId = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Renames an existing API key.
    /// </summary>
    /// <param name="apiKeyId">
    /// API key identifier.
    /// </param>
    /// <param name="name">
    /// New display name for the API key.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// API key identifier.
    /// </returns>
    /// <remarks>
    /// Permission and domain restriction cannot be changed through this method; delete
    /// and re-create the key if those need to change.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/api-keys/update-api-key" />
    Task<ResendResponse<Guid>> ApiKeyUpdateAsync( Guid apiKeyId, string name, CancellationToken cancellationToken = default );

    /// <summary>
    /// Remove an existing API key.
    /// </summary>
    /// <param name="apiKeyId">
    /// API key identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/api-keys/delete-api-key" />
    Task<ResendResponse> ApiKeyDeleteAsync( Guid apiKeyId, CancellationToken cancellationToken = default );

    #endregion

    #region OAuth Grants

    /// <summary>
    /// Lists all OAuth grants.
    /// </summary>
    /// <param name="query">
    /// Pagination query.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>Paginated list of OAuth grants.</returns>
    /// <see href="https://resend.com/docs/api-reference/oauth/list-grants"/>
    Task<ResendResponse<PaginatedResult<OAuthGrant>>> OAuthGrantListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Revoke an existing OAuth grant. Revoking a grant invalidates every access
    /// and refresh token issued under it.
    /// </summary>
    /// <param name="oauthGrantId">
    /// OAuth grant identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Outcome of the revocation.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/oauth/revoke-grant"/>
    Task<ResendResponse<OAuthGrantRevoked>> OAuthGrantRevokeAsync( Guid oauthGrantId, CancellationToken cancellationToken = default );

    #endregion

    #region Audiences

    /// <summary>
    /// Create a list of contacts.
    /// </summary>
    /// <param name="name">
    /// The name of the audience you want to create.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/audiences/create-audience" />
    [Obsolete( "Use Segments instead" )]
    Task<ResendResponse<Guid>> AudienceAddAsync( string name, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a single audience.
    /// </summary>
    /// /// <param name="audienceId">
    /// The audience identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// List of Audience.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/audiences/get-audience" />
    [Obsolete( "Use Segments instead" )]
    Task<ResendResponse<Audience>> AudienceRetrieveAsync( Guid audienceId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Remove an existing audience.
    /// </summary>
    /// <param name="audienceId">
    /// The Audience ID.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/audiences/delete-audience" />
    [Obsolete( "Use Segments instead" )]
    Task<ResendResponse> AudienceDeleteAsync( Guid audienceId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a list of audiences.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// A list of Audience.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/audiences/list-audiences" />
    /// <remarks>
    /// From March 9, 2027, without a limit this returns only the first 20 items.
    /// Use the overload that takes a <see cref="PaginatedQuery" /> and page with
    /// <see cref="PaginatedQuery.After" />.
    /// </remarks>
    [Obsolete( "Use Segments instead" )]
    Task<ResendResponse<List<Audience>>> AudienceListAsync( CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a page of audiences.
    /// </summary>
    /// <param name="query">
    /// Pagination query. Set <see cref="PaginatedQuery.Limit" /> (1-100).
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Page of audiences.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/audiences/list-audiences" />
    [Obsolete( "Use Segments instead" )]
    Task<ResendResponse<PaginatedResult<Audience>>> AudienceListAsync( PaginatedQuery query, CancellationToken cancellationToken = default );

    /// <summary>
    /// Iterates over every audience, requesting pages of <paramref name="limit" />
    /// items until there are no more.
    /// </summary>
    /// <param name="limit">
    /// Page size (1-100), defaults to 100.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancellation token.
    /// </param>
    /// <returns>
    /// Every audience.
    /// </returns>
    /// <exception cref="ResendException">
    /// Thrown if any page request fails, regardless of <see cref="ResendClientOptions.ThrowExceptions" />.
    /// </exception>
    /// <see href="https://resend.com/docs/api-reference/pagination"/>
    [Obsolete( "Use Segments instead" )]

    #endregion

    #region Contacts

    /// <summary>
    /// Create a contact.
    /// </summary>
    /// <param name="data">
    /// Contact data.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// Contact Id. 
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/create-contact" />
    Task<ResendResponse<Guid>> ContactAddAsync( ContactData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a contact.
    /// </summary>
    /// <param name="contactId">
    /// Contact identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// A Contact.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/get-contact" />
    Task<ResendResponse<Contact>> ContactRetrieveAsync( Guid contactId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a single contact from an audience using email address.
    /// </summary>
    /// <param name="email">
    /// Contact email.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// A Contact.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/get-contact" />
    Task<ResendResponse<Contact>> ContactRetrieveByEmailAsync( string email, CancellationToken cancellationToken = default );

    /// <summary>
    /// Update an existing contact.
    /// </summary>
    /// <param name="contactId">
    /// Contact identifier.
    /// </param>
    /// <param name="data">
    /// Contact data.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/update-contact" />
    Task<ResendResponse> ContactUpdateAsync( Guid contactId, ContactData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Update an existing contact.
    /// </summary>
    /// <param name="email">
    /// Email.
    /// </param>
    /// <param name="data">
    /// Contact data.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/update-contact" />
    Task<ResendResponse> ContactUpdateByEmailAsync( string email, ContactData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Remove a contact.
    /// </summary>
    /// <param name="contactId">
    /// Contact identifier.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// Task.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/delete-contact" />
    Task<ResendResponse> ContactDeleteAsync( Guid contactId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Remove a contact by their email address.
    /// </summary>
    /// <param name="email">
    /// Email address of the contact.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// Task
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/delete-contact" />
    Task<ResendResponse> ContactDeleteByEmailAsync( string email, CancellationToken cancellationToken = default );

    /// <summary>
    /// List contacts.
    /// </summary>
    /// <param name="query">
    /// Paginated query.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancelation token.
    /// </param>
    /// <returns>
    /// List of contacts.
    /// </returns>
    /// <see href="https://resend.com/docs/api-reference/contacts/list-contacts" />
    Task<ResendResponse<PaginatedResult<Contact>>> ContactListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists segments for a contact.
    /// </summary>
    /// <param name="contactId">Contact identifier.</param>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of segments.</returns>
    Task<ResendResponse<PaginatedResult<Segment>>> ContactListSegmentsAsync( Guid contactId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Adds a contact to a segment.
    /// </summary>
    /// <param name="contactId">Contact identifier.</param>
    /// <param name="segmentId">Segment identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> ContactAddToSegmentAsync( Guid contactId, Guid segmentId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Removes a contact from a segment.
    /// </summary>
    /// <param name="contactId">Contact identifier.</param>
    /// <param name="segmentId">Segment identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> ContactRemoveFromSegmentAsync( Guid contactId, Guid segmentId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a list of topics subscriptions for a contact.
    /// </summary>
    /// <param name="contactId">Contact identifier.</param>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of topic subscriptions.</returns>
    Task<ResendResponse<PaginatedResult<TopicSubscription>>> ContactListTopicsAsync( Guid contactId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Update topic subscriptions for a contact.
    /// </summary>
    /// <param name="contactId">Contact identifier.</param>
    /// <param name="topics">List of topic subscriptions.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result.</returns>
    Task<ResendResponse> ContactUpdateTopicsAsync( Guid contactId, List<TopicSubscription> topics, CancellationToken cancellationToken = default );

    #endregion

    #region Contact Properties

    /// <summary>
    /// List custom contact properties.
    /// </summary>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    Task<ResendResponse<PaginatedResult<ContactProperty>>> ContactPropListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Creates a custom contact property.
    /// </summary>
    /// <param name="prop">Property data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    Task<ResendResponse<Guid>> ContactPropCreateAsync( ContactPropertyData prop, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a custom contact property.
    /// </summary>
    /// <param name="propId">Property identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    Task<ResendResponse<ContactProperty>> ContactPropRetrieveAsync( Guid propId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates a custom contact property.
    /// </summary>
    /// <param name="propId">Property identifier.</param>
    /// <param name="prop">Property data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    Task<ResendResponse> ContactPropUpdateAsync( Guid propId, ContactPropertyUpdateData prop, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes a custom contact property.
    /// </summary>
    /// <param name="propId">Property identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns></returns>
    Task<ResendResponse> ContactPropDeleteAsync( Guid propId, CancellationToken cancellationToken = default );

    #endregion

    #region Broadcasts

    /// <summary>
    /// Create a broadcast.
    /// </summary>
    /// <param name="data">Broadcast data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Broadcast identifier.</returns>
    Task<ResendResponse<Guid>> BroadcastAddAsync( BroadcastData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a broadcast.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Broadcast data.</returns>
    Task<ResendResponse<Broadcast>> BroadcastRetrieveAsync( Guid broadcastId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates a draft broadcast.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="data">Broadcast data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> BroadcastUpdateAsync( Guid broadcastId, BroadcastUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Sends a broadcast immediately.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> BroadcastSendAsync( Guid broadcastId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Schedules a broadcast for a future moment.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="scheduleFor">Moment for which broadcast is being scheduled for.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> BroadcastScheduleAsync( Guid broadcastId, DateTime scheduleFor, CancellationToken cancellationToken = default );

    /// <summary>
    /// Cancels a queued or scheduled broadcast.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> BroadcastCancelAsync( Guid broadcastId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Duplicates a broadcast.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Identifier of newly created duplicate.</returns>
    /// <see href="https://resend.com/docs/api-reference/broadcasts/duplicate-broadcast"/>
    Task<ResendResponse<Guid>> BroadcastDuplicateAsync( Guid broadcastId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists all broadcasts.
    /// </summary>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of broadcasts</returns>
    /// <remarks>
    /// From March 9, 2027, without a limit this returns only the first 20 items.
    /// Use the overload that takes a <see cref="PaginatedQuery" /> and page with
    /// <see cref="PaginatedQuery.After" />.
    /// </remarks>
    Task<ResendResponse<List<Broadcast>>> BroadcastListAsync( CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists a page of broadcasts.
    /// </summary>
    /// <param name="query">Pagination query. Set <see cref="PaginatedQuery.Limit" /> (1-100).</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Page of broadcasts.</returns>
    /// <see href="https://resend.com/docs/api-reference/broadcasts/list-broadcasts"/>
    Task<ResendResponse<PaginatedResult<Broadcast>>> BroadcastListAsync( PaginatedQuery query, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists a broadcast's recipients for a given event type.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="type">Recipient event type to filter by.</param>
    /// <param name="query">Filters and pagination.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Page of recipients.</returns>
    /// <see href="https://resend.com/docs/api-reference/broadcasts/list-broadcast-recipients"/>
    Task<ResendResponse<PaginatedResult<BroadcastRecipient>>> BroadcastListRecipientsAsync( Guid broadcastId, BroadcastRecipientEventType type, BroadcastListRecipientsQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Removes a broadcast.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> BroadcastDeleteAsync( Guid broadcastId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists the links clicked in a broadcast.
    /// </summary>
    /// <param name="broadcastId">Broadcast identifier.</param>
    /// <param name="query">Pagination query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Page of clicked links.</returns>
    Task<ResendResponse<PaginatedResult<BroadcastClickedLink>>> BroadcastClickedLinksAsync( Guid broadcastId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    #endregion

    #region Receiving

    /// <summary>
    /// Lists received emails.
    /// </summary>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of received emails.</returns>
    Task<ResendResponse<PaginatedResult<ReceivedEmail>>> ReceivedEmailListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists received emails, filtered by recipient and received date.
    /// </summary>
    /// <param name="query">Filters and pagination.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of received emails.</returns>
    Task<ResendResponse<PaginatedResult<ReceivedEmail>>> ReceivedEmailListAsync( ReceivedEmailListQuery? query, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a received email.
    /// </summary>
    /// <param name="emailId"></param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Received email.</returns>
    Task<ResendResponse<ReceivedEmail>> ReceivedEmailRetrieveAsync( Guid emailId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists attachments associated with a received email.
    /// </summary>
    /// <param name="emailId">Email identifier.</param>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of attachments.</returns>
    Task<ResendResponse<PaginatedResult<ReceivedEmailAttachment>>> ReceivedEmailAttachmentListAsync( Guid emailId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves an attachment from a received email.
    /// </summary>
    /// <param name="emailId">Email identifier.</param>
    /// <param name="attachmentId">Attachment identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Attachment.</returns>
    Task<ResendResponse<ReceivedEmailAttachment>> ReceivedEmailAttachmentRetrieveAsync( Guid emailId, Guid attachmentId, CancellationToken cancellationToken = default );

    #endregion

    #region Segments

    /// <summary>
    /// Lists segments.
    /// </summary>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of segments.</returns>
    /// <remarks>
    /// From March 9, 2027, without a <see cref="PaginatedQuery.Limit" /> this returns
    /// only the first 20 items.
    /// Set <see cref="PaginatedQuery.Limit" /> and page with <see cref="PaginatedQuery.After" />.
    /// </remarks>
    Task<ResendResponse<PaginatedResult<Segment>>> SegmentListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Create a segment.
    /// </summary>
    /// <param name="segment">Segment data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Segment identifier.</returns>
    Task<ResendResponse<Guid>> SegmentCreateAsync( SegmentData segment, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a segment.
    /// </summary>
    /// <param name="segmentId">Segment identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Segment.</returns>
    Task<ResendResponse<Segment>> SegmentRetrieveAsync( Guid segmentId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates a segment.
    /// </summary>
    /// <param name="segmentId">Segment identifier.</param>
    /// <param name="segment">Segment data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Updated segment.</returns>
    Task<ResendResponse<SegmentUpdateResult>> SegmentUpdateAsync( Guid segmentId, SegmentData segment, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes a segment.
    /// </summary>
    /// <param name="segmentId">Segment identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> SegmentDeleteAsync( Guid segmentId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists contacts in a segment.
    /// </summary>
    /// <param name="segmentId">Segment identifier.</param>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of contacts.</returns>
    /// <see href="https://resend.com/docs/api-reference/segments/list-segment-contacts" />
    /// <remarks>
    /// From March 9, 2027, without a <see cref="PaginatedQuery.Limit" /> this returns
    /// only the first 20 items.
    /// Set <see cref="PaginatedQuery.Limit" /> and page with <see cref="PaginatedQuery.After" />.
    /// </remarks>
    Task<ResendResponse<PaginatedResult<Contact>>> SegmentListContactsAsync( Guid segmentId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    #endregion

    #region Templates

    /// <summary>
    /// Lists templates.
    /// </summary>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of templates.</returns>
    Task<ResendResponse<PaginatedResult<TemplateSummary>>> TemplateListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Create a template.
    /// </summary>
    /// <param name="template">Template data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Topic identifier.</returns>
    Task<ResendResponse<Guid>> TemplateCreateAsync( TemplateData template, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a template.
    /// </summary>
    /// <param name="templateId">Template identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Template.</returns>
    Task<ResendResponse<Template>> TemplateRetrieveAsync( Guid templateId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a template, by alias.
    /// </summary>
    /// <param name="templateAlias">Template alias.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Template.</returns>
    Task<ResendResponse<Template>> TemplateRetrieveAsync( string templateAlias, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates a template.
    /// </summary>
    /// <param name="templateId">Template identifier.</param>
    /// <param name="template">Template data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TemplateUpdateAsync( Guid templateId, TemplateData template, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates a template, by alias.
    /// </summary>
    /// <param name="templateAlias">Template alias.</param>
    /// <param name="template">Template data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TemplateUpdateAsync( string templateAlias, TemplateData template, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes a template.
    /// </summary>
    /// <param name="templateId">Template identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TemplateDeleteAsync( Guid templateId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes a template, by alias.
    /// </summary>
    /// <param name="templateAlias">Template alias.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TemplateDeleteAsync( string templateAlias, CancellationToken cancellationToken = default );

    /// <summary>
    /// Publishes a template.
    /// </summary>
    /// <param name="templateId">Template identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TemplatePublishAsync( Guid templateId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Publishes a template, by alias.
    /// </summary>
    /// <param name="templateAlias">Template alias.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TemplatePublishAsync( string templateAlias, CancellationToken cancellationToken = default );

    /// <summary>
    /// Duplicates a template.
    /// </summary>
    /// <param name="templateId">Template identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Identifier of newly created duplicate.</returns>
    Task<ResendResponse<Guid>> TemplateDuplicateAsync( Guid templateId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Duplicates a template, by alias.
    /// </summary>
    /// <param name="templateAlias">Template alias.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Identifier of newly created duplicate.</returns>
    Task<ResendResponse<Guid>> TemplateDuplicateAsync( string templateAlias, CancellationToken cancellationToken = default );

    #endregion

    #region Topics

    /// <summary>
    /// Lists topics.
    /// </summary>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of topics.</returns>
    Task<ResendResponse<PaginatedResult<Topic>>> TopicListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Create a topic.
    /// </summary>
    /// <param name="topic">Topic data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Topic identifier.</returns>
    Task<ResendResponse<Guid>> TopicCreateAsync( TopicData topic, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieve a topic.
    /// </summary>
    /// <param name="topicId">Topic identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Topic.</returns>
    Task<ResendResponse<Topic>> TopicRetrieveAsync( Guid topicId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates a topic.
    /// </summary>
    /// <param name="topicId">Topic identifier.</param>
    /// <param name="topic">Topic data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TopicUpdateAsync( Guid topicId, TopicData topic, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes a topic.
    /// </summary>
    /// <param name="topicId">Topic identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> TopicDeleteAsync( Guid topicId, CancellationToken cancellationToken = default );

    #endregion

    #region Webhooks

    /// <summary>
    /// Lists webhooks.
    /// </summary>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>List of webhooks.</returns>
    Task<ResendResponse<PaginatedResult<Webhook>>> WebhookListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Creates a webhook.
    /// </summary>
    /// <param name="webhook">Webhook data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse<WebhookNew>> WebhookCreateAsync( WebhookData webhook, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a webhook.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse<Webhook>> WebhookRetrieveAsync( Guid webhookId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates a webhook.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="webhook">Webhook data.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> WebhookUpdateAsync( Guid webhookId, WebhookData webhook, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes a webhook.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> WebhookDeleteAsync( Guid webhookId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Rotates the signing secret of a webhook.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="cancellationToken">Cancelation token.</param>
    /// <returns>Webhook identifier and new signing secret.</returns>
    Task<ResendResponse<WebhookNew>> WebhookRotateSigningSecretAsync( Guid webhookId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists webhook events.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of webhook events.</returns>
    Task<ResendResponse<WebhookEventListResult>> WebhookEventListAsync( Guid webhookId, PaginatedAfterQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a webhook event.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="eventId">Webhook event identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Webhook event.</returns>
    Task<ResendResponse<WebhookEventDetails>> WebhookEventRetrieveAsync( Guid webhookId, string eventId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Replays a webhook event.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="eventId">Webhook event identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Response.</returns>
    Task<ResendResponse> WebhookEventReplayAsync( Guid webhookId, string eventId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists delivery attempts for a webhook event.
    /// </summary>
    /// <param name="webhookId">Webhook identifier.</param>
    /// <param name="eventId">Webhook event identifier.</param>
    /// <param name="query">Paginated query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of webhook event delivery attempts.</returns>
    Task<ResendResponse<WebhookEventAttemptListResult>> WebhookEventAttemptListAsync( Guid webhookId, string eventId, PaginatedAfterQuery? query = null, CancellationToken cancellationToken = default );

    #endregion

    #region Logs

    /// <summary>
    /// Lists API request logs.
    /// </summary>
    /// <param name="query">Pagination query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of logs.</returns>
    /// <see href="https://resend.com/docs/api-reference/logs/list-logs"/>
    Task<ResendResponse<PaginatedResult<Log>>> LogListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a single API request log, including request and response bodies when available.
    /// </summary>
    /// <param name="logId">Log identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Log entry.</returns>
    /// <see href="https://resend.com/docs/api-reference/logs/retrieve-log"/>
    Task<ResendResponse<Log>> LogRetrieveAsync( Guid logId, CancellationToken cancellationToken = default );

    #endregion

    #region Usage

    /// <summary>
    /// Retrieves account-level usage and quota data.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Usage snapshot.</returns>
    /// <see href="https://resend.com/docs/api-reference/usage/retrieve-usage"/>
    Task<ResendResponse<Usage>> UsageAsync( CancellationToken cancellationToken = default );

    #endregion

    #region Security checks

    /// <summary>
    /// Lists every security check, with the result of its latest run.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of security checks.</returns>
    /// <remarks>Requires a full access API key.</remarks>
    /// <see href="https://resend.com/docs/api-reference/security-checks/list-security-checks"/>
    Task<ResendResponse<List<SecurityCheck>>> SecurityCheckListAsync( CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves one security check, with the result of its latest run.
    /// </summary>
    /// <param name="securityCheckId">Security check identifier. See <see cref="SecurityCheckId"/>.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Security check.</returns>
    /// <remarks>Requires a full access API key.</remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="securityCheckId"/> is null, empty or whitespace.
    /// </exception>
    /// <see href="https://resend.com/docs/api-reference/security-checks/retrieve-security-check"/>
    Task<ResendResponse<SecurityCheck>> SecurityCheckRetrieveAsync( string securityCheckId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves the API keys, apps, or client versions that a security check flags.
    /// </summary>
    /// <param name="securityCheckId">Security check identifier. See <see cref="SecurityCheckId"/>.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Up to 250 findings. <see cref="SecurityCheck.FindingCount"/> on the check is the full number.
    /// </returns>
    /// <remarks>
    /// Requires a full access API key. The list is always empty for <c>team.*</c> checks.
    /// Throws a 403 <see cref="ResendException"/> for <c>members.*</c> checks: view those
    /// findings in the dashboard, at <see cref="SecurityCheck.DashboardUrl"/>.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="securityCheckId"/> is null, empty or whitespace.
    /// </exception>
    /// <see href="https://resend.com/docs/api-reference/security-checks/list-security-check-findings"/>
    Task<ResendResponse<List<SecurityCheckFinding>>> SecurityCheckFindingListAsync( string securityCheckId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Requests a new run of every security check.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Recheck acknowledgement.</returns>
    /// <remarks>
    /// Requires a full access API key. If a recheck was requested or finished in the
    /// last 15 seconds, no new run starts. Throws a 429 <see cref="ResendException"/> after
    /// 10 rechecks in an hour or 50 in a day.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/security-checks/run-security-checks"/>
    Task<ResendResponse<SecurityCheckRecheckResult>> SecurityCheckRecheckAsync( CancellationToken cancellationToken = default );

    #endregion

    #region Suppressions

    /// <summary>
    /// Adds an email address to the suppression list.
    /// </summary>
    /// <param name="email">Email address to suppress.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New suppression identifier.</returns>
    /// <see href="https://resend.com/docs/api-reference/suppressions/add-suppression"/>
    Task<ResendResponse<Guid>> SuppressionAddAsync( string email, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists suppressions.
    /// </summary>
    /// <param name="query">Pagination query, optionally filtered by origin.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of suppressions.</returns>
    /// <remarks>
    /// List entries do not carry the <c>object</c> discriminator; use
    /// <see cref="SuppressionRetrieveAsync"/> for the full <see cref="Suppression"/>.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/suppressions/list-suppressions"/>
    Task<ResendResponse<PaginatedResult<SuppressionSummary>>> SuppressionListAsync( SuppressionListQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a single suppression.
    /// </summary>
    /// <param name="suppressionIdOrEmail">Suppression identifier or the suppressed email address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Suppression.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="suppressionIdOrEmail"/> is null, empty or whitespace.
    /// </exception>
    /// <see href="https://resend.com/docs/api-reference/suppressions/get-suppression"/>
    Task<ResendResponse<Suppression>> SuppressionRetrieveAsync( string suppressionIdOrEmail, CancellationToken cancellationToken = default );

    /// <summary>
    /// Removes a single suppression, allowing Resend to deliver to the address again.
    /// </summary>
    /// <param name="suppressionIdOrEmail">Suppression identifier or the suppressed email address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Outcome of the removal.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="suppressionIdOrEmail"/> is null, empty or whitespace.
    /// </exception>
    /// <see href="https://resend.com/docs/api-reference/suppressions/remove-suppression"/>
    Task<ResendResponse<SuppressionRemoveResult>> SuppressionRemoveAsync( string suppressionIdOrEmail, CancellationToken cancellationToken = default );

    /// <summary>
    /// Adds up to 100 email addresses to the suppression list at once.
    /// </summary>
    /// <param name="emails">Email addresses to suppress.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New suppression identifiers.</returns>
    /// <remarks>
    /// Fewer identifiers may be returned than addresses sent: the API lowercases, trims and
    /// dedupes the addresses, so case variants of one address collapse into a single entry.
    /// Do not pair the result with the input by index. Re-adding an already-suppressed
    /// address is not an error -- it returns the existing identifier.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/suppressions/add-suppressions"/>
    Task<ResendResponse<List<Guid>>> SuppressionBatchAddAsync( IEnumerable<string> emails, CancellationToken cancellationToken = default );

    /// <summary>
    /// Removes up to 100 suppressions at once, by email address.
    /// </summary>
    /// <param name="emails">Suppressed email addresses to remove.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Outcome of each removal.</returns>
    /// <remarks>
    /// The API accepts either email addresses or identifiers in a single call, never both;
    /// use <see cref="SuppressionBatchRemoveAsync(IEnumerable{Guid}, CancellationToken)"/> to
    /// remove by identifier.
    /// <para>
    /// Only addresses that were actually suppressed appear in the result, and the addresses
    /// are lowercased, trimmed and deduped first -- so the result may be shorter than the
    /// input and must not be paired with it by index. Unlike
    /// <see cref="SuppressionRemoveAsync"/>, an address that was not suppressed is silently
    /// absent rather than a not-found error.
    /// </para>
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/suppressions/remove-suppressions"/>
    Task<ResendResponse<List<SuppressionRemoveResult>>> SuppressionBatchRemoveAsync( IEnumerable<string> emails, CancellationToken cancellationToken = default );

    /// <summary>
    /// Removes up to 100 suppressions at once, by identifier.
    /// </summary>
    /// <param name="suppressionIds">Suppression identifiers to remove.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Outcome of each removal.</returns>
    /// <remarks>
    /// The API accepts either email addresses or identifiers in a single call, never both;
    /// use <see cref="SuppressionBatchRemoveAsync(IEnumerable{string}, CancellationToken)"/> to
    /// remove by email address.
    /// <para>
    /// Only identifiers that were actually suppressed appear in the result, so it may be
    /// shorter than the input and must not be paired with it by index. Unlike
    /// <see cref="SuppressionRemoveAsync"/>, an identifier that was not suppressed is
    /// silently absent rather than a not-found error.
    /// </para>
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/suppressions/remove-suppressions"/>
    Task<ResendResponse<List<SuppressionRemoveResult>>> SuppressionBatchRemoveAsync( IEnumerable<Guid> suppressionIds, CancellationToken cancellationToken = default );

    #endregion

    #region Automations and events

    /// <summary>
    /// Creates an automation.
    /// </summary>
    /// <param name="data">Automation definition.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New automation identifier.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/create-automation"/>
    Task<ResendResponse<Guid>> AutomationCreateAsync( AutomationCreateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates an automation.
    /// </summary>
    /// <param name="automationId">Automation identifier.</param>
    /// <param name="data">Fields to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Automation identifier.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/update-automation"/>
    Task<ResendResponse<Guid>> AutomationUpdateAsync( Guid automationId, AutomationUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves an automation by identifier.
    /// </summary>
    /// <param name="automationId">Automation identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Automation.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/retrieve-automation"/>
    Task<ResendResponse<Automation>> AutomationRetrieveAsync( Guid automationId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists automations.
    /// </summary>
    /// <param name="query">Filters and pagination.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of automations.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/list-automations"/>
    Task<ResendResponse<PaginatedResult<AutomationSummary>>> AutomationListAsync( AutomationListQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Duplicates an automation.
    /// </summary>
    /// <param name="automationId">Automation identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New automation identifier.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/duplicate-automation"/>
    Task<ResendResponse<Guid>> AutomationDuplicateAsync( Guid automationId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Stops a running automation (sets status to <c>disabled</c>).
    /// </summary>
    /// <param name="automationId">Automation identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result including updated status.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/stop-automation"/>
    Task<ResendResponse<AutomationStopResult>> AutomationStopAsync( Guid automationId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes an automation.
    /// </summary>
    /// <param name="automationId">Automation identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Deletion confirmation.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/delete-automation"/>
    Task<ResendResponse<AutomationDeleteResult>> AutomationDeleteAsync( Guid automationId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists runs for an automation.
    /// </summary>
    /// <param name="automationId">Automation identifier.</param>
    /// <param name="query">Filters and pagination.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of runs.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/list-automation-runs"/>
    Task<ResendResponse<PaginatedResult<AutomationRunSummary>>> AutomationRunListAsync( Guid automationId, AutomationRunListQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a single automation run.
    /// </summary>
    /// <param name="automationId">Automation identifier.</param>
    /// <param name="runId">Run identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Run detail.</returns>
    /// <see href="https://resend.com/docs/api-reference/automations/retrieve-automation-run"/>
    Task<ResendResponse<AutomationRun>> AutomationRunRetrieveAsync( Guid automationId, Guid runId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Creates an event definition (name and optional payload schema).
    /// </summary>
    /// <param name="data">Event name and optional schema.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New event identifier (HTTP 201).</returns>
    /// <see href="https://resend.com/docs/api-reference/events/create-event"/>
    Task<ResendResponse<Guid>> EventCreateAsync( EventCreateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves an event by identifier.
    /// </summary>
    /// <param name="eventId">Event identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Event definition.</returns>
    /// <see href="https://resend.com/docs/api-reference/events/retrieve-event"/>
    Task<ResendResponse<EventResource>> EventRetrieveAsync( Guid eventId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves an event by identifier or name.
    /// </summary>
    /// <param name="eventIdOrName">Event id (UUID) or name (for example <c>user.created</c>).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Event definition.</returns>
    /// <see href="https://resend.com/docs/api-reference/events/retrieve-event"/>
    Task<ResendResponse<EventResource>> EventRetrieveAsync( string eventIdOrName, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists event definitions.
    /// </summary>
    /// <param name="query">Pagination query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of events.</returns>
    /// <see href="https://resend.com/docs/api-reference/events/list-events"/>
    Task<ResendResponse<PaginatedResult<EventResource>>> EventListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates an event definition (for example its payload schema).
    /// </summary>
    /// <param name="eventId">Event identifier.</param>
    /// <param name="data">Fields to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>ID of the updated event.</returns>
    /// <see href="https://resend.com/docs/api-reference/events/update-event"/>
    Task<ResendResponse<Guid>> EventUpdateAsync( Guid eventId, EventUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates an event definition by identifier or name.
    /// </summary>
    /// <param name="eventIdOrName">Event id (UUID) or name.</param>
    /// <param name="data">Fields to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>ID of the updated event.</returns>
    /// <see href="https://resend.com/docs/api-reference/events/update-event"/>
    Task<ResendResponse<Guid>> EventUpdateAsync( string eventIdOrName, EventUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes an event definition.
    /// </summary>
    /// <param name="eventId">Event identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Delete result including the event id and confirmation flag.</returns>
    /// <see href="https://resend.com/docs/api-reference/events/delete-event"/>
    Task<ResendResponse<EventDeleteResult>> EventDeleteAsync( Guid eventId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes an event definition by identifier or name.
    /// </summary>
    /// <param name="eventIdOrName">Event id (UUID) or name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Delete result including the event id and confirmation flag.</returns>
    /// <see href="https://resend.com/docs/api-reference/events/delete-event"/>
    Task<ResendResponse<EventDeleteResult>> EventDeleteAsync( string eventIdOrName, CancellationToken cancellationToken = default );

    /// <summary>
    /// Sends a named event (for example to trigger automations).
    /// </summary>
    /// <param name="data">Event name, contact or email, and optional payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Accepted event metadata (HTTP 202).</returns>
    /// <see href="https://resend.com/docs/api-reference/events/send-event"/>
    Task<ResendResponse<EventSendResult>> EventSendAsync( EventSendData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Sends a named event using idempotency key, such that retries do not start
    /// duplicate automation runs.
    /// </summary>
    /// <param name="idempotencyKey">Idempotency key. Between 1 and 256 characters.</param>
    /// <param name="data">Event name, contact or email, and optional payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Accepted event metadata (HTTP 202).</returns>
    /// <see href="https://resend.com/docs/api-reference/events/send-event"/>
    Task<ResendResponse<EventSendResult>> EventSendAsync( string idempotencyKey, EventSendData data, CancellationToken cancellationToken = default );

    #endregion

    #region Inboxes

    /// <summary>
    /// Creates an inbox that sends and receives email at an address on one of your domains.
    /// </summary>
    /// <param name="data">Inbox address and settings.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New inbox identifier.</returns>
    /// <remarks>
    /// The domain must belong to the team. Without <see cref="InboxCreateData.Forwarding"/>,
    /// the domain must have receiving enabled, with DKIM and SPF verified and the inbound MX
    /// record verified or pending. With forwarding, the domain only needs DKIM and SPF
    /// verified for sending, and Resend generates a receiving address on the team inbound
    /// domain. A domain that does not meet these rules returns a 422 validation_error. An
    /// address or receiving address that is already in use returns a 409. A team that has
    /// reached the inbox limit of its plan returns a 403 validation_error. A blocked account
    /// returns a 451.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/create-inbox"/>
    Task<ResendResponse<Guid>> InboxCreateAsync( InboxCreateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists the inboxes of the team, newest first.
    /// </summary>
    /// <param name="query">Pagination query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of inboxes.</returns>
    /// <remarks>
    /// The list items carry fewer fields than a single inbox. Use
    /// <see cref="InboxRetrieveAsync(InboxIdOrEmail, CancellationToken)"/> to get all its fields. The
    /// cursors take an inbox identifier. A value that is not a UUID returns a 422, and an
    /// unknown identifier returns a 404.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/list-inboxes"/>
    Task<ResendResponse<PaginatedResult<InboxSummary>>> InboxListAsync( PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a single inbox.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Inbox.</returns>
    /// <see href="https://resend.com/docs/api-reference/inboxes/get-inbox"/>
    Task<ResendResponse<Inbox>> InboxRetrieveAsync( InboxIdOrEmail inboxId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates the internal name of an inbox, or the name recipients see when mail is sent
    /// from it.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="data">Fields to update. At least one of name or from name is required.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Inbox identifier.</returns>
    /// <see href="https://resend.com/docs/api-reference/inboxes/update-inbox"/>
    Task<ResendResponse<Guid>> InboxUpdateAsync( InboxIdOrEmail inboxId, InboxUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Removes an inbox.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Deletion confirmation.</returns>
    /// <remarks>
    /// An inbox that does not exist or was already removed returns a 404 not_found.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/delete-inbox"/>
    Task<ResendResponse<InboxDeleteResult>> InboxDeleteAsync( InboxIdOrEmail inboxId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves the agent settings of an inbox.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Agent settings.</returns>
    /// <remarks>
    /// An inbox without a configured agent returns empty settings.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/get-agent"/>
    Task<ResendResponse<InboxAgent>> InboxAgentRetrieveAsync( InboxIdOrEmail inboxId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates the agent settings of an inbox.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="data">Fields to update. Omitted fields keep their current value.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Inbox agent identifier.</returns>
    /// <remarks>
    /// The agent is created when the inbox has none.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/update-agent"/>
    Task<ResendResponse<Guid>> InboxAgentUpdateAsync( InboxIdOrEmail inboxId, InboxAgentUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists every label on an inbox, oldest first.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of labels.</returns>
    /// <remarks>
    /// The list is not paginated.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/list-labels"/>
    Task<ResendResponse<List<InboxLabel>>> InboxLabelListAsync( InboxIdOrEmail inboxId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Creates a label on an inbox.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="data">Label name and color.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New label identifier.</returns>
    /// <remarks>
    /// An inbox can have at most 100 labels. Label names are unique per inbox, compared
    /// without case. A duplicate name or a full inbox returns a 422 validation_error.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/create-label"/>
    Task<ResendResponse<Guid>> InboxLabelCreateAsync( InboxIdOrEmail inboxId, InboxLabelCreateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Renames or recolors an inbox label.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="labelId">Label identifier.</param>
    /// <param name="data">Fields to update. Omitted fields keep their current value.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Label identifier.</returns>
    /// <remarks>
    /// A new name must not match another label on the inbox, compared without case, or the
    /// request returns a 422 validation_error.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/update-label"/>
    Task<ResendResponse<Guid>> InboxLabelUpdateAsync( InboxIdOrEmail inboxId, Guid labelId, InboxLabelUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Deletes an inbox label and removes it from every thread that carries it.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="labelId">Label identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Deletion confirmation.</returns>
    /// <see href="https://resend.com/docs/api-reference/inboxes/delete-label"/>
    Task<ResendResponse<InboxLabelDeleteResult>> InboxLabelDeleteAsync( InboxIdOrEmail inboxId, Guid labelId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists the threads in an inbox, most recently active first.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="query">Filters and pagination.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of threads.</returns>
    /// <remarks>
    /// A thread is a conversation made up of one or more emails. The cursors take a thread
    /// identifier, and only one of them can be passed. A date cursor returns a 422
    /// validation_error. A cursor thread that is not in the selected folders returns a 404.
    /// To find threads by text, sender, recipient, attachment, or date,
    /// use <see cref="InboxThreadSearchAsync"/>.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/list-threads"/>
    Task<ResendResponse<PaginatedResult<InboxThread>>> InboxThreadListAsync( InboxIdOrEmail inboxId, InboxThreadListQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Searches the threads of an inbox by the text of their emails, who sent or received
    /// them, whether they have attachments, and their dates.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="query">Search filters and pagination.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of matching threads.</returns>
    /// <remarks>
    /// Results are ordered by latest activity, newest first, and paginate like
    /// <see cref="InboxThreadListAsync"/>. Search can be up to about a minute behind new
    /// emails. When more than 10,000 threads match, search covers the 10,000 with the newest
    /// matching email.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/search-threads"/>
    Task<ResendResponse<PaginatedResult<InboxThreadSearchResult>>> InboxThreadSearchAsync( InboxIdOrEmail inboxId, InboxThreadSearchQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves the summary of a single inbox thread.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Thread summary.</returns>
    /// <remarks>
    /// The emails in the thread are listed with
    /// <see cref="InboxThreadEmailListAsync(InboxIdOrEmail, Guid, PaginatedQuery?, CancellationToken)"/>.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/get-thread"/>
    Task<ResendResponse<InboxThreadSummary>> InboxThreadRetrieveAsync( InboxIdOrEmail inboxId, Guid threadId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Marks an inbox thread read or unread, moves it to a folder, or adds and removes
    /// labels.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="data">Fields to update. At least one field is required.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated thread summary.</returns>
    /// <remarks>
    /// A label identifier cannot be both added and removed in the same request. Removing a
    /// label from a thread keeps the label itself. Moving a thread out of trash restores it
    /// and clears its deletion deadline. The changes apply in this order: read, folder,
    /// added labels, removed labels. They are not atomic, so a 404 for a label leaves the
    /// earlier changes applied.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/update-thread"/>
    Task<ResendResponse<InboxThreadSummary>> InboxThreadUpdateAsync( InboxIdOrEmail inboxId, Guid threadId, InboxThreadUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Moves an inbox thread to trash and schedules it for deletion in 30 days.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Removal outcome.</returns>
    /// <remarks>
    /// This is reversible. To restore the thread, update its folder to inbox, archive, or
    /// spam, which also clears the deletion deadline.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/delete-thread"/>
    Task<ResendResponse<InboxThreadDeleteResult>> InboxThreadDeleteAsync( InboxIdOrEmail inboxId, Guid threadId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Applies one or more labels to an inbox thread.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="labelIds">Between 1 and 10 label identifiers, each a label of the inbox.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Every label on the thread after the change.</returns>
    /// <remarks>
    /// Labels already on the thread stay on it. A label identifier that is not a label of the
    /// inbox returns a 404, and nothing changes. To replace the labels of the thread, use
    /// <see cref="InboxThreadLabelSetAsync"/>.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/add-thread-labels"/>
    Task<ResendResponse<List<InboxThreadLabel>>> InboxThreadLabelAddAsync( InboxIdOrEmail inboxId, Guid threadId, List<Guid> labelIds, CancellationToken cancellationToken = default );

    /// <summary>
    /// Replaces every label on an inbox thread with the given labels, in one atomic change.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="labelIds">Up to 100 label identifiers, each a label of the inbox.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Every label on the thread after the change.</returns>
    /// <remarks>
    /// The labels themselves are kept. An empty list takes every label off the thread. A label
    /// identifier that is not a label of the inbox returns a 404, and nothing changes.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/set-thread-labels"/>
    Task<ResendResponse<List<InboxThreadLabel>>> InboxThreadLabelSetAsync( InboxIdOrEmail inboxId, Guid threadId, List<Guid> labelIds, CancellationToken cancellationToken = default );

    /// <summary>
    /// Takes one label off an inbox thread.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="labelId">Label identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Every label on the thread after the change.</returns>
    /// <remarks>
    /// The label itself is kept, and stays on every other thread that carries it. A label that
    /// is not on the thread returns the current labels. To delete the label, use
    /// <see cref="InboxLabelDeleteAsync"/>.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/remove-thread-label"/>
    Task<ResendResponse<List<InboxThreadLabel>>> InboxThreadLabelRemoveAsync( InboxIdOrEmail inboxId, Guid threadId, Guid labelId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists the emails of an inbox thread, oldest first.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="query">Pagination query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of emails.</returns>
    /// <remarks>
    /// Pass the identifier of the last email as the after cursor to get the next, newer
    /// page. Pass the identifier of the first email as the before cursor to get the
    /// previous, older page. You cannot combine the two cursors. A cursor that is not an
    /// email of the thread returns a 404.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/list-thread-emails"/>
    Task<ResendResponse<PaginatedResult<InboxThreadEmail>>> InboxThreadEmailListAsync( InboxIdOrEmail inboxId, Guid threadId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a single email of an inbox thread.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="emailId">Email identifier, as returned by <see cref="InboxThreadEmailListAsync(InboxIdOrEmail, Guid, PaginatedQuery?, CancellationToken)"/>.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Thread email.</returns>
    /// <see href="https://resend.com/docs/api-reference/inboxes/get-thread-email"/>
    Task<ResendResponse<InboxThreadEmail>> InboxThreadEmailRetrieveAsync( InboxIdOrEmail inboxId, Guid threadId, Guid emailId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Sends a reply to an email of an inbox thread, from the inbox address, right away.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="emailId">Identifier of the email to reply to, as returned by <see cref="InboxThreadEmailListAsync(InboxIdOrEmail, Guid, PaginatedQuery?, CancellationToken)"/>.</param>
    /// <param name="data">Reply content.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Identifier of the sent email.</returns>
    /// <remarks>
    /// No draft is stored. The to recipients come from the message you reply to. For a
    /// message the inbox received, the reply goes to its Reply-To addresses, or to its
    /// sender when it has no Reply-To. For a message the inbox sent, the reply goes to that
    /// message's to recipients. Set <see cref="InboxThreadEmailReplyData.ReplyAll"/> to also
    /// copy the other recipients of the message. The reply threads under the message
    /// through the In-Reply-To and References headers.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/reply-thread-email"/>
    Task<ResendResponse<Guid>> InboxThreadEmailReplyAsync( InboxIdOrEmail inboxId, Guid threadId, Guid emailId, InboxThreadEmailReplyData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Sends a reply to an email of an inbox thread using idempotency key, such that retries do
    /// not yield duplicate submissions.
    /// </summary>
    /// <param name="idempotencyKey">Idempotency key. Between 1 and 256 characters.</param>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="emailId">Identifier of the email to reply to, as returned by <see cref="InboxThreadEmailListAsync(InboxIdOrEmail, Guid, PaginatedQuery?, CancellationToken)"/>.</param>
    /// <param name="data">Reply content.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Identifier of the sent email.</returns>
    /// <remarks>
    /// No draft is stored. The to recipients come from the message you reply to. For a
    /// message the inbox received, the reply goes to its Reply-To addresses, or to its
    /// sender when it has no Reply-To. For a message the inbox sent, the reply goes to that
    /// message's to recipients. Set <see cref="InboxThreadEmailReplyData.ReplyAll"/> to also
    /// copy the other recipients of the message. The reply threads under the message
    /// through the In-Reply-To and References headers.
    /// <para>
    /// A retry with the same key within 24 hours returns the first successful response, with
    /// the <c>idempotent-replayed: true</c> header. A failed request is not stored, so you
    /// can retry it with the same key. Reusing the key with a different body, or while the
    /// first request is still running, returns a 409.
    /// </para>
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/reply-thread-email"/>
    Task<ResendResponse<Guid>> InboxThreadEmailReplyAsync( string idempotencyKey, InboxIdOrEmail inboxId, Guid threadId, Guid emailId, InboxThreadEmailReplyData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Forwards an email of an inbox thread, from the inbox address, right away.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="emailId">Identifier of the email to forward, as returned by <see cref="InboxThreadEmailListAsync(InboxIdOrEmail, Guid, PaginatedQuery?, CancellationToken)"/>.</param>
    /// <param name="data">Recipients and optional note.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Identifier of the sent email.</returns>
    /// <remarks>
    /// No draft is stored. The original message is quoted under a forwarded-message banner,
    /// below the optional note. The attachments of the original message are sent with the
    /// forward, together with any attachments you add. The request fails when they exceed
    /// 25 MB of content in total. An original attachment that was sent from a
    /// URL cannot be forwarded, and the request returns a 422.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/forward-thread-email"/>
    Task<ResendResponse<Guid>> InboxThreadEmailForwardAsync( InboxIdOrEmail inboxId, Guid threadId, Guid emailId, InboxThreadEmailForwardData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Forwards an email of an inbox thread using idempotency key, such that retries do not
    /// yield duplicate submissions.
    /// </summary>
    /// <param name="idempotencyKey">Idempotency key. Between 1 and 256 characters.</param>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="threadId">Thread identifier.</param>
    /// <param name="emailId">Identifier of the email to forward, as returned by <see cref="InboxThreadEmailListAsync(InboxIdOrEmail, Guid, PaginatedQuery?, CancellationToken)"/>.</param>
    /// <param name="data">Recipients and optional note.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Identifier of the sent email.</returns>
    /// <remarks>
    /// No draft is stored. The original message is quoted under a forwarded-message banner,
    /// below the optional note. The attachments of the original message are sent with the
    /// forward, together with any attachments you add. The request fails when they exceed
    /// 25 MB of content in total. An original attachment that was sent from a
    /// URL cannot be forwarded, and the request returns a 422.
    /// <para>
    /// A retry with the same key within 24 hours returns the first successful response, with
    /// the <c>idempotent-replayed: true</c> header. A failed request is not stored, so you
    /// can retry it with the same key. Reusing the key with a different body, or while the
    /// first request is still running, returns a 409.
    /// </para>
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/forward-thread-email"/>
    Task<ResendResponse<Guid>> InboxThreadEmailForwardAsync( string idempotencyKey, InboxIdOrEmail inboxId, Guid threadId, Guid emailId, InboxThreadEmailForwardData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Lists the unsent drafts on an inbox, most recently updated first.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="query">Pagination query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Page of drafts.</returns>
    /// <remarks>
    /// The cursors take a draft identifier from the current page. A cursor that is not an
    /// unsent draft on this inbox returns a 404.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/list-drafts"/>
    Task<ResendResponse<PaginatedResult<InboxDraftSummary>>> InboxDraftListAsync( InboxIdOrEmail inboxId, PaginatedQuery? query = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Creates an unsent draft on an inbox.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="data">Draft content.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Draft identifier.</returns>
    /// <remarks>
    /// Attachments are stored on the draft, so a path file is downloaded when the request is
    /// made. Only one unsent reply draft can target an email, so a reply draft
    /// request for an email that already has one returns the identifier of the existing
    /// draft. That request ignores every other field, except attachments, which replace the
    /// attachments of the existing draft. A reply draft created without a subject stores an
    /// empty subject and gets no <c>Re:</c> prefix, so set one before you send it.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/create-draft"/>
    Task<ResendResponse<Guid>> InboxDraftCreateAsync( InboxIdOrEmail inboxId, InboxDraftCreateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Creates an unsent draft on an inbox using idempotency key, such that retries do not
    /// yield duplicate drafts.
    /// </summary>
    /// <param name="idempotencyKey">Idempotency key. Between 1 and 256 characters.</param>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="data">Draft content.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Draft identifier.</returns>
    /// <remarks>
    /// Attachments are stored on the draft, so a path file is downloaded when the request is
    /// made. Only one unsent reply draft can target an email, so a reply draft
    /// request for an email that already has one returns the identifier of the existing
    /// draft. That request ignores every other field, except attachments, which replace the
    /// attachments of the existing draft. A reply draft created without a subject stores an
    /// empty subject and gets no <c>Re:</c> prefix, so set one before you send it.
    /// <para>
    /// A retry with the same key within 24 hours returns the first successful response, with
    /// the <c>idempotent-replayed: true</c> header. A failed request is not stored, so you
    /// can retry it with the same key. Reusing the key with a different body, or while the
    /// first request is still running, returns a 409.
    /// </para>
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/create-draft"/>
    Task<ResendResponse<Guid>> InboxDraftCreateAsync( string idempotencyKey, InboxIdOrEmail inboxId, InboxDraftCreateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Retrieves a single draft.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="draftId">Draft identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Draft.</returns>
    /// <see href="https://resend.com/docs/api-reference/inboxes/get-draft"/>
    Task<ResendResponse<InboxDraft>> InboxDraftRetrieveAsync( InboxIdOrEmail inboxId, Guid draftId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Updates the content of an unsent draft.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="draftId">Draft identifier.</param>
    /// <param name="data">Fields to update. Fields that are not assigned are left unchanged.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Draft identifier.</returns>
    /// <remarks>
    /// Assigning attachments replaces every attachment on the draft. A draft that was
    /// already sent, or that changed during the request, returns a 409.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/update-draft"/>
    Task<ResendResponse<Guid>> InboxDraftUpdateAsync( InboxIdOrEmail inboxId, Guid draftId, InboxDraftUpdateData data, CancellationToken cancellationToken = default );

    /// <summary>
    /// Discards an unsent draft.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="draftId">Draft identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Deletion confirmation.</returns>
    /// <remarks>
    /// A draft that was already sent, or that changed during the request, returns a 409.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/delete-draft"/>
    Task<ResendResponse<InboxDraftDeleteResult>> InboxDraftDeleteAsync( InboxIdOrEmail inboxId, Guid draftId, CancellationToken cancellationToken = default );

    /// <summary>
    /// Sends a draft from the inbox address.
    /// </summary>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="draftId">Draft identifier.</param>
    /// <param name="data">Optional custom headers. Without it, the request has no body.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Identifier of the sent email.</returns>
    /// <remarks>
    /// A reply draft is sent in its thread. A draft without a thread starts a new thread.
    /// The draft must have at least one to recipient, a non-empty subject, and an HTML or
    /// plain text body, or the request returns a 422. A draft that was already sent returns
    /// a 409.
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/send-draft"/>
    Task<ResendResponse<Guid>> InboxDraftSendAsync( InboxIdOrEmail inboxId, Guid draftId, InboxDraftSendData? data = null, CancellationToken cancellationToken = default );

    /// <summary>
    /// Sends a draft using idempotency key, such that retries do not yield duplicate
    /// submissions.
    /// </summary>
    /// <param name="idempotencyKey">Idempotency key. Between 1 and 256 characters.</param>
    /// <param name="inboxId">Inbox identifier or email address.</param>
    /// <param name="draftId">Draft identifier.</param>
    /// <param name="data">Optional custom headers. Without it, the request has no body.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Identifier of the sent email.</returns>
    /// <remarks>
    /// A reply draft is sent in its thread. A draft without a thread starts a new thread.
    /// The draft must have at least one to recipient, a non-empty subject, and an HTML or
    /// plain text body, or the request returns a 422. A draft that was already sent returns
    /// a 409.
    /// <para>
    /// A retry with the same key within 24 hours returns the first successful response, with
    /// the <c>idempotent-replayed: true</c> header. A failed request is not stored, so you
    /// can retry it with the same key. Reusing the key with a different body, or while the
    /// first request is still running, returns a 409.
    /// </para>
    /// </remarks>
    /// <see href="https://resend.com/docs/api-reference/inboxes/send-draft"/>
    Task<ResendResponse<Guid>> InboxDraftSendAsync( string idempotencyKey, InboxIdOrEmail inboxId, Guid draftId, InboxDraftSendData? data = null, CancellationToken cancellationToken = default );

    #endregion
}
