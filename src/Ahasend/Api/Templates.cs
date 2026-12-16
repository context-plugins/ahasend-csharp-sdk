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
using Ahasend.Requests.Templates;

namespace Ahasend.Api;

/// <summary>
/// Create, change, publish and delete the account's transactional templates, and read them with their drafts, their published versions and the variables a send must supply
/// </summary>
public sealed class Templates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Templates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a transactional template. Its fields go to its draft, as a
    /// dashboard save does, so sends keep failing until it is published: pass
    /// <c>publish: true</c> to publish it in the same request, or call Publish
    /// Template.
    /// <para>
    /// <c>content.mjml</c> makes an <c>advanced</c> template and <c>content.html</c> an <c>html</c>
    /// template. A template with neither must name its <c>editor</c>. The editor never
    /// changes after create.
    /// </para>
    /// <para>
    /// MJML is compiled in strict mode, and HTML must use full <c>https://</c> URLs
    /// for its images and stylesheets: the API cannot upload files.
    /// </para>
    /// <para>
    /// A create with <c>publish: true</c> and nothing to publish is refused and
    /// creates nothing.
    /// </para>
    /// </remarks>
    public Task<Template> CreateTemplate(CreateTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Template>(),
            CreateTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Template"/> of <see cref="CreateTemplateError"/> instance.</returns>
    /// <remarks>
    /// Creates a transactional template. Its fields go to its draft, as a
    /// dashboard save does, so sends keep failing until it is published: pass
    /// <c>publish: true</c> to publish it in the same request, or call Publish
    /// Template.
    /// <para>
    /// <c>content.mjml</c> makes an <c>advanced</c> template and <c>content.html</c> an <c>html</c>
    /// template. A template with neither must name its <c>editor</c>. The editor never
    /// changes after create.
    /// </para>
    /// <para>
    /// MJML is compiled in strict mode, and HTML must use full <c>https://</c> URLs
    /// for its images and stylesheets: the API cannot upload files.
    /// </para>
    /// <para>
    /// A create with <c>publish: true</c> and nothing to publish is refused and
    /// creates nothing.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Template, CreateTemplateError>> CreateTemplateAsResult(CreateTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Template>(),
            CreateTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a transactional template, as the dashboard does. Sends of it fail
    /// from then on, and a second delete answers 404.
    /// </remarks>
    public Task<SuccessResponse> DeleteTemplate(DeleteTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteTemplateError"/> instance.</returns>
    /// <remarks>
    /// Deletes a transactional template, as the dashboard does. Sends of it fail
    /// from then on, and a second delete answers 404.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteTemplateError>> DeleteTemplateAsResult(DeleteTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Discard Template Draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DiscardTemplateDraftError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discards a template's draft, the changes saved in the dashboard or through
    /// the API that are not published yet. A template with no draft is answered
    /// as it is, so the request can be repeated safely.
    /// </remarks>
    public Task<Template> DiscardTemplateDraft(DiscardTemplateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/draft"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Template>(),
            DiscardTemplateDraftError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Discard Template Draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Template"/> of <see cref="DiscardTemplateDraftError"/> instance.</returns>
    /// <remarks>
    /// Discards a template's draft, the changes saved in the dashboard or through
    /// the API that are not published yet. A template with no draft is answered
    /// as it is, so the request can be repeated safely.
    /// </remarks>
    public Task<ApiResult<Template, DiscardTemplateDraftError>> DiscardTemplateDraftAsResult(DiscardTemplateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/draft"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Template>(),
            DiscardTemplateDraftError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one of the account's transactional templates: its published
    /// copy, which is what a send uses, with its content and the variable list
    /// a send has to satisfy. <c>has_draft</c> says whether changes are waiting to
    /// be published; Get Template Draft returns them. A campaign design's ID
    /// is not addressable here and answers 404.
    /// </remarks>
    public Task<Template> GetTemplate(GetTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Template>(),
            GetTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Template"/> of <see cref="GetTemplateError"/> instance.</returns>
    /// <remarks>
    /// Returns one of the account's transactional templates: its published
    /// copy, which is what a send uses, with its content and the variable list
    /// a send has to satisfy. <c>has_draft</c> says whether changes are waiting to
    /// be published; Get Template Draft returns them. A campaign design's ID
    /// is not addressable here and answers 404.
    /// </remarks>
    public Task<ApiResult<Template, GetTemplateError>> GetTemplateAsResult(GetTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Template>(),
            GetTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Template Draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TemplateDraft"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTemplateDraftError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a template's draft: the changes saved in the dashboard or
    /// through the API that are not published yet. Sends use the published
    /// copy, which Get Template returns, until the draft is published.
    /// <para>
    /// A template with no draft answers 404 <c>template has no draft</c>; its
    /// <c>has_draft</c> is false.
    /// </para>
    /// </remarks>
    public Task<TemplateDraft> GetTemplateDraft(GetTemplateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/draft"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplateDraft>(),
            GetTemplateDraftError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Template Draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TemplateDraft"/> of <see cref="GetTemplateDraftError"/> instance.</returns>
    /// <remarks>
    /// Returns a template's draft: the changes saved in the dashboard or
    /// through the API that are not published yet. Sends use the published
    /// copy, which Get Template returns, until the draft is published.
    /// <para>
    /// A template with no draft answers 404 <c>template has no draft</c>; its
    /// <c>has_draft</c> is false.
    /// </para>
    /// </remarks>
    public Task<ApiResult<TemplateDraft, GetTemplateDraftError>> GetTemplateDraftAsResult(GetTemplateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/draft"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplateDraft>(),
            GetTemplateDraftError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TemplateVersionDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one published version of a template with its content.
    /// </remarks>
    public Task<TemplateVersionDetail> GetTemplateVersion(GetTemplateVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/versions/{version_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("template_id", request.TemplateId),
                new TemplateParam("version_id", request.VersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplateVersionDetail>(),
            GetTemplateVersionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TemplateVersionDetail"/> of <see cref="GetTemplateVersionError"/> instance.</returns>
    /// <remarks>
    /// Returns one published version of a template with its content.
    /// </remarks>
    public Task<ApiResult<TemplateVersionDetail, GetTemplateVersionError>> GetTemplateVersionAsResult(GetTemplateVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/versions/{version_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("template_id", request.TemplateId),
                new TemplateParam("version_id", request.VersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplateVersionDetail>(),
            GetTemplateVersionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Template Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TemplateVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTemplateVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a template's published versions, newest first, without their
    /// content. Every publish of a draft makes a version. A template keeps its
    /// 50 most recent versions, so the list is not paginated. Get Template
    /// Version returns one version with its content.
    /// </remarks>
    public Task<TemplateVersionsResponse> ListTemplateVersions(ListTemplateVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/versions"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplateVersionsResponse>(),
            ListTemplateVersionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Template Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TemplateVersionsResponse"/> of <see cref="ListTemplateVersionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a template's published versions, newest first, without their
    /// content. Every publish of a draft makes a version. A template keeps its
    /// 50 most recent versions, so the list is not paginated. Get Template
    /// Version returns one version with its content.
    /// </remarks>
    public Task<ApiResult<TemplateVersionsResponse, ListTemplateVersionsError>> ListTemplateVersionsAsResult(ListTemplateVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/versions"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplateVersionsResponse>(),
            ListTemplateVersionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a cursor-paginated list of the account's transactional
    /// templates, newest first. Campaign designs are a different resource and
    /// never appear here. Each template is listed without its <c>content</c>; Get
    /// Template returns it.
    /// <para>
    /// A template with no design yet is listed like any other; whether it can
    /// be sent is the send's answer, not this one.
    /// </para>
    /// </remarks>
    public Task<PaginatedTemplatesResponse> ListTemplates(ListTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedTemplatesResponse>(),
            ListTemplatesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedTemplatesResponse"/> of <see cref="ListTemplatesError"/> instance.</returns>
    /// <remarks>
    /// Returns a cursor-paginated list of the account's transactional
    /// templates, newest first. Campaign designs are a different resource and
    /// never appear here. Each template is listed without its <c>content</c>; Get
    /// Template returns it.
    /// <para>
    /// A template with no design yet is listed like any other; whether it can
    /// be sent is the send's answer, not this one.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaginatedTemplatesResponse, ListTemplatesError>> ListTemplatesAsResult(ListTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedTemplatesResponse>(),
            ListTemplatesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Publish Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublishTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Publishes a template's draft, so sends use it, and keeps it as a new
    /// version. The whole draft is published, including changes made in the
    /// dashboard. A template with no draft has nothing to publish and is answered
    /// as it is when its published copy has a body, so the request can be
    /// repeated safely.
    /// <para>
    /// The operation takes no request body; one sent is ignored.
    /// </para>
    /// </remarks>
    public Task<Template> PublishTemplate(PublishTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/publish"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Template>(),
            PublishTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Publish Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Template"/> of <see cref="PublishTemplateError"/> instance.</returns>
    /// <remarks>
    /// Publishes a template's draft, so sends use it, and keeps it as a new
    /// version. The whole draft is published, including changes made in the
    /// dashboard. A template with no draft has nothing to publish and is answered
    /// as it is when its published copy has a body, so the request can be
    /// repeated safely.
    /// <para>
    /// The operation takes no request body; one sent is ignored.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Template, PublishTemplateError>> PublishTemplateAsResult(PublishTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/publish"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Template>(),
            PublishTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restore Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RestoreTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Restores a published version into the template's draft. With
    /// <c>publish: true</c> the draft is then published, as Publish Template does;
    /// a version the publish checks refuse is refused before the restore, and
    /// the draft is left as it was.
    /// </remarks>
    public Task<Template> RestoreTemplateVersion(RestoreTemplateVersionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/versions/{version_id}/restore"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("template_id", request.TemplateId),
                new TemplateParam("version_id", request.VersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Template>(),
            RestoreTemplateVersionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restore Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Template"/> of <see cref="RestoreTemplateVersionError"/> instance.</returns>
    /// <remarks>
    /// Restores a published version into the template's draft. With
    /// <c>publish: true</c> the draft is then published, as Publish Template does;
    /// a version the publish checks refuse is refused before the restore, and
    /// the draft is left as it was.
    /// </remarks>
    public Task<ApiResult<Template, RestoreTemplateVersionError>> RestoreTemplateVersionAsResult(RestoreTemplateVersionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}/versions/{version_id}/restore"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("template_id", request.TemplateId),
                new TemplateParam("version_id", request.VersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Template>(),
            RestoreTemplateVersionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Template"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Changes a transactional template. Every field but <c>name</c> goes to the
    /// template's draft, the same draft the dashboard edits, and sends use the
    /// published copy until the draft is published: pass <c>publish: true</c>, or call
    /// Publish Template. A publish publishes the whole draft, including changes
    /// made in the dashboard. A draft that ends up equal to the published copy is
    /// not kept, and a request that changes nothing changes nothing, so the same
    /// request can be repeated safely.
    /// <para>
    /// <c>name</c> is not drafted: it changes when the request succeeds, as its last
    /// step. A field the request leaves out is neither changed nor checked,
    /// apart from a custom text kept beside a new design (see
    /// <c>TemplateContentInput</c>).
    /// </para>
    /// <para>
    /// When the template changes in the dashboard or through another request
    /// while this one writes it, the request applies its fields again over the
    /// new draft. It answers 503 when that keeps happening; retry it.
    /// </para>
    /// </remarks>
    public Task<Template> UpdateTemplate(UpdateTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Template>(),
            UpdateTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Template"/> of <see cref="UpdateTemplateError"/> instance.</returns>
    /// <remarks>
    /// Changes a transactional template. Every field but <c>name</c> goes to the
    /// template's draft, the same draft the dashboard edits, and sends use the
    /// published copy until the draft is published: pass <c>publish: true</c>, or call
    /// Publish Template. A publish publishes the whole draft, including changes
    /// made in the dashboard. A draft that ends up equal to the published copy is
    /// not kept, and a request that changes nothing changes nothing, so the same
    /// request can be repeated safely.
    /// <para>
    /// <c>name</c> is not drafted: it changes when the request succeeds, as its last
    /// step. A field the request leaves out is neither changed nor checked,
    /// apart from a custom text kept beside a new design (see
    /// <c>TemplateContentInput</c>).
    /// </para>
    /// <para>
    /// When the template changes in the dashboard or through another request
    /// while this one writes it, the request applies its fields again over the
    /// new draft. It answers 503 when that keeps happening; retry it.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Template, UpdateTemplateError>> UpdateTemplateAsResult(UpdateTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/templates/{template_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("template_id", request.TemplateId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Template>(),
            UpdateTemplateError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
