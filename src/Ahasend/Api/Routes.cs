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
using Ahasend.Requests.Routes;

namespace Ahasend.Api;

/// <summary>
/// Manage inbound email routing
/// </summary>
public sealed class Routes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Routes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatedRoute"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRouteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new route for inbound email routing. Authorization uses the
    /// domain in <c>recipient</c>: the global write role or its matching
    /// domain-specific write role is sufficient.
    /// </remarks>
    public Task<CreatedRoute> CreateRoute(CreateRouteOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/routes"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatedRoute>(),
            CreateRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatedRoute"/> of <see cref="CreateRouteError"/> instance.</returns>
    /// <remarks>
    /// Creates a new route for inbound email routing. Authorization uses the
    /// domain in <c>recipient</c>: the global write role or its matching
    /// domain-specific write role is sufficient.
    /// </remarks>
    public Task<ApiResult<CreatedRoute, CreateRouteError>> CreateRouteAsResult(CreateRouteOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/routes"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatedRoute>(),
            CreateRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRouteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a route. Access requires the global delete role or a delete role
    /// matching the route's recipient domain.
    /// </remarks>
    public Task<SuccessResponse> DeleteRoute(DeleteRouteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/routes/{route_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("route_id", request.RouteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteRouteError"/> instance.</returns>
    /// <remarks>
    /// Deletes a route. Access requires the global delete role or a delete role
    /// matching the route's recipient domain.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteRouteError>> DeleteRouteAsResult(DeleteRouteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/routes/{route_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("route_id", request.RouteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Route"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRouteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a specific route by ID. Access requires the global read role or
    /// a read role matching the route's recipient domain.
    /// </remarks>
    public Task<Route> GetRoute(GetRouteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/routes/{route_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("route_id", request.RouteId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Route>(),
            GetRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Route"/> of <see cref="GetRouteError"/> instance.</returns>
    /// <remarks>
    /// Returns a specific route by ID. Access requires the global read role or
    /// a read role matching the route's recipient domain.
    /// </remarks>
    public Task<ApiResult<Route, GetRouteError>> GetRouteAsResult(GetRouteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/routes/{route_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("route_id", request.RouteId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Route>(),
            GetRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Routes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedRoutesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRoutesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of routes for the account. A domain-scoped key must
    /// provide the matching <c>domain</c> query parameter; the global read role can
    /// list without that filter.
    /// </remarks>
    public Task<PaginatedRoutesResponse> GetRoutes(GetRoutesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/routes"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("domain", request.Domain),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedRoutesResponse>(),
            GetRoutesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Routes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedRoutesResponse"/> of <see cref="GetRoutesError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of routes for the account. A domain-scoped key must
    /// provide the matching <c>domain</c> query parameter; the global read role can
    /// list without that filter.
    /// </remarks>
    public Task<ApiResult<PaginatedRoutesResponse, GetRoutesError>> GetRoutesAsResult(GetRoutesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/routes"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("domain", request.Domain),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedRoutesResponse>(),
            GetRoutesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Route"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRouteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing route. A domain-scoped key must authorize the
    /// existing recipient domain and, when <c>recipient</c> changes, the new domain;
    /// <c>routes:write:all</c> satisfies both checks.
    /// </remarks>
    public Task<Route> UpdateRoute(UpdateRouteOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/routes/{route_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("route_id", request.RouteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Route>(),
            UpdateRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Route
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Route"/> of <see cref="UpdateRouteError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing route. A domain-scoped key must authorize the
    /// existing recipient domain and, when <c>recipient</c> changes, the new domain;
    /// <c>routes:write:all</c> satisfies both checks.
    /// </remarks>
    public Task<ApiResult<Route, UpdateRouteError>> UpdateRouteAsResult(UpdateRouteOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/routes/{route_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("route_id", request.RouteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Route>(),
            UpdateRouteError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);
}
