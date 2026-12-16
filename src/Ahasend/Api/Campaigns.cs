using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ahasend.Core;
using Ahasend.Core.Exceptions;
using Ahasend.Core.Models;
using Ahasend.Core.Request;
using Ahasend.Core.Response;
using Ahasend.Errors;
using Ahasend.Models;
using Ahasend.Requests.Campaigns;

namespace Ahasend.Api;

/// <summary>
/// Create, change, read, duplicate, delete, test and send the account's marketing campaigns, and read their stats and recipients
/// </summary>
public sealed class Campaigns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Campaigns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Campaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a draft marketing campaign. Every field but <c>name</c> is
    /// optional and can be set later with Update Campaign; the campaign
    /// answers its <c>issues</c> until it is ready to send.
    /// <para>
    /// The design comes from <c>content</c> (<c>content.mjml</c> makes an <c>advanced</c>
    /// design and <c>content.html</c> an <c>html</c> one), from an <c>editor</c> alone (an
    /// empty design the dashboard's editor opens), or from a campaign
    /// template named by <c>template_id</c>, which the campaign copies. MJML is
    /// compiled in strict mode, and HTML must use full <c>https://</c> URLs for
    /// its images and stylesheets: the API cannot upload files.
    /// </para>
    /// <para>
    /// The subject, preview text, sender and reply-to are checked by the
    /// rules of the dashboard, and their refusals use the dashboard's
    /// sentences.
    /// </para>
    /// </remarks>
    public Task<Campaign> CreateCampaign(CreateCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Campaign>(),
            CreateCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Campaign"/> of <see cref="CreateCampaignError"/> instance.</returns>
    /// <remarks>
    /// Creates a draft marketing campaign. Every field but <c>name</c> is
    /// optional and can be set later with Update Campaign; the campaign
    /// answers its <c>issues</c> until it is ready to send.
    /// <para>
    /// The design comes from <c>content</c> (<c>content.mjml</c> makes an <c>advanced</c>
    /// design and <c>content.html</c> an <c>html</c> one), from an <c>editor</c> alone (an
    /// empty design the dashboard's editor opens), or from a campaign
    /// template named by <c>template_id</c>, which the campaign copies. MJML is
    /// compiled in strict mode, and HTML must use full <c>https://</c> URLs for
    /// its images and stylesheets: the API cannot upload files.
    /// </para>
    /// <para>
    /// The subject, preview text, sender and reply-to are checked by the
    /// rules of the dashboard, and their refusals use the dashboard's
    /// sentences.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Campaign, CreateCampaignError>> CreateCampaignAsResult(CreateCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Campaign>(),
            CreateCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a draft campaign with its design and its list choices. A
    /// campaign that is not a draft cannot be deleted, and a second delete
    /// answers 404.
    /// </remarks>
    public Task<SuccessResponse> DeleteCampaign(DeleteCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteCampaignError"/> instance.</returns>
    /// <remarks>
    /// Deletes a draft campaign with its design and its list choices. A
    /// campaign that is not a draft cannot be deleted, and a second delete
    /// answers 404.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteCampaignError>> DeleteCampaignAsResult(DeleteCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Duplicate Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Campaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DuplicateCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Makes a new draft from a campaign in any status: a copy of its
    /// design, its subject, preview text, sender and reply-to address, and
    /// its lists that still exist, in the same order. The copy's design is
    /// its own.
    /// </remarks>
    public Task<Campaign> DuplicateCampaign(DuplicateCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/duplicate"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Campaign>(),
            DuplicateCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Duplicate Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Campaign"/> of <see cref="DuplicateCampaignError"/> instance.</returns>
    /// <remarks>
    /// Makes a new draft from a campaign in any status: a copy of its
    /// design, its subject, preview text, sender and reply-to address, and
    /// its lists that still exist, in the same order. The copy's design is
    /// its own.
    /// </remarks>
    public Task<ApiResult<Campaign, DuplicateCampaignError>> DuplicateCampaignAsResult(DuplicateCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/duplicate"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Campaign>(),
            DuplicateCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Campaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one of the account's campaigns with its lists, its content
    /// and, for a draft, the issues that keep it from being sent.
    /// </remarks>
    public Task<Campaign> GetCampaign(GetCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Campaign>(),
            GetCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Campaign"/> of <see cref="GetCampaignError"/> instance.</returns>
    /// <remarks>
    /// Returns one of the account's campaigns with its lists, its content
    /// and, for a draft, the issues that keep it from being sent.
    /// </remarks>
    public Task<ApiResult<Campaign, GetCampaignError>> GetCampaignAsResult(GetCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Campaign>(),
            GetCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignStats"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCampaignStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the numbers of a campaign: its live counters, its stored
    /// report and the rates from both, the numbers the dashboard's report
    /// shows. The stored report is recounted from time to time; a request
    /// that finds it missing or old asks for a recount and answers what is
    /// stored.
    /// </remarks>
    public Task<CampaignStats> GetCampaignStats(GetCampaignStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/stats"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CampaignStats>(),
            GetCampaignStatsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CampaignStats"/> of <see cref="GetCampaignStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns the numbers of a campaign: its live counters, its stored
    /// report and the rates from both, the numbers the dashboard's report
    /// shows. The stored report is recounted from time to time; a request
    /// that finds it missing or old asks for a recount and answers what is
    /// stored.
    /// </remarks>
    public Task<ApiResult<CampaignStats, GetCampaignStatsError>> GetCampaignStatsAsResult(GetCampaignStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/stats"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CampaignStats>(),
            GetCampaignStatsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaign Recipients
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedCampaignRecipientsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCampaignRecipientsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a cursor-paginated list of a campaign's recipients in one
    /// status or with one bounce classification, by contact ID, the highest
    /// first. Send exactly one of <c>status</c> and <c>bounce_classification</c>.
    /// </remarks>
    public Task<PaginatedCampaignRecipientsResponse> ListCampaignRecipients(ListCampaignRecipientsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/recipients"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [
                new Param("status", request.Status),
                new Param("bounce_classification", request.BounceClassification),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedCampaignRecipientsResponse>(),
            ListCampaignRecipientsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaign Recipients
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedCampaignRecipientsResponse"/> of <see cref="ListCampaignRecipientsError"/> instance.</returns>
    /// <remarks>
    /// Returns a cursor-paginated list of a campaign's recipients in one
    /// status or with one bounce classification, by contact ID, the highest
    /// first. Send exactly one of <c>status</c> and <c>bounce_classification</c>.
    /// </remarks>
    public Task<ApiResult<PaginatedCampaignRecipientsResponse, ListCampaignRecipientsError>> ListCampaignRecipientsAsResult(ListCampaignRecipientsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/recipients"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [
                new Param("status", request.Status),
                new Param("bounce_classification", request.BounceClassification),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedCampaignRecipientsResponse>(),
            ListCampaignRecipientsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaigns
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedCampaignsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCampaignsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a cursor-paginated list of the account's marketing campaigns,
    /// newest first. Each campaign is listed without its lists, content and
    /// issues; Get Campaign returns them.
    /// </remarks>
    public Task<PaginatedCampaignsResponse> ListCampaigns(ListCampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("status", request.Status),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedCampaignsResponse>(),
            ListCampaignsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaigns
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedCampaignsResponse"/> of <see cref="ListCampaignsError"/> instance.</returns>
    /// <remarks>
    /// Returns a cursor-paginated list of the account's marketing campaigns,
    /// newest first. Each campaign is listed without its lists, content and
    /// issues; Get Campaign returns them.
    /// </remarks>
    public Task<ApiResult<PaginatedCampaignsResponse, ListCampaignsError>> ListCampaignsAsResult(ListCampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("status", request.Status),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedCampaignsResponse>(),
            ListCampaignsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignSend"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a draft campaign now, or at <c>send_at</c>. A campaign with any
    /// issue is refused with the issues. The send then checks what would
    /// stop the campaign at its send time: its sender domain must still be
    /// verified and not paused, the account must be able to send, and its
    /// lists must have subscribed contacts. For a send at a later time, a
    /// block that a payment or the next billing period can clear is a
    /// warning instead of a refusal.
    /// <para>
    /// The campaign moves to <c>validating</c> and goes through the same list
    /// validation and review as a send from the dashboard, which move it on
    /// from there. Read <c>status</c> and <c>status_reason</c> with Get Campaign. To
    /// change the send time, unschedule the campaign and send it again.
    /// </para>
    /// </remarks>
    public Task<CampaignSend> SendCampaign(SendCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/send"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignSend>(),
            SendCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CampaignSend"/> of <see cref="SendCampaignError"/> instance.</returns>
    /// <remarks>
    /// Sends a draft campaign now, or at <c>send_at</c>. A campaign with any
    /// issue is refused with the issues. The send then checks what would
    /// stop the campaign at its send time: its sender domain must still be
    /// verified and not paused, the account must be able to send, and its
    /// lists must have subscribed contacts. For a send at a later time, a
    /// block that a payment or the next billing period can clear is a
    /// warning instead of a refusal.
    /// <para>
    /// The campaign moves to <c>validating</c> and goes through the same list
    /// validation and review as a send from the dashboard, which move it on
    /// from there. Read <c>status</c> and <c>status_reason</c> with Get Campaign. To
    /// change the send time, unschedule the campaign and send it again.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CampaignSend, SendCampaignError>> SendCampaignAsResult(SendCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/send"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignSend>(),
            SendCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignTest"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TestCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a test of a draft campaign to up to 5 addresses. Each address
    /// gets the design with placeholders for the contact's fields; its
    /// links lead to a contact that does not exist. A campaign with any
    /// issue but <c>unsubscribe_link_missing</c> is refused with the issues.
    /// <para>
    /// An account can send 50 test emails per day (UTC), counted per
    /// address, from the API and the dashboard together. An address the
    /// mail server refused still counts; a test that sent nothing (502)
    /// does not.
    /// </para>
    /// <para>
    /// With an <c>Idempotency-Key</c>, a 2xx answer is stored and replayed, so a
    /// retry with the same key sends nothing again. Unlike other
    /// operations, a 4xx answer is not stored: it releases the key, so a
    /// retry with the same key, for example after the daily limit resets,
    /// is answered afresh.
    /// </para>
    /// </remarks>
    public Task<CampaignTest> TestCampaign(TestCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/test"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignTest>(),
            TestCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CampaignTest"/> of <see cref="TestCampaignError"/> instance.</returns>
    /// <remarks>
    /// Sends a test of a draft campaign to up to 5 addresses. Each address
    /// gets the design with placeholders for the contact's fields; its
    /// links lead to a contact that does not exist. A campaign with any
    /// issue but <c>unsubscribe_link_missing</c> is refused with the issues.
    /// <para>
    /// An account can send 50 test emails per day (UTC), counted per
    /// address, from the API and the dashboard together. An address the
    /// mail server refused still counts; a test that sent nothing (502)
    /// does not.
    /// </para>
    /// <para>
    /// With an <c>Idempotency-Key</c>, a 2xx answer is stored and replayed, so a
    /// retry with the same key sends nothing again. Unlike other
    /// operations, a 4xx answer is not stored: it releases the key, so a
    /// retry with the same key, for example after the daily limit resets,
    /// is answered afresh.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CampaignTest, TestCampaignError>> TestCampaignAsResult(TestCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/test"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignTest>(),
            TestCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Unschedule Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Campaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UnscheduleCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a <c>validating</c> or <c>scheduled</c> campaign to <c>draft</c>: it cancels
    /// the list validation that runs, or the scheduled send. A campaign that
    /// has queued mail, or that is in any other status, cannot be
    /// unscheduled. The request takes no body.
    /// </remarks>
    public Task<Campaign> UnscheduleCampaign(UnscheduleCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/unschedule"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Campaign>(),
            UnscheduleCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Unschedule Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Campaign"/> of <see cref="UnscheduleCampaignError"/> instance.</returns>
    /// <remarks>
    /// Returns a <c>validating</c> or <c>scheduled</c> campaign to <c>draft</c>: it cancels
    /// the list validation that runs, or the scheduled send. A campaign that
    /// has queued mail, or that is in any other status, cannot be
    /// unscheduled. The request takes no body.
    /// </remarks>
    public Task<ApiResult<Campaign, UnscheduleCampaignError>> UnscheduleCampaignAsResult(UnscheduleCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}/unschedule"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Campaign>(),
            UnscheduleCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Campaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Changes a draft campaign. A field the request leaves out is neither
    /// changed nor checked, and <c>null</c> clears <c>subject</c>, <c>preheader</c>, <c>from</c>
    /// and <c>reply_to</c>. A campaign that is not a draft cannot be changed.
    /// <para>
    /// The change waits for any other change of the same campaign, from the
    /// dashboard or the API, and a send that starts after it reads it. The
    /// design of a <c>simple</c> campaign can be changed only in the dashboard:
    /// send only <c>content.text</c> for one. Between this request and a
    /// dashboard editor open on the same campaign, the later design save
    /// wins.
    /// </para>
    /// </remarks>
    public Task<Campaign> UpdateCampaign(UpdateCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Campaign>(),
            UpdateCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Campaign"/> of <see cref="UpdateCampaignError"/> instance.</returns>
    /// <remarks>
    /// Changes a draft campaign. A field the request leaves out is neither
    /// changed nor checked, and <c>null</c> clears <c>subject</c>, <c>preheader</c>, <c>from</c>
    /// and <c>reply_to</c>. A campaign that is not a draft cannot be changed.
    /// <para>
    /// The change waits for any other change of the same campaign, from the
    /// dashboard or the API, and a send that starts after it reads it. The
    /// design of a <c>simple</c> campaign can be changed only in the dashboard:
    /// send only <c>content.text</c> for one. Between this request and a
    /// dashboard editor open on the same campaign, the later design save
    /// wins.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Campaign, UpdateCampaignError>> UpdateCampaignAsResult(UpdateCampaignOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaigns/{campaign_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("campaign_id", request.CampaignId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Campaign>(),
            UpdateCampaignError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
