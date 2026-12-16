<!-- Generated file — do not edit; regenerated with the SDK. -->

# Domains — operations

Accessor: `client.Domains` · Source: `src/Ahasend/Api/Domains.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CheckDomainDns

- **Auth**: `options.BearerAuth`
- **Signature**: `CheckDomainDns(CheckDomainDnsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Domain`
- **Returns**: `Domain`
- **Result**: `Task<ApiResult<Domain, CheckDomainDnsError>> CheckDomainDnsAsResult(CheckDomainDnsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CheckDomainDnsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckDomainDnsRequest` | `src/Ahasend/Requests/Domains/CheckDomainDnsRequest.cs` |
| `Domain` | `src/Ahasend/Models/Domain.cs` |
| `CheckDomainDnsError` | `src/Ahasend/Errors/CheckDomainDnsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### CreateDomain

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateDomain(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Domain`
- **Result**: `Task<ApiResult<Domain, CreateDomainError>> CreateDomainAsResult(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainOperationRequest` | `src/Ahasend/Requests/Domains/CreateDomainOperationRequest.cs` |
| `CreateDomainRequest` | `src/Ahasend/Models/CreateDomainRequest.cs` |
| `Domain` | `src/Ahasend/Models/Domain.cs` |
| `CreateDomainError` | `src/Ahasend/Errors/CreateDomainError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteDomain

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `DeleteDomain(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Domain`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteDomainError>> DeleteDomainAsResult(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainRequest` | `src/Ahasend/Requests/Domains/DeleteDomainRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteDomainError` | `src/Ahasend/Errors/DeleteDomainError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetDomain

- **Auth**: `options.BearerAuth`
- **Signature**: `GetDomain(GetDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Domain`
- **Returns**: `Domain`
- **Result**: `Task<ApiResult<Domain, GetDomainError>> GetDomainAsResult(GetDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainRequest` | `src/Ahasend/Requests/Domains/GetDomainRequest.cs` |
| `Domain` | `src/Ahasend/Models/Domain.cs` |
| `GetDomainError` | `src/Ahasend/Errors/GetDomainError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetDomains

- **Auth**: `options.BearerAuth`
- **Signature**: `GetDomains(GetDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `dns_valid` ← `DnsValid`, `sending_type` ← `SendingType`, `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedDomainsResponse`
- **Result**: `Task<ApiResult<PaginatedDomainsResponse, GetDomainsError>> GetDomainsAsResult(GetDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainsRequest` | `src/Ahasend/Requests/Domains/GetDomainsRequest.cs` |
| `SendingTypeGetDomains` | `src/Ahasend/Models/Enums/SendingTypeGetDomains.cs` |
| `PaginatedDomainsResponse` | `src/Ahasend/Models/PaginatedDomainsResponse.cs` |
| `GetDomainsError` | `src/Ahasend/Errors/GetDomainsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateDomain

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateDomain(UpdateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Domain`, `Body`
- **Returns**: `Domain`
- **Result**: `Task<ApiResult<Domain, UpdateDomainError>> UpdateDomainAsResult(UpdateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainOperationRequest` | `src/Ahasend/Requests/Domains/UpdateDomainOperationRequest.cs` |
| `UpdateDomainRequest` | `src/Ahasend/Models/UpdateDomainRequest.cs` |
| `Domain` | `src/Ahasend/Models/Domain.cs` |
| `UpdateDomainError` | `src/Ahasend/Errors/UpdateDomainError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

