<!-- Generated file — do not edit; regenerated with the SDK. -->

# Accounts — operations

Accessor: `client.Accounts` · Source: `src/Ahasend/Api/Accounts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAccountMember

- **Auth**: `options.BearerAuth`
- **Signature**: `AddAccountMember(AddAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `UserAccount`
- **Result**: `Task<ApiResult<UserAccount, AddAccountMemberError>> AddAccountMemberAsResult(AddAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddAccountMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAccountMemberRequest` | `src/Ahasend/Requests/Accounts/AddAccountMemberRequest.cs` |
| `AddMemberRequest` | `src/Ahasend/Models/AddMemberRequest.cs` |
| `UserAccount` | `src/Ahasend/Models/UserAccount.cs` |
| `AddAccountMemberError` | `src/Ahasend/Errors/AddAccountMemberError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `GetAccount(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `Account`
- **Result**: `Task<ApiResult<Account, GetAccountError>> GetAccountAsResult(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountRequest` | `src/Ahasend/Requests/Accounts/GetAccountRequest.cs` |
| `Account` | `src/Ahasend/Models/Account.cs` |
| `GetAccountError` | `src/Ahasend/Errors/GetAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetAccountMembers

- **Auth**: `options.BearerAuth`
- **Signature**: `GetAccountMembers(GetAccountMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `AccountMembersResponse`
- **Result**: `Task<ApiResult<AccountMembersResponse, GetAccountMembersError>> GetAccountMembersAsResult(GetAccountMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountMembersRequest` | `src/Ahasend/Requests/Accounts/GetAccountMembersRequest.cs` |
| `AccountMembersResponse` | `src/Ahasend/Models/AccountMembersResponse.cs` |
| `GetAccountMembersError` | `src/Ahasend/Errors/GetAccountMembersError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### RemoveAccountMember

- **Auth**: `options.BearerAuth`
- **Signature**: `RemoveAccountMember(RemoveAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `UserId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, RemoveAccountMemberError>> RemoveAccountMemberAsResult(RemoveAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveAccountMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveAccountMemberRequest` | `src/Ahasend/Requests/Accounts/RemoveAccountMemberRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `RemoveAccountMemberError` | `src/Ahasend/Errors/RemoveAccountMemberError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateAccount

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateAccount(UpdateAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Account`
- **Result**: `Task<ApiResult<Account, UpdateAccountError>> UpdateAccountAsResult(UpdateAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccountOperationRequest` | `src/Ahasend/Requests/Accounts/UpdateAccountOperationRequest.cs` |
| `UpdateAccountRequest` | `src/Ahasend/Models/UpdateAccountRequest.cs` |
| `Account` | `src/Ahasend/Models/Account.cs` |
| `UpdateAccountError` | `src/Ahasend/Errors/UpdateAccountError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

