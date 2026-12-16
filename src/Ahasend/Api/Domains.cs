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
using Ahasend.Requests.Domains;

namespace Ahasend.Api;

/// <summary>
/// Manage sending domains
/// </summary>
public sealed class Domains
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Domains(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Check Domain DNS
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Domain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckDomainDnsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Triggers a DNS validation check for the domain. If the domain was checked within the last 60 seconds, the cached validation result is returned instead of performing a fresh lookup.
    /// </remarks>
    public Task<Domain> CheckDomainDns(CheckDomainDnsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}/check-dns"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Domain>(),
            CheckDomainDnsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check Domain DNS
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Domain"/> of <see cref="CheckDomainDnsError"/> instance.</returns>
    /// <remarks>
    /// Triggers a DNS validation check for the domain. If the domain was checked within the last 60 seconds, the cached validation result is returned instead of performing a fresh lookup.
    /// </remarks>
    public Task<ApiResult<Domain, CheckDomainDnsError>> CheckDomainDnsAsResult(CheckDomainDnsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}/check-dns"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Domain>(),
            CheckDomainDnsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Domain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new domain
    /// </remarks>
    public Task<Domain> CreateDomain(CreateDomainOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/domains"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Domain>(),
            CreateDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Domain"/> of <see cref="CreateDomainError"/> instance.</returns>
    /// <remarks>
    /// Creates a new domain
    /// </remarks>
    public Task<ApiResult<Domain, CreateDomainError>> CreateDomainAsResult(CreateDomainOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/domains"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Domain>(),
            CreateDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a domain
    /// </remarks>
    public Task<SuccessResponse> DeleteDomain(DeleteDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteDomainError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteDomainError"/> instance.</returns>
    /// <remarks>
    /// Deletes a domain
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteDomainError>> DeleteDomainAsResult(DeleteDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteDomainError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Domain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a specific domain by name
    /// </remarks>
    public Task<Domain> GetDomain(GetDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Domain>(),
            GetDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Domain"/> of <see cref="GetDomainError"/> instance.</returns>
    /// <remarks>
    /// Returns a specific domain by name
    /// </remarks>
    public Task<ApiResult<Domain, GetDomainError>> GetDomainAsResult(GetDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Domain>(),
            GetDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedDomainsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDomainsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of domains for the account
    /// </remarks>
    public Task<PaginatedDomainsResponse> GetDomains(GetDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/domains"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("dns_valid", request.DnsValid),
                new Param("sending_type", request.SendingType),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedDomainsResponse>(),
            GetDomainsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedDomainsResponse"/> of <see cref="GetDomainsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of domains for the account
    /// </remarks>
    public Task<ApiResult<PaginatedDomainsResponse, GetDomainsError>> GetDomainsAsResult(GetDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/domains"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("dns_valid", request.DnsValid),
                new Param("sending_type", request.SendingType),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedDomainsResponse>(),
            GetDomainsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Domain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates DNS domain settings such as custom subdomains and DKIM rotation interval.
    /// </remarks>
    public Task<Domain> UpdateDomain(UpdateDomainOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Domain>(),
            UpdateDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Domain"/> of <see cref="UpdateDomainError"/> instance.</returns>
    /// <remarks>
    /// Updates DNS domain settings such as custom subdomains and DKIM rotation interval.
    /// </remarks>
    public Task<ApiResult<Domain, UpdateDomainError>> UpdateDomainAsResult(UpdateDomainOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/domains/{domain}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("domain", request.Domain)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Domain>(),
            UpdateDomainError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
