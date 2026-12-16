<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subaccounts — operations

Accessor: `client.Subaccounts` · Source: `src/Ahasend/Api/Subaccounts.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateSubAccount(CreateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `SubAccount`
- **Result**: `Task<ApiResult<SubAccount, CreateSubAccountError>> CreateSubAccountAsResult(CreateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubAccountOperationRequest` | `src/Ahasend/Requests/Subaccounts/CreateSubAccountOperationRequest.cs` |
| `CreateSubAccountRequest` | `src/Ahasend/Models/CreateSubAccountRequest.cs` |
| `SubAccount` | `src/Ahasend/Models/SubAccount.cs` |
| `CreateSubAccountError` | `src/Ahasend/Errors/CreateSubAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### CreateSubAccountApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateSubAccountApiKey(CreateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`, `Body`
- **Returns**: `V2AccountsSubAccountsApiKeysResponse`
- **Result**: `Task<ApiResult<V2AccountsSubAccountsApiKeysResponse, CreateSubAccountApiKeyError>> CreateSubAccountApiKeyAsResult(CreateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubAccountApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubAccountApiKeyRequest` | `src/Ahasend/Requests/Subaccounts/CreateSubAccountApiKeyRequest.cs` |
| `CreateApiKeyRequest` | `src/Ahasend/Models/CreateApiKeyRequest.cs` |
| `V2AccountsSubAccountsApiKeysResponse` | `src/Ahasend/Models/V2AccountsSubAccountsApiKeysResponse.cs` |
| `CreateSubAccountApiKeyError` | `src/Ahasend/Errors/CreateSubAccountApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteSubAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteSubAccount(DeleteSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteSubAccountError>> DeleteSubAccountAsResult(DeleteSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSubAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubAccountRequest` | `src/Ahasend/Requests/Subaccounts/DeleteSubAccountRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteSubAccountError` | `src/Ahasend/Errors/DeleteSubAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteSubAccountApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteSubAccountApiKey(DeleteSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`, `KeyId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteSubAccountApiKeyError>> DeleteSubAccountApiKeyAsResult(DeleteSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSubAccountApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubAccountApiKeyRequest` | `src/Ahasend/Requests/Subaccounts/DeleteSubAccountApiKeyRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteSubAccountApiKeyError` | `src/Ahasend/Errors/DeleteSubAccountApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetSubAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `GetSubAccount(GetSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`
- **Returns**: `SubAccount`
- **Result**: `Task<ApiResult<SubAccount, GetSubAccountError>> GetSubAccountAsResult(GetSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubAccountRequest` | `src/Ahasend/Requests/Subaccounts/GetSubAccountRequest.cs` |
| `SubAccount` | `src/Ahasend/Models/SubAccount.cs` |
| `GetSubAccountError` | `src/Ahasend/Errors/GetSubAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetSubAccountApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `GetSubAccountApiKey(GetSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`, `KeyId`
- **Returns**: `ApiKeyModel`
- **Result**: `Task<ApiResult<ApiKeyModel, GetSubAccountApiKeyError>> GetSubAccountApiKeyAsResult(GetSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubAccountApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubAccountApiKeyRequest` | `src/Ahasend/Requests/Subaccounts/GetSubAccountApiKeyRequest.cs` |
| `ApiKeyModel` | `src/Ahasend/Models/ApiKeyModel.cs` |
| `GetSubAccountApiKeyError` | `src/Ahasend/Errors/GetSubAccountApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetSubAccountsUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetSubAccountsUsage(GetSubAccountsUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `SubAccountUsageResponse`
- **Result**: `Task<ApiResult<SubAccountUsageResponse, GetSubAccountsUsageError>> GetSubAccountsUsageAsResult(GetSubAccountsUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubAccountsUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubAccountsUsageRequest` | `src/Ahasend/Requests/Subaccounts/GetSubAccountsUsageRequest.cs` |
| `SubAccountUsageResponse` | `src/Ahasend/Models/SubAccountUsageResponse.cs` |
| `GetSubAccountsUsageError` | `src/Ahasend/Errors/GetSubAccountsUsageError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### ListSubAccountApiKeys

- **Auth**: `options.BearerAuth`
- **Signature**: `ListSubAccountApiKeys(ListSubAccountApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedApiKeysResponse`
- **Result**: `Task<ApiResult<PaginatedApiKeysResponse, ListSubAccountApiKeysError>> ListSubAccountApiKeysAsResult(ListSubAccountApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSubAccountApiKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubAccountApiKeysRequest` | `src/Ahasend/Requests/Subaccounts/ListSubAccountApiKeysRequest.cs` |
| `PaginatedApiKeysResponse` | `src/Ahasend/Models/PaginatedApiKeysResponse.cs` |
| `ListSubAccountApiKeysError` | `src/Ahasend/Errors/ListSubAccountApiKeysError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### ListSubAccounts

- **Auth**: `options.BearerAuth`
- **Signature**: `ListSubAccounts(ListSubAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedSubAccountsResponse`
- **Result**: `Task<ApiResult<PaginatedSubAccountsResponse, ListSubAccountsError>> ListSubAccountsAsResult(ListSubAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSubAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubAccountsRequest` | `src/Ahasend/Requests/Subaccounts/ListSubAccountsRequest.cs` |
| `PaginatedSubAccountsResponse` | `src/Ahasend/Models/PaginatedSubAccountsResponse.cs` |
| `ListSubAccountsError` | `src/Ahasend/Errors/ListSubAccountsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### SuspendSubAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `SuspendSubAccount(SuspendSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`, `Body`
- **Returns**: `SubAccount`
- **Result**: `Task<ApiResult<SubAccount, SuspendSubAccountError>> SuspendSubAccountAsResult(SuspendSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SuspendSubAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuspendSubAccountOperationRequest` | `src/Ahasend/Requests/Subaccounts/SuspendSubAccountOperationRequest.cs` |
| `SuspendSubAccountRequest` | `src/Ahasend/Models/SuspendSubAccountRequest.cs` |
| `SubAccount` | `src/Ahasend/Models/SubAccount.cs` |
| `SuspendSubAccountError` | `src/Ahasend/Errors/SuspendSubAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UnpauseSubAccountDomain

- **Auth**: `options.BearerAuth`
- **Signature**: `UnpauseSubAccountDomain(UnpauseSubAccountDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`, `Domain`
- **Returns**: `Domain`
- **Result**: `Task<ApiResult<Domain, UnpauseSubAccountDomainError>> UnpauseSubAccountDomainAsResult(UnpauseSubAccountDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnpauseSubAccountDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnpauseSubAccountDomainRequest` | `src/Ahasend/Requests/Subaccounts/UnpauseSubAccountDomainRequest.cs` |
| `Domain` | `src/Ahasend/Models/Domain.cs` |
| `UnpauseSubAccountDomainError` | `src/Ahasend/Errors/UnpauseSubAccountDomainError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UnsuspendSubAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `UnsuspendSubAccount(UnsuspendSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`
- **Returns**: `SubAccount`
- **Result**: `Task<ApiResult<SubAccount, UnsuspendSubAccountError>> UnsuspendSubAccountAsResult(UnsuspendSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnsuspendSubAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnsuspendSubAccountRequest` | `src/Ahasend/Requests/Subaccounts/UnsuspendSubAccountRequest.cs` |
| `SubAccount` | `src/Ahasend/Models/SubAccount.cs` |
| `UnsuspendSubAccountError` | `src/Ahasend/Errors/UnsuspendSubAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateSubAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateSubAccount(UpdateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`, `Body`
- **Returns**: `SubAccount`
- **Result**: `Task<ApiResult<SubAccount, UpdateSubAccountError>> UpdateSubAccountAsResult(UpdateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSubAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubAccountOperationRequest` | `src/Ahasend/Requests/Subaccounts/UpdateSubAccountOperationRequest.cs` |
| `UpdateSubAccountRequestUpdateSubAccountAnyOf` | `src/Ahasend/Models/AnyOf/UpdateSubAccountRequestUpdateSubAccountAnyOf.cs` |
| `SubAccount` | `src/Ahasend/Models/SubAccount.cs` |
| `UpdateSubAccountError` | `src/Ahasend/Errors/UpdateSubAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateSubAccountApiKey

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateSubAccountApiKey(UpdateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SubAccountId`, `KeyId`, `Body`
- **Returns**: `ApiKeyModel`
- **Result**: `Task<ApiResult<ApiKeyModel, UpdateSubAccountApiKeyError>> UpdateSubAccountApiKeyAsResult(UpdateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSubAccountApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubAccountApiKeyRequest` | `src/Ahasend/Requests/Subaccounts/UpdateSubAccountApiKeyRequest.cs` |
| `UpdateApiKeyRequestUpdateApiKeyAnyOf` | `src/Ahasend/Models/AnyOf/UpdateApiKeyRequestUpdateApiKeyAnyOf.cs` |
| `ApiKeyModel` | `src/Ahasend/Models/ApiKeyModel.cs` |
| `UpdateSubAccountApiKeyError` | `src/Ahasend/Errors/UpdateSubAccountApiKeyError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

