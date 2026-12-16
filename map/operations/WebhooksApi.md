<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/Ahasend/Api/WebhooksApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhook

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `CreateWebhook(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CreatedWebhook`
- **Result**: `Task<ApiResult<CreatedWebhook, CreateWebhookError>> CreateWebhookAsResult(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookOperationRequest` | `src/Ahasend/Requests/WebhooksApi/CreateWebhookOperationRequest.cs` |
| `CreateWebhookRequest` | `src/Ahasend/Models/CreateWebhookRequest.cs` |
| `CreatedWebhook` | `src/Ahasend/Models/CreatedWebhook.cs` |
| `CreateWebhookError` | `src/Ahasend/Errors/CreateWebhookError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteWebhook

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `WebhookId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteWebhookError>> DeleteWebhookAsResult(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookRequest` | `src/Ahasend/Requests/WebhooksApi/DeleteWebhookRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteWebhookError` | `src/Ahasend/Errors/DeleteWebhookError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetWebhook

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `WebhookId`
- **Returns**: `Webhook`
- **Result**: `Task<ApiResult<Webhook, GetWebhookError>> GetWebhookAsResult(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhookRequest` | `src/Ahasend/Requests/WebhooksApi/GetWebhookRequest.cs` |
| `Webhook` | `src/Ahasend/Models/Webhook.cs` |
| `GetWebhookError` | `src/Ahasend/Errors/GetWebhookError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetWebhooks

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetWebhooks(GetWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `enabled` ← `Enabled`, `on_reception` ← `OnReception`, `on_delivered` ← `OnDelivered`, `on_transient_error` ← `OnTransientError`, `on_failed` ← `OnFailed`, `on_bounced` ← `OnBounced`, `on_suppressed` ← `OnSuppressed`, `on_opened` ← `OnOpened`, `on_clicked` ← `OnClicked`, `on_suppression_created` ← `OnSuppressionCreated`, `on_dns_error` ← `OnDnsError`, `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedWebhooksResponse`
- **Result**: `Task<ApiResult<PaginatedWebhooksResponse, GetWebhooksError>> GetWebhooksAsResult(GetWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWebhooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhooksRequest` | `src/Ahasend/Requests/WebhooksApi/GetWebhooksRequest.cs` |
| `PaginatedWebhooksResponse` | `src/Ahasend/Models/PaginatedWebhooksResponse.cs` |
| `GetWebhooksError` | `src/Ahasend/Errors/GetWebhooksError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateWebhook

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `UpdateWebhook(UpdateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `WebhookId`, `Body`
- **Returns**: `Webhook`
- **Result**: `Task<ApiResult<Webhook, UpdateWebhookError>> UpdateWebhookAsResult(UpdateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWebhookOperationRequest` | `src/Ahasend/Requests/WebhooksApi/UpdateWebhookOperationRequest.cs` |
| `UpdateWebhookRequest` | `src/Ahasend/Models/UpdateWebhookRequest.cs` |
| `Webhook` | `src/Ahasend/Models/Webhook.cs` |
| `UpdateWebhookError` | `src/Ahasend/Errors/UpdateWebhookError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

