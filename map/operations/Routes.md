<!-- Generated file — do not edit; regenerated with the SDK. -->

# Routes — operations

Accessor: `client.Routes` · Source: `src/Ahasend/Api/Routes.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRoute

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `CreateRoute(CreateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `CreatedRoute`
- **Result**: `Task<ApiResult<CreatedRoute, CreateRouteError>> CreateRouteAsResult(CreateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRouteError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRouteOperationRequest` | `src/Ahasend/Requests/Routes/CreateRouteOperationRequest.cs` |
| `CreateRouteRequest` | `src/Ahasend/Models/CreateRouteRequest.cs` |
| `CreatedRoute` | `src/Ahasend/Models/CreatedRoute.cs` |
| `CreateRouteError` | `src/Ahasend/Errors/CreateRouteError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteRoute

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `DeleteRoute(DeleteRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `RouteId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteRouteError>> DeleteRouteAsResult(DeleteRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRouteError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRouteRequest` | `src/Ahasend/Requests/Routes/DeleteRouteRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteRouteError` | `src/Ahasend/Errors/DeleteRouteError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetRoute

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetRoute(GetRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `RouteId`
- **Returns**: `Route`
- **Result**: `Task<ApiResult<Route, GetRouteError>> GetRouteAsResult(GetRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRouteError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRouteRequest` | `src/Ahasend/Requests/Routes/GetRouteRequest.cs` |
| `Route` | `src/Ahasend/Models/Route.cs` |
| `GetRouteError` | `src/Ahasend/Errors/GetRouteError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetRoutes

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `GetRoutes(GetRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `domain` ← `Domain`, `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`
- **Returns**: `PaginatedRoutesResponse`
- **Result**: `Task<ApiResult<PaginatedRoutesResponse, GetRoutesError>> GetRoutesAsResult(GetRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoutesRequest` | `src/Ahasend/Requests/Routes/GetRoutesRequest.cs` |
| `PaginatedRoutesResponse` | `src/Ahasend/Models/PaginatedRoutesResponse.cs` |
| `GetRoutesError` | `src/Ahasend/Errors/GetRoutesError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateRoute

- **Auth**: `options.BearerAuth` OR `options.BearerAuth`
- **Signature**: `UpdateRoute(UpdateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `RouteId`, `Body`
- **Returns**: `Route`
- **Result**: `Task<ApiResult<Route, UpdateRouteError>> UpdateRouteAsResult(UpdateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRouteError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRouteOperationRequest` | `src/Ahasend/Requests/Routes/UpdateRouteOperationRequest.cs` |
| `UpdateRouteRequest` | `src/Ahasend/Models/UpdateRouteRequest.cs` |
| `Route` | `src/Ahasend/Models/Route.cs` |
| `UpdateRouteError` | `src/Ahasend/Errors/UpdateRouteError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

