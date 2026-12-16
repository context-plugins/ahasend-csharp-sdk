<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contacts — operations

Accessor: `client.Contacts` · Source: `src/Ahasend/Api/Contacts.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchUpsertContacts

- **Auth**: `options.BearerAuth`
- **Signature**: `BatchUpsertContacts(BatchUpsertContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `BatchUpsertContactsResponse`
- **Result**: `Task<ApiResult<BatchUpsertContactsResponse, BatchUpsertContactsError>> BatchUpsertContactsAsResult(BatchUpsertContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchUpsertContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpsertContactsOperationRequest` | `src/Ahasend/Requests/Contacts/BatchUpsertContactsOperationRequest.cs` |
| `BatchUpsertContactsRequest` | `src/Ahasend/Models/BatchUpsertContactsRequest.cs` |
| `BatchUpsertContactsResponse` | `src/Ahasend/Models/BatchUpsertContactsResponse.cs` |
| `BatchUpsertContactsError` | `src/Ahasend/Errors/BatchUpsertContactsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### CreateContact

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateContact(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Contact`
- **Result**: `Task<ApiResult<Contact, CreateContactError>> CreateContactAsResult(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactOperationRequest` | `src/Ahasend/Requests/Contacts/CreateContactOperationRequest.cs` |
| `CreateContactRequest` | `src/Ahasend/Models/CreateContactRequest.cs` |
| `Contact` | `src/Ahasend/Models/Contact.cs` |
| `CreateContactError` | `src/Ahasend/Errors/CreateContactError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteContact

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteContact(DeleteContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `IdOrEmail`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteContactError>> DeleteContactAsResult(DeleteContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactRequest` | `src/Ahasend/Requests/Contacts/DeleteContactRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteContactError` | `src/Ahasend/Errors/DeleteContactError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetContact

- **Auth**: `options.BearerAuth`
- **Signature**: `GetContact(GetContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `IdOrEmail`
- **Returns**: `Contact`
- **Result**: `Task<ApiResult<Contact, GetContactError>> GetContactAsResult(GetContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactRequest` | `src/Ahasend/Requests/Contacts/GetContactRequest.cs` |
| `Contact` | `src/Ahasend/Models/Contact.cs` |
| `GetContactError` | `src/Ahasend/Errors/GetContactError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetContacts

- **Auth**: `options.BearerAuth`
- **Signature**: `GetContacts(GetContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`, `email` ← `Email`, `status` ← `Status`, `subscribed` ← `Subscribed`, `from_time` ← `FromTime`, `to_time` ← `ToTime`
- **Returns**: `PaginatedContactsResponse`
- **Result**: `Task<ApiResult<PaginatedContactsResponse, GetContactsError>> GetContactsAsResult(GetContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactsRequest` | `src/Ahasend/Requests/Contacts/GetContactsRequest.cs` |
| `Status` | `src/Ahasend/Models/Enums/Status.cs` |
| `PaginatedContactsResponse` | `src/Ahasend/Models/PaginatedContactsResponse.cs` |
| `GetContactsError` | `src/Ahasend/Errors/GetContactsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateContact

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateContact(UpdateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `IdOrEmail`, `Body`
- **Returns**: `Contact`
- **Result**: `Task<ApiResult<Contact, UpdateContactError>> UpdateContactAsResult(UpdateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactOperationRequest` | `src/Ahasend/Requests/Contacts/UpdateContactOperationRequest.cs` |
| `UpdateContactRequest` | `src/Ahasend/Models/UpdateContactRequest.cs` |
| `Contact` | `src/Ahasend/Models/Contact.cs` |
| `UpdateContactError` | `src/Ahasend/Errors/UpdateContactError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

