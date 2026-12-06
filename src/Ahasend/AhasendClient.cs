using System.Net.Http;
using Ahasend.Api;
using Ahasend.Core;
using Ahasend.Core.Configuration;
using Ahasend.Core.Logging;
using Ahasend.Core.Models;

namespace Ahasend;

/// <summary>
/// The AhaSend API v2 allows you to send transactional emails, manage domains, webhooks, routes, API keys, and view statistics. ## Authentication
/// All API requests must be authenticated using a Bearer token in the Authorization header:
/// <code>
/// Authorization: Bearer aha-sk-64-CHARACTER-RANDOM-STRING
/// </code>
/// <para>
/// ## Scopes
/// API keys have specific scopes that control access to different resources and actions:
/// </para>
/// <para>
/// ### Message Scopes
/// - <c>messages:send:all</c> - Send messages from any domain in the account
/// - <c>messages:send:{domain}</c> - Send messages from a specific domain
/// - <c>messages:cancel:all</c> - Cancel messages from any domain
/// - <c>messages:cancel:{domain}</c> - Cancel messages from a specific domain
/// - <c>messages:read:all</c> - Read messages from any domain
/// - <c>messages:read:{domain}</c> - Read messages from a specific domain
/// </para>
/// <para>
/// ### Domain Scopes
/// - <c>domains:read</c> - Read all domains
/// - <c>domains:write</c> - Create and update domains
/// - <c>domains:delete:all</c> - Delete any domain
/// - <c>domains:delete:{domain}</c> - Delete a specific domain
/// </para>
/// <para>
/// ### Account Scopes
/// - <c>accounts:read</c> - Read account information
/// - <c>accounts:write</c> - Update account settings
/// - <c>accounts:billing</c> - Access billing information
/// - <c>accounts:members:read</c> - Read account members
/// - <c>accounts:members:add</c> - Add account members
/// - <c>accounts:members:update</c> - Update account members
/// - <c>accounts:members:remove</c> - Remove account members
/// </para>
/// <para>
/// ### Webhook Scopes
/// - <c>webhooks:read:all</c> - Read all webhooks
/// - <c>webhooks:read:{domain}</c> - Read webhooks for a specific domain
/// - <c>webhooks:write:all</c> - Create and update webhooks
/// - <c>webhooks:write:{domain}</c> - Create and update webhooks for a specific domain
/// - <c>webhooks:delete:all</c> - Delete any webhook
/// - <c>webhooks:delete:{domain}</c> - Delete webhooks for a specific domain
/// </para>
/// <para>
/// ### Route Scopes
/// - <c>routes:read:all</c> - Read all routes
/// - <c>routes:read:{domain}</c> - Read routes for a specific domain
/// - <c>routes:write:all</c> - Create and update routes
/// - <c>routes:write:{domain}</c> - Create and update routes for a specific domain
/// - <c>routes:delete:all</c> - Delete any route
/// - <c>routes:delete:{domain}</c> - Delete routes for a specific domain
/// </para>
/// <para>
/// ### Suppression Scopes
/// - <c>suppressions:read</c> - Read suppressions
/// - <c>suppressions:write</c> - Create suppressions
/// - <c>suppressions:delete</c> - Delete suppressions
/// - <c>suppressions:wipe</c> - Delete the account's suppressions except protected ones (dangerous)
/// </para>
/// <para>
/// ### Template Scopes
/// - <c>templates:read</c> - Read transactional templates, their drafts and their published versions, and campaign templates
/// - <c>templates:write</c> - Create and update transactional templates, and publish, discard and restore their drafts; create and update campaign templates
/// - <c>templates:delete</c> - Delete transactional templates and campaign templates
/// </para>
/// <para>
/// ### Campaign Scopes
/// - <c>campaigns:read</c> - Read campaigns, their stats and their recipients
/// - <c>campaigns:write</c> - Create, update and duplicate campaigns
/// - <c>campaigns:delete</c> - Delete draft campaigns
/// - <c>campaigns:send</c> - Send, unschedule and test-send campaigns
/// </para>
/// <para>
/// ### Contact Scopes
/// - <c>contacts:read</c> - Read contacts
/// - <c>contacts:write</c> - Create and update contacts
/// - <c>contacts:delete</c> - Delete contacts
/// </para>
/// <para>
/// ### Contact lifecycle and attributes
/// Contacts are account-global. A contact created through this API joins no
/// list on its own; campaigns target lists, so add it to one with the Lists
/// endpoints before a campaign can reach it. Contact subscription state and suppression records are independent:
/// creating, updating, unsubscribing, resubscribing, or deleting a contact
/// never creates, changes, or removes complaint, permanent, or protected
/// suppressions. Prefer unsubscribe over delete when the goal is only to stop
/// marketing mail, because unsubscribe is reversible and preserves contact
/// history. Writable attribute keys and types come from the account's contact-attribute
/// definitions managed in the dashboard; this API does not expose property
/// definition CRUD.
/// </para>
/// </summary>
public sealed class AhasendClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AhasendClient(HttpClient httpClient, AhasendClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AhasendClient/2.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AHASEND_LOG"),
            "AhasendClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// Manage API keys for authentication and access control
    /// </summary>
    public ApiKeys ApiKeys => field ??= new ApiKeys(_rawClient, _server, _auth);

    /// <summary>
    /// Manage account settings and members
    /// </summary>
    public Accounts Accounts => field ??= new Accounts(_rawClient, _server, _auth);

    /// <summary>
    /// Create, change, read and delete the account's campaign templates, the designs a campaign copies when it is made from one
    /// </summary>
    public CampaignTemplates CampaignTemplates => field ??= new CampaignTemplates(_rawClient, _server, _auth);

    /// <summary>
    /// Create, change, read, duplicate, delete, test and send the account's marketing campaigns, and read their stats and recipients
    /// </summary>
    public Campaigns Campaigns => field ??= new Campaigns(_rawClient, _server, _auth);

    /// <summary>
    /// Read, create, update, batch upsert, and delete account-global contacts
    /// </summary>
    public Contacts Contacts => field ??= new Contacts(_rawClient, _server, _auth);

    /// <summary>
    /// Manage sending domains
    /// </summary>
    public Domains Domains => field ??= new Domains(_rawClient, _server, _auth);

    /// <summary>
    /// APIs for sending emails
    /// </summary>
    public EmailApi EmailApi => field ??= new EmailApi(_rawClient, _server, _auth);

    /// <summary>
    /// Manage contact lists and the contacts on them
    /// </summary>
    public Lists Lists => field ??= new Lists(_rawClient, _server, _auth);

    /// <summary>
    /// Send and manage transactional messages
    /// </summary>
    public Messages Messages => field ??= new Messages(_rawClient, _server, _auth);

    /// <summary>
    /// Manage inbound email routing
    /// </summary>
    public Routes Routes => field ??= new Routes(_rawClient, _server, _auth);

    /// <summary>
    /// Manage SMTP authentication credentials
    /// </summary>
    public SmtpCredentials SmtpCredentials => field ??= new SmtpCredentials(_rawClient, _server, _auth);

    /// <summary>
    /// Access transactional email statistics
    /// </summary>
    public Statistics Statistics => field ??= new Statistics(_rawClient, _server, _auth);

    public Subaccounts Subaccounts => field ??= new Subaccounts(_rawClient, _server, _auth);

    /// <summary>
    /// Manage email suppressions
    /// </summary>
    public Suppressions Suppressions => field ??= new Suppressions(_rawClient, _server, _auth);

    /// <summary>
    /// Create, change, publish and delete the account's transactional templates, and read them with their drafts, their published versions and the variables a send must supply
    /// </summary>
    public Templates Templates => field ??= new Templates(_rawClient, _server, _auth);

    /// <summary>
    /// Utility endpoints for health checks and diagnostics
    /// </summary>
    public Utility Utility => field ??= new Utility(_rawClient, _server, _auth);

    /// <summary>
    /// Manage webhook notifications
    /// </summary>
    public WebhooksApi WebhooksApi => field ??= new WebhooksApi(_rawClient, _server, _auth);
}
