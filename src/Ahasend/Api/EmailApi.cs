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
using Ahasend.Requests.EmailApi;

namespace Ahasend.Api;

/// <summary>
/// APIs for sending emails
/// </summary>
public sealed class EmailApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EmailApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// AhaSend Send Emails
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessfulResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendEmailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// You can send emails to up to 100 recipients using this API at the same time.
    /// </remarks>
    public Task<SuccessfulResponse> SendEmail(SendEmailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAhaSendEmailApi("/email/send"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SuccessfulResponse>(),
            SendEmailError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// AhaSend Send Emails
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessfulResponse"/> of <see cref="SendEmailError"/> instance.</returns>
    /// <remarks>
    /// You can send emails to up to 100 recipients using this API at the same time.
    /// </remarks>
    public Task<ApiResult<SuccessfulResponse, SendEmailError>> SendEmailAsResult(SendEmailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAhaSendEmailApi("/email/send"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SuccessfulResponse>(),
            SendEmailError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
