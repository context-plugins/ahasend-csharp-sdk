<!-- Generated file — do not edit; regenerated with the SDK. -->

# EmailApi — operations

Accessor: `client.EmailApi` · Source: `src/Ahasend/Api/EmailApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SendEmail

- **Server group**: `DefaultAhaSendEmailApi`
- **Auth**: `options.ApiKey`
- **Signature**: `SendEmail(SendEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SuccessfulResponse`
- **Result**: `Task<ApiResult<SuccessfulResponse, SendEmailError>> SendEmailAsResult(SendEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendEmailError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestResponse([NotNullWhen(true)] out BadRequestResponse? value)` [400] · `TryGetAccessDeniedResponse([NotNullWhen(true)] out AccessDeniedResponse? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendEmailRequest` | `src/Ahasend/Requests/EmailApi/SendEmailRequest.cs` |
| `Email` | `src/Ahasend/Models/Email.cs` |
| `SuccessfulResponse` | `src/Ahasend/Models/SuccessfulResponse.cs` |
| `SendEmailError` | `src/Ahasend/Errors/SendEmailError.cs` |
| `BadRequestResponse` | `src/Ahasend/Models/BadRequestResponse.cs` |
| `AccessDeniedResponse` | `src/Ahasend/Models/AccessDeniedResponse.cs` |

