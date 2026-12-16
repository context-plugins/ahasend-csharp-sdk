using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ahasend.Core;
using Ahasend.Core.Authentication;
using Ahasend.Core.Exceptions;
using Ahasend.Core.Models;
using Ahasend.Core.Request;
using Ahasend.Core.Response;
using Ahasend.Errors;
using Ahasend.Models;
using Ahasend.Requests.WebhooksApi;

namespace Ahasend.Api;

/// <summary>
/// Manage webhook notifications
/// </summary>
public sealed class WebhooksApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatedWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new webhook for event notifications. A <c>scoped</c> webhook
    /// requires at least one domain and the key must have write permission for
    /// every supplied domain. A <c>global</c> webhook requires
    /// <c>webhooks:write:all</c>; supplied domains are accepted but ignored, and
    /// the response contains <c>domains: []</c>.
    /// </remarks>
    public Task<CreatedWebhook> CreateWebhook(CreateWebhookOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/webhooks"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatedWebhook>(),
            CreateWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatedWebhook"/> of <see cref="CreateWebhookError"/> instance.</returns>
    /// <remarks>
    /// Creates a new webhook for event notifications. A <c>scoped</c> webhook
    /// requires at least one domain and the key must have write permission for
    /// every supplied domain. A <c>global</c> webhook requires
    /// <c>webhooks:write:all</c>; supplied domains are accepted but ignored, and
    /// the response contains <c>domains: []</c>.
    /// </remarks>
    public Task<ApiResult<CreatedWebhook, CreateWebhookError>> CreateWebhookAsResult(CreateWebhookOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/webhooks"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatedWebhook>(),
            CreateWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a webhook. Access requires the global delete role or a delete
    /// role matching at least one associated domain.
    /// </remarks>
    public Task<SuccessResponse> DeleteWebhook(DeleteWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/webhooks/{webhook_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("webhook_id", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteWebhookError"/> instance.</returns>
    /// <remarks>
    /// Deletes a webhook. Access requires the global delete role or a delete
    /// role matching at least one associated domain.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteWebhookError>> DeleteWebhookAsResult(DeleteWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/webhooks/{webhook_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("webhook_id", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Webhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a specific webhook by ID. Access requires the global read role
    /// or a read role matching at least one associated domain.
    /// </remarks>
    public Task<Webhook> GetWebhook(GetWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/webhooks/{webhook_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("webhook_id", request.WebhookId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Webhook>(),
            GetWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Webhook"/> of <see cref="GetWebhookError"/> instance.</returns>
    /// <remarks>
    /// Returns a specific webhook by ID. Access requires the global read role
    /// or a read role matching at least one associated domain.
    /// </remarks>
    public Task<ApiResult<Webhook, GetWebhookError>> GetWebhookAsResult(GetWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/webhooks/{webhook_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("webhook_id", request.WebhookId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Webhook>(),
            GetWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Webhooks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedWebhooksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWebhooksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of webhooks for the account
    /// <para>
    /// The global read role sees all webhooks. Domain-scoped read roles return
    /// only webhooks associated with at least one authorized domain.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>enabled</c>: Filter by enabled status
    /// - Event filters: <c>on_reception</c>, <c>on_delivered</c>, <c>on_transient_error</c>, <c>on_failed</c>, <c>on_bounced</c>, <c>on_suppressed</c>, <c>on_opened</c>, <c>on_clicked</c>, <c>on_suppression_created</c>, <c>on_dns_error</c>
    /// - <c>limit</c>: Maximum number of items to return (1-100, default: 100)
    /// - <c>after</c>: Pagination cursor for the next page
    /// - <c>before</c>: Pagination cursor for the previous page
    /// </para>
    /// </remarks>
    public Task<PaginatedWebhooksResponse> GetWebhooks(GetWebhooksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/webhooks"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("enabled", request.Enabled),
                new Param("on_reception", request.OnReception),
                new Param("on_delivered", request.OnDelivered),
                new Param("on_transient_error", request.OnTransientError),
                new Param("on_failed", request.OnFailed),
                new Param("on_bounced", request.OnBounced),
                new Param("on_suppressed", request.OnSuppressed),
                new Param("on_opened", request.OnOpened),
                new Param("on_clicked", request.OnClicked),
                new Param("on_suppression_created", request.OnSuppressionCreated),
                new Param("on_dns_error", request.OnDnsError),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedWebhooksResponse>(),
            GetWebhooksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Webhooks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedWebhooksResponse"/> of <see cref="GetWebhooksError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of webhooks for the account
    /// <para>
    /// The global read role sees all webhooks. Domain-scoped read roles return
    /// only webhooks associated with at least one authorized domain.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>enabled</c>: Filter by enabled status
    /// - Event filters: <c>on_reception</c>, <c>on_delivered</c>, <c>on_transient_error</c>, <c>on_failed</c>, <c>on_bounced</c>, <c>on_suppressed</c>, <c>on_opened</c>, <c>on_clicked</c>, <c>on_suppression_created</c>, <c>on_dns_error</c>
    /// - <c>limit</c>: Maximum number of items to return (1-100, default: 100)
    /// - <c>after</c>: Pagination cursor for the next page
    /// - <c>before</c>: Pagination cursor for the previous page
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaginatedWebhooksResponse, GetWebhooksError>> GetWebhooksAsResult(GetWebhooksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/webhooks"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("enabled", request.Enabled),
                new Param("on_reception", request.OnReception),
                new Param("on_delivered", request.OnDelivered),
                new Param("on_transient_error", request.OnTransientError),
                new Param("on_failed", request.OnFailed),
                new Param("on_bounced", request.OnBounced),
                new Param("on_suppressed", request.OnSuppressed),
                new Param("on_opened", request.OnOpened),
                new Param("on_clicked", request.OnClicked),
                new Param("on_suppression_created", request.OnSuppressionCreated),
                new Param("on_dns_error", request.OnDnsError),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedWebhooksResponse>(),
            GetWebhooksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Webhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing webhook. Omitted or null fields are unchanged.
    /// Omitted/null <c>domains</c> preserves associations, while <c>[]</c> clears the
    /// associations of a resulting-scoped webhook. Moving from global to
    /// scoped requires a non-empty <c>domains</c> array in the same request. Moving
    /// to global clears associations and ignores supplied domains.
    /// <para>
    /// A domain-scoped key must be authorized for the existing webhook and
    /// every newly supplied domain; changing to global requires
    /// <c>webhooks:write:all</c>.
    /// </para>
    /// <para>
    /// <b>Note:</b> The webhook secret is not updatable
    /// </para>
    /// </remarks>
    public Task<Webhook> UpdateWebhook(UpdateWebhookOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/webhooks/{webhook_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("webhook_id", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Webhook>(),
            UpdateWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Webhook"/> of <see cref="UpdateWebhookError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing webhook. Omitted or null fields are unchanged.
    /// Omitted/null <c>domains</c> preserves associations, while <c>[]</c> clears the
    /// associations of a resulting-scoped webhook. Moving from global to
    /// scoped requires a non-empty <c>domains</c> array in the same request. Moving
    /// to global clears associations and ignores supplied domains.
    /// <para>
    /// A domain-scoped key must be authorized for the existing webhook and
    /// every newly supplied domain; changing to global requires
    /// <c>webhooks:write:all</c>.
    /// </para>
    /// <para>
    /// <b>Note:</b> The webhook secret is not updatable
    /// </para>
    /// </remarks>
    public Task<ApiResult<Webhook, UpdateWebhookError>> UpdateWebhookAsResult(UpdateWebhookOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/webhooks/{webhook_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("webhook_id", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Webhook>(),
            UpdateWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);
}
