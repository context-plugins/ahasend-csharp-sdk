using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ahasend.Core;
using Ahasend.Core.Authentication;
using Ahasend.Core.Exceptions;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;
using Ahasend.Core.Request;
using Ahasend.Core.Response;
using Ahasend.Errors;
using Ahasend.Models;
using Ahasend.Requests.Statistics;

namespace Ahasend.Api;

/// <summary>
/// Access transactional email statistics
/// </summary>
public sealed class Statistics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Statistics(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Bounce Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BounceStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBounceStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns transactional bounce statistics grouped by classification
    /// <para>
    /// The global statistics role can query all sender domains. A
    /// domain-scoped key is limited to authorized domains and must authorize
    /// every comma-separated value supplied in <c>sender_domain</c>.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>from_time</c>: Filter statistics after this date (RFC3339 format)
    /// - <c>to_time</c>: Filter statistics before this date (RFC3339 format)
    /// - <c>sender_domain</c>: Filter by sender domain
    /// - <c>recipient_domains</c>: Filter by recipient domain
    /// - <c>tags</c>: Filter by tags (comma-separated)
    /// - <c>group_by</c>: Group by time period (hour, day, week, month)
    /// </para>
    /// </remarks>
    public Task<BounceStatisticsResponse> GetBounceStatistics(GetBounceStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/statistics/transactional/bounce"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("sender_domain", request.SenderDomain),
                new Param("recipient_domains", request.RecipientDomains),
                new Param("tags", request.Tags),
                new Param("group_by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BounceStatisticsResponse>(),
            GetBounceStatisticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Bounce Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BounceStatisticsResponse"/> of <see cref="GetBounceStatisticsError"/> instance.</returns>
    /// <remarks>
    /// Returns transactional bounce statistics grouped by classification
    /// <para>
    /// The global statistics role can query all sender domains. A
    /// domain-scoped key is limited to authorized domains and must authorize
    /// every comma-separated value supplied in <c>sender_domain</c>.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>from_time</c>: Filter statistics after this date (RFC3339 format)
    /// - <c>to_time</c>: Filter statistics before this date (RFC3339 format)
    /// - <c>sender_domain</c>: Filter by sender domain
    /// - <c>recipient_domains</c>: Filter by recipient domain
    /// - <c>tags</c>: Filter by tags (comma-separated)
    /// - <c>group_by</c>: Group by time period (hour, day, week, month)
    /// </para>
    /// </remarks>
    public Task<ApiResult<BounceStatisticsResponse, GetBounceStatisticsError>> GetBounceStatisticsAsResult(GetBounceStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/statistics/transactional/bounce"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("sender_domain", request.SenderDomain),
                new Param("recipient_domains", request.RecipientDomains),
                new Param("tags", request.Tags),
                new Param("group_by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BounceStatisticsResponse>(),
            GetBounceStatisticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Deliverability Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeliverabilityStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDeliverabilityStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns transactional deliverability statistics grouped by status
    /// <para>
    /// The global statistics role can query all sender domains. A
    /// domain-scoped key is limited to authorized domains and must authorize
    /// every comma-separated value supplied in <c>sender_domain</c>.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>from_time</c>: Filter statistics after this date (RFC3339 format)
    /// - <c>to_time</c>: Filter statistics before this date (RFC3339 format)
    /// - <c>sender_domain</c>: Filter by sender domain
    /// - <c>recipient_domains</c>: Filter by recipient domain
    /// - <c>tags</c>: Filter by tags (comma-separated)
    /// - <c>group_by</c>: Group by time period (hour, day, week, month)
    /// </para>
    /// </remarks>
    public Task<DeliverabilityStatisticsResponse> GetDeliverabilityStatistics(GetDeliverabilityStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/statistics/transactional/deliverability"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("sender_domain", request.SenderDomain),
                new Param("recipient_domains", request.RecipientDomains),
                new Param("tags", request.Tags),
                new Param("group_by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DeliverabilityStatisticsResponse>(),
            GetDeliverabilityStatisticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Deliverability Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeliverabilityStatisticsResponse"/> of <see cref="GetDeliverabilityStatisticsError"/> instance.</returns>
    /// <remarks>
    /// Returns transactional deliverability statistics grouped by status
    /// <para>
    /// The global statistics role can query all sender domains. A
    /// domain-scoped key is limited to authorized domains and must authorize
    /// every comma-separated value supplied in <c>sender_domain</c>.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>from_time</c>: Filter statistics after this date (RFC3339 format)
    /// - <c>to_time</c>: Filter statistics before this date (RFC3339 format)
    /// - <c>sender_domain</c>: Filter by sender domain
    /// - <c>recipient_domains</c>: Filter by recipient domain
    /// - <c>tags</c>: Filter by tags (comma-separated)
    /// - <c>group_by</c>: Group by time period (hour, day, week, month)
    /// </para>
    /// </remarks>
    public Task<ApiResult<DeliverabilityStatisticsResponse, GetDeliverabilityStatisticsError>> GetDeliverabilityStatisticsAsResult(GetDeliverabilityStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/statistics/transactional/deliverability"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("sender_domain", request.SenderDomain),
                new Param("recipient_domains", request.RecipientDomains),
                new Param("tags", request.Tags),
                new Param("group_by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DeliverabilityStatisticsResponse>(),
            GetDeliverabilityStatisticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Delivery Time Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeliveryTimeStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDeliveryTimeStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns transactional delivery time statistics grouped by recipient domain
    /// <para>
    /// The global statistics role can query all sender domains. A
    /// domain-scoped key is limited to authorized domains and must authorize
    /// every comma-separated value supplied in <c>sender_domain</c>.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>from_time</c>: Filter statistics after this date (RFC3339 format)
    /// - <c>to_time</c>: Filter statistics before this date (RFC3339 format)
    /// - <c>sender_domain</c>: Filter by sender domain
    /// - <c>recipient_domains</c>: Filter by recipient domains
    /// - <c>tags</c>: Filter by tags (comma-separated)
    /// - <c>group_by</c>: Group by time period (hour, day, week, month)
    /// </para>
    /// </remarks>
    public Task<DeliveryTimeStatisticsResponse> GetDeliveryTimeStatistics(GetDeliveryTimeStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/statistics/transactional/delivery-time"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("sender_domain", request.SenderDomain),
                new Param("recipient_domains", request.RecipientDomains),
                new Param("tags", request.Tags),
                new Param("group_by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DeliveryTimeStatisticsResponse>(),
            GetDeliveryTimeStatisticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Delivery Time Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeliveryTimeStatisticsResponse"/> of <see cref="GetDeliveryTimeStatisticsError"/> instance.</returns>
    /// <remarks>
    /// Returns transactional delivery time statistics grouped by recipient domain
    /// <para>
    /// The global statistics role can query all sender domains. A
    /// domain-scoped key is limited to authorized domains and must authorize
    /// every comma-separated value supplied in <c>sender_domain</c>.
    /// </para>
    /// <para>
    /// <b>Query Parameters:</b>
    /// - <c>from_time</c>: Filter statistics after this date (RFC3339 format)
    /// - <c>to_time</c>: Filter statistics before this date (RFC3339 format)
    /// - <c>sender_domain</c>: Filter by sender domain
    /// - <c>recipient_domains</c>: Filter by recipient domains
    /// - <c>tags</c>: Filter by tags (comma-separated)
    /// - <c>group_by</c>: Group by time period (hour, day, week, month)
    /// </para>
    /// </remarks>
    public Task<ApiResult<DeliveryTimeStatisticsResponse, GetDeliveryTimeStatisticsError>> GetDeliveryTimeStatisticsAsResult(GetDeliveryTimeStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/statistics/transactional/delivery-time"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("sender_domain", request.SenderDomain),
                new Param("recipient_domains", request.RecipientDomains),
                new Param("tags", request.Tags),
                new Param("group_by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DeliveryTimeStatisticsResponse>(),
            GetDeliveryTimeStatisticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);
}
