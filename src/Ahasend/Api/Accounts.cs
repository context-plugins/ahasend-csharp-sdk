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
using Ahasend.Requests.Accounts;

namespace Ahasend.Api;

/// <summary>
/// Manage account settings and members
/// </summary>
public sealed class Accounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Accounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Account Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UserAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddAccountMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a new member to the account
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - <c>email</c> must be a valid email address
    /// - <c>role</c> must be one of: Administrator, Developer, Analyst, Billing Manager
    /// </para>
    /// </remarks>
    public Task<UserAccount> AddAccountMember(AddAccountMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/members"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UserAccount>(),
            AddAccountMemberError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Account Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UserAccount"/> of <see cref="AddAccountMemberError"/> instance.</returns>
    /// <remarks>
    /// Adds a new member to the account
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - <c>email</c> must be a valid email address
    /// - <c>role</c> must be one of: Administrator, Developer, Analyst, Billing Manager
    /// </para>
    /// </remarks>
    public Task<ApiResult<UserAccount, AddAccountMemberError>> AddAccountMemberAsResult(AddAccountMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/members"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UserAccount>(),
            AddAccountMemberError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns account information
    /// </remarks>
    public Task<Account> GetAccount(GetAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Account>(),
            GetAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Account"/> of <see cref="GetAccountError"/> instance.</returns>
    /// <remarks>
    /// Returns account information
    /// </remarks>
    public Task<ApiResult<Account, GetAccountError>> GetAccountAsResult(GetAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Account>(),
            GetAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Account Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountMembersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of account members
    /// </remarks>
    public Task<AccountMembersResponse> GetAccountMembers(GetAccountMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/members"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountMembersResponse>(),
            GetAccountMembersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Account Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AccountMembersResponse"/> of <see cref="GetAccountMembersError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of account members
    /// </remarks>
    public Task<ApiResult<AccountMembersResponse, GetAccountMembersError>> GetAccountMembersAsResult(GetAccountMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/members"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountMembersResponse>(),
            GetAccountMembersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Account Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveAccountMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a member from the account
    /// <para>
    /// <b>Restrictions:</b>
    /// - You cannot delete yourself
    /// - You cannot delete the account owner
    /// </para>
    /// </remarks>
    public Task<SuccessResponse> RemoveAccountMember(RemoveAccountMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/members/{user_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("user_id", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            RemoveAccountMemberError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Account Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="RemoveAccountMemberError"/> instance.</returns>
    /// <remarks>
    /// Removes a member from the account
    /// <para>
    /// <b>Restrictions:</b>
    /// - You cannot delete yourself
    /// - You cannot delete the account owner
    /// </para>
    /// </remarks>
    public Task<ApiResult<SuccessResponse, RemoveAccountMemberError>> RemoveAccountMemberAsResult(RemoveAccountMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/members/{user_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("user_id", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            RemoveAccountMemberError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates account settings
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - <c>name</c> must be maximum 255 characters
    /// - <c>website</c> must be a domain such as <c>acme.com</c>, or an http(s) URL such as <c>https://acme.com</c>; it is stored as the host, so <c>https://acme.com/team</c> is read back as <c>acme.com</c>. Maximum 255 characters
    /// - <c>message_metadata_retention</c> must be between 1 and 30 days
    /// - <c>message_data_retention</c> must be between 0 and 30 days
    /// </para>
    /// </remarks>
    public Task<Account> UpdateAccount(UpdateAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            UpdateAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Account"/> of <see cref="UpdateAccountError"/> instance.</returns>
    /// <remarks>
    /// Updates account settings
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - <c>name</c> must be maximum 255 characters
    /// - <c>website</c> must be a domain such as <c>acme.com</c>, or an http(s) URL such as <c>https://acme.com</c>; it is stored as the host, so <c>https://acme.com/team</c> is read back as <c>acme.com</c>. Maximum 255 characters
    /// - <c>message_metadata_retention</c> must be between 1 and 30 days
    /// - <c>message_data_retention</c> must be between 0 and 30 days
    /// </para>
    /// </remarks>
    public Task<ApiResult<Account, UpdateAccountError>> UpdateAccountAsResult(UpdateAccountOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            UpdateAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
