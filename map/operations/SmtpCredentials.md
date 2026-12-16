<!-- Generated file — do not edit; regenerated with the SDK. -->

# SmtpCredentials — operations

Accessor: `client.SmtpCredentials` · Source: `src/Ahasend/Api/SmtpCredentials.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSmtpCredential

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `CreateSmtpCredential(CreateSmtpCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CreatedSmtpCredential`
- **Result**: `Task<ApiResult<CreatedSmtpCredential, CreateSmtpCredentialError>> CreateSmtpCredentialAsResult(CreateSmtpCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSmtpCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSmtpCredentialOperationRequest` | `src/Ahasend/Requests/SmtpCredentials/CreateSmtpCredentialOperationRequest.cs` |
| `CreateSmtpCredentialRequest` | `src/Ahasend/Models/CreateSmtpCredentialRequest.cs` |
| `CreatedSmtpCredential` | `src/Ahasend/Models/CreatedSmtpCredential.cs` |
| `CreateSmtpCredentialError` | `src/Ahasend/Errors/CreateSmtpCredentialError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteSmtpCredential

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `DeleteSmtpCredential(DeleteSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SmtpCredentialId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteSmtpCredentialError>> DeleteSmtpCredentialAsResult(DeleteSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSmtpCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSmtpCredentialRequest` | `src/Ahasend/Requests/SmtpCredentials/DeleteSmtpCredentialRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteSmtpCredentialError` | `src/Ahasend/Errors/DeleteSmtpCredentialError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetSmtpCredential

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetSmtpCredential(GetSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SmtpCredentialId`
- **Returns**: `SmtpCredential`
- **Result**: `Task<ApiResult<SmtpCredential, GetSmtpCredentialError>> GetSmtpCredentialAsResult(GetSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSmtpCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSmtpCredentialRequest` | `src/Ahasend/Requests/SmtpCredentials/GetSmtpCredentialRequest.cs` |
| `SmtpCredential` | `src/Ahasend/Models/SmtpCredential.cs` |
| `GetSmtpCredentialError` | `src/Ahasend/Errors/GetSmtpCredentialError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetSmtpCredentials

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetSmtpCredentials(GetSmtpCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedSmtpCredentialsResponse`
- **Result**: `Task<ApiResult<PaginatedSmtpCredentialsResponse, GetSmtpCredentialsError>> GetSmtpCredentialsAsResult(GetSmtpCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSmtpCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSmtpCredentialsRequest` | `src/Ahasend/Requests/SmtpCredentials/GetSmtpCredentialsRequest.cs` |
| `PaginatedSmtpCredentialsResponse` | `src/Ahasend/Models/PaginatedSmtpCredentialsResponse.cs` |
| `GetSmtpCredentialsError` | `src/Ahasend/Errors/GetSmtpCredentialsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

