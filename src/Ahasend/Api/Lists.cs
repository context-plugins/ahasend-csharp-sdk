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
using Ahasend.Requests.Lists;

namespace Ahasend.Api;

/// <summary>
/// Manage contact lists and the contacts on them
/// </summary>
public sealed class Lists
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Lists(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch add contacts to a list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchAddListContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchAddListContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Synchronously adds one through 1,000 existing contacts to one list.
    /// This operation only ever inserts: an entry whose membership already
    /// exists is reported <c>already_member</c> and the stored row is left exactly
    /// as it stands, whatever its status, so bulk work can never erase an
    /// unsubscribe. A membership it creates is <c>confirmed</c>. No contact is
    /// created, and an entry naming nobody in this account is reported
    /// <c>not_found</c>.
    /// <para>
    /// One malformed entry does not cost the others their result. An entry is
    /// reported <c>invalid</c> when it is not an object, names neither or both of
    /// <c>email</c> and <c>id</c>, carries any other property, holds an <c>id</c> that is
    /// not a string or not a UUID, or an <c>email</c> that is not a string or fails
    /// the validation contact writes apply, or repeats an identifier another
    /// entry already used. Duplicates are
    /// counted on the normalized identifier, so <c>A@x.com</c> and <c>a@x.com</c> are
    /// one identifier and both entries fail. A contact named twice by
    /// different kinds of identifier is settled by payload order: the earliest
    /// position that would create the membership takes <c>added</c>, and every
    /// later one takes <c>already_member</c>. An unknown property beside <c>data</c> is
    /// still a 400 for the whole request.
    /// </para>
    /// <para>
    /// The memberships and the optional idempotency replay response commit
    /// atomically and use the ordinary 24-hour replay window. Every status
    /// this operation's handler produces is stored and replayable: the 200,
    /// the 404 for a list that is not there, and each of the 400s below.
    /// Reusing a key with a different method, resolved path, or semantic JSON
    /// payload returns 422. An identical keyed request replays the same status
    /// and a semantically equivalent JSON response.
    /// </para>
    /// <para>
    /// Measured pacing guidance: batch size is a cap, not a throughput target.
    /// Measure end-to-end latency with representative data, submit the next
    /// synchronous batch only after the previous response, and reduce batch
    /// size or pace requests when latency grows. Honor 429 responses before
    /// continuing; the API makes no fixed throughput guarantee.
    /// </para>
    /// </remarks>
    public Task<BatchAddListContactsResponse> BatchAddListContacts(BatchAddListContactsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts/batch"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAddListContactsResponse>(),
            BatchAddListContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch add contacts to a list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchAddListContactsResponse"/> of <see cref="BatchAddListContactsError"/> instance.</returns>
    /// <remarks>
    /// Synchronously adds one through 1,000 existing contacts to one list.
    /// This operation only ever inserts: an entry whose membership already
    /// exists is reported <c>already_member</c> and the stored row is left exactly
    /// as it stands, whatever its status, so bulk work can never erase an
    /// unsubscribe. A membership it creates is <c>confirmed</c>. No contact is
    /// created, and an entry naming nobody in this account is reported
    /// <c>not_found</c>.
    /// <para>
    /// One malformed entry does not cost the others their result. An entry is
    /// reported <c>invalid</c> when it is not an object, names neither or both of
    /// <c>email</c> and <c>id</c>, carries any other property, holds an <c>id</c> that is
    /// not a string or not a UUID, or an <c>email</c> that is not a string or fails
    /// the validation contact writes apply, or repeats an identifier another
    /// entry already used. Duplicates are
    /// counted on the normalized identifier, so <c>A@x.com</c> and <c>a@x.com</c> are
    /// one identifier and both entries fail. A contact named twice by
    /// different kinds of identifier is settled by payload order: the earliest
    /// position that would create the membership takes <c>added</c>, and every
    /// later one takes <c>already_member</c>. An unknown property beside <c>data</c> is
    /// still a 400 for the whole request.
    /// </para>
    /// <para>
    /// The memberships and the optional idempotency replay response commit
    /// atomically and use the ordinary 24-hour replay window. Every status
    /// this operation's handler produces is stored and replayable: the 200,
    /// the 404 for a list that is not there, and each of the 400s below.
    /// Reusing a key with a different method, resolved path, or semantic JSON
    /// payload returns 422. An identical keyed request replays the same status
    /// and a semantically equivalent JSON response.
    /// </para>
    /// <para>
    /// Measured pacing guidance: batch size is a cap, not a throughput target.
    /// Measure end-to-end latency with representative data, submit the next
    /// synchronous batch only after the previous response, and reduce batch
    /// size or pace requests when latency grows. Honor 429 responses before
    /// continuing; the API makes no fixed throughput guarantee.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BatchAddListContactsResponse, BatchAddListContactsError>> BatchAddListContactsAsResult(BatchAddListContactsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts/batch"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAddListContactsResponse>(),
            BatchAddListContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContactList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates one list. Lists are static, private, and single opt-in, and
    /// names are not unique within an account. A new list has no members, so
    /// its <c>contact_count</c> is 0.
    /// <para>
    /// The optional <c>Idempotency-Key</c> follows the ordinary 24-hour v2 replay
    /// contract. An identical request replays the same status and semantically
    /// equivalent JSON body with <c>Idempotent-Replayed: true</c>. Reusing the key
    /// with a different method, resolved path, or semantic JSON payload
    /// returns 422.
    /// </para>
    /// </remarks>
    public Task<ContactList> CreateList(CreateListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ContactList>(),
            CreateListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ContactList"/> of <see cref="CreateListError"/> instance.</returns>
    /// <remarks>
    /// Creates one list. Lists are static, private, and single opt-in, and
    /// names are not unique within an account. A new list has no members, so
    /// its <c>contact_count</c> is 0.
    /// <para>
    /// The optional <c>Idempotency-Key</c> follows the ordinary 24-hour v2 replay
    /// contract. An identical request replays the same status and semantically
    /// equivalent JSON body with <c>Idempotent-Replayed: true</c>. Reusing the key
    /// with a different method, resolved path, or semantic JSON payload
    /// returns 422.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ContactList, CreateListError>> CreateListAsResult(CreateListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ContactList>(),
            CreateListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Soft-deletes one account-scoped list. The list stops being readable and
    /// stops contributing recipients to any campaign, but every membership row
    /// is kept, so deleting a list never discards the record that someone
    /// unsubscribed from it or reported it as spam. Those memberships stop
    /// being readable with the list: this list answers 404 afterwards, and it
    /// no longer appears among a contact's lists.
    /// <para>
    /// Deleting a list that is already gone returns 404, so a client retrying
    /// to convergence converges.
    /// </para>
    /// </remarks>
    public Task<SuccessResponse> DeleteList(DeleteListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteListError"/> instance.</returns>
    /// <remarks>
    /// Soft-deletes one account-scoped list. The list stops being readable and
    /// stops contributing recipients to any campaign, but every membership row
    /// is kept, so deleting a list never discards the record that someone
    /// unsubscribed from it or reported it as spam. Those memberships stop
    /// being readable with the list: this list answers 404 afterwards, and it
    /// no longer appears among a contact's lists.
    /// <para>
    /// Deleting a list that is already gone returns 404, so a client retrying
    /// to convergence converges.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteListError>> DeleteListAsResult(DeleteListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a Contact from a List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteListContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes one contact from one list. UUID-shaped path values resolve by
    /// ID; all other values resolve by trimmed, lowercased email. Email
    /// identifiers must be percent-encoded exactly once as URL path segments;
    /// pass a raw email to SDKs, including addresses such as
    /// <c>user+tag@example.com</c>.
    /// <para>
    /// This deletes the membership row, and with it any record that the
    /// contact unsubscribed from this list, so re-adding them later is silent.
    /// Prefer unsubscribe over delete when the intent is only to prevent
    /// marketing delivery: <c>PUT</c> the same path with
    /// <c>{"subscription_status": "unsubscribed"}</c> instead, which is reversible
    /// and keeps the record. A <c>complained</c> membership, one whose contact
    /// reported the list as spam, cannot be removed and returns 409, so the
    /// contact cannot be added back as <c>confirmed</c>. Removing a membership that
    /// is not there returns 404.
    /// </para>
    /// </remarks>
    public Task<SuccessResponse> DeleteListContact(DeleteListContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts/{id_or_email}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("list_id", request.ListId),
                new TemplateParam("id_or_email", request.IdOrEmail),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteListContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a Contact from a List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="DeleteListContactError"/> instance.</returns>
    /// <remarks>
    /// Removes one contact from one list. UUID-shaped path values resolve by
    /// ID; all other values resolve by trimmed, lowercased email. Email
    /// identifiers must be percent-encoded exactly once as URL path segments;
    /// pass a raw email to SDKs, including addresses such as
    /// <c>user+tag@example.com</c>.
    /// <para>
    /// This deletes the membership row, and with it any record that the
    /// contact unsubscribed from this list, so re-adding them later is silent.
    /// Prefer unsubscribe over delete when the intent is only to prevent
    /// marketing delivery: <c>PUT</c> the same path with
    /// <c>{"subscription_status": "unsubscribed"}</c> instead, which is reversible
    /// and keeps the record. A <c>complained</c> membership, one whose contact
    /// reported the list as spam, cannot be removed and returns 409, so the
    /// contact cannot be added back as <c>confirmed</c>. Removing a membership that
    /// is not there returns 404.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SuccessResponse, DeleteListContactError>> DeleteListContactAsResult(DeleteListContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts/{id_or_email}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("list_id", request.ListId),
                new TemplateParam("id_or_email", request.IdOrEmail),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            DeleteListContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a Contact's Lists
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedListContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactListsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the lists one contact is on, newest first on the membership's
    /// own <c>(created_at, id)</c>. Each item carries the membership with the list
    /// embedded, and soft-deleted lists are excluded. This is the reverse of
    /// <c>GET /v2/accounts/{account_id}/lists/{list_id}/contacts</c>, and the only
    /// way to answer what one person is subscribed to without walking every
    /// list. <c>after</c> and <c>before</c> are mutually exclusive.
    /// <para>
    /// UUID-shaped path values resolve by ID; all other values resolve by
    /// trimmed, lowercased email. Email identifiers must be percent-encoded
    /// exactly once as URL path segments; pass a raw email to SDKs, including
    /// addresses such as <c>user+tag@example.com</c>.
    /// </para>
    /// <para>
    /// To stop marketing mail to someone everywhere at once, `PUT
    /// /v2/accounts/{account_id}/contacts/{id_or_email}` with
    /// <c>{"unsubscribed": true}</c>; there is no remove-from-all-lists operation.
    /// That is an account-wide verdict campaigns honour, and it does not
    /// change any membership here: every row still reads back with the status
    /// it holds, though the contact no longer counts toward any list's
    /// <c>contact_count</c>. To record the decision on one list, <c>PUT</c> that
    /// membership with <c>{"subscription_status": "unsubscribed"}</c>.
    /// </para>
    /// </remarks>
    public Task<PaginatedListContactsResponse> GetContactLists(GetContactListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}/lists"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("subscription_status", request.SubscriptionStatus),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedListContactsResponse>(),
            GetContactListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a Contact's Lists
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedListContactsResponse"/> of <see cref="GetContactListsError"/> instance.</returns>
    /// <remarks>
    /// Returns the lists one contact is on, newest first on the membership's
    /// own <c>(created_at, id)</c>. Each item carries the membership with the list
    /// embedded, and soft-deleted lists are excluded. This is the reverse of
    /// <c>GET /v2/accounts/{account_id}/lists/{list_id}/contacts</c>, and the only
    /// way to answer what one person is subscribed to without walking every
    /// list. <c>after</c> and <c>before</c> are mutually exclusive.
    /// <para>
    /// UUID-shaped path values resolve by ID; all other values resolve by
    /// trimmed, lowercased email. Email identifiers must be percent-encoded
    /// exactly once as URL path segments; pass a raw email to SDKs, including
    /// addresses such as <c>user+tag@example.com</c>.
    /// </para>
    /// <para>
    /// To stop marketing mail to someone everywhere at once, `PUT
    /// /v2/accounts/{account_id}/contacts/{id_or_email}` with
    /// <c>{"unsubscribed": true}</c>; there is no remove-from-all-lists operation.
    /// That is an account-wide verdict campaigns honour, and it does not
    /// change any membership here: every row still reads back with the status
    /// it holds, though the contact no longer counts toward any list's
    /// <c>contact_count</c>. To record the decision on one list, <c>PUT</c> that
    /// membership with <c>{"subscription_status": "unsubscribed"}</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaginatedListContactsResponse, GetContactListsError>> GetContactListsAsResult(GetContactListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/contacts/{id_or_email}/lists"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("id_or_email", request.IdOrEmail)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("subscription_status", request.SubscriptionStatus),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedListContactsResponse>(),
            GetContactListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContactList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one account-scoped list, including <c>contact_count</c>.
    /// </remarks>
    public Task<ContactList> GetList(GetListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ContactList>(),
            GetListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ContactList"/> of <see cref="GetListError"/> instance.</returns>
    /// <remarks>
    /// Returns one account-scoped list, including <c>contact_count</c>.
    /// </remarks>
    public Task<ApiResult<ContactList, GetListError>> GetListAsResult(GetListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ContactList>(),
            GetListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contacts on a List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedListContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetListContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one list's members, newest first on the membership's own
    /// <c>(created_at, id)</c>. Each item carries the membership, its <c>contact_id</c>,
    /// and the contact's normalized email; <c>include_contacts=true</c> embeds the
    /// whole contact and additionally requires the <c>contacts:read</c> scope.
    /// <c>after</c> and <c>before</c> are mutually exclusive.
    /// <para>
    /// <c>subscription_status=confirmed</c> answers who a campaign on this list can
    /// reach, subject to the account-wide checks campaign initialization also
    /// applies. The filter accepts <c>complained</c> as well, because such a
    /// membership exists and must be findable even though no caller can write
    /// that status.
    /// </para>
    /// </remarks>
    public Task<PaginatedListContactsResponse> GetListContacts(GetListContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("subscription_status", request.SubscriptionStatus),
                new Param("email", request.Email),
                new Param("include_contacts", request.IncludeContacts),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedListContactsResponse>(),
            GetListContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contacts on a List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedListContactsResponse"/> of <see cref="GetListContactsError"/> instance.</returns>
    /// <remarks>
    /// Returns one list's members, newest first on the membership's own
    /// <c>(created_at, id)</c>. Each item carries the membership, its <c>contact_id</c>,
    /// and the contact's normalized email; <c>include_contacts=true</c> embeds the
    /// whole contact and additionally requires the <c>contacts:read</c> scope.
    /// <c>after</c> and <c>before</c> are mutually exclusive.
    /// <para>
    /// <c>subscription_status=confirmed</c> answers who a campaign on this list can
    /// reach, subject to the account-wide checks campaign initialization also
    /// applies. The filter accepts <c>complained</c> as well, because such a
    /// membership exists and must be findable even though no caller can write
    /// that status.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaginatedListContactsResponse, GetListContactsError>> GetListContactsAsResult(GetListContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("subscription_status", request.SubscriptionStatus),
                new Param("email", request.Email),
                new Param("include_contacts", request.IncludeContacts),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedListContactsResponse>(),
            GetListContactsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lists
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedContactListsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetListsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the account's lists in newest-first <c>(created_at, id)</c> order.
    /// <c>after</c> and <c>before</c> are mutually exclusive. Every list carries
    /// <c>contact_count</c>, the number of members a campaign to it would reach.
    /// </remarks>
    public Task<PaginatedContactListsResponse> GetLists(GetListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("name", request.Name),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedContactListsResponse>(),
            GetListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lists
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedContactListsResponse"/> of <see cref="GetListsError"/> instance.</returns>
    /// <remarks>
    /// Returns the account's lists in newest-first <c>(created_at, id)</c> order.
    /// <c>after</c> and <c>before</c> are mutually exclusive. Every list carries
    /// <c>contact_count</c>, the number of members a campaign to it would reach.
    /// </remarks>
    public Task<ApiResult<PaginatedContactListsResponse, GetListsError>> GetListsAsResult(GetListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
                new Param("name", request.Name),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedContactListsResponse>(),
            GetListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContactList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially updates one account-scoped list. An omitted or null property
    /// leaves the stored value unchanged; a present <c>tags</c> array replaces the
    /// stored tags, and an empty one clears them. A stored value that breaks a
    /// bound this API introduces reads back fine and fails only when it is
    /// re-sent here.
    /// </remarks>
    public Task<ContactList> UpdateList(UpdateListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ContactList>(),
            UpdateListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ContactList"/> of <see cref="UpdateListError"/> instance.</returns>
    /// <remarks>
    /// Partially updates one account-scoped list. An omitted or null property
    /// leaves the stored value unchanged; a present <c>tags</c> array replaces the
    /// stored tags, and an empty one clears them. A stored value that breaks a
    /// bound this API introduces reads back fine and fails only when it is
    /// re-sent here.
    /// </remarks>
    public Task<ApiResult<ContactList, UpdateListError>> UpdateListAsResult(UpdateListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("list_id", request.ListId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ContactList>(),
            UpdateListError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add or Update a List Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpsertListContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds one existing contact to one list, or updates the membership that
    /// is already there, and returns the membership either way. No contact is
    /// created.
    /// <para>
    /// A membership this call creates is <c>confirmed</c> unless the body names
    /// another status. On a membership that already exists, a body naming no
    /// status leaves the stored status exactly as it is: a PUT is not an
    /// implicit resubscribe, and naming a status is the deliberate act that
    /// may resubscribe. A write that names the status the membership already
    /// holds changes nothing at all, <c>updated_at</c> included, so a retry leaves
    /// the row identical.
    /// </para>
    /// <para>
    /// <c>confirmed</c> sets <c>subscribed_at</c> and clears <c>unsubscribed_at</c>;
    /// <c>unsubscribed</c> sets <c>unsubscribed_at</c> and leaves <c>subscribed_at</c> as it
    /// was; <c>unconfirmed</c> sets neither.
    /// </para>
    /// <para>
    /// UUID-shaped path values resolve by ID; all other values resolve by
    /// trimmed, lowercased email. Email identifiers must be percent-encoded
    /// exactly once as URL path segments; pass a raw email to SDKs, including
    /// addresses such as <c>user+tag@example.com</c>.
    /// </para>
    /// </remarks>
    public Task<ListContact> UpsertListContact(UpsertListContactOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts/{id_or_email}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("list_id", request.ListId),
                new TemplateParam("id_or_email", request.IdOrEmail),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListContact>(),
            UpsertListContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add or Update a List Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListContact"/> of <see cref="UpsertListContactError"/> instance.</returns>
    /// <remarks>
    /// Adds one existing contact to one list, or updates the membership that
    /// is already there, and returns the membership either way. No contact is
    /// created.
    /// <para>
    /// A membership this call creates is <c>confirmed</c> unless the body names
    /// another status. On a membership that already exists, a body naming no
    /// status leaves the stored status exactly as it is: a PUT is not an
    /// implicit resubscribe, and naming a status is the deliberate act that
    /// may resubscribe. A write that names the status the membership already
    /// holds changes nothing at all, <c>updated_at</c> included, so a retry leaves
    /// the row identical.
    /// </para>
    /// <para>
    /// <c>confirmed</c> sets <c>subscribed_at</c> and clears <c>unsubscribed_at</c>;
    /// <c>unsubscribed</c> sets <c>unsubscribed_at</c> and leaves <c>subscribed_at</c> as it
    /// was; <c>unconfirmed</c> sets neither.
    /// </para>
    /// <para>
    /// UUID-shaped path values resolve by ID; all other values resolve by
    /// trimmed, lowercased email. Email identifiers must be percent-encoded
    /// exactly once as URL path segments; pass a raw email to SDKs, including
    /// addresses such as <c>user+tag@example.com</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ListContact, UpsertListContactError>> UpsertListContactAsResult(UpsertListContactOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/lists/{list_id}/contacts/{id_or_email}"),
            [
                new TemplateParam("account_id", request.AccountId),
                new TemplateParam("list_id", request.ListId),
                new TemplateParam("id_or_email", request.IdOrEmail),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListContact>(),
            UpsertListContactError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
