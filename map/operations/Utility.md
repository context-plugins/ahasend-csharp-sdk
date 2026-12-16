<!-- Generated file — do not edit; regenerated with the SDK. -->

# Utility — operations

Accessor: `client.Utility` · Source: `src/Ahasend/Api/Utility.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Ping

- **Auth**: `options.BearerAuth`
- **Signature**: `Ping(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, PingError>> PingAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PingError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `PingError` | `src/Ahasend/Errors/PingError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

