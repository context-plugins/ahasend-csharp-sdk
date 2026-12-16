<!-- Generated file — do not edit; regenerated with the SDK. -->

# Lists — operations

Accessor: `client.Lists` · Source: `src/Ahasend/Api/Lists.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchAddListContacts

- **Auth**: `options.BearerAuth`
- **Signature**: `BatchAddListContacts(BatchAddListContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ListId`, `Body`
- **Returns**: `BatchAddListContactsResponse`
- **Result**: `Task<ApiResult<BatchAddListContactsResponse, BatchAddListContactsError>> BatchAddListContactsAsResult(BatchAddListContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAddListContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAddListContactsOperationRequest` | `src/Ahasend/Requests/Lists/BatchAddListContactsOperationRequest.cs` |
| `BatchAddListContactsRequest` | `src/Ahasend/Models/BatchAddListContactsRequest.cs` |
| `BatchAddListContactsResponse` | `src/Ahasend/Models/BatchAddListContactsResponse.cs` |
| `BatchAddListContactsError` | `src/Ahasend/Errors/BatchAddListContactsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### CreateList

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateList(CreateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `ContactList`
- **Result**: `Task<ApiResult<ContactList, CreateListError>> CreateListAsResult(CreateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateListError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateListRequest` | `src/Ahasend/Requests/Lists/CreateListRequest.cs` |
| `CreateContactListRequest` | `src/Ahasend/Models/CreateContactListRequest.cs` |
| `ContactList` | `src/Ahasend/Models/ContactList.cs` |
| `CreateListError` | `src/Ahasend/Errors/CreateListError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteList

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteList(DeleteListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ListId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteListError>> DeleteListAsResult(DeleteListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteListError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteListRequest` | `src/Ahasend/Requests/Lists/DeleteListRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteListError` | `src/Ahasend/Errors/DeleteListError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### DeleteListContact

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteListContact(DeleteListContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ListId`, `IdOrEmail`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, DeleteListContactError>> DeleteListContactAsResult(DeleteListContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteListContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteListContactRequest` | `src/Ahasend/Requests/Lists/DeleteListContactRequest.cs` |
| `SuccessResponse` | `src/Ahasend/Models/SuccessResponse.cs` |
| `DeleteListContactError` | `src/Ahasend/Errors/DeleteListContactError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetContactLists

- **Auth**: `options.BearerAuth`
- **Signature**: `GetContactLists(GetContactListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `IdOrEmail`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`, `subscription_status` ← `SubscriptionStatus`
- **Returns**: `PaginatedListContactsResponse`
- **Result**: `Task<ApiResult<PaginatedListContactsResponse, GetContactListsError>> GetContactListsAsResult(GetContactListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContactListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactListsRequest` | `src/Ahasend/Requests/Lists/GetContactListsRequest.cs` |
| `SubscriptionStatusVariantIvzoyb` | `src/Ahasend/Models/Enums/SubscriptionStatusVariantIvzoyb.cs` |
| `PaginatedListContactsResponse` | `src/Ahasend/Models/PaginatedListContactsResponse.cs` |
| `GetContactListsError` | `src/Ahasend/Errors/GetContactListsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetList

- **Auth**: `options.BearerAuth`
- **Signature**: `GetList(GetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ListId`
- **Returns**: `ContactList`
- **Result**: `Task<ApiResult<ContactList, GetListError>> GetListAsResult(GetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetListError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetListRequest` | `src/Ahasend/Requests/Lists/GetListRequest.cs` |
| `ContactList` | `src/Ahasend/Models/ContactList.cs` |
| `GetListError` | `src/Ahasend/Errors/GetListError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetListContacts

- **Auth**: `options.BearerAuth`
- **Signature**: `GetListContacts(GetListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ListId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`, `subscription_status` ← `SubscriptionStatus`, `email` ← `Email`, `include_contacts` ← `IncludeContacts`
- **Returns**: `PaginatedListContactsResponse`
- **Result**: `Task<ApiResult<PaginatedListContactsResponse, GetListContactsError>> GetListContactsAsResult(GetListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetListContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetListContactsRequest` | `src/Ahasend/Requests/Lists/GetListContactsRequest.cs` |
| `SubscriptionStatusVariantIvzoyb` | `src/Ahasend/Models/Enums/SubscriptionStatusVariantIvzoyb.cs` |
| `PaginatedListContactsResponse` | `src/Ahasend/Models/PaginatedListContactsResponse.cs` |
| `GetListContactsError` | `src/Ahasend/Errors/GetListContactsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### GetLists

- **Auth**: `options.BearerAuth`
- **Signature**: `GetLists(GetListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `after` ← `After`, `before` ← `Before`, `name` ← `Name`
- **Returns**: `PaginatedContactListsResponse`
- **Result**: `Task<ApiResult<PaginatedContactListsResponse, GetListsError>> GetListsAsResult(GetListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetListsRequest` | `src/Ahasend/Requests/Lists/GetListsRequest.cs` |
| `PaginatedContactListsResponse` | `src/Ahasend/Models/PaginatedContactListsResponse.cs` |
| `GetListsError` | `src/Ahasend/Errors/GetListsError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpdateList

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateList(UpdateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ListId`, `Body`
- **Returns**: `ContactList`
- **Result**: `Task<ApiResult<ContactList, UpdateListError>> UpdateListAsResult(UpdateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateListError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateListRequest` | `src/Ahasend/Requests/Lists/UpdateListRequest.cs` |
| `UpdateContactListRequest` | `src/Ahasend/Models/UpdateContactListRequest.cs` |
| `ContactList` | `src/Ahasend/Models/ContactList.cs` |
| `UpdateListError` | `src/Ahasend/Errors/UpdateListError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

### UpsertListContact

- **Auth**: `options.BearerAuth`
- **Signature**: `UpsertListContact(UpsertListContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ListId`, `IdOrEmail`, `Body`
- **Returns**: `ListContact`
- **Result**: `Task<ApiResult<ListContact, UpsertListContactError>> UpsertListContactAsResult(UpsertListContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpsertListContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpsertListContactOperationRequest` | `src/Ahasend/Requests/Lists/UpsertListContactOperationRequest.cs` |
| `UpsertListContactRequest` | `src/Ahasend/Models/UpsertListContactRequest.cs` |
| `ListContact` | `src/Ahasend/Models/ListContact.cs` |
| `UpsertListContactError` | `src/Ahasend/Errors/UpsertListContactError.cs` |
| `ErrorResponseModel` | `src/Ahasend/Models/ErrorResponseModel.cs` |

