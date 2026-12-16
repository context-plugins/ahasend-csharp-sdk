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
using Ahasend.Requests.SmtpCredentials;

namespace Ahasend.Api;

/// <summary>
/// Manage SMTP authentication credentials
/// </summary>
public sealed class SmtpCredentials
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SmtpCredentials(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create SMTP Credential
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatedSmtpCredential"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSmtpCredentialError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new SMTP credential for SMTP authentication. A <c>scoped</c>
    /// credential requires at least one domain and the key must have write
    /// permission for every supplied domain. A <c>global</c> credential requires
    /// <c>smtp-credentials:write:all</c>; supplied domains are accepted but ignored,
    /// and the response contains <c>domains: []</c>. SMTP credentials have no
    /// update endpoint.
    /// </remarks>
    public Task<CreatedSmtpCredential> CreateSmtpCredential(CreateSmtpCredentialOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatedSmtpCredential>(),
            CreateSmtpCredentialError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create SMTP Credential
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatedSmtpCredential"/> of <see cref="CreateSmtpCredentialError"/> instance.</returns>
    /// <remarks>
    /// Creates a new SMTP credential for SMTP authentication. A <c>scoped</c>
    /// credential requires at least one domain and the key must have write
    /// permission for every supplied domain. A <c>global</c> credential requires
    /// <c>smtp-credentials:write:all</c>; supplied domains are accepted but ignored,
    /// and the response contains <c>domains: []</c>. SMTP credentials have no
    /// update endpoint.
    /// </remarks>
    public Task<ApiResult<CreatedSmtpCredential, CreateSmtpCredentialError>> CreateSmtpCredentialAsResult(CreateSmtpCredentialOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatedSmtpCredential>(),
            CreateSmtpCredentialError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete SMTP Credential
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSmtpCredentialError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an SMTP credential. Access requires the global delete role or a
    /// delete role matching at least one associated domain.
    /// </remarks>
    public Task<SuccessResponse> DeleteSmtpCredential(DeleteSmtpCredentialRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials/{smtp_credential_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("smtp_credential_id", request.SmtpCredentialId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSmtpCredentialError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete SMTP Credential
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteSmtpCredentialError"/> instance.</returns>
    /// <remarks>
    /// Deletes an SMTP credential. Access requires the global delete role or a
    /// delete role matching at least one associated domain.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteSmtpCredentialError>> DeleteSmtpCredentialAsResult(DeleteSmtpCredentialRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials/{smtp_credential_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("smtp_credential_id", request.SmtpCredentialId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteSmtpCredentialError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get SMTP Credential
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SmtpCredential"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSmtpCredentialError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a specific SMTP credential by ID. Access requires the global
    /// read role or a read role matching at least one associated domain.
    /// </remarks>
    public Task<SmtpCredential> GetSmtpCredential(GetSmtpCredentialRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials/{smtp_credential_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("smtp_credential_id", request.SmtpCredentialId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SmtpCredential>(),
            GetSmtpCredentialError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get SMTP Credential
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SmtpCredential"/> of <see cref="GetSmtpCredentialError"/> instance.</returns>
    /// <remarks>
    /// Returns a specific SMTP credential by ID. Access requires the global
    /// read role or a read role matching at least one associated domain.
    /// </remarks>
    public Task<ApiResult<SmtpCredential, GetSmtpCredentialError>> GetSmtpCredentialAsResult(GetSmtpCredentialRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials/{smtp_credential_id}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("smtp_credential_id", request.SmtpCredentialId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SmtpCredential>(),
            GetSmtpCredentialError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get SMTP Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedSmtpCredentialsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSmtpCredentialsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of SMTP credentials for the account. The global read role
    /// sees all credentials; domain-scoped roles return credentials associated
    /// with at least one authorized domain.
    /// </remarks>
    public Task<PaginatedSmtpCredentialsResponse> GetSmtpCredentials(GetSmtpCredentialsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedSmtpCredentialsResponse>(),
            GetSmtpCredentialsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get SMTP Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedSmtpCredentialsResponse"/> of <see cref="GetSmtpCredentialsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of SMTP credentials for the account. The global read role
    /// sees all credentials; domain-scoped roles return credentials associated
    /// with at least one authorized domain.
    /// </remarks>
    public Task<ApiResult<PaginatedSmtpCredentialsResponse, GetSmtpCredentialsError>> GetSmtpCredentialsAsResult(GetSmtpCredentialsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/smtp-credentials"),
            [new TemplateParam("account_id", request.AccountId)],
            [new Param("limit", request.Limit), new Param("after", request.After), new Param("before", request.Before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedSmtpCredentialsResponse>(),
            GetSmtpCredentialsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);
}
