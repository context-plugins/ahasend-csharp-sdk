<!-- Generated file — do not edit; regenerated with the SDK. -->

# Suppressions — operations

Accessor: `client.Suppressions` · Source: `src/Ahasend/Api/Suppressions.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSuppression

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateSuppression(CreateSuppressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CreateSuppressionResponse`
- **Result**: `Task<ApiResult<CreateSuppressionResponse, CreateSuppressionError>> CreateSuppressionAsResult(CreateSuppressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSuppressionOperationRequest` | `src/Ahasend/Requests/Suppressions/CreateSuppressionOperationRequest.cs` |
| `CreateSuppressionRequest` | `src/Ahasend/Models/CreateSuppressionRequest.cs` |
| `CreateSuppressionResponse` | `src/Ahasend/Models/CreateSuppressionResponse.cs` |
| `CreateSuppressionError` | `src/Ahasend/Errors/CreateSuppressionError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteAllSuppressions

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteAllSuppressions(DeleteAllSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `domain` ← `Domain`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteAllSuppressionsError>> DeleteAllSuppressionsAsResult(DeleteAllSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAllSuppressionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAllSuppressionsRequest` | `src/Ahasend/Requests/Suppressions/DeleteAllSuppressionsRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteAllSuppressionsError` | `src/Ahasend/Errors/DeleteAllSuppressionsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteSuppression

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteSuppression(DeleteSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Email`
- **Query params (wire ← C#)**: `email` ← `Email`, `domain` ← `Domain`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteSuppressionError>> DeleteSuppressionAsResult(DeleteSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSuppressionRequest` | `src/Ahasend/Requests/Suppressions/DeleteSuppressionRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteSuppressionError` | `src/Ahasend/Errors/DeleteSuppressionError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetSuppressions

- **Auth**: `options.BearerAuth`
- **Signature**: `GetSuppressions(GetSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `domain` ← `Domain`, `email` ← `Email`, `from_time` ← `FromTime`, `to_time` ← `ToTime`, `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedSuppressionsResponse`
- **Result**: `Task<ApiResult<PaginatedSuppressionsResponse, GetSuppressionsError>> GetSuppressionsAsResult(GetSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSuppressionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSuppressionsRequest` | `src/Ahasend/Requests/Suppressions/GetSuppressionsRequest.cs` |
| `PaginatedSuppressionsResponse` | `src/Ahasend/Models/PaginatedSuppressionsResponse.cs` |
| `GetSuppressionsError` | `src/Ahasend/Errors/GetSuppressionsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

