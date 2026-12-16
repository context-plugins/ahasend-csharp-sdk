<!-- Generated file — do not edit; regenerated with the SDK. -->

# Messages — operations

Accessor: `client.Messages` · Source: `src/Ahasend/Api/Messages.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelMessage

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `CancelMessage(CancelMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `MessageId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, CancelMessageError>> CancelMessageAsResult(CancelMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelMessageRequest` | `src/Ahasend/Requests/Messages/CancelMessageRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `CancelMessageError` | `src/Ahasend/Errors/CancelMessageError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### CreateConversationMessage

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `CreateConversationMessage(CreateConversationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CreateMessageResponse`
- **Result**: `Task<ApiResult<CreateMessageResponse, CreateConversationMessageError>> CreateConversationMessageAsResult(CreateConversationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConversationMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConversationMessageOperationRequest` | `src/Ahasend/Requests/Messages/CreateConversationMessageOperationRequest.cs` |
| `CreateConversationMessageRequest` | `src/Ahasend/Models/CreateConversationMessageRequest.cs` |
| `CreateMessageResponse` | `src/Ahasend/Models/CreateMessageResponse.cs` |
| `CreateConversationMessageError` | `src/Ahasend/Errors/CreateConversationMessageError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### CreateMessage

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `CreateMessage(CreateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CreateMessageResponse`
- **Result**: `Task<ApiResult<CreateMessageResponse, CreateMessageError>> CreateMessageAsResult(CreateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMessageOperationRequest` | `src/Ahasend/Requests/Messages/CreateMessageOperationRequest.cs` |
| `CreateMessageRequest` | `src/Ahasend/Models/CreateMessageRequest.cs` |
| `CreateMessageResponse` | `src/Ahasend/Models/CreateMessageResponse.cs` |
| `CreateMessageError` | `src/Ahasend/Errors/CreateMessageError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### CreateTemplateMessage

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `CreateTemplateMessage(CreateTemplateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CreateMessageResponse`
- **Result**: `Task<ApiResult<CreateMessageResponse, CreateTemplateMessageError>> CreateTemplateMessageAsResult(CreateTemplateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTemplateMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTemplateMessageOperationRequest` | `src/Ahasend/Requests/Messages/CreateTemplateMessageOperationRequest.cs` |
| `CreateTemplateMessageRequest` | `src/Ahasend/Models/CreateTemplateMessageRequest.cs` |
| `CreateMessageResponse` | `src/Ahasend/Models/CreateMessageResponse.cs` |
| `CreateTemplateMessageError` | `src/Ahasend/Errors/CreateTemplateMessageError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetMessage

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetMessage(GetMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `MessageId`
- **Returns**: `Message`
- **Result**: `Task<ApiResult<Message, GetMessageError>> GetMessageAsResult(GetMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMessageRequest` | `src/Ahasend/Requests/Messages/GetMessageRequest.cs` |
| `Message` | `src/Ahasend/Models/Message.cs` |
| `GetMessageError` | `src/Ahasend/Errors/GetMessageError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetMessages

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetMessages(GetMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `status` ← `Status`, `sender` ← `Sender`, `recipient` ← `Recipient`, `subject` ← `Subject`, `message_id_header` ← `MessageIdHeader`, `tags` ← `Tags`, `from_time` ← `FromTime`, `to_time` ← `ToTime`, `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedMessagesResponse`
- **Result**: `Task<ApiResult<PaginatedMessagesResponse, GetMessagesError>> GetMessagesAsResult(GetMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMessagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMessagesRequest` | `src/Ahasend/Requests/Messages/GetMessagesRequest.cs` |
| `PaginatedMessagesResponse` | `src/Ahasend/Models/PaginatedMessagesResponse.cs` |
| `GetMessagesError` | `src/Ahasend/Errors/GetMessagesError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

