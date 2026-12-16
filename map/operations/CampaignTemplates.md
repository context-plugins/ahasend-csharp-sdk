<!-- Generated file — do not edit; regenerated with the SDK. -->

# CampaignTemplates — operations

Accessor: `client.CampaignTemplates` · Source: `src/Ahasend/Api/CampaignTemplates.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCampaignTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateCampaignTemplate(CreateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CampaignTemplate`
- **Result**: `Task<ApiResult<CampaignTemplate, CreateCampaignTemplateError>> CreateCampaignTemplateAsResult(CreateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCampaignTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCampaignTemplateOperationRequest` | `src/Ahasend/Requests/CampaignTemplates/CreateCampaignTemplateOperationRequest.cs` |
| `CreateCampaignTemplateRequest` | `src/Ahasend/Models/CreateCampaignTemplateRequest.cs` |
| `CampaignTemplate` | `src/Ahasend/Models/CampaignTemplate.cs` |
| `CreateCampaignTemplateError` | `src/Ahasend/Errors/CreateCampaignTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteCampaignTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteCampaignTemplate(DeleteCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteCampaignTemplateError>> DeleteCampaignTemplateAsResult(DeleteCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCampaignTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignTemplateRequest` | `src/Ahasend/Requests/CampaignTemplates/DeleteCampaignTemplateRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteCampaignTemplateError` | `src/Ahasend/Errors/DeleteCampaignTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetCampaignTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCampaignTemplate(GetCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `CampaignTemplate`
- **Result**: `Task<ApiResult<CampaignTemplate, GetCampaignTemplateError>> GetCampaignTemplateAsResult(GetCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCampaignTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignTemplateRequest` | `src/Ahasend/Requests/CampaignTemplates/GetCampaignTemplateRequest.cs` |
| `CampaignTemplate` | `src/Ahasend/Models/CampaignTemplate.cs` |
| `GetCampaignTemplateError` | `src/Ahasend/Errors/GetCampaignTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### ListCampaignTemplates

- **Auth**: `options.BearerAuth`
- **Signature**: `ListCampaignTemplates(ListCampaignTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedCampaignTemplatesResponse`
- **Result**: `Task<ApiResult<PaginatedCampaignTemplatesResponse, ListCampaignTemplatesError>> ListCampaignTemplatesAsResult(ListCampaignTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCampaignTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCampaignTemplatesRequest` | `src/Ahasend/Requests/CampaignTemplates/ListCampaignTemplatesRequest.cs` |
| `PaginatedCampaignTemplatesResponse` | `src/Ahasend/Models/PaginatedCampaignTemplatesResponse.cs` |
| `ListCampaignTemplatesError` | `src/Ahasend/Errors/ListCampaignTemplatesError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateCampaignTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateCampaignTemplate(UpdateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`, `Body`
- **Returns**: `CampaignTemplate`
- **Result**: `Task<ApiResult<CampaignTemplate, UpdateCampaignTemplateError>> UpdateCampaignTemplateAsResult(UpdateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignTemplateOperationRequest` | `src/Ahasend/Requests/CampaignTemplates/UpdateCampaignTemplateOperationRequest.cs` |
| `UpdateCampaignTemplateRequest` | `src/Ahasend/Models/UpdateCampaignTemplateRequest.cs` |
| `CampaignTemplate` | `src/Ahasend/Models/CampaignTemplate.cs` |
| `UpdateCampaignTemplateError` | `src/Ahasend/Errors/UpdateCampaignTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

