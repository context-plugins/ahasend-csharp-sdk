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
using Ahasend.Requests.Subaccounts;

namespace Ahasend.Api;

public sealed class Subaccounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Subaccounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSubAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new sub account under the parent account
    /// </remarks>
    public Task<SubAccount> CreateSubAccount(CreateSubAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubAccount>(),
            CreateSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SubAccount"/> of <see cref="CreateSubAccountError"/> instance.</returns>
    /// <remarks>
    /// Creates a new sub account under the parent account
    /// </remarks>
    public Task<ApiResult<SubAccount, CreateSubAccountError>> CreateSubAccountAsResult(CreateSubAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubAccount>(),
            CreateSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2AccountsSubAccountsApiKeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSubAccountApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an API key owned by the sub account. Parent credentials must belong to the parent account and include <c>sub-account-api-keys:write</c>; sub-account credentials cannot manage nested API keys. The returned <c>secret_key</c> authenticates as the child account and should be stored immediately.
    /// <para>
    /// Bootstrap example:
    /// 1. Create the sub account with <c>POST /v2/accounts/{account_id}/sub-accounts</c> and a unique <c>Idempotency-Key</c>.
    /// 2. Create the bootstrap child API key with this endpoint and a different unique <c>Idempotency-Key</c>.
    /// 3. Store the one-time <c>secret_key</c> from the <c>201</c> response. Exact idempotent replays within 5 minutes return the same <c>secret_key</c>.
    /// 4. Use that child secret with the child <c>sub_account_id</c> as the <c>account_id</c> on ordinary v2 routes.
    /// </para>
    /// </remarks>
    public Task<V2AccountsSubAccountsApiKeysResponse> CreateSubAccountApiKey(CreateSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V2AccountsSubAccountsApiKeysResponse>(),
            CreateSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="V2AccountsSubAccountsApiKeysResponse"/> of <see cref="CreateSubAccountApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Creates an API key owned by the sub account. Parent credentials must belong to the parent account and include <c>sub-account-api-keys:write</c>; sub-account credentials cannot manage nested API keys. The returned <c>secret_key</c> authenticates as the child account and should be stored immediately.
    /// <para>
    /// Bootstrap example:
    /// 1. Create the sub account with <c>POST /v2/accounts/{account_id}/sub-accounts</c> and a unique <c>Idempotency-Key</c>.
    /// 2. Create the bootstrap child API key with this endpoint and a different unique <c>Idempotency-Key</c>.
    /// 3. Store the one-time <c>secret_key</c> from the <c>201</c> response. Exact idempotent replays within 5 minutes return the same <c>secret_key</c>.
    /// 4. Use that child secret with the child <c>sub_account_id</c> as the <c>account_id</c> on ordinary v2 routes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<V2AccountsSubAccountsApiKeysResponse, CreateSubAccountApiKeyError>> CreateSubAccountApiKeyAsResult(CreateSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V2AccountsSubAccountsApiKeysResponse>(),
            CreateSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSubAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Soft-deletes a sub account under the parent account
    /// </remarks>
    public Task<SuccessResponse> DeleteSubAccount(DeleteSubAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteSubAccountError"/> instance.</returns>
    /// <remarks>
    /// Soft-deletes a sub account under the parent account
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteSubAccountError>> DeleteSubAccountAsResult(DeleteSubAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSubAccountApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an API key owned by a sub account.
    /// </remarks>
    public Task<SuccessResponse> DeleteSubAccountApiKey(DeleteSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys/{key_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("key_id", request.KeyId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteSubAccountApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Deletes an API key owned by a sub account.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteSubAccountApiKeyError>> DeleteSubAccountApiKeyAsResult(DeleteSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys/{key_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("key_id", request.KeyId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a specific sub account under the parent account
    /// </remarks>
    public Task<SubAccount> GetSubAccount(GetSubAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SubAccount>(),
            GetSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SubAccount"/> of <see cref="GetSubAccountError"/> instance.</returns>
    /// <remarks>
    /// Returns a specific sub account under the parent account
    /// </remarks>
    public Task<ApiResult<SubAccount, GetSubAccountError>> GetSubAccountAsResult(GetSubAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SubAccount>(),
            GetSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiKeyModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubAccountApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a specific API key owned by a sub account. The <c>secret_key</c> field is omitted from read responses.
    /// </remarks>
    public Task<ApiKeyModel> GetSubAccountApiKey(GetSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys/{key_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("key_id", request.KeyId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiKeyModel>(),
            GetSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiKeyModel"/> of <see cref="GetSubAccountApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Returns a specific API key owned by a sub account. The <c>secret_key</c> field is omitted from read responses.
    /// </remarks>
    public Task<ApiResult<ApiKeyModel, GetSubAccountApiKeyError>> GetSubAccountApiKeyAsResult(GetSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys/{key_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("key_id", request.KeyId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiKeyModel>(),
            GetSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sub-Account Usage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubAccountUsageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubAccountsUsageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns current billing-period usage and proportional allocated cost for the parent and active sub accounts
    /// </remarks>
    public Task<SubAccountUsageResponse> GetSubAccountsUsage(GetSubAccountsUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/usage"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SubAccountUsageResponse>(),
            GetSubAccountsUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sub-Account Usage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SubAccountUsageResponse"/> of <see cref="GetSubAccountsUsageError"/> instance.</returns>
    /// <remarks>
    /// Returns current billing-period usage and proportional allocated cost for the parent and active sub accounts
    /// </remarks>
    public Task<ApiResult<SubAccountUsageResponse, GetSubAccountsUsageError>> GetSubAccountsUsageAsResult(GetSubAccountsUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/usage"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SubAccountUsageResponse>(),
            GetSubAccountsUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sub-Account API Keys
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedApiKeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubAccountApiKeysError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a cursor-paginated list of API keys owned by a sub account. The <c>secret_key</c> field is omitted from list responses.
    /// </remarks>
    public Task<PaginatedApiKeysResponse> ListSubAccountApiKeys(ListSubAccountApiKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedApiKeysResponse>(),
            ListSubAccountApiKeysError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sub-Account API Keys
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedApiKeysResponse"/> of <see cref="ListSubAccountApiKeysError"/> instance.</returns>
    /// <remarks>
    /// Returns a cursor-paginated list of API keys owned by a sub account. The <c>secret_key</c> field is omitted from list responses.
    /// </remarks>
    public Task<ApiResult<PaginatedApiKeysResponse, ListSubAccountApiKeysError>> ListSubAccountApiKeysAsResult(ListSubAccountApiKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedApiKeysResponse>(),
            ListSubAccountApiKeysError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sub Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedSubAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubAccountsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a cursor-paginated list of sub accounts under the parent account. Soft-deleted sub accounts are not included; usage billed for sub accounts deleted during the current period is reported by the usage endpoint's <c>removed_sub_accounts</c> aggregate.
    /// </remarks>
    public Task<PaginatedSubAccountsResponse> ListSubAccounts(ListSubAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedSubAccountsResponse>(),
            ListSubAccountsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sub Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedSubAccountsResponse"/> of <see cref="ListSubAccountsError"/> instance.</returns>
    /// <remarks>
    /// Returns a cursor-paginated list of sub accounts under the parent account. Soft-deleted sub accounts are not included; usage billed for sub accounts deleted during the current period is reported by the usage endpoint's <c>removed_sub_accounts</c> aggregate.
    /// </remarks>
    public Task<ApiResult<PaginatedSubAccountsResponse, ListSubAccountsError>> ListSubAccountsAsResult(ListSubAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedSubAccountsResponse>(),
            ListSubAccountsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SuspendSubAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pauses sending on a sub account under the parent account. The status of the sub account becomes <c>suspended</c>.
    /// </remarks>
    public Task<SubAccount> SuspendSubAccount(SuspendSubAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/suspend"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubAccount>(),
            SuspendSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SubAccount"/> of <see cref="SuspendSubAccountError"/> instance.</returns>
    /// <remarks>
    /// Pauses sending on a sub account under the parent account. The status of the sub account becomes <c>suspended</c>.
    /// </remarks>
    public Task<ApiResult<SubAccount, SuspendSubAccountError>> SuspendSubAccountAsResult(SuspendSubAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/suspend"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubAccount>(),
            SuspendSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Unpause Sub Account Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Domain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UnpauseSubAccountDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lifts the pause on a domain of a sub account under the parent account, so that the domain can send again.
    /// The call is idempotent: if sending from the domain is not paused, it changes nothing and returns the domain.
    /// A change of the pause can take some minutes to apply to new email.
    /// </remarks>
    public Task<Domain> UnpauseSubAccountDomain(UnpauseSubAccountDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/domains/{domain}/unpause"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("domain", request.Domain),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Domain>(),
            UnpauseSubAccountDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Unpause Sub Account Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Domain"/> of <see cref="UnpauseSubAccountDomainError"/> instance.</returns>
    /// <remarks>
    /// Lifts the pause on a domain of a sub account under the parent account, so that the domain can send again.
    /// The call is idempotent: if sending from the domain is not paused, it changes nothing and returns the domain.
    /// A change of the pause can take some minutes to apply to new email.
    /// </remarks>
    public Task<ApiResult<Domain, UnpauseSubAccountDomainError>> UnpauseSubAccountDomainAsResult(UnpauseSubAccountDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/domains/{domain}/unpause"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("domain", request.Domain),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Domain>(),
            UnpauseSubAccountDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UnsuspendSubAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resumes sending on a paused sub account under the parent account
    /// </remarks>
    public Task<SubAccount> UnsuspendSubAccount(UnsuspendSubAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/unsuspend"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SubAccount>(),
            UnsuspendSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SubAccount"/> of <see cref="UnsuspendSubAccountError"/> instance.</returns>
    /// <remarks>
    /// Resumes sending on a paused sub account under the parent account
    /// </remarks>
    public Task<ApiResult<SubAccount, UnsuspendSubAccountError>> UnsuspendSubAccountAsResult(UnsuspendSubAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/unsuspend"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SubAccount>(),
            UnsuspendSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSubAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a sub account's editable settings
    /// </remarks>
    public Task<SubAccount> UpdateSubAccount(UpdateSubAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubAccount>(),
            UpdateSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Sub Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SubAccount"/> of <see cref="UpdateSubAccountError"/> instance.</returns>
    /// <remarks>
    /// Updates a sub account's editable settings
    /// </remarks>
    public Task<ApiResult<SubAccount, UpdateSubAccountError>> UpdateSubAccountAsResult(UpdateSubAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubAccount>(),
            UpdateSubAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiKeyModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSubAccountApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the label and scopes for an API key owned by a sub account. Updated scopes are validated against the child account.
    /// </remarks>
    public Task<ApiKeyModel> UpdateSubAccountApiKey(UpdateSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys/{key_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("key_id", request.KeyId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiKeyModel>(),
            UpdateSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Sub-Account API Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApiKeyModel"/> of <see cref="UpdateSubAccountApiKeyError"/> instance.</returns>
    /// <remarks>
    /// Updates the label and scopes for an API key owned by a sub account. Updated scopes are validated against the child account.
    /// </remarks>
    public Task<ApiResult<ApiKeyModel, UpdateSubAccountApiKeyError>> UpdateSubAccountApiKeyAsResult(UpdateSubAccountApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/sub-accounts/{sub_account_id}/api-keys/{key_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("sub_account_id", request.SubAccountId),
                new TemplateParam("key_id", request.KeyId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiKeyModel>(),
            UpdateSubAccountApiKeyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
