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
using Ahasend.Requests.Contacts;

namespace Ahasend.Api;

/// <summary>
/// Read, create, update, batch upsert, and delete account-global contacts
/// </summary>
public sealed class Contacts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Contacts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch upsert contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchUpsertContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchUpsertContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Synchronously creates or updates one through 1,000 account-global
    /// contacts. Duplicate normalized emails all fail without application;
    /// deterministic record failures do not block valid records. Successful
    /// effects and the optional idempotency replay response commit atomically
    /// and use the ordinary 24-hour replay window. Malformed, empty, and
    /// over-cap request 400s are also deterministic and replayable. Reusing a
    /// key with a different method, resolved path, or semantic JSON payload
    /// returns 422. An identical keyed request replays the same status and a
    /// semantically equivalent JSON response.
    /// <para>
    /// Measured pacing guidance: batch size is a cap, not a throughput target.
    /// Measure end-to-end latency with representative data, submit the next
    /// synchronous batch only after the previous response, and reduce batch
    /// size or pace requests when latency grows. Honor 429 responses before
    /// continuing; the API makes no fixed throughput guarantee.
    /// </para>
    /// </remarks>
    public Task<BatchUpsertContactsResponse> BatchUpsertContacts(BatchUpsertContactsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/contacts/batch"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpsertContactsResponse>(),
            BatchUpsertContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch upsert contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchUpsertContactsResponse"/> of <see cref="BatchUpsertContactsError"/> instance.</returns>
    /// <remarks>
    /// Synchronously creates or updates one through 1,000 account-global
    /// contacts. Duplicate normalized emails all fail without application;
    /// deterministic record failures do not block valid records. Successful
    /// effects and the optional idempotency replay response commit atomically
    /// and use the ordinary 24-hour replay window. Malformed, empty, and
    /// over-cap request 400s are also deterministic and replayable. Reusing a
    /// key with a different method, resolved path, or semantic JSON payload
    /// returns 422. An identical keyed request replays the same status and a
    /// semantically equivalent JSON response.
    /// <para>
    /// Measured pacing guidance: batch size is a cap, not a throughput target.
    /// Measure end-to-end latency with representative data, submit the next
    /// synchronous batch only after the previous response, and reduce batch
    /// size or pace requests when latency grows. Honor 429 responses before
    /// continuing; the API makes no fixed throughput guarantee.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BatchUpsertContactsResponse, BatchUpsertContactsError>> BatchUpsertContactsAsResult(BatchUpsertContactsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/contacts/batch"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpsertContactsResponse>(),
            BatchUpsertContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Contact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates one account-global contact with no list membership. Email is
    /// trimmed and lowercased. Writable attributes must match the account's
    /// dashboard-managed definitions; validation, membership, and activity
    /// fields are response-only. The contact cannot be campaign-targeted until
    /// it is added to a list with the Lists endpoints. This operation does not
    /// read or change suppression records.
    /// <para>
    /// The optional <c>Idempotency-Key</c> follows the ordinary 24-hour v2 replay contract.
    /// Successful 201, controller-produced deterministic 400, and duplicate
    /// contact 409 outcomes are stored for 24 hours. An identical request
    /// replays the same status and semantically equivalent JSON body with
    /// <c>Idempotent-Replayed: true</c>. Authentication, authorization, rate-limit,
    /// payload-mismatch, and server-error responses are not stored. Reusing
    /// the key with a different method, resolved path, or semantic JSON payload
    /// returns 422.
    /// </para>
    /// </remarks>
    public Task<Contact> CreateContact(CreateContactOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/contacts"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Contact>(),
            CreateContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Contact"/> of <see cref="CreateContactError"/> instance.</returns>
    /// <remarks>
    /// Creates one account-global contact with no list membership. Email is
    /// trimmed and lowercased. Writable attributes must match the account's
    /// dashboard-managed definitions; validation, membership, and activity
    /// fields are response-only. The contact cannot be campaign-targeted until
    /// it is added to a list with the Lists endpoints. This operation does not
    /// read or change suppression records.
    /// <para>
    /// The optional <c>Idempotency-Key</c> follows the ordinary 24-hour v2 replay contract.
    /// Successful 201, controller-produced deterministic 400, and duplicate
    /// contact 409 outcomes are stored for 24 hours. An identical request
    /// replays the same status and semantically equivalent JSON body with
    /// <c>Idempotent-Replayed: true</c>. Authentication, authorization, rate-limit,
    /// payload-mismatch, and server-error responses are not stored. Reusing
    /// the key with a different method, resolved path, or semantic JSON payload
    /// returns 422.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Contact, CreateContactError>> CreateContactAsResult(CreateContactOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/contacts"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Contact>(),
            CreateContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permanently deletes one account-scoped contact. UUID-shaped path values
    /// resolve by ID; all other values resolve by trimmed, lowercased email;
    /// email identifiers must be percent-encoded exactly once as URL path
    /// segments.
    /// <para>
    /// This is destructive history removal. Running and paused workflow
    /// instances and their active jobs are cancelled, while the cancelled
    /// workflow rows and events remain for audit. The contact and its
    /// unsubscribe record, list memberships, campaign-recipient records, opens,
    /// and clicks are permanently removed by cascades. Complaint, permanent,
    /// and protected suppressions remain byte-for-byte unchanged. Prefer unsubscribe over
    /// delete when the intent is only to prevent marketing delivery.
    /// </para>
    /// </remarks>
    public Task<SuccessResponse> DeleteContact(DeleteContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteContactError"/> instance.</returns>
    /// <remarks>
    /// Permanently deletes one account-scoped contact. UUID-shaped path values
    /// resolve by ID; all other values resolve by trimmed, lowercased email;
    /// email identifiers must be percent-encoded exactly once as URL path
    /// segments.
    /// <para>
    /// This is destructive history removal. Running and paused workflow
    /// instances and their active jobs are cancelled, while the cancelled
    /// workflow rows and events remain for audit. The contact and its
    /// unsubscribe record, list memberships, campaign-recipient records, opens,
    /// and clicks are permanently removed by cascades. Complaint, permanent,
    /// and protected suppressions remain byte-for-byte unchanged. Prefer unsubscribe over
    /// delete when the intent is only to prevent marketing delivery.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteContactError>> DeleteContactAsResult(DeleteContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Contact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one account-scoped contact. UUID-shaped values resolve by ID;
    /// all other values resolve by trimmed, lowercased email. Email identifiers
    /// must be percent-encoded exactly once as URL path segments; pass a raw
    /// email to SDKs, including addresses such as <c>user+tag@example.com</c>.
    /// </remarks>
    public Task<Contact> GetContact(GetContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Contact>(),
            GetContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Contact"/> of <see cref="GetContactError"/> instance.</returns>
    /// <remarks>
    /// Returns one account-scoped contact. UUID-shaped values resolve by ID;
    /// all other values resolve by trimmed, lowercased email. Email identifiers
    /// must be percent-encoded exactly once as URL path segments; pass a raw
    /// email to SDKs, including addresses such as <c>user+tag@example.com</c>.
    /// </remarks>
    public Task<ApiResult<Contact, GetContactError>> GetContactAsResult(GetContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Contact>(),
            GetContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns account-global contacts in newest-first <c>(created_at, id)</c> order.
    /// <c>after</c> and <c>before</c> are mutually exclusive. Attribute values are
    /// recursive legacy JSON; they are intentionally broader than canonical
    /// values accepted by contact writes.
    /// </remarks>
    public Task<PaginatedContactsResponse> GetContacts(GetContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/contacts"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("email", request.Email),
                new Param("status", request.Status),
                new Param("subscribed", request.Subscribed),
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedContactsResponse>(),
            GetContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedContactsResponse"/> of <see cref="GetContactsError"/> instance.</returns>
    /// <remarks>
    /// Returns account-global contacts in newest-first <c>(created_at, id)</c> order.
    /// <c>after</c> and <c>before</c> are mutually exclusive. Attribute values are
    /// recursive legacy JSON; they are intentionally broader than canonical
    /// values accepted by contact writes.
    /// </remarks>
    public Task<ApiResult<PaginatedContactsResponse, GetContactsError>> GetContactsAsResult(GetContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/contacts"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("email", request.Email),
                new Param("status", request.Status),
                new Param("subscribed", request.Subscribed),
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedContactsResponse>(),
            GetContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Contact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially updates one account-scoped contact. UUID-shaped path values
    /// resolve by ID; all other values resolve by trimmed, lowercased email.
    /// Email identifiers must be percent-encoded exactly once as URL path
    /// segments. A null attribute member deletes that key; the other writable
    /// values remain canonical and dashboard-definition driven. Subscription
    /// changes are independent of suppression records.
    /// </remarks>
    public Task<Contact> UpdateContact(UpdateContactOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Contact>(),
            UpdateContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Contact"/> of <see cref="UpdateContactError"/> instance.</returns>
    /// <remarks>
    /// Partially updates one account-scoped contact. UUID-shaped path values
    /// resolve by ID; all other values resolve by trimmed, lowercased email.
    /// Email identifiers must be percent-encoded exactly once as URL path
    /// segments. A null attribute member deletes that key; the other writable
    /// values remain canonical and dashboard-definition driven. Subscription
    /// changes are independent of suppression records.
    /// </remarks>
    public Task<ApiResult<Contact, UpdateContactError>> UpdateContactAsResult(UpdateContactOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Contact>(),
            UpdateContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
