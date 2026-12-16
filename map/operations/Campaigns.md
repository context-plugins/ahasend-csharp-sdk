<!-- Generated file — do not edit; regenerated with the SDK. -->

# Campaigns — operations

Accessor: `client.Campaigns` · Source: `src/Ahasend/Api/Campaigns.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateCampaign(CreateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Campaign`
- **Result**: `Task<ApiResult<Campaign, CreateCampaignError>> CreateCampaignAsResult(CreateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCampaignOperationRequest` | `src/Ahasend/Requests/Campaigns/CreateCampaignOperationRequest.cs` |
| `CreateCampaignRequest` | `src/Ahasend/Models/CreateCampaignRequest.cs` |
| `Campaign` | `src/Ahasend/Models/Campaign.cs` |
| `CreateCampaignError` | `src/Ahasend/Errors/CreateCampaignError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteCampaign(DeleteCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteCampaignError>> DeleteCampaignAsResult(DeleteCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignRequest` | `src/Ahasend/Requests/Campaigns/DeleteCampaignRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteCampaignError` | `src/Ahasend/Errors/DeleteCampaignError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DuplicateCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `DuplicateCampaign(DuplicateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`
- **Returns**: `Campaign`
- **Result**: `Task<ApiResult<Campaign, DuplicateCampaignError>> DuplicateCampaignAsResult(DuplicateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DuplicateCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DuplicateCampaignOperationRequest` | `src/Ahasend/Requests/Campaigns/DuplicateCampaignOperationRequest.cs` |
| `DuplicateCampaignRequest` | `src/Ahasend/Models/DuplicateCampaignRequest.cs` |
| `Campaign` | `src/Ahasend/Models/Campaign.cs` |
| `DuplicateCampaignError` | `src/Ahasend/Errors/DuplicateCampaignError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCampaign(GetCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`
- **Returns**: `Campaign`
- **Result**: `Task<ApiResult<Campaign, GetCampaignError>> GetCampaignAsResult(GetCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignRequest` | `src/Ahasend/Requests/Campaigns/GetCampaignRequest.cs` |
| `Campaign` | `src/Ahasend/Models/Campaign.cs` |
| `GetCampaignError` | `src/Ahasend/Errors/GetCampaignError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetCampaignStats

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCampaignStats(GetCampaignStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`
- **Returns**: `CampaignStats`
- **Result**: `Task<ApiResult<CampaignStats, GetCampaignStatsError>> GetCampaignStatsAsResult(GetCampaignStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCampaignStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCampaignStatsRequest` | `src/Ahasend/Requests/Campaigns/GetCampaignStatsRequest.cs` |
| `CampaignStats` | `src/Ahasend/Models/CampaignStats.cs` |
| `GetCampaignStatsError` | `src/Ahasend/Errors/GetCampaignStatsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### ListCampaignRecipients

- **Auth**: `options.BearerAuth`
- **Signature**: `ListCampaignRecipients(ListCampaignRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`
- **Query params (wire ← C#)**: `status` ← `Status`, `bounce_classification` ← `BounceClassification`, `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedCampaignRecipientsResponse`
- **Result**: `Task<ApiResult<PaginatedCampaignRecipientsResponse, ListCampaignRecipientsError>> ListCampaignRecipientsAsResult(ListCampaignRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCampaignRecipientsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCampaignRecipientsRequest` | `src/Ahasend/Requests/Campaigns/ListCampaignRecipientsRequest.cs` |
| `PaginatedCampaignRecipientsResponse` | `src/Ahasend/Models/PaginatedCampaignRecipientsResponse.cs` |
| `ListCampaignRecipientsError` | `src/Ahasend/Errors/ListCampaignRecipientsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### ListCampaigns

- **Auth**: `options.BearerAuth`
- **Signature**: `ListCampaigns(ListCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `status` ← `Status`, `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedCampaignsResponse`
- **Result**: `Task<ApiResult<PaginatedCampaignsResponse, ListCampaignsError>> ListCampaignsAsResult(ListCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCampaignsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCampaignsRequest` | `src/Ahasend/Requests/Campaigns/ListCampaignsRequest.cs` |
| `CampaignStatus` | `src/Ahasend/Models/Enums/CampaignStatus.cs` |
| `PaginatedCampaignsResponse` | `src/Ahasend/Models/PaginatedCampaignsResponse.cs` |
| `ListCampaignsError` | `src/Ahasend/Errors/ListCampaignsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### SendCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `SendCampaign(SendCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`
- **Returns**: `CampaignSend`
- **Result**: `Task<ApiResult<CampaignSend, SendCampaignError>> SendCampaignAsResult(SendCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetCampaignNotReady([NotNullWhen(true)] out CampaignNotReady? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendCampaignOperationRequest` | `src/Ahasend/Requests/Campaigns/SendCampaignOperationRequest.cs` |
| `SendCampaignRequest` | `src/Ahasend/Models/SendCampaignRequest.cs` |
| `CampaignSend` | `src/Ahasend/Models/CampaignSend.cs` |
| `SendCampaignError` | `src/Ahasend/Errors/SendCampaignError.cs` |
| `CampaignNotReady` | `src/Ahasend/Models/CampaignNotReady.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### TestCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `TestCampaign(TestCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`, `Body`
- **Returns**: `CampaignTest`
- **Result**: `Task<ApiResult<CampaignTest, TestCampaignError>> TestCampaignAsResult(TestCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetCampaignNotReady([NotNullWhen(true)] out CampaignNotReady? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404, 409, 422, 429, 500, 502, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestCampaignOperationRequest` | `src/Ahasend/Requests/Campaigns/TestCampaignOperationRequest.cs` |
| `TestCampaignRequest` | `src/Ahasend/Models/TestCampaignRequest.cs` |
| `CampaignTest` | `src/Ahasend/Models/CampaignTest.cs` |
| `TestCampaignError` | `src/Ahasend/Errors/TestCampaignError.cs` |
| `CampaignNotReady` | `src/Ahasend/Models/CampaignNotReady.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UnscheduleCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `UnscheduleCampaign(UnscheduleCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`
- **Returns**: `Campaign`
- **Result**: `Task<ApiResult<Campaign, UnscheduleCampaignError>> UnscheduleCampaignAsResult(UnscheduleCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnscheduleCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnscheduleCampaignRequest` | `src/Ahasend/Requests/Campaigns/UnscheduleCampaignRequest.cs` |
| `Campaign` | `src/Ahasend/Models/Campaign.cs` |
| `UnscheduleCampaignError` | `src/Ahasend/Errors/UnscheduleCampaignError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateCampaign

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateCampaign(UpdateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CampaignId`, `Body`
- **Returns**: `Campaign`
- **Result**: `Task<ApiResult<Campaign, UpdateCampaignError>> UpdateCampaignAsResult(UpdateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCampaignOperationRequest` | `src/Ahasend/Requests/Campaigns/UpdateCampaignOperationRequest.cs` |
| `UpdateCampaignRequest` | `src/Ahasend/Models/UpdateCampaignRequest.cs` |
| `Campaign` | `src/Ahasend/Models/Campaign.cs` |
| `UpdateCampaignError` | `src/Ahasend/Errors/UpdateCampaignError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

