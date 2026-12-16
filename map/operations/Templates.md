<!-- Generated file — do not edit; regenerated with the SDK. -->

# Templates — operations

Accessor: `client.Templates` · Source: `src/Ahasend/Api/Templates.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateTemplate(CreateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Template`
- **Result**: `Task<ApiResult<Template, CreateTemplateError>> CreateTemplateAsResult(CreateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTemplateOperationRequest` | `src/Ahasend/Requests/Templates/CreateTemplateOperationRequest.cs` |
| `CreateTemplateRequest` | `src/Ahasend/Models/CreateTemplateRequest.cs` |
| `Template` | `src/Ahasend/Models/Template.cs` |
| `CreateTemplateError` | `src/Ahasend/Errors/CreateTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteTemplate(DeleteTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteTemplateError>> DeleteTemplateAsResult(DeleteTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTemplateRequest` | `src/Ahasend/Requests/Templates/DeleteTemplateRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteTemplateError` | `src/Ahasend/Errors/DeleteTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DiscardTemplateDraft

- **Auth**: `options.BearerAuth`
- **Signature**: `DiscardTemplateDraft(DiscardTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `Template`
- **Result**: `Task<ApiResult<Template, DiscardTemplateDraftError>> DiscardTemplateDraftAsResult(DiscardTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DiscardTemplateDraftError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DiscardTemplateDraftRequest` | `src/Ahasend/Requests/Templates/DiscardTemplateDraftRequest.cs` |
| `Template` | `src/Ahasend/Models/Template.cs` |
| `DiscardTemplateDraftError` | `src/Ahasend/Errors/DiscardTemplateDraftError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `GetTemplate(GetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `Template`
- **Result**: `Task<ApiResult<Template, GetTemplateError>> GetTemplateAsResult(GetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemplateRequest` | `src/Ahasend/Requests/Templates/GetTemplateRequest.cs` |
| `Template` | `src/Ahasend/Models/Template.cs` |
| `GetTemplateError` | `src/Ahasend/Errors/GetTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetTemplateDraft

- **Auth**: `options.BearerAuth`
- **Signature**: `GetTemplateDraft(GetTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `TemplateDraft`
- **Result**: `Task<ApiResult<TemplateDraft, GetTemplateDraftError>> GetTemplateDraftAsResult(GetTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTemplateDraftError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemplateDraftRequest` | `src/Ahasend/Requests/Templates/GetTemplateDraftRequest.cs` |
| `TemplateDraft` | `src/Ahasend/Models/TemplateDraft.cs` |
| `GetTemplateDraftError` | `src/Ahasend/Errors/GetTemplateDraftError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetTemplateVersion

- **Auth**: `options.BearerAuth`
- **Signature**: `GetTemplateVersion(GetTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`, `VersionId`
- **Returns**: `TemplateVersionDetail`
- **Result**: `Task<ApiResult<TemplateVersionDetail, GetTemplateVersionError>> GetTemplateVersionAsResult(GetTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemplateVersionRequest` | `src/Ahasend/Requests/Templates/GetTemplateVersionRequest.cs` |
| `TemplateVersionDetail` | `src/Ahasend/Models/TemplateVersionDetail.cs` |
| `GetTemplateVersionError` | `src/Ahasend/Errors/GetTemplateVersionError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### ListTemplateVersions

- **Auth**: `options.BearerAuth`
- **Signature**: `ListTemplateVersions(ListTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `TemplateVersionsResponse`
- **Result**: `Task<ApiResult<TemplateVersionsResponse, ListTemplateVersionsError>> ListTemplateVersionsAsResult(ListTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTemplateVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTemplateVersionsRequest` | `src/Ahasend/Requests/Templates/ListTemplateVersionsRequest.cs` |
| `TemplateVersionsResponse` | `src/Ahasend/Models/TemplateVersionsResponse.cs` |
| `ListTemplateVersionsError` | `src/Ahasend/Errors/ListTemplateVersionsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### ListTemplates

- **Auth**: `options.BearerAuth`
- **Signature**: `ListTemplates(ListTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedTemplatesResponse`
- **Result**: `Task<ApiResult<PaginatedTemplatesResponse, ListTemplatesError>> ListTemplatesAsResult(ListTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTemplatesRequest` | `src/Ahasend/Requests/Templates/ListTemplatesRequest.cs` |
| `PaginatedTemplatesResponse` | `src/Ahasend/Models/PaginatedTemplatesResponse.cs` |
| `ListTemplatesError` | `src/Ahasend/Errors/ListTemplatesError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### PublishTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `PublishTemplate(PublishTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`
- **Returns**: `Template`
- **Result**: `Task<ApiResult<Template, PublishTemplateError>> PublishTemplateAsResult(PublishTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PublishTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublishTemplateRequest` | `src/Ahasend/Requests/Templates/PublishTemplateRequest.cs` |
| `Template` | `src/Ahasend/Models/Template.cs` |
| `PublishTemplateError` | `src/Ahasend/Errors/PublishTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### RestoreTemplateVersion

- **Auth**: `options.BearerAuth`
- **Signature**: `RestoreTemplateVersion(RestoreTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`, `VersionId`
- **Returns**: `Template`
- **Result**: `Task<ApiResult<Template, RestoreTemplateVersionError>> RestoreTemplateVersionAsResult(RestoreTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreTemplateVersionOperationRequest` | `src/Ahasend/Requests/Templates/RestoreTemplateVersionOperationRequest.cs` |
| `RestoreTemplateVersionRequest` | `src/Ahasend/Models/RestoreTemplateVersionRequest.cs` |
| `Template` | `src/Ahasend/Models/Template.cs` |
| `RestoreTemplateVersionError` | `src/Ahasend/Errors/RestoreTemplateVersionError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateTemplate

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateTemplate(UpdateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `TemplateId`, `Body`
- **Returns**: `Template`
- **Result**: `Task<ApiResult<Template, UpdateTemplateError>> UpdateTemplateAsResult(UpdateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTemplateOperationRequest` | `src/Ahasend/Requests/Templates/UpdateTemplateOperationRequest.cs` |
| `UpdateTemplateRequest` | `src/Ahasend/Models/UpdateTemplateRequest.cs` |
| `Template` | `src/Ahasend/Models/Template.cs` |
| `UpdateTemplateError` | `src/Ahasend/Errors/UpdateTemplateError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

