using System;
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
using Ahasend.Requests.Messages;

namespace Ahasend.Api;

/// <summary>
/// Send and manage transactional messages
/// </summary>
public sealed class Messages
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Messages(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a scheduled message. Access requires <c>messages:cancel:all</c> or a
    /// cancel role matching the message's sender domain.
    /// </remarks>
    public Task<SuccessResponse> CancelMessage(CancelMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/messages/{message_id}/cancel"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("message_id", request.MessageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            CancelMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="CancelMessageError"/> instance.</returns>
    /// <remarks>
    /// Cancels a scheduled message. Access requires <c>messages:cancel:all</c> or a
    /// cancel role matching the message's sender domain.
    /// </remarks>
    public Task<ApiResult<SuccessResponse, CancelMessageError>> CancelMessageAsResult(CancelMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/messages/{message_id}/cancel"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("message_id", request.MessageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            CancelMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Conversational Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConversationMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and sends a conversational message (with support for CC and BCC) to one or more recipients. This API does not support template substitutions, use Create Message instead if you need substitutions.
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - Either <c>text_content</c> or <c>html_content</c> is required
    /// - <c>from.email</c> must be from a domain you own with valid DNS records
    /// - <c>retention.metadata</c> must be between 1 and 30 days
    /// - <c>retention.data</c> must be between 0 and 30 days
    /// - If the <c>reply_to</c> parameter is provided, do not include <c>reply-to</c> in headers
    /// - If the <c>cc</c> parameter is provided, do not include <c>cc</c> in headers
    /// - <c>message-id</c> header will be ignored and automatically generated
    /// - header names must be visible ASCII with no space and no colon; an empty name, or one holding a space, a colon or a line break, is rejected
    /// - Schedule times must be in RFC3339 format
    /// - <c>schedule.first_attempt</c> must be in the future and within 7 days of the request
    /// - <c>schedule.expires</c> must be in the future and within 8 days of the request
    /// </para>
    /// <para>
    /// Authorization uses the domain in <c>from.email</c>: either
    /// <c>messages:send:all</c> or the matching domain-specific send role is
    /// sufficient.
    /// </para>
    /// </remarks>
    public Task<CreateMessageResponse> CreateConversationMessage(CreateConversationMessageOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/messages/conversation"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMessageResponse>(),
            CreateConversationMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Conversational Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateMessageResponse"/> of <see cref="CreateConversationMessageError"/> instance.</returns>
    /// <remarks>
    /// Creates and sends a conversational message (with support for CC and BCC) to one or more recipients. This API does not support template substitutions, use Create Message instead if you need substitutions.
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - Either <c>text_content</c> or <c>html_content</c> is required
    /// - <c>from.email</c> must be from a domain you own with valid DNS records
    /// - <c>retention.metadata</c> must be between 1 and 30 days
    /// - <c>retention.data</c> must be between 0 and 30 days
    /// - If the <c>reply_to</c> parameter is provided, do not include <c>reply-to</c> in headers
    /// - If the <c>cc</c> parameter is provided, do not include <c>cc</c> in headers
    /// - <c>message-id</c> header will be ignored and automatically generated
    /// - header names must be visible ASCII with no space and no colon; an empty name, or one holding a space, a colon or a line break, is rejected
    /// - Schedule times must be in RFC3339 format
    /// - <c>schedule.first_attempt</c> must be in the future and within 7 days of the request
    /// - <c>schedule.expires</c> must be in the future and within 8 days of the request
    /// </para>
    /// <para>
    /// Authorization uses the domain in <c>from.email</c>: either
    /// <c>messages:send:all</c> or the matching domain-specific send role is
    /// sufficient.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CreateMessageResponse, CreateConversationMessageError>> CreateConversationMessageAsResult(CreateConversationMessageOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/messages/conversation"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMessageResponse>(),
            CreateConversationMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and sends a message to one or more recipients. This API cannot be used if you want to send a conversational/P2P message and set CC or BCC. Use Create Conversation Message instead.
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - Either <c>text_content</c> or <c>html_content</c> is required
    /// - <c>from.email</c> must be from a domain you own with valid DNS records
    /// - <c>retention.metadata</c> must be between 1 and 30 days
    /// - <c>retention.data</c> must be between 0 and 30 days
    /// - If <c>reply_to</c> is provided, do not include <c>reply-to</c> in headers
    /// - <c>message-id</c> header will be ignored and automatically generated
    /// - Schedule times must be in RFC3339 format
    /// - <c>schedule.first_attempt</c> must be in the future and within 7 days of the request
    /// - <c>schedule.expires</c> must be in the future and within 8 days of the request
    /// </para>
    /// <para>
    /// <b>Headers and subject:</b>
    /// - Header names must be visible ASCII with no space and no colon. An empty name, or one holding a space, a colon or a line break, is rejected.
    /// - A substitution value that a header uses must not contain a line break. Such a request is rejected, and the error names the recipient.
    /// - A <c>{{ name }}</c> in a subject that carries an emoji or an accented character is replaced before the message is built, for each recipient whose message carries substitutions. Such a subject is rejected when it holds template syntax other than <c>{{ name }}</c>, when a substitution value holds <c>{{</c>, <c>{%</c> or <c>{#</c>, or when the subject and the values combine into template syntax. See <c>subject</c>.
    /// </para>
    /// <para>
    /// Authorization uses the domain in <c>from.email</c>: either
    /// <c>messages:send:all</c> or the matching domain-specific send role is
    /// sufficient.
    /// </para>
    /// </remarks>
    public Task<CreateMessageResponse> CreateMessage(CreateMessageOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/messages"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMessageResponse>(),
            CreateMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateMessageResponse"/> of <see cref="CreateMessageError"/> instance.</returns>
    /// <remarks>
    /// Creates and sends a message to one or more recipients. This API cannot be used if you want to send a conversational/P2P message and set CC or BCC. Use Create Conversation Message instead.
    /// <para>
    /// <b>Validation Requirements:</b>
    /// - Either <c>text_content</c> or <c>html_content</c> is required
    /// - <c>from.email</c> must be from a domain you own with valid DNS records
    /// - <c>retention.metadata</c> must be between 1 and 30 days
    /// - <c>retention.data</c> must be between 0 and 30 days
    /// - If <c>reply_to</c> is provided, do not include <c>reply-to</c> in headers
    /// - <c>message-id</c> header will be ignored and automatically generated
    /// - Schedule times must be in RFC3339 format
    /// - <c>schedule.first_attempt</c> must be in the future and within 7 days of the request
    /// - <c>schedule.expires</c> must be in the future and within 8 days of the request
    /// </para>
    /// <para>
    /// <b>Headers and subject:</b>
    /// - Header names must be visible ASCII with no space and no colon. An empty name, or one holding a space, a colon or a line break, is rejected.
    /// - A substitution value that a header uses must not contain a line break. Such a request is rejected, and the error names the recipient.
    /// - A <c>{{ name }}</c> in a subject that carries an emoji or an accented character is replaced before the message is built, for each recipient whose message carries substitutions. Such a subject is rejected when it holds template syntax other than <c>{{ name }}</c>, when a substitution value holds <c>{{</c>, <c>{%</c> or <c>{#</c>, or when the subject and the values combine into template syntax. See <c>subject</c>.
    /// </para>
    /// <para>
    /// Authorization uses the domain in <c>from.email</c>: either
    /// <c>messages:send:all</c> or the matching domain-specific send role is
    /// sufficient.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CreateMessageResponse, CreateMessageError>> CreateMessageAsResult(CreateMessageOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/messages"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMessageResponse>(),
            CreateMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Template Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTemplateMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a stored transactional template to one or more recipients. Each recipient gets a separate message. The template supplies the body. It also supplies the subject, the sender and the reply-to when the request does not give them. To send content that is not stored in a template, use Create Message. <b>The message:</b>
    /// The message has the template's HTML body, with the template's preview text added, and the template's text body. It has no AMP part. The message records the template: the message's <c>template_id</c> (Get Message) is the ID of this template. <b>Variables:</b>
    /// Values for the template's variables come only from each recipient's <c>substitutions</c>. Every recipient must give a value for each required variable of the template (see <c>variables</c> on Get Template). If a recipient does not, the request is rejected with a 400 that names each recipient and the variables it does not give, and no message is sent. A value for a name that the template does not use is accepted. To fill a <c>list</c> variable, send an array; the template's <c>variables</c> show the fields each element needs. Your <c>subject</c> and <c>headers</c> resolve from the same values. A <c>{{ name }}</c> that has no value becomes empty. <b>Reserved variables:</b>
    /// The send supplies <c>email</c> for each recipient: the recipient's address. When the template's design uses <c>unsubscribe_url</c>, the send also supplies it: a link made for each recipient. The message then carries <c>List-Unsubscribe</c> with that link and <c>List-Unsubscribe-Post: List-Unsubscribe=One-Click</c>, so the unsubscribe button of a mail client works. That button suppresses the recipient for the sending domain at once. The link opens a confirmation page, and the suppression happens when the recipient confirms. A <c>List-Unsubscribe</c> or <c>List-Unsubscribe-Post</c> in your <c>headers</c> is dropped, in any letter case. When the design does not use <c>unsubscribe_url</c>, no link is made and your headers are sent as you give them. A recipient's own value for a reserved variable is replaced. <b>Fields that are not accepted:</b>
    /// These fields at the top of the request are rejected with a 400. Any value except <c>null</c> is rejected, <c>""</c> and <c>{}</c> included. - <c>substitutions</c>: <c>substitutions go on each recipient, not at the top of the request</c>
    /// - <c>text_content</c>, <c>html_content</c> and <c>amp_content</c>: <c> is not accepted, the template supplies the body</c>, with the name of the field
    /// <para>
    /// A request with more than one of them gets the error for the first in this list. These fields are checked as soon as the request body is read, before the rest of the request. <b>Sender:</b>
    /// - When the request has no <c>from</c>, the message is sent from the template's default sender. When the template has no default sender, the request is rejected with a 400 <c>from is required because the template has no default sender</c>. - A <c>from</c> given in the request is used even when the template has a default sender. It must have an <c>email</c>, and it is checked as on Create Message. - The sender, the request's or the template's, must be from a domain you own with valid DNS records. - When the request has no <c>reply_to</c> and no <c>reply-to</c> in <c>headers</c>, the template's reply-to is used. <b>Subject:</b>
    /// The request's <c>subject</c> is used when it holds more than spaces. If not, the template's published subject is used. When neither has a subject, the request is rejected with a 400 <c>the template has no subject, publish one on the template page or pass subject</c>. <b>Headers and subject:</b>
    /// - Header names must be visible ASCII with no space and no colon. An empty name, or one holding a space, a colon or a line break, is rejected. - A substitution value that a header uses must not contain a line break. Such a request is rejected, and the error names the recipient. - A <c>{{ name }}</c> in a subject that carries an emoji or an accented character is replaced before the message is built, on every send.
    /// </para>
    /// </remarks>
    public Task<CreateMessageResponse> CreateTemplateMessage(CreateTemplateMessageOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/messages/template"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMessageResponse>(),
            CreateTemplateMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Template Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateMessageResponse"/> of <see cref="CreateTemplateMessageError"/> instance.</returns>
    /// <remarks>
    /// Sends a stored transactional template to one or more recipients. Each recipient gets a separate message. The template supplies the body. It also supplies the subject, the sender and the reply-to when the request does not give them. To send content that is not stored in a template, use Create Message. <b>The message:</b>
    /// The message has the template's HTML body, with the template's preview text added, and the template's text body. It has no AMP part. The message records the template: the message's <c>template_id</c> (Get Message) is the ID of this template. <b>Variables:</b>
    /// Values for the template's variables come only from each recipient's <c>substitutions</c>. Every recipient must give a value for each required variable of the template (see <c>variables</c> on Get Template). If a recipient does not, the request is rejected with a 400 that names each recipient and the variables it does not give, and no message is sent. A value for a name that the template does not use is accepted. To fill a <c>list</c> variable, send an array; the template's <c>variables</c> show the fields each element needs. Your <c>subject</c> and <c>headers</c> resolve from the same values. A <c>{{ name }}</c> that has no value becomes empty. <b>Reserved variables:</b>
    /// The send supplies <c>email</c> for each recipient: the recipient's address. When the template's design uses <c>unsubscribe_url</c>, the send also supplies it: a link made for each recipient. The message then carries <c>List-Unsubscribe</c> with that link and <c>List-Unsubscribe-Post: List-Unsubscribe=One-Click</c>, so the unsubscribe button of a mail client works. That button suppresses the recipient for the sending domain at once. The link opens a confirmation page, and the suppression happens when the recipient confirms. A <c>List-Unsubscribe</c> or <c>List-Unsubscribe-Post</c> in your <c>headers</c> is dropped, in any letter case. When the design does not use <c>unsubscribe_url</c>, no link is made and your headers are sent as you give them. A recipient's own value for a reserved variable is replaced. <b>Fields that are not accepted:</b>
    /// These fields at the top of the request are rejected with a 400. Any value except <c>null</c> is rejected, <c>""</c> and <c>{}</c> included. - <c>substitutions</c>: <c>substitutions go on each recipient, not at the top of the request</c>
    /// - <c>text_content</c>, <c>html_content</c> and <c>amp_content</c>: <c> is not accepted, the template supplies the body</c>, with the name of the field
    /// <para>
    /// A request with more than one of them gets the error for the first in this list. These fields are checked as soon as the request body is read, before the rest of the request. <b>Sender:</b>
    /// - When the request has no <c>from</c>, the message is sent from the template's default sender. When the template has no default sender, the request is rejected with a 400 <c>from is required because the template has no default sender</c>. - A <c>from</c> given in the request is used even when the template has a default sender. It must have an <c>email</c>, and it is checked as on Create Message. - The sender, the request's or the template's, must be from a domain you own with valid DNS records. - When the request has no <c>reply_to</c> and no <c>reply-to</c> in <c>headers</c>, the template's reply-to is used. <b>Subject:</b>
    /// The request's <c>subject</c> is used when it holds more than spaces. If not, the template's published subject is used. When neither has a subject, the request is rejected with a 400 <c>the template has no subject, publish one on the template page or pass subject</c>. <b>Headers and subject:</b>
    /// - Header names must be visible ASCII with no space and no colon. An empty name, or one holding a space, a colon or a line break, is rejected. - A substitution value that a header uses must not contain a line break. Such a request is rejected, and the error names the recipient. - A <c>{{ name }}</c> in a subject that carries an emoji or an accented character is replaced before the message is built, on every send.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CreateMessageResponse, CreateTemplateMessageError>> CreateTemplateMessageAsResult(CreateTemplateMessageOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/messages/template"),
            [new TemplateParam("account_id", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMessageResponse>(),
            CreateTemplateMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Message"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the complete message by its ID, including raw content and parsed content structure.
    /// Access requires <c>messages:read:all</c> or a read role matching the
    /// message's sender domain.
    /// </remarks>
    public Task<Message> GetMessage(GetMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/messages/{message_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("message_id", request.MessageId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Message>(),
            GetMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Message"/> of <see cref="GetMessageError"/> instance.</returns>
    /// <remarks>
    /// Returns the complete message by its ID, including raw content and parsed content structure.
    /// Access requires <c>messages:read:all</c> or a read role matching the
    /// message's sender domain.
    /// </remarks>
    public Task<ApiResult<Message, GetMessageError>> GetMessageAsResult(GetMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/messages/{message_id}"),
            [new TemplateParam("account_id", request.AccountId), new TemplateParam("message_id", request.MessageId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Message>(),
            GetMessageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedMessagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMessagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of message summaries for the account. Can be filtered by various parameters.
    /// <para>
    /// <c>messages:read:all</c> can read across the account. Domain-scoped keys see
    /// only messages for domains authorized by their matching read roles.
    /// </para>
    /// </remarks>
    public Task<PaginatedMessagesResponse> GetMessages(GetMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/accounts/{account_id}/messages"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("status", request.Status),
                new Param("sender", request.Sender),
                new Param("recipient", request.Recipient),
                new Param("subject", request.Subject),
                new Param("message_id_header", request.MessageIdHeader),
                new Param("tags", request.Tags),
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedMessagesResponse>(),
            GetMessagesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedMessagesResponse"/> of <see cref="GetMessagesError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of message summaries for the account. Can be filtered by various parameters.
    /// <para>
    /// <c>messages:read:all</c> can read across the account. Domain-scoped keys see
    /// only messages for domains authorized by their matching read roles.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaginatedMessagesResponse, GetMessagesError>> GetMessagesAsResult(GetMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2/accounts/{account_id}/messages"),
            [new TemplateParam("account_id", request.AccountId)],
            [
                new Param("status", request.Status),
                new Param("sender", request.Sender),
                new Param("recipient", request.Recipient),
                new Param("subject", request.Subject),
                new Param("message_id_header", request.MessageIdHeader),
                new Param("tags", request.Tags),
                new Param("from_time", request.FromTime?.ToIso8601()),
                new Param("to_time", request.ToTime?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("after", request.After),
                new Param("before", request.Before),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedMessagesResponse>(),
            GetMessagesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.BearerAuth),
            requestOptions,
            cancellationToken);
}
