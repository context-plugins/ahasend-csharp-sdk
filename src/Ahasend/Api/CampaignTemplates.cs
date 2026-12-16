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
using Ahasend.Requests.CampaignTemplates;

namespace Ahasend.Api;

/// <summary>
/// Create, change, read and delete the account's campaign templates, the designs a campaign copies when it is made from one
/// </summary>
public sealed class CampaignTemplates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CampaignTemplates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignTemplate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCampaignTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a campaign template. A campaign template has no draft: what
    /// the request sets is what a campaign made from the template copies.
    /// <para>
    /// <c>content.mjml</c> makes an <c>advanced</c> campaign template and
    /// <c>content.html</c> an <c>html</c> one. A campaign template with neither must
    /// name its <c>editor</c>; without <c>content</c> it is created with an empty
    /// design, which the dashboard's editor opens. The editor never changes
    /// after create.
    /// </para>
    /// <para>
    /// MJML is compiled in strict mode, and HTML must use full <c>https://</c>
    /// URLs for its images and stylesheets: the API cannot upload files.
    /// </para>
    /// </remarks>
    public Task<CampaignTemplate> CreateCampaignTemplate(CreateCampaignTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaign-templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignTemplate>(),
            CreateCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CampaignTemplate"/> of <see cref="CreateCampaignTemplateError"/> instance.</returns>
    /// <remarks>
    /// Creates a campaign template. A campaign template has no draft: what
    /// the request sets is what a campaign made from the template copies.
    /// <para>
    /// <c>content.mjml</c> makes an <c>advanced</c> campaign template and
    /// <c>content.html</c> an <c>html</c> one. A campaign template with neither must
    /// name its <c>editor</c>; without <c>content</c> it is created with an empty
    /// design, which the dashboard's editor opens. The editor never changes
    /// after create.
    /// </para>
    /// <para>
    /// MJML is compiled in strict mode, and HTML must use full <c>https://</c>
    /// URLs for its images and stylesheets: the API cannot upload files.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CampaignTemplate, CreateCampaignTemplateError>> CreateCampaignTemplateAsResult(CreateCampaignTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaign-templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignTemplate>(),
            CreateCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCampaignTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a campaign template, as the dashboard does. Campaigns made
    /// from it keep their own copies, and a second delete answers 404.
    /// </remarks>
    public Task<SuccessResponse> DeleteCampaignTemplate(DeleteCampaignTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaign-templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteCampaignTemplateError"/> instance.</returns>
    /// <remarks>
    /// Deletes a campaign template, as the dashboard does. Campaigns made
    /// from it keep their own copies, and a second delete answers 404.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteCampaignTemplateError>> DeleteCampaignTemplateAsResult(DeleteCampaignTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaign-templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignTemplate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCampaignTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one of the account's campaign templates with its content. A
    /// transactional template's ID is not addressable here and answers 404.
    /// </remarks>
    public Task<CampaignTemplate> GetCampaignTemplate(GetCampaignTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaign-templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CampaignTemplate>(),
            GetCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CampaignTemplate"/> of <see cref="GetCampaignTemplateError"/> instance.</returns>
    /// <remarks>
    /// Returns one of the account's campaign templates with its content. A
    /// transactional template's ID is not addressable here and answers 404.
    /// </remarks>
    public Task<ApiResult<CampaignTemplate, GetCampaignTemplateError>> GetCampaignTemplateAsResult(GetCampaignTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaign-templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CampaignTemplate>(),
            GetCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaign Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedCampaignTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCampaignTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a cursor-paginated list of the account's campaign templates,
    /// newest first. Transactional templates are a different resource and
    /// never appear here. Each campaign template is listed without its
    /// <c>content</c>; Get Campaign Template returns it.
    /// </remarks>
    public Task<PaginatedCampaignTemplatesResponse> ListCampaignTemplates(ListCampaignTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaign-templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedCampaignTemplatesResponse>(),
            ListCampaignTemplatesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaign Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedCampaignTemplatesResponse"/> of <see cref="ListCampaignTemplatesError"/> instance.</returns>
    /// <remarks>
    /// Returns a cursor-paginated list of the account's campaign templates,
    /// newest first. Transactional templates are a different resource and
    /// never appear here. Each campaign template is listed without its
    /// <c>content</c>; Get Campaign Template returns it.
    /// </remarks>
    public Task<ApiResult<PaginatedCampaignTemplatesResponse, ListCampaignTemplatesError>> ListCampaignTemplatesAsResult(ListCampaignTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaign-templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedCampaignTemplatesResponse>(),
            ListCampaignTemplatesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignTemplate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Changes a campaign template's name, its content, or both. A field the
    /// request leaves out is neither changed nor checked. The change applies
    /// at once; campaigns already made from the template keep their own
    /// copies. A name or content equal to the stored one changes nothing, so
    /// the same request can be repeated safely. The editor never changes.
    /// <para>
    /// The design of a <c>simple</c> campaign template can be changed only in the
    /// dashboard: send only <c>content.text</c> for one. A design saved later in
    /// the dashboard, also from an editor opened before this request,
    /// replaces the design this request wrote.
    /// </para>
    /// </remarks>
    public Task<CampaignTemplate> UpdateCampaignTemplate(UpdateCampaignTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/campaign-templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignTemplate>(),
            UpdateCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CampaignTemplate"/> of <see cref="UpdateCampaignTemplateError"/> instance.</returns>
    /// <remarks>
    /// Changes a campaign template's name, its content, or both. A field the
    /// request leaves out is neither changed nor checked. The change applies
    /// at once; campaigns already made from the template keep their own
    /// copies. A name or content equal to the stored one changes nothing, so
    /// the same request can be repeated safely. The editor never changes.
    /// <para>
    /// The design of a <c>simple</c> campaign template can be changed only in the
    /// dashboard: send only <c>content.text</c> for one. A design saved later in
    /// the dashboard, also from an editor opened before this request,
    /// replaces the design this request wrote.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CampaignTemplate, UpdateCampaignTemplateError>> UpdateCampaignTemplateAsResult(UpdateCampaignTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/campaign-templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CampaignTemplate>(),
            UpdateCampaignTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
