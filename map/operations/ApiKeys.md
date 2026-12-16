<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApiKeys — operations

Accessor: `client.ApiKeys` · Source: `src/Ahasend/Api/ApiKeys.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateApiKey(CreateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `V2AccountsApiKeysResponse`
- **Result**: `Task<ApiResult<V2AccountsApiKeysResponse, CreateApiKeyError>> CreateApiKeyAsResult(CreateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApiKeyOperationRequest` | `src/Ahasend/Requests/ApiKeys/CreateApiKeyOperationRequest.cs` |
| `CreateApiKeyRequest` | `src/Ahasend/Models/CreateApiKeyRequest.cs` |
| `V2AccountsApiKeysResponse` | `src/Ahasend/Models/V2AccountsApiKeysResponse.cs` |
| `CreateApiKeyError` | `src/Ahasend/Errors/CreateApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteApiKey(DeleteApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `KeyId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteApiKeyError>> DeleteApiKeyAsResult(DeleteApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiKeyRequest` | `src/Ahasend/Requests/ApiKeys/DeleteApiKeyRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteApiKeyError` | `src/Ahasend/Errors/DeleteApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `GetApiKey(GetApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `KeyId`
- **Returns**: `ApiKeyModel`
- **Result**: `Task<ApiResult<ApiKeyModel, GetApiKeyError>> GetApiKeyAsResult(GetApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiKeyRequest` | `src/Ahasend/Requests/ApiKeys/GetApiKeyRequest.cs` |
| `ApiKeyModel` | `src/Ahasend/Models/ApiKeyModel.cs` |
| `GetApiKeyError` | `src/Ahasend/Errors/GetApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetApiKeys

- **Auth**: `options.BearerAuth`
- **Signature**: `GetApiKeys(GetApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedApiKeysResponse`
- **Result**: `Task<ApiResult<PaginatedApiKeysResponse, GetApiKeysError>> GetApiKeysAsResult(GetApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApiKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiKeysRequest` | `src/Ahasend/Requests/ApiKeys/GetApiKeysRequest.cs` |
| `PaginatedApiKeysResponse` | `src/Ahasend/Models/PaginatedApiKeysResponse.cs` |
| `GetApiKeysError` | `src/Ahasend/Errors/GetApiKeysError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateApiKey(UpdateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `KeyId`, `Body`
- **Returns**: `ApiKeyModel`
- **Result**: `Task<ApiResult<ApiKeyModel, UpdateApiKeyError>> UpdateApiKeyAsResult(UpdateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApiKeyOperationRequest` | `src/Ahasend/Requests/ApiKeys/UpdateApiKeyOperationRequest.cs` |
| `UpdateApiKeyRequestUpdateApiKeyAnyOf` | `src/Ahasend/Models/AnyOf/UpdateApiKeyRequestUpdateApiKeyAnyOf.cs` |
| `ApiKeyModel` | `src/Ahasend/Models/ApiKeyModel.cs` |
| `UpdateApiKeyError` | `src/Ahasend/Errors/UpdateApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

