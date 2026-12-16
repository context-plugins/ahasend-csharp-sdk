<!-- Generated file — do not edit; regenerated with the SDK. -->

# Statistics — operations

Accessor: `client.Statistics` · Source: `src/Ahasend/Api/Statistics.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBounceStatistics

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetBounceStatistics(GetBounceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `from_time` ← `FromTime`, `to_time` ← `ToTime`, `sender_domain` ← `SenderDomain`, `recipient_domains` ← `RecipientDomains`, `tags` ← `Tags`, `group_by` ← `GroupBy`
- **Returns**: `BounceStatisticsResponse`
- **Result**: `Task<ApiResult<BounceStatisticsResponse, GetBounceStatisticsError>> GetBounceStatisticsAsResult(GetBounceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBounceStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBounceStatisticsRequest` | `src/Ahasend/Requests/Statistics/GetBounceStatisticsRequest.cs` |
| `GroupBy` | `src/Ahasend/Models/Enums/GroupBy.cs` |
| `BounceStatisticsResponse` | `src/Ahasend/Models/BounceStatisticsResponse.cs` |
| `GetBounceStatisticsError` | `src/Ahasend/Errors/GetBounceStatisticsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetDeliverabilityStatistics

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetDeliverabilityStatistics(GetDeliverabilityStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `from_time` ← `FromTime`, `to_time` ← `ToTime`, `sender_domain` ← `SenderDomain`, `recipient_domains` ← `RecipientDomains`, `tags` ← `Tags`, `group_by` ← `GroupBy`
- **Returns**: `DeliverabilityStatisticsResponse`
- **Result**: `Task<ApiResult<DeliverabilityStatisticsResponse, GetDeliverabilityStatisticsError>> GetDeliverabilityStatisticsAsResult(GetDeliverabilityStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeliverabilityStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeliverabilityStatisticsRequest` | `src/Ahasend/Requests/Statistics/GetDeliverabilityStatisticsRequest.cs` |
| `GroupBy` | `src/Ahasend/Models/Enums/GroupBy.cs` |
| `DeliverabilityStatisticsResponse` | `src/Ahasend/Models/DeliverabilityStatisticsResponse.cs` |
| `GetDeliverabilityStatisticsError` | `src/Ahasend/Errors/GetDeliverabilityStatisticsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetDeliveryTimeStatistics

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetDeliveryTimeStatistics(GetDeliveryTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `from_time` ← `FromTime`, `to_time` ← `ToTime`, `sender_domain` ← `SenderDomain`, `recipient_domains` ← `RecipientDomains`, `tags` ← `Tags`, `group_by` ← `GroupBy`
- **Returns**: `DeliveryTimeStatisticsResponse`
- **Result**: `Task<ApiResult<DeliveryTimeStatisticsResponse, GetDeliveryTimeStatisticsError>> GetDeliveryTimeStatisticsAsResult(GetDeliveryTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeliveryTimeStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeliveryTimeStatisticsRequest` | `src/Ahasend/Requests/Statistics/GetDeliveryTimeStatisticsRequest.cs` |
| `GroupBy` | `src/Ahasend/Models/Enums/GroupBy.cs` |
| `DeliveryTimeStatisticsResponse` | `src/Ahasend/Models/DeliveryTimeStatisticsResponse.cs` |
| `GetDeliveryTimeStatisticsError` | `src/Ahasend/Errors/GetDeliveryTimeStatisticsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

