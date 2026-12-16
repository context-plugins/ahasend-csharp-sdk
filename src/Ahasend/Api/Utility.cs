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

namespace Ahasend.Api;

/// <summary>
/// Utility endpoints for health checks and diagnostics
/// </summary>
public sealed class Utility
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Utility(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Ping
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Health check endpoint that returns a simple pong response
    /// </remarks>
    public Task<SuccessResponse> Ping(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/ping"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            PingError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ping
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="PingError"/> instance.</returns>
    /// <remarks>
    /// Health check endpoint that returns a simple pong response
    /// </remarks>
    public Task<ApiResult<SuccessResponse, PingError>> PingAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/ping"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            PingError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
