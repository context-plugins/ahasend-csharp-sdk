using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ahasend.Core;
using Ahasend.Core.Exceptions;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Core.Request;
using Ahasend.Core.Response;
using Ahasend.Errors;
using Ahasend.Models;
using Ahasend.Requests.Suppressions;

namespace Ahasend.Api;

/// <summary>
/// Manage email suppressions
/// </summary>
public sealed class Suppressions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Suppressions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Suppression
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSuppressionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSuppressionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new suppression for an email address
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - <c>email</c> must be a valid email address
    /// - <c>expires_at</c> must be in RFC3339 format
    /// - <c>domain</c> is optional - if not provided, applies to all account domains
    /// </para>
    /// </remarks>
    public Task<CreateSuppressionResponse> CreateSuppression(CreateSuppressionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/suppressions"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSuppressionResponse>(),
            CreateSuppressionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Suppression
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSuppressionResponse"/> of <see cref="CreateSuppressionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new suppression for an email address
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - <c>email</c> must be a valid email address
    /// - <c>expires_at</c> must be in RFC3339 format
    /// - <c>domain</c> is optional - if not provided, applies to all account domains
    /// </para>
    /// </remarks>
    public Task<ApiResult<CreateSuppressionResponse, CreateSuppressionError>> CreateSuppressionAsResult(CreateSuppressionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/suppressions"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSuppressionResponse>(),
            CreateSuppressionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete All Suppressions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAllSuppressionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the account's suppressions, except protected ones. A suppression is
    /// protected when the recipient made the decision themselves, by unsubscribing or by
    /// reporting the message as spam; those are kept. The response message reports how
    /// many were kept when any were.
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>domain</c>: Optional domain filter to delete suppressions for specific domain only
    /// </para>
    /// </remarks>
    public Task<SuccessResponse> DeleteAllSuppressions(DeleteAllSuppressionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/suppressions/all"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("domain", request.Domain)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteAllSuppressionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete All Suppressions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteAllSuppressionsError"/> instance.</returns>
    /// <remarks>
    /// Deletes the account's suppressions, except protected ones. A suppression is
    /// protected when the recipient made the decision themselves, by unsubscribing or by
    /// reporting the message as spam; those are kept. The response message reports how
    /// many were kept when any were.
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>domain</c>: Optional domain filter to delete suppressions for specific domain only
    /// </para>
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteAllSuppressionsError>> DeleteAllSuppressionsAsResult(DeleteAllSuppressionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/suppressions/all"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("domain", request.Domain)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteAllSuppressionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Suppression
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSuppressionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes suppressions for an email address
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>email</c>: Required email address to delete from suppression list
    /// - <c>domain</c>: Optional domain filter to delete suppressions for specific domain only
    /// </para>
    /// </remarks>
    public Task<SuccessResponse> DeleteSuppression(DeleteSuppressionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/suppressions"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("email", request.Email), new Param("domain", request.Domain)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSuppressionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Suppression
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteSuppressionError"/> instance.</returns>
    /// <remarks>
    /// Deletes suppressions for an email address
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>email</c>: Required email address to delete from suppression list
    /// - <c>domain</c>: Optional domain filter to delete suppressions for specific domain only
    /// </para>
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteSuppressionError>> DeleteSuppressionAsResult(DeleteSuppressionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/suppressions"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("email", request.Email), new Param("domain", request.Domain)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSuppressionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Suppressions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedSuppressionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSuppressionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of suppressions for the account
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>domain</c>: Filter by domain (optional)
    /// - <c>email</c>: Filter by email (optional)
    /// - <c>from_time</c>: Filter suppressions created after this time (RFC3339 format, optional)
    /// - <c>to_time</c>: Filter suppressions created before this time (RFC3339 format, optional)
    /// - <c>limit</c>: Maximum number of items to return (1-100, default: 100)
    /// - <c>after</c>: Pagination cursor for the next page
    /// - <c>before</c>: Pagination cursor for the previous page
    /// </para>
    /// </remarks>
    public Task<PaginatedSuppressionsResponse> GetSuppressions(GetSuppressionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/suppressions"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("domain", request.Domain),
                new Param("email", request.Email),
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedSuppressionsResponse>(),
            GetSuppressionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Suppressions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedSuppressionsResponse"/> of <see cref="GetSuppressionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of suppressions for the account
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>domain</c>: Filter by domain (optional)
    /// - <c>email</c>: Filter by email (optional)
    /// - <c>from_time</c>: Filter suppressions created after this time (RFC3339 format, optional)
    /// - <c>to_time</c>: Filter suppressions created before this time (RFC3339 format, optional)
    /// - <c>limit</c>: Maximum number of items to return (1-100, default: 100)
    /// - <c>after</c>: Pagination cursor for the next page
    /// - <c>before</c>: Pagination cursor for the previous page
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaginatedSuppressionsResponse, GetSuppressionsError>> GetSuppressionsAsResult(GetSuppressionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/suppressions"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("domain", request.Domain),
                new Param("email", request.Email),
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedSuppressionsResponse>(),
            GetSuppressionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
