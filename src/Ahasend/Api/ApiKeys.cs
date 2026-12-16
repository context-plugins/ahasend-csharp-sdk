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
using Ahasend.Requests.ApiKeys;

namespace Ahasend.Api;

/// <summary>
/// Manage API keys for authentication and access control
/// </summary>
public sealed class ApiKeys
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ApiKeys(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2AccountsApiKeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new API key with the specified scopes
    /// </remarks>
    public Task<V2AccountsApiKeysResponse> CreateApiKey(CreateApiKeyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/api-keys"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V2AccountsApiKeysResponse>(),
            CreateApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="V2AccountsApiKeysResponse"/> of <see cref="CreateApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Creates a new API key with the specified scopes
    /// </remarks>
    public Task<ApiResult<V2AccountsApiKeysResponse, CreateApiKeyError>> CreateApiKeyAsResult(CreateApiKeyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/api-keys"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V2AccountsApiKeysResponse>(),
            CreateApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an API key
    /// </remarks>
    public Task<SuccessResponse> DeleteApiKey(DeleteApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/api-keys/{key_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("key_id", request.KeyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Deletes an API key
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteApiKeyError>> DeleteApiKeyAsResult(DeleteApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/api-keys/{key_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("key_id", request.KeyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiKeyModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a specific API key by ID
    /// </remarks>
    public Task<ApiKeyModel> GetApiKey(GetApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/api-keys/{key_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("key_id", request.KeyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiKeyModel>(),
            GetApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiKeyModel"/> of <see cref="GetApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Returns a specific API key by ID
    /// </remarks>
    public Task<ApiResult<ApiKeyModel, GetApiKeyError>> GetApiKeyAsResult(GetApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/api-keys/{key_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("key_id", request.KeyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiKeyModel>(),
            GetApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get API Keys
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedApiKeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiKeysError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of API keys for the account
    /// </remarks>
    public Task<PaginatedApiKeysResponse> GetApiKeys(GetApiKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/api-keys"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedApiKeysResponse>(),
            GetApiKeysError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get API Keys
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedApiKeysResponse"/> of <see cref="GetApiKeysError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of API keys for the account
    /// </remarks>
    public Task<ApiResult<PaginatedApiKeysResponse, GetApiKeysError>> GetApiKeysAsResult(GetApiKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/api-keys"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedApiKeysResponse>(),
            GetApiKeysError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiKeyModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing API key's label and scopes
    /// </remarks>
    public Task<ApiKeyModel> UpdateApiKey(UpdateApiKeyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/api-keys/{key_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("key_id", request.KeyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiKeyModel>(),
            UpdateApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiKeyModel"/> of <see cref="UpdateApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing API key's label and scopes
    /// </remarks>
    public Task<ApiResult<ApiKeyModel, UpdateApiKeyError>> UpdateApiKeyAsResult(UpdateApiKeyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/api-keys/{key_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("key_id", request.KeyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiKeyModel>(),
            UpdateApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
