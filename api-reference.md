# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AhasendClient](src/Ahasend/AhasendClient.cs)

## ApiKeys

> Source: [ApiKeys](src/Ahasend/Api/ApiKeys.cs)

<details>
<summary><code>Task&lt;V2AccountsApiKeysResponse&gt; CreateApiKey(CreateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new API key with the specified scopes

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeys.CreateApiKey(new CreateApiKeyOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateApiKeyRequest { Label = "some example string", Scopes = ["some example string"] },
    });
    // TODO: Handle 'response' of type V2AccountsApiKeysResponse
}
catch (ApiException<CreateApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApiKeys.CreateApiKeyAsResult(new CreateApiKeyOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateApiKeyRequest { Label = "some example string", Scopes = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type V2AccountsApiKeysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApiKeyOperationRequest](src/Ahasend/Requests/ApiKeys/CreateApiKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2AccountsApiKeysResponse](src/Ahasend/Models/V2AccountsApiKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateApiKeyError](src/Ahasend/Errors/CreateApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;V2AccountsApiKeysResponse, CreateApiKeyError&gt;&gt; CreateApiKeyAsResult(CreateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteApiKey(DeleteApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an API key

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeys.DeleteApiKey(new DeleteApiKeyRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApiKeys.DeleteApiKeyAsResult(new DeleteApiKeyRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApiKeyRequest](src/Ahasend/Requests/ApiKeys/DeleteApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteApiKeyError](src/Ahasend/Errors/DeleteApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteApiKeyError&gt;&gt; DeleteApiKeyAsResult(DeleteApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiKeyModel&gt; GetApiKey(GetApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a specific API key by ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeys.GetApiKey(new GetApiKeyRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiKeyModel
}
catch (ApiException<GetApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApiKeys.GetApiKeyAsResult(new GetApiKeyRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApiKeyModel
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiKeyRequest](src/Ahasend/Requests/ApiKeys/GetApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiKeyModel](src/Ahasend/Models/ApiKeyModel.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetApiKeyError](src/Ahasend/Errors/GetApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApiKeyModel, GetApiKeyError&gt;&gt; GetApiKeyAsResult(GetApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedApiKeysResponse&gt; GetApiKeys(GetApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of API keys for the account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeys.GetApiKeys(new GetApiKeysRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedApiKeysResponse
}
catch (ApiException<GetApiKeysError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApiKeys.GetApiKeysAsResult(new GetApiKeysRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedApiKeysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiKeysRequest](src/Ahasend/Requests/ApiKeys/GetApiKeysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedApiKeysResponse](src/Ahasend/Models/PaginatedApiKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetApiKeysError](src/Ahasend/Errors/GetApiKeysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedApiKeysResponse, GetApiKeysError&gt;&gt; GetApiKeysAsResult(GetApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiKeyModel&gt; UpdateApiKey(UpdateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing API key's label and scopes

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeys.UpdateApiKey(new UpdateApiKeyOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateApiKeyRequest { Label = "some example string" },
    });
    // TODO: Handle 'response' of type ApiKeyModel
}
catch (ApiException<UpdateApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApiKeys.UpdateApiKeyAsResult(new UpdateApiKeyOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new UpdateApiKeyRequest { Label = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApiKeyModel
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApiKeyOperationRequest](src/Ahasend/Requests/ApiKeys/UpdateApiKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiKeyModel](src/Ahasend/Models/ApiKeyModel.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateApiKeyError](src/Ahasend/Errors/UpdateApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApiKeyModel, UpdateApiKeyError&gt;&gt; UpdateApiKeyAsResult(UpdateApiKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Accounts

> Source: [Accounts](src/Ahasend/Api/Accounts.cs)

<details>
<summary><code>Task&lt;UserAccount&gt; AddAccountMember(AddAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a new member to the account

**Validation Requirements:**
- `email` must be a valid email address
- `role` must be one of: Administrator, Developer, Analyst, Billing Manager

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.AddAccountMember(new AddAccountMemberRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new AddMemberRequest { Email = "user@example.com", Role = RoleAddMemberRequest.Administrator },
    });
    // TODO: Handle 'response' of type UserAccount
}
catch (ApiException<AddAccountMemberError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.AddAccountMemberAsResult(new AddAccountMemberRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new AddMemberRequest { Email = "user@example.com", Role = RoleAddMemberRequest.Administrator },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UserAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAccountMemberRequest](src/Ahasend/Requests/Accounts/AddAccountMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UserAccount](src/Ahasend/Models/UserAccount.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[AddAccountMemberError](src/Ahasend/Errors/AddAccountMemberError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UserAccount, AddAccountMemberError&gt;&gt; AddAccountMemberAsResult(AddAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Account&gt; GetAccount(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns account information

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.GetAccount(new GetAccountRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<GetAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.GetAccountAsResult(new GetAccountRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Account
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountRequest](src/Ahasend/Requests/Accounts/GetAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/Ahasend/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetAccountError](src/Ahasend/Errors/GetAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Account, GetAccountError&gt;&gt; GetAccountAsResult(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountMembersResponse&gt; GetAccountMembers(GetAccountMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of account members

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.GetAccountMembers(new GetAccountMembersRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AccountMembersResponse
}
catch (ApiException<GetAccountMembersError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.GetAccountMembersAsResult(new GetAccountMembersRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AccountMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountMembersRequest](src/Ahasend/Requests/Accounts/GetAccountMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountMembersResponse](src/Ahasend/Models/AccountMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetAccountMembersError](src/Ahasend/Errors/GetAccountMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AccountMembersResponse, GetAccountMembersError&gt;&gt; GetAccountMembersAsResult(GetAccountMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; RemoveAccountMember(RemoveAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a member from the account

**Restrictions:**
- You cannot delete yourself
- You cannot delete the account owner

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.RemoveAccountMember(new RemoveAccountMemberRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<RemoveAccountMemberError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.RemoveAccountMemberAsResult(new RemoveAccountMemberRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveAccountMemberRequest](src/Ahasend/Requests/Accounts/RemoveAccountMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[RemoveAccountMemberError](src/Ahasend/Errors/RemoveAccountMemberError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, RemoveAccountMemberError&gt;&gt; RemoveAccountMemberAsResult(RemoveAccountMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Account&gt; UpdateAccount(UpdateAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates account settings

**Validation Requirements:**
- `name` must be maximum 255 characters
- `website` must be a domain such as `acme.com`, or an http(s) URL such as `https://acme.com`; it is stored as the host, so `https://acme.com/team` is read back as `acme.com`. Maximum 255 characters
- `message_metadata_retention` must be between 1 and 30 days
- `message_data_retention` must be between 0 and 30 days

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdateAccount(new UpdateAccountOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateAccountRequest(),
    });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<UpdateAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.UpdateAccountAsResult(new UpdateAccountOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new UpdateAccountRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Account
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccountOperationRequest](src/Ahasend/Requests/Accounts/UpdateAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/Ahasend/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateAccountError](src/Ahasend/Errors/UpdateAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Account, UpdateAccountError&gt;&gt; UpdateAccountAsResult(UpdateAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CampaignTemplates

> Source: [CampaignTemplates](src/Ahasend/Api/CampaignTemplates.cs)

<details>
<summary><code>Task&lt;CampaignTemplate&gt; CreateCampaignTemplate(CreateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a campaign template. A campaign template has no draft: what
the request sets is what a campaign made from the template copies.

`content.mjml` makes an `advanced` campaign template and
`content.html` an `html` one. A campaign template with neither must
name its `editor`; without `content` it is created with an empty
design, which the dashboard's editor opens. The editor never changes
after create.

MJML is compiled in strict mode, and HTML must use full `https://`
URLs for its images and stylesheets: the API cannot upload files.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CampaignTemplates.CreateCampaignTemplate(new CreateCampaignTemplateOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateCampaignTemplateRequest { Name = "some example string" },
    });
    // TODO: Handle 'response' of type CampaignTemplate
}
catch (ApiException<CreateCampaignTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CampaignTemplates.CreateCampaignTemplateAsResult(new CreateCampaignTemplateOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateCampaignTemplateRequest { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CampaignTemplate
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCampaignTemplateOperationRequest](src/Ahasend/Requests/CampaignTemplates/CreateCampaignTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignTemplate](src/Ahasend/Models/CampaignTemplate.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateCampaignTemplateError](src/Ahasend/Errors/CreateCampaignTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CampaignTemplate, CreateCampaignTemplateError&gt;&gt; CreateCampaignTemplateAsResult(CreateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteCampaignTemplate(DeleteCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a campaign template, as the dashboard does. Campaigns made
from it keep their own copies, and a second delete answers 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CampaignTemplates.DeleteCampaignTemplate(new DeleteCampaignTemplateRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteCampaignTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CampaignTemplates.DeleteCampaignTemplateAsResult(new DeleteCampaignTemplateRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCampaignTemplateRequest](src/Ahasend/Requests/CampaignTemplates/DeleteCampaignTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteCampaignTemplateError](src/Ahasend/Errors/DeleteCampaignTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteCampaignTemplateError&gt;&gt; DeleteCampaignTemplateAsResult(DeleteCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignTemplate&gt; GetCampaignTemplate(GetCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one of the account's campaign templates with its content. A
transactional template's ID is not addressable here and answers 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CampaignTemplates.GetCampaignTemplate(new GetCampaignTemplateRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CampaignTemplate
}
catch (ApiException<GetCampaignTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CampaignTemplates.GetCampaignTemplateAsResult(new GetCampaignTemplateRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CampaignTemplate
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCampaignTemplateRequest](src/Ahasend/Requests/CampaignTemplates/GetCampaignTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignTemplate](src/Ahasend/Models/CampaignTemplate.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetCampaignTemplateError](src/Ahasend/Errors/GetCampaignTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CampaignTemplate, GetCampaignTemplateError&gt;&gt; GetCampaignTemplateAsResult(GetCampaignTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedCampaignTemplatesResponse&gt; ListCampaignTemplates(ListCampaignTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a cursor-paginated list of the account's campaign templates,
newest first. Transactional templates are a different resource and
never appear here. Each campaign template is listed without its
`content`; Get Campaign Template returns it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CampaignTemplates.ListCampaignTemplates(new ListCampaignTemplatesRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedCampaignTemplatesResponse
}
catch (ApiException<ListCampaignTemplatesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CampaignTemplates.ListCampaignTemplatesAsResult(new ListCampaignTemplatesRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedCampaignTemplatesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCampaignTemplatesRequest](src/Ahasend/Requests/CampaignTemplates/ListCampaignTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedCampaignTemplatesResponse](src/Ahasend/Models/PaginatedCampaignTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[ListCampaignTemplatesError](src/Ahasend/Errors/ListCampaignTemplatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedCampaignTemplatesResponse, ListCampaignTemplatesError&gt;&gt; ListCampaignTemplatesAsResult(ListCampaignTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignTemplate&gt; UpdateCampaignTemplate(UpdateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes a campaign template's name, its content, or both. A field the
request leaves out is neither changed nor checked. The change applies
at once; campaigns already made from the template keep their own
copies. A name or content equal to the stored one changes nothing, so
the same request can be repeated safely. The editor never changes.

The design of a `simple` campaign template can be changed only in the
dashboard: send only `content.text` for one. A design saved later in
the dashboard, also from an editor opened before this request,
replaces the design this request wrote.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CampaignTemplates.UpdateCampaignTemplate(new UpdateCampaignTemplateOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new UpdateCampaignTemplateRequest(),
    });
    // TODO: Handle 'response' of type CampaignTemplate
}
catch (ApiException<UpdateCampaignTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CampaignTemplates.UpdateCampaignTemplateAsResult(new UpdateCampaignTemplateOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new UpdateCampaignTemplateRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CampaignTemplate
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCampaignTemplateOperationRequest](src/Ahasend/Requests/CampaignTemplates/UpdateCampaignTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignTemplate](src/Ahasend/Models/CampaignTemplate.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateCampaignTemplateError](src/Ahasend/Errors/UpdateCampaignTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CampaignTemplate, UpdateCampaignTemplateError&gt;&gt; UpdateCampaignTemplateAsResult(UpdateCampaignTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Campaigns

> Source: [Campaigns](src/Ahasend/Api/Campaigns.cs)

<details>
<summary><code>Task&lt;Campaign&gt; CreateCampaign(CreateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a draft marketing campaign. Every field but `name` is
optional and can be set later with Update Campaign; the campaign
answers its `issues` until it is ready to send.

The design comes from `content` (`content.mjml` makes an `advanced`
design and `content.html` an `html` one), from an `editor` alone (an
empty design the dashboard's editor opens), or from a campaign
template named by `template_id`, which the campaign copies. MJML is
compiled in strict mode, and HTML must use full `https://` URLs for
its images and stylesheets: the API cannot upload files.

The subject, preview text, sender and reply-to are checked by the
rules of the dashboard, and their refusals use the dashboard's
sentences.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.CreateCampaign(new CreateCampaignOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateCampaignRequest { Name = "some example string" },
    });
    // TODO: Handle 'response' of type Campaign
}
catch (ApiException<CreateCampaignError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.CreateCampaignAsResult(new CreateCampaignOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateCampaignRequest { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Campaign
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCampaignOperationRequest](src/Ahasend/Requests/Campaigns/CreateCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Campaign](src/Ahasend/Models/Campaign.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateCampaignError](src/Ahasend/Errors/CreateCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Campaign, CreateCampaignError&gt;&gt; CreateCampaignAsResult(CreateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteCampaign(DeleteCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a draft campaign with its design and its list choices. A
campaign that is not a draft cannot be deleted, and a second delete
answers 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.DeleteCampaign(new DeleteCampaignRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteCampaignError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.DeleteCampaignAsResult(new DeleteCampaignRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCampaignRequest](src/Ahasend/Requests/Campaigns/DeleteCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteCampaignError](src/Ahasend/Errors/DeleteCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteCampaignError&gt;&gt; DeleteCampaignAsResult(DeleteCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Campaign&gt; DuplicateCampaign(DuplicateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Makes a new draft from a campaign in any status: a copy of its
design, its subject, preview text, sender and reply-to address, and
its lists that still exist, in the same order. The copy's design is
its own.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.DuplicateCampaign(new DuplicateCampaignOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
    });
    // TODO: Handle 'response' of type Campaign
}
catch (ApiException<DuplicateCampaignError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.DuplicateCampaignAsResult(new DuplicateCampaignOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Campaign
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DuplicateCampaignOperationRequest](src/Ahasend/Requests/Campaigns/DuplicateCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Campaign](src/Ahasend/Models/Campaign.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DuplicateCampaignError](src/Ahasend/Errors/DuplicateCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Campaign, DuplicateCampaignError&gt;&gt; DuplicateCampaignAsResult(DuplicateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Campaign&gt; GetCampaign(GetCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one of the account's campaigns with its lists, its content
and, for a draft, the issues that keep it from being sent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.GetCampaign(new GetCampaignRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Campaign
}
catch (ApiException<GetCampaignError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.GetCampaignAsResult(new GetCampaignRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Campaign
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCampaignRequest](src/Ahasend/Requests/Campaigns/GetCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Campaign](src/Ahasend/Models/Campaign.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetCampaignError](src/Ahasend/Errors/GetCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Campaign, GetCampaignError&gt;&gt; GetCampaignAsResult(GetCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignStats&gt; GetCampaignStats(GetCampaignStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the numbers of a campaign: its live counters, its stored
report and the rates from both, the numbers the dashboard's report
shows. The stored report is recounted from time to time; a request
that finds it missing or old asks for a recount and answers what is
stored.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.GetCampaignStats(new GetCampaignStatsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CampaignStats
}
catch (ApiException<GetCampaignStatsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.GetCampaignStatsAsResult(new GetCampaignStatsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CampaignStats
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCampaignStatsRequest](src/Ahasend/Requests/Campaigns/GetCampaignStatsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignStats](src/Ahasend/Models/CampaignStats.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetCampaignStatsError](src/Ahasend/Errors/GetCampaignStatsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CampaignStats, GetCampaignStatsError&gt;&gt; GetCampaignStatsAsResult(GetCampaignStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedCampaignRecipientsResponse&gt; ListCampaignRecipients(ListCampaignRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a cursor-paginated list of a campaign's recipients in one
status or with one bounce classification, by contact ID, the highest
first. Send exactly one of `status` and `bounce_classification`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.ListCampaignRecipients(new ListCampaignRecipientsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedCampaignRecipientsResponse
}
catch (ApiException<ListCampaignRecipientsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.ListCampaignRecipientsAsResult(new ListCampaignRecipientsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedCampaignRecipientsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCampaignRecipientsRequest](src/Ahasend/Requests/Campaigns/ListCampaignRecipientsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedCampaignRecipientsResponse](src/Ahasend/Models/PaginatedCampaignRecipientsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[ListCampaignRecipientsError](src/Ahasend/Errors/ListCampaignRecipientsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedCampaignRecipientsResponse, ListCampaignRecipientsError&gt;&gt; ListCampaignRecipientsAsResult(ListCampaignRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedCampaignsResponse&gt; ListCampaigns(ListCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a cursor-paginated list of the account's marketing campaigns,
newest first. Each campaign is listed without its lists, content and
issues; Get Campaign returns them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.ListCampaigns(new ListCampaignsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedCampaignsResponse
}
catch (ApiException<ListCampaignsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.ListCampaignsAsResult(new ListCampaignsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedCampaignsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCampaignsRequest](src/Ahasend/Requests/Campaigns/ListCampaignsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedCampaignsResponse](src/Ahasend/Models/PaginatedCampaignsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[ListCampaignsError](src/Ahasend/Errors/ListCampaignsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedCampaignsResponse, ListCampaignsError&gt;&gt; ListCampaignsAsResult(ListCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignSend&gt; SendCampaign(SendCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a draft campaign now, or at `send_at`. A campaign with any
issue is refused with the issues. The send then checks what would
stop the campaign at its send time: its sender domain must still be
verified and not paused, the account must be able to send, and its
lists must have subscribed contacts. For a send at a later time, a
block that a payment or the next billing period can clear is a
warning instead of a refusal.

The campaign moves to `validating` and goes through the same list
validation and review as a send from the dashboard, which move it on
from there. Read `status` and `status_reason` with Get Campaign. To
change the send time, unschedule the campaign and send it again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.SendCampaign(new SendCampaignOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
    });
    // TODO: Handle 'response' of type CampaignSend
}
catch (ApiException<SendCampaignError> ex)
{
    if (ex.Error.TryGetCampaignNotReady(out var error))
    {
        // TODO: Handle 'error' of type CampaignNotReady
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.SendCampaignAsResult(new SendCampaignOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CampaignSend
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCampaignNotReady(out var payload))
    {
        // TODO: Handle 'payload' of type CampaignNotReady
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendCampaignOperationRequest](src/Ahasend/Requests/Campaigns/SendCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignSend](src/Ahasend/Models/CampaignSend.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[SendCampaignError](src/Ahasend/Errors/SendCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CampaignSend, SendCampaignError&gt;&gt; SendCampaignAsResult(SendCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignTest&gt; TestCampaign(TestCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a test of a draft campaign to up to 5 addresses. Each address
gets the design with placeholders for the contact's fields; its
links lead to a contact that does not exist. A campaign with any
issue but `unsubscribe_link_missing` is refused with the issues.

An account can send 50 test emails per day (UTC), counted per
address, from the API and the dashboard together. An address the
mail server refused still counts; a test that sent nothing (502)
does not.

With an `Idempotency-Key`, a 2xx answer is stored and replayed, so a
retry with the same key sends nothing again. Unlike other
operations, a 4xx answer is not stored: it releases the key, so a
retry with the same key, for example after the daily limit resets,
is answered afresh.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.TestCampaign(new TestCampaignOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new TestCampaignRequest { To = ["some example string"] },
    });
    // TODO: Handle 'response' of type CampaignTest
}
catch (ApiException<TestCampaignError> ex)
{
    if (ex.Error.TryGetCampaignNotReady(out var error))
    {
        // TODO: Handle 'error' of type CampaignNotReady
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.TestCampaignAsResult(new TestCampaignOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new TestCampaignRequest { To = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CampaignTest
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCampaignNotReady(out var payload))
    {
        // TODO: Handle 'payload' of type CampaignNotReady
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestCampaignOperationRequest](src/Ahasend/Requests/Campaigns/TestCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignTest](src/Ahasend/Models/CampaignTest.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[TestCampaignError](src/Ahasend/Errors/TestCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CampaignTest, TestCampaignError&gt;&gt; TestCampaignAsResult(TestCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Campaign&gt; UnscheduleCampaign(UnscheduleCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a `validating` or `scheduled` campaign to `draft`: it cancels
the list validation that runs, or the scheduled send. A campaign that
has queued mail, or that is in any other status, cannot be
unscheduled. The request takes no body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.UnscheduleCampaign(new UnscheduleCampaignRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
    });
    // TODO: Handle 'response' of type Campaign
}
catch (ApiException<UnscheduleCampaignError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.UnscheduleCampaignAsResult(new UnscheduleCampaignRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Campaign
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnscheduleCampaignRequest](src/Ahasend/Requests/Campaigns/UnscheduleCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Campaign](src/Ahasend/Models/Campaign.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UnscheduleCampaignError](src/Ahasend/Errors/UnscheduleCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Campaign, UnscheduleCampaignError&gt;&gt; UnscheduleCampaignAsResult(UnscheduleCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Campaign&gt; UpdateCampaign(UpdateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes a draft campaign. A field the request leaves out is neither
changed nor checked, and `null` clears `subject`, `preheader`, `from`
and `reply_to`. A campaign that is not a draft cannot be changed.

The change waits for any other change of the same campaign, from the
dashboard or the API, and a send that starts after it reads it. The
design of a `simple` campaign can be changed only in the dashboard:
send only `content.text` for one. Between this request and a
dashboard editor open on the same campaign, the later design save
wins.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.UpdateCampaign(new UpdateCampaignOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new UpdateCampaignRequest(),
    });
    // TODO: Handle 'response' of type Campaign
}
catch (ApiException<UpdateCampaignError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Campaigns.UpdateCampaignAsResult(new UpdateCampaignOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CampaignId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new UpdateCampaignRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Campaign
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCampaignOperationRequest](src/Ahasend/Requests/Campaigns/UpdateCampaignOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Campaign](src/Ahasend/Models/Campaign.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateCampaignError](src/Ahasend/Errors/UpdateCampaignError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Campaign, UpdateCampaignError&gt;&gt; UpdateCampaignAsResult(UpdateCampaignOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Contacts

> Source: [Contacts](src/Ahasend/Api/Contacts.cs)

<details>
<summary><code>Task&lt;BatchUpsertContactsResponse&gt; BatchUpsertContacts(BatchUpsertContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Synchronously creates or updates one through 1,000 account-global
contacts. Duplicate normalized emails all fail without application;
deterministic record failures do not block valid records. Successful
effects and the optional idempotency replay response commit atomically
and use the ordinary 24-hour replay window. Malformed, empty, and
over-cap request 400s are also deterministic and replayable. Reusing a
key with a different method, resolved path, or semantic JSON payload
returns 422. An identical keyed request replays the same status and a
semantically equivalent JSON response.

Measured pacing guidance: batch size is a cap, not a throughput target.
Measure end-to-end latency with representative data, submit the next
synchronous batch only after the previous response, and reduce batch
size or pace requests when latency grows. Honor 429 responses before
continuing; the API makes no fixed throughput guarantee.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.BatchUpsertContacts(new BatchUpsertContactsOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new BatchUpsertContactsRequest { Data = [new BatchUpsertContactInput { Email = "user@example.com" }] },
    });
    // TODO: Handle 'response' of type BatchUpsertContactsResponse
}
catch (ApiException<BatchUpsertContactsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Contacts.BatchUpsertContactsAsResult(new BatchUpsertContactsOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new BatchUpsertContactsRequest { Data = [new BatchUpsertContactInput { Email = "user@example.com" }] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchUpsertContactsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchUpsertContactsOperationRequest](src/Ahasend/Requests/Contacts/BatchUpsertContactsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchUpsertContactsResponse](src/Ahasend/Models/BatchUpsertContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[BatchUpsertContactsError](src/Ahasend/Errors/BatchUpsertContactsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchUpsertContactsResponse, BatchUpsertContactsError&gt;&gt; BatchUpsertContactsAsResult(BatchUpsertContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Contact&gt; CreateContact(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates one account-global contact with no list membership. Email is
trimmed and lowercased. Writable attributes must match the account's
dashboard-managed definitions; validation, membership, and activity
fields are response-only. The contact cannot be campaign-targeted until
it is added to a list with the Lists endpoints. This operation does not
read or change suppression records.

The optional `Idempotency-Key` follows the ordinary 24-hour v2 replay contract.
Successful 201, controller-produced deterministic 400, and duplicate
contact 409 outcomes are stored for 24 hours. An identical request
replays the same status and semantically equivalent JSON body with
`Idempotent-Replayed: true`. Authentication, authorization, rate-limit,
payload-mismatch, and server-error responses are not stored. Reusing
the key with a different method, resolved path, or semantic JSON payload
returns 422.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.CreateContact(new CreateContactOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateContactRequest { Email = "user@example.com" },
    });
    // TODO: Handle 'response' of type Contact
}
catch (ApiException<CreateContactError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Contacts.CreateContactAsResult(new CreateContactOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateContactRequest { Email = "user@example.com" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Contact
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContactOperationRequest](src/Ahasend/Requests/Contacts/CreateContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Contact](src/Ahasend/Models/Contact.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateContactError](src/Ahasend/Errors/CreateContactError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Contact, CreateContactError&gt;&gt; CreateContactAsResult(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteContact(DeleteContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes one account-scoped contact. UUID-shaped path values
resolve by ID; all other values resolve by trimmed, lowercased email;
email identifiers must be percent-encoded exactly once as URL path
segments.

This is destructive history removal. Running and paused workflow
instances and their active jobs are cancelled, while the cancelled
workflow rows and events remain for audit. The contact and its
unsubscribe record, list memberships, campaign-recipient records, opens,
and clicks are permanently removed by cascades. Complaint, permanent,
and protected suppressions remain byte-for-byte unchanged. Prefer unsubscribe over
delete when the intent is only to prevent marketing delivery.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.DeleteContact(new DeleteContactRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdOrEmail = "some example string",
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteContactError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Contacts.DeleteContactAsResult(new DeleteContactRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdOrEmail = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactRequest](src/Ahasend/Requests/Contacts/DeleteContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteContactError](src/Ahasend/Errors/DeleteContactError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteContactError&gt;&gt; DeleteContactAsResult(DeleteContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Contact&gt; GetContact(GetContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one account-scoped contact. UUID-shaped values resolve by ID;
all other values resolve by trimmed, lowercased email. Email identifiers
must be percent-encoded exactly once as URL path segments; pass a raw
email to SDKs, including addresses such as `user+tag@example.com`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.GetContact(new GetContactRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdOrEmail = "some example string",
    });
    // TODO: Handle 'response' of type Contact
}
catch (ApiException<GetContactError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Contacts.GetContactAsResult(new GetContactRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdOrEmail = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Contact
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactRequest](src/Ahasend/Requests/Contacts/GetContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Contact](src/Ahasend/Models/Contact.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetContactError](src/Ahasend/Errors/GetContactError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Contact, GetContactError&gt;&gt; GetContactAsResult(GetContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedContactsResponse&gt; GetContacts(GetContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns account-global contacts in newest-first `(created_at, id)` order.
`after` and `before` are mutually exclusive. Attribute values are
recursive legacy JSON; they are intentionally broader than canonical
values accepted by contact writes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.GetContacts(new GetContactsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedContactsResponse
}
catch (ApiException<GetContactsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Contacts.GetContactsAsResult(new GetContactsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedContactsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactsRequest](src/Ahasend/Requests/Contacts/GetContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedContactsResponse](src/Ahasend/Models/PaginatedContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetContactsError](src/Ahasend/Errors/GetContactsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedContactsResponse, GetContactsError&gt;&gt; GetContactsAsResult(GetContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Contact&gt; UpdateContact(UpdateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially updates one account-scoped contact. UUID-shaped path values
resolve by ID; all other values resolve by trimmed, lowercased email.
Email identifiers must be percent-encoded exactly once as URL path
segments. A null attribute member deletes that key; the other writable
values remain canonical and dashboard-definition driven. Subscription
changes are independent of suppression records.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.UpdateContact(new UpdateContactOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdOrEmail = "some example string",
        Body = new UpdateContactRequest(),
    });
    // TODO: Handle 'response' of type Contact
}
catch (ApiException<UpdateContactError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Contacts.UpdateContactAsResult(new UpdateContactOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdOrEmail = "some example string",
    Body = new UpdateContactRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Contact
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactOperationRequest](src/Ahasend/Requests/Contacts/UpdateContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Contact](src/Ahasend/Models/Contact.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateContactError](src/Ahasend/Errors/UpdateContactError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Contact, UpdateContactError&gt;&gt; UpdateContactAsResult(UpdateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Domains

> Source: [Domains](src/Ahasend/Api/Domains.cs)

<details>
<summary><code>Task&lt;Domain&gt; CheckDomainDns(CheckDomainDnsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Triggers a DNS validation check for the domain. If the domain was checked within the last 60 seconds, the cached validation result is returned instead of performing a fresh lookup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.CheckDomainDns(new CheckDomainDnsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Domain = "example.com",
    });
    // TODO: Handle 'response' of type Domain
}
catch (ApiException<CheckDomainDnsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.CheckDomainDnsAsResult(new CheckDomainDnsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Domain = "example.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Domain
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckDomainDnsRequest](src/Ahasend/Requests/Domains/CheckDomainDnsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Domain](src/Ahasend/Models/Domain.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CheckDomainDnsError](src/Ahasend/Errors/CheckDomainDnsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Domain, CheckDomainDnsError&gt;&gt; CheckDomainDnsAsResult(CheckDomainDnsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Domain&gt; CreateDomain(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new domain

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.CreateDomain(new CreateDomainOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateDomainRequest { Domain = "example.com" },
    });
    // TODO: Handle 'response' of type Domain
}
catch (ApiException<CreateDomainError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.CreateDomainAsResult(new CreateDomainOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateDomainRequest { Domain = "example.com" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Domain
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainOperationRequest](src/Ahasend/Requests/Domains/CreateDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Domain](src/Ahasend/Models/Domain.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateDomainError](src/Ahasend/Errors/CreateDomainError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Domain, CreateDomainError&gt;&gt; CreateDomainAsResult(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteDomain(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a domain

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.DeleteDomain(new DeleteDomainRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Domain = "example.com",
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteDomainError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.DeleteDomainAsResult(new DeleteDomainRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Domain = "example.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainRequest](src/Ahasend/Requests/Domains/DeleteDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainError](src/Ahasend/Errors/DeleteDomainError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteDomainError&gt;&gt; DeleteDomainAsResult(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Domain&gt; GetDomain(GetDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a specific domain by name

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.GetDomain(new GetDomainRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Domain = "example.com",
    });
    // TODO: Handle 'response' of type Domain
}
catch (ApiException<GetDomainError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.GetDomainAsResult(new GetDomainRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Domain = "example.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Domain
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDomainRequest](src/Ahasend/Requests/Domains/GetDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Domain](src/Ahasend/Models/Domain.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetDomainError](src/Ahasend/Errors/GetDomainError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Domain, GetDomainError&gt;&gt; GetDomainAsResult(GetDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedDomainsResponse&gt; GetDomains(GetDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of domains for the account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.GetDomains(new GetDomainsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedDomainsResponse
}
catch (ApiException<GetDomainsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.GetDomainsAsResult(new GetDomainsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedDomainsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDomainsRequest](src/Ahasend/Requests/Domains/GetDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedDomainsResponse](src/Ahasend/Models/PaginatedDomainsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetDomainsError](src/Ahasend/Errors/GetDomainsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedDomainsResponse, GetDomainsError&gt;&gt; GetDomainsAsResult(GetDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Domain&gt; UpdateDomain(UpdateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates DNS domain settings such as custom subdomains and DKIM rotation interval.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.UpdateDomain(new UpdateDomainOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Domain = "example.com",
        Body = new UpdateDomainRequest(),
    });
    // TODO: Handle 'response' of type Domain
}
catch (ApiException<UpdateDomainError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Domains.UpdateDomainAsResult(new UpdateDomainOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Domain = "example.com",
    Body = new UpdateDomainRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Domain
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainOperationRequest](src/Ahasend/Requests/Domains/UpdateDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Domain](src/Ahasend/Models/Domain.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainError](src/Ahasend/Errors/UpdateDomainError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Domain, UpdateDomainError&gt;&gt; UpdateDomainAsResult(UpdateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EmailApi

> Source: [EmailApi](src/Ahasend/Api/EmailApi.cs)

<details>
<summary><code>Task&lt;SuccessfulResponse&gt; SendEmail(SendEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can send emails to up to 100 recipients using this API at the same time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EmailApi.SendEmail(new SendEmailRequest
    {
        Body = new Email
        {
            From = new ContactAhaSendEmailApi { Email = "some example string" },
            Recipients = [new ContactAhaSendEmailApi { Email = "some example string" }],
            Content = new Content { Subject = "some example string" },
        },
    });
    // TODO: Handle 'response' of type SuccessfulResponse
}
catch (ApiException<SendEmailError> ex)
{
    if (ex.Error.TryGetBadRequestResponse(out var error))
    {
        // TODO: Handle 'error' of type BadRequestResponse
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EmailApi.SendEmailAsResult(new SendEmailRequest
{
    Body = new Email
    {
        From = new ContactAhaSendEmailApi { Email = "some example string" },
        Recipients = [new ContactAhaSendEmailApi { Email = "some example string" }],
        Content = new Content { Subject = "some example string" },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessfulResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestResponse(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendEmailRequest](src/Ahasend/Requests/EmailApi/SendEmailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessfulResponse](src/Ahasend/Models/SuccessfulResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[SendEmailError](src/Ahasend/Errors/SendEmailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessfulResponse, SendEmailError&gt;&gt; SendEmailAsResult(SendEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Lists

> Source: [Lists](src/Ahasend/Api/Lists.cs)

<details>
<summary><code>Task&lt;BatchAddListContactsResponse&gt; BatchAddListContacts(BatchAddListContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Synchronously adds one through 1,000 existing contacts to one list.
This operation only ever inserts: an entry whose membership already
exists is reported `already_member` and the stored row is left exactly
as it stands, whatever its status, so bulk work can never erase an
unsubscribe. A membership it creates is `confirmed`. No contact is
created, and an entry naming nobody in this account is reported
`not_found`.

One malformed entry does not cost the others their result. An entry is
reported `invalid` when it is not an object, names neither or both of
`email` and `id`, carries any other property, holds an `id` that is
not a string or not a UUID, or an `email` that is not a string or fails
the validation contact writes apply, or repeats an identifier another
entry already used. Duplicates are
counted on the normalized identifier, so `A@x.com` and `a@x.com` are
one identifier and both entries fail. A contact named twice by
different kinds of identifier is settled by payload order: the earliest
position that would create the membership takes `added`, and every
later one takes `already_member`. An unknown property beside `data` is
still a 400 for the whole request.

The memberships and the optional idempotency replay response commit
atomically and use the ordinary 24-hour replay window. Every status
this operation's handler produces is stored and replayable: the 200,
the 404 for a list that is not there, and each of the 400s below.
Reusing a key with a different method, resolved path, or semantic JSON
payload returns 422. An identical keyed request replays the same status
and a semantically equivalent JSON response.

Measured pacing guidance: batch size is a cap, not a throughput target.
Measure end-to-end latency with representative data, submit the next
synchronous batch only after the previous response, and reduce batch
size or pace requests when latency grows. Honor 429 responses before
continuing; the API makes no fixed throughput guarantee.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.BatchAddListContacts(new BatchAddListContactsOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new BatchAddListContactsRequest { Data = [new BatchAddListContactInput()] },
    });
    // TODO: Handle 'response' of type BatchAddListContactsResponse
}
catch (ApiException<BatchAddListContactsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.BatchAddListContactsAsResult(new BatchAddListContactsOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new BatchAddListContactsRequest { Data = [new BatchAddListContactInput()] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchAddListContactsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAddListContactsOperationRequest](src/Ahasend/Requests/Lists/BatchAddListContactsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAddListContactsResponse](src/Ahasend/Models/BatchAddListContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[BatchAddListContactsError](src/Ahasend/Errors/BatchAddListContactsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchAddListContactsResponse, BatchAddListContactsError&gt;&gt; BatchAddListContactsAsResult(BatchAddListContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactList&gt; CreateList(CreateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates one list. Lists are static, private, and single opt-in, and
names are not unique within an account. A new list has no members, so
its `contact_count` is 0.

The optional `Idempotency-Key` follows the ordinary 24-hour v2 replay
contract. An identical request replays the same status and semantically
equivalent JSON body with `Idempotent-Replayed: true`. Reusing the key
with a different method, resolved path, or semantic JSON payload
returns 422.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.CreateList(new CreateListRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateContactListRequest { Name = "some example string" },
    });
    // TODO: Handle 'response' of type ContactList
}
catch (ApiException<CreateListError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.CreateListAsResult(new CreateListRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateContactListRequest { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ContactList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateListRequest](src/Ahasend/Requests/Lists/CreateListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactList](src/Ahasend/Models/ContactList.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateListError](src/Ahasend/Errors/CreateListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ContactList, CreateListError&gt;&gt; CreateListAsResult(CreateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteList(DeleteListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Soft-deletes one account-scoped list. The list stops being readable and
stops contributing recipients to any campaign, but every membership row
is kept, so deleting a list never discards the record that someone
unsubscribed from it or reported it as spam. Those memberships stop
being readable with the list: this list answers 404 afterwards, and it
no longer appears among a contact's lists.

Deleting a list that is already gone returns 404, so a client retrying
to convergence converges.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.DeleteList(new DeleteListRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteListError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.DeleteListAsResult(new DeleteListRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteListRequest](src/Ahasend/Requests/Lists/DeleteListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteListError](src/Ahasend/Errors/DeleteListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteListError&gt;&gt; DeleteListAsResult(DeleteListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteListContact(DeleteListContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one contact from one list. UUID-shaped path values resolve by
ID; all other values resolve by trimmed, lowercased email. Email
identifiers must be percent-encoded exactly once as URL path segments;
pass a raw email to SDKs, including addresses such as
`user+tag@example.com`.

This deletes the membership row, and with it any record that the
contact unsubscribed from this list, so re-adding them later is silent.
Prefer unsubscribe over delete when the intent is only to prevent
marketing delivery: `PUT` the same path with
`{"subscription_status": "unsubscribed"}` instead, which is reversible
and keeps the record. A `complained` membership, one whose contact
reported the list as spam, cannot be removed and returns 409, so the
contact cannot be added back as `confirmed`. Removing a membership that
is not there returns 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.DeleteListContact(new DeleteListContactRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdOrEmail = "some example string",
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteListContactError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.DeleteListContactAsResult(new DeleteListContactRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdOrEmail = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteListContactRequest](src/Ahasend/Requests/Lists/DeleteListContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteListContactError](src/Ahasend/Errors/DeleteListContactError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteListContactError&gt;&gt; DeleteListContactAsResult(DeleteListContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedListContactsResponse&gt; GetContactLists(GetContactListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the lists one contact is on, newest first on the membership's
own `(created_at, id)`. Each item carries the membership with the list
embedded, and soft-deleted lists are excluded. This is the reverse of
`GET /v2/accounts/{account_id}/lists/{list_id}/contacts`, and the only
way to answer what one person is subscribed to without walking every
list. `after` and `before` are mutually exclusive.

UUID-shaped path values resolve by ID; all other values resolve by
trimmed, lowercased email. Email identifiers must be percent-encoded
exactly once as URL path segments; pass a raw email to SDKs, including
addresses such as `user+tag@example.com`.

To stop marketing mail to someone everywhere at once, `PUT
/v2/accounts/{account_id}/contacts/{id_or_email}` with
`{"unsubscribed": true}`; there is no remove-from-all-lists operation.
That is an account-wide verdict campaigns honour, and it does not
change any membership here: every row still reads back with the status
it holds, though the contact no longer counts toward any list's
`contact_count`. To record the decision on one list, `PUT` that
membership with `{"subscription_status": "unsubscribed"}`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.GetContactLists(new GetContactListsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdOrEmail = "some example string",
    });
    // TODO: Handle 'response' of type PaginatedListContactsResponse
}
catch (ApiException<GetContactListsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.GetContactListsAsResult(new GetContactListsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdOrEmail = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedListContactsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactListsRequest](src/Ahasend/Requests/Lists/GetContactListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedListContactsResponse](src/Ahasend/Models/PaginatedListContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetContactListsError](src/Ahasend/Errors/GetContactListsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedListContactsResponse, GetContactListsError&gt;&gt; GetContactListsAsResult(GetContactListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactList&gt; GetList(GetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one account-scoped list, including `contact_count`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.GetList(new GetListRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ContactList
}
catch (ApiException<GetListError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.GetListAsResult(new GetListRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ContactList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListRequest](src/Ahasend/Requests/Lists/GetListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactList](src/Ahasend/Models/ContactList.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetListError](src/Ahasend/Errors/GetListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ContactList, GetListError&gt;&gt; GetListAsResult(GetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedListContactsResponse&gt; GetListContacts(GetListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one list's members, newest first on the membership's own
`(created_at, id)`. Each item carries the membership, its `contact_id`,
and the contact's normalized email; `include_contacts=true` embeds the
whole contact and additionally requires the `contacts:read` scope.
`after` and `before` are mutually exclusive.

`subscription_status=confirmed` answers who a campaign on this list can
reach, subject to the account-wide checks campaign initialization also
applies. The filter accepts `complained` as well, because such a
membership exists and must be findable even though no caller can write
that status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.GetListContacts(new GetListContactsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedListContactsResponse
}
catch (ApiException<GetListContactsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.GetListContactsAsResult(new GetListContactsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedListContactsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListContactsRequest](src/Ahasend/Requests/Lists/GetListContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedListContactsResponse](src/Ahasend/Models/PaginatedListContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetListContactsError](src/Ahasend/Errors/GetListContactsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedListContactsResponse, GetListContactsError&gt;&gt; GetListContactsAsResult(GetListContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedContactListsResponse&gt; GetLists(GetListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the account's lists in newest-first `(created_at, id)` order.
`after` and `before` are mutually exclusive. Every list carries
`contact_count`, the number of members a campaign to it would reach.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.GetLists(new GetListsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedContactListsResponse
}
catch (ApiException<GetListsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.GetListsAsResult(new GetListsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedContactListsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListsRequest](src/Ahasend/Requests/Lists/GetListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedContactListsResponse](src/Ahasend/Models/PaginatedContactListsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetListsError](src/Ahasend/Errors/GetListsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedContactListsResponse, GetListsError&gt;&gt; GetListsAsResult(GetListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactList&gt; UpdateList(UpdateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially updates one account-scoped list. An omitted or null property
leaves the stored value unchanged; a present `tags` array replaces the
stored tags, and an empty one clears them. A stored value that breaks a
bound this API introduces reads back fine and fails only when it is
re-sent here.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.UpdateList(new UpdateListRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateContactListRequest(),
    });
    // TODO: Handle 'response' of type ContactList
}
catch (ApiException<UpdateListError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.UpdateListAsResult(new UpdateListRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new UpdateContactListRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ContactList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateListRequest](src/Ahasend/Requests/Lists/UpdateListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactList](src/Ahasend/Models/ContactList.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateListError](src/Ahasend/Errors/UpdateListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ContactList, UpdateListError&gt;&gt; UpdateListAsResult(UpdateListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListContact&gt; UpsertListContact(UpsertListContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one existing contact to one list, or updates the membership that
is already there, and returns the membership either way. No contact is
created.

A membership this call creates is `confirmed` unless the body names
another status. On a membership that already exists, a body naming no
status leaves the stored status exactly as it is: a PUT is not an
implicit resubscribe, and naming a status is the deliberate act that
may resubscribe. A write that names the status the membership already
holds changes nothing at all, `updated_at` included, so a retry leaves
the row identical.

`confirmed` sets `subscribed_at` and clears `unsubscribed_at`;
`unsubscribed` sets `unsubscribed_at` and leaves `subscribed_at` as it
was; `unconfirmed` sets neither.

UUID-shaped path values resolve by ID; all other values resolve by
trimmed, lowercased email. Email identifiers must be percent-encoded
exactly once as URL path segments; pass a raw email to SDKs, including
addresses such as `user+tag@example.com`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.UpsertListContact(new UpsertListContactOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdOrEmail = "some example string",
        Body = new UpsertListContactRequest(),
    });
    // TODO: Handle 'response' of type ListContact
}
catch (ApiException<UpsertListContactError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Lists.UpsertListContactAsResult(new UpsertListContactOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    ListId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdOrEmail = "some example string",
    Body = new UpsertListContactRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListContact
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpsertListContactOperationRequest](src/Ahasend/Requests/Lists/UpsertListContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListContact](src/Ahasend/Models/ListContact.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpsertListContactError](src/Ahasend/Errors/UpsertListContactError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListContact, UpsertListContactError&gt;&gt; UpsertListContactAsResult(UpsertListContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Messages

> Source: [Messages](src/Ahasend/Api/Messages.cs)

<details>
<summary><code>Task&lt;SuccessResponse&gt; CancelMessage(CancelMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a scheduled message. Access requires `messages:cancel:all` or a
cancel role matching the message's sender domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.CancelMessage(new CancelMessageRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        MessageId = "some example string",
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<CancelMessageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messages.CancelMessageAsResult(new CancelMessageRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    MessageId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelMessageRequest](src/Ahasend/Requests/Messages/CancelMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CancelMessageError](src/Ahasend/Errors/CancelMessageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, CancelMessageError&gt;&gt; CancelMessageAsResult(CancelMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateMessageResponse&gt; CreateConversationMessage(CreateConversationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and sends a conversational message (with support for CC and BCC) to one or more recipients. This API does not support template substitutions, use Create Message instead if you need substitutions.

**Validation Requirements:**
- Either `text_content` or `html_content` is required
- `from.email` must be from a domain you own with valid DNS records
- `retention.metadata` must be between 1 and 30 days
- `retention.data` must be between 0 and 30 days
- If the `reply_to` parameter is provided, do not include `reply-to` in headers
- If the `cc` parameter is provided, do not include `cc` in headers
- `message-id` header will be ignored and automatically generated
- header names must be visible ASCII with no space and no colon; an empty name, or one holding a space, a colon or a line break, is rejected
- Schedule times must be in RFC3339 format
- `schedule.first_attempt` must be in the future and within 7 days of the request
- `schedule.expires` must be in the future and within 8 days of the request

Authorization uses the domain in `from.email`: either
`messages:send:all` or the matching domain-specific send role is
sufficient.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.CreateConversationMessage(new CreateConversationMessageOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateConversationMessageRequest
        {
            From = new Address { Email = "user@example.com" },
            To = [new Address { Email = "user@example.com" }],
            Subject = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreateMessageResponse
}
catch (ApiException<CreateConversationMessageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messages.CreateConversationMessageAsResult(new CreateConversationMessageOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateConversationMessageRequest
    {
        From = new Address { Email = "user@example.com" },
        To = [new Address { Email = "user@example.com" }],
        Subject = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMessageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConversationMessageOperationRequest](src/Ahasend/Requests/Messages/CreateConversationMessageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMessageResponse](src/Ahasend/Models/CreateMessageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateConversationMessageError](src/Ahasend/Errors/CreateConversationMessageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMessageResponse, CreateConversationMessageError&gt;&gt; CreateConversationMessageAsResult(CreateConversationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateMessageResponse&gt; CreateMessage(CreateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and sends a message to one or more recipients. This API cannot be used if you want to send a conversational/P2P message and set CC or BCC. Use Create Conversation Message instead.

**Validation Requirements:**
- Either `text_content` or `html_content` is required
- `from.email` must be from a domain you own with valid DNS records
- `retention.metadata` must be between 1 and 30 days
- `retention.data` must be between 0 and 30 days
- If `reply_to` is provided, do not include `reply-to` in headers
- `message-id` header will be ignored and automatically generated
- Schedule times must be in RFC3339 format
- `schedule.first_attempt` must be in the future and within 7 days of the request
- `schedule.expires` must be in the future and within 8 days of the request

**Headers and subject:**
- Header names must be visible ASCII with no space and no colon. An empty name, or one holding a space, a colon or a line break, is rejected.
- A substitution value that a header uses must not contain a line break. Such a request is rejected, and the error names the recipient.
- A `{{ name }}` in a subject that carries an emoji or an accented character is replaced before the message is built, for each recipient whose message carries substitutions. Such a subject is rejected when it holds template syntax other than `{{ name }}`, when a substitution value holds `{{`, `{%` or `{#`, or when the subject and the values combine into template syntax. See `subject`.

Authorization uses the domain in `from.email`: either
`messages:send:all` or the matching domain-specific send role is
sufficient.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.CreateMessage(new CreateMessageOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateMessageRequest
        {
            From = new Address { Email = "user@example.com" },
            Recipients = [new Recipient { Email = "user@example.com" }],
            Subject = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreateMessageResponse
}
catch (ApiException<CreateMessageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messages.CreateMessageAsResult(new CreateMessageOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateMessageRequest
    {
        From = new Address { Email = "user@example.com" },
        Recipients = [new Recipient { Email = "user@example.com" }],
        Subject = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMessageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMessageOperationRequest](src/Ahasend/Requests/Messages/CreateMessageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMessageResponse](src/Ahasend/Models/CreateMessageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateMessageError](src/Ahasend/Errors/CreateMessageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMessageResponse, CreateMessageError&gt;&gt; CreateMessageAsResult(CreateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateMessageResponse&gt; CreateTemplateMessage(CreateTemplateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a stored transactional template to one or more recipients. Each recipient gets a separate message. The template supplies the body. It also supplies the subject, the sender and the reply-to when the request does not give them. To send content that is not stored in a template, use Create Message. **The message:**
The message has the template's HTML body, with the template's preview text added, and the template's text body. It has no AMP part. The message records the template: the message's `template_id` (Get Message) is the ID of this template. **Variables:**
Values for the template's variables come only from each recipient's `substitutions`. Every recipient must give a value for each required variable of the template (see `variables` on Get Template). If a recipient does not, the request is rejected with a 400 that names each recipient and the variables it does not give, and no message is sent. A value for a name that the template does not use is accepted. To fill a `list` variable, send an array; the template's `variables` show the fields each element needs. Your `subject` and `headers` resolve from the same values. A `{{ name }}` that has no value becomes empty. **Reserved variables:**
The send supplies `email` for each recipient: the recipient's address. When the template's design uses `unsubscribe_url`, the send also supplies it: a link made for each recipient. The message then carries `List-Unsubscribe` with that link and `List-Unsubscribe-Post: List-Unsubscribe=One-Click`, so the unsubscribe button of a mail client works. That button suppresses the recipient for the sending domain at once. The link opens a confirmation page, and the suppression happens when the recipient confirms. A `List-Unsubscribe` or `List-Unsubscribe-Post` in your `headers` is dropped, in any letter case. When the design does not use `unsubscribe_url`, no link is made and your headers are sent as you give them. A recipient's own value for a reserved variable is replaced. **Fields that are not accepted:**
These fields at the top of the request are rejected with a 400. Any value except `null` is rejected, `""` and `{}` included. - `substitutions`: `substitutions go on each recipient, not at the top of the request`
- `text_content`, `html_content` and `amp_content`: ` is not accepted, the template supplies the body`, with the name of the field

A request with more than one of them gets the error for the first in this list. These fields are checked as soon as the request body is read, before the rest of the request. **Sender:**
- When the request has no `from`, the message is sent from the template's default sender. When the template has no default sender, the request is rejected with a 400 `from is required because the template has no default sender`. - A `from` given in the request is used even when the template has a default sender. It must have an `email`, and it is checked as on Create Message. - The sender, the request's or the template's, must be from a domain you own with valid DNS records. - When the request has no `reply_to` and no `reply-to` in `headers`, the template's reply-to is used. **Subject:**
The request's `subject` is used when it holds more than spaces. If not, the template's published subject is used. When neither has a subject, the request is rejected with a 400 `the template has no subject, publish one on the template page or pass subject`. **Headers and subject:**
- Header names must be visible ASCII with no space and no colon. An empty name, or one holding a space, a colon or a line break, is rejected. - A substitution value that a header uses must not contain a line break. Such a request is rejected, and the error names the recipient. - A `{{ name }}` in a subject that carries an emoji or an accented character is replaced before the message is built, on every send.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.CreateTemplateMessage(new CreateTemplateMessageOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateTemplateMessageRequest
        {
            TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            Recipients = [new Recipient { Email = "user@example.com" }],
        },
    });
    // TODO: Handle 'response' of type CreateMessageResponse
}
catch (ApiException<CreateTemplateMessageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messages.CreateTemplateMessageAsResult(new CreateTemplateMessageOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateTemplateMessageRequest
    {
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Recipients = [new Recipient { Email = "user@example.com" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMessageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTemplateMessageOperationRequest](src/Ahasend/Requests/Messages/CreateTemplateMessageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMessageResponse](src/Ahasend/Models/CreateMessageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateTemplateMessageError](src/Ahasend/Errors/CreateTemplateMessageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMessageResponse, CreateTemplateMessageError&gt;&gt; CreateTemplateMessageAsResult(CreateTemplateMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Message&gt; GetMessage(GetMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the complete message by its ID, including raw content and parsed content structure.
Access requires `messages:read:all` or a read role matching the
message's sender domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.GetMessage(new GetMessageRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        MessageId = "some example string",
    });
    // TODO: Handle 'response' of type Message
}
catch (ApiException<GetMessageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messages.GetMessageAsResult(new GetMessageRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    MessageId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Message
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMessageRequest](src/Ahasend/Requests/Messages/GetMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Message](src/Ahasend/Models/Message.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetMessageError](src/Ahasend/Errors/GetMessageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Message, GetMessageError&gt;&gt; GetMessageAsResult(GetMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedMessagesResponse&gt; GetMessages(GetMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of message summaries for the account. Can be filtered by various parameters.

`messages:read:all` can read across the account. Domain-scoped keys see
only messages for domains authorized by their matching read roles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.GetMessages(new GetMessagesRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Status = "Bounced,Failed",
        Tags = "billing,urgent",
        FromTime = DateTimeOffset.Parse("2023-12-25T10:30:00Z"),
        ToTime = DateTimeOffset.Parse("2023-12-26T10:30:00Z"),
    });
    // TODO: Handle 'response' of type PaginatedMessagesResponse
}
catch (ApiException<GetMessagesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messages.GetMessagesAsResult(new GetMessagesRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Status = "Bounced,Failed",
    Tags = "billing,urgent",
    FromTime = DateTimeOffset.Parse("2023-12-25T10:30:00Z"),
    ToTime = DateTimeOffset.Parse("2023-12-26T10:30:00Z"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedMessagesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMessagesRequest](src/Ahasend/Requests/Messages/GetMessagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedMessagesResponse](src/Ahasend/Models/PaginatedMessagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetMessagesError](src/Ahasend/Errors/GetMessagesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedMessagesResponse, GetMessagesError&gt;&gt; GetMessagesAsResult(GetMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Routes

> Source: [Routes](src/Ahasend/Api/Routes.cs)

<details>
<summary><code>Task&lt;CreatedRoute&gt; CreateRoute(CreateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new route for inbound email routing. Authorization uses the
domain in `recipient`: the global write role or its matching
domain-specific write role is sufficient.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routes.CreateRoute(new CreateRouteOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateRouteRequest
        {
            Name = "some example string",
            Url = "https://example.com",
            Recipient = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreatedRoute
}
catch (ApiException<CreateRouteError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Routes.CreateRouteAsResult(new CreateRouteOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateRouteRequest
    {
        Name = "some example string",
        Url = "https://example.com",
        Recipient = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatedRoute
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRouteOperationRequest](src/Ahasend/Requests/Routes/CreateRouteOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatedRoute](src/Ahasend/Models/CreatedRoute.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateRouteError](src/Ahasend/Errors/CreateRouteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatedRoute, CreateRouteError&gt;&gt; CreateRouteAsResult(CreateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteRoute(DeleteRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a route. Access requires the global delete role or a delete role
matching the route's recipient domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routes.DeleteRoute(new DeleteRouteRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        RouteId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteRouteError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Routes.DeleteRouteAsResult(new DeleteRouteRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    RouteId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRouteRequest](src/Ahasend/Requests/Routes/DeleteRouteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteRouteError](src/Ahasend/Errors/DeleteRouteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteRouteError&gt;&gt; DeleteRouteAsResult(DeleteRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Route&gt; GetRoute(GetRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a specific route by ID. Access requires the global read role or
a read role matching the route's recipient domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routes.GetRoute(new GetRouteRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        RouteId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Route
}
catch (ApiException<GetRouteError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Routes.GetRouteAsResult(new GetRouteRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    RouteId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Route
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRouteRequest](src/Ahasend/Requests/Routes/GetRouteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Route](src/Ahasend/Models/Route.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetRouteError](src/Ahasend/Errors/GetRouteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Route, GetRouteError&gt;&gt; GetRouteAsResult(GetRouteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedRoutesResponse&gt; GetRoutes(GetRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of routes for the account. A domain-scoped key must
provide the matching `domain` query parameter; the global read role can
list without that filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routes.GetRoutes(new GetRoutesRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedRoutesResponse
}
catch (ApiException<GetRoutesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Routes.GetRoutesAsResult(new GetRoutesRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedRoutesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoutesRequest](src/Ahasend/Requests/Routes/GetRoutesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedRoutesResponse](src/Ahasend/Models/PaginatedRoutesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetRoutesError](src/Ahasend/Errors/GetRoutesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedRoutesResponse, GetRoutesError&gt;&gt; GetRoutesAsResult(GetRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Route&gt; UpdateRoute(UpdateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing route. A domain-scoped key must authorize the
existing recipient domain and, when `recipient` changes, the new domain;
`routes:write:all` satisfies both checks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routes.UpdateRoute(new UpdateRouteOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        RouteId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateRouteRequest(),
    });
    // TODO: Handle 'response' of type Route
}
catch (ApiException<UpdateRouteError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Routes.UpdateRouteAsResult(new UpdateRouteOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    RouteId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new UpdateRouteRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Route
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRouteOperationRequest](src/Ahasend/Requests/Routes/UpdateRouteOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Route](src/Ahasend/Models/Route.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateRouteError](src/Ahasend/Errors/UpdateRouteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Route, UpdateRouteError&gt;&gt; UpdateRouteAsResult(UpdateRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SmtpCredentials

> Source: [SmtpCredentials](src/Ahasend/Api/SmtpCredentials.cs)

<details>
<summary><code>Task&lt;CreatedSmtpCredential&gt; CreateSmtpCredential(CreateSmtpCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new SMTP credential for SMTP authentication. A `scoped`
credential requires at least one domain and the key must have write
permission for every supplied domain. A `global` credential requires
`smtp-credentials:write:all`; supplied domains are accepted but ignored,
and the response contains `domains: []`. SMTP credentials have no
update endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SmtpCredentials.CreateSmtpCredential(new CreateSmtpCredentialOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateSmtpCredentialRequest { Name = "some example string", Scope = Scope.Global },
    });
    // TODO: Handle 'response' of type CreatedSmtpCredential
}
catch (ApiException<CreateSmtpCredentialError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SmtpCredentials.CreateSmtpCredentialAsResult(new CreateSmtpCredentialOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateSmtpCredentialRequest { Name = "some example string", Scope = Scope.Global },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatedSmtpCredential
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSmtpCredentialOperationRequest](src/Ahasend/Requests/SmtpCredentials/CreateSmtpCredentialOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatedSmtpCredential](src/Ahasend/Models/CreatedSmtpCredential.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateSmtpCredentialError](src/Ahasend/Errors/CreateSmtpCredentialError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatedSmtpCredential, CreateSmtpCredentialError&gt;&gt; CreateSmtpCredentialAsResult(CreateSmtpCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteSmtpCredential(DeleteSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an SMTP credential. Access requires the global delete role or a
delete role matching at least one associated domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SmtpCredentials.DeleteSmtpCredential(new DeleteSmtpCredentialRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SmtpCredentialId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteSmtpCredentialError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SmtpCredentials.DeleteSmtpCredentialAsResult(new DeleteSmtpCredentialRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SmtpCredentialId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSmtpCredentialRequest](src/Ahasend/Requests/SmtpCredentials/DeleteSmtpCredentialRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteSmtpCredentialError](src/Ahasend/Errors/DeleteSmtpCredentialError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteSmtpCredentialError&gt;&gt; DeleteSmtpCredentialAsResult(DeleteSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SmtpCredential&gt; GetSmtpCredential(GetSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a specific SMTP credential by ID. Access requires the global
read role or a read role matching at least one associated domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SmtpCredentials.GetSmtpCredential(new GetSmtpCredentialRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SmtpCredentialId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SmtpCredential
}
catch (ApiException<GetSmtpCredentialError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SmtpCredentials.GetSmtpCredentialAsResult(new GetSmtpCredentialRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SmtpCredentialId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SmtpCredential
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSmtpCredentialRequest](src/Ahasend/Requests/SmtpCredentials/GetSmtpCredentialRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SmtpCredential](src/Ahasend/Models/SmtpCredential.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetSmtpCredentialError](src/Ahasend/Errors/GetSmtpCredentialError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SmtpCredential, GetSmtpCredentialError&gt;&gt; GetSmtpCredentialAsResult(GetSmtpCredentialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedSmtpCredentialsResponse&gt; GetSmtpCredentials(GetSmtpCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of SMTP credentials for the account. The global read role
sees all credentials; domain-scoped roles return credentials associated
with at least one authorized domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SmtpCredentials.GetSmtpCredentials(new GetSmtpCredentialsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedSmtpCredentialsResponse
}
catch (ApiException<GetSmtpCredentialsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SmtpCredentials.GetSmtpCredentialsAsResult(new GetSmtpCredentialsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedSmtpCredentialsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSmtpCredentialsRequest](src/Ahasend/Requests/SmtpCredentials/GetSmtpCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedSmtpCredentialsResponse](src/Ahasend/Models/PaginatedSmtpCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetSmtpCredentialsError](src/Ahasend/Errors/GetSmtpCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedSmtpCredentialsResponse, GetSmtpCredentialsError&gt;&gt; GetSmtpCredentialsAsResult(GetSmtpCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Statistics

> Source: [Statistics](src/Ahasend/Api/Statistics.cs)

<details>
<summary><code>Task&lt;BounceStatisticsResponse&gt; GetBounceStatistics(GetBounceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns transactional bounce statistics grouped by classification

The global statistics role can query all sender domains. A
domain-scoped key is limited to authorized domains and must authorize
every comma-separated value supplied in `sender_domain`.

**Query Parameters:**
- `from_time`: Filter statistics after this date (RFC3339 format)
- `to_time`: Filter statistics before this date (RFC3339 format)
- `sender_domain`: Filter by sender domain
- `recipient_domains`: Filter by recipient domain
- `tags`: Filter by tags (comma-separated)
- `group_by`: Group by time period (hour, day, week, month)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Statistics.GetBounceStatistics(new GetBounceStatisticsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        RecipientDomains = "gmail.com,googlemail.com",
    });
    // TODO: Handle 'response' of type BounceStatisticsResponse
}
catch (ApiException<GetBounceStatisticsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Statistics.GetBounceStatisticsAsResult(new GetBounceStatisticsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    RecipientDomains = "gmail.com,googlemail.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BounceStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBounceStatisticsRequest](src/Ahasend/Requests/Statistics/GetBounceStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BounceStatisticsResponse](src/Ahasend/Models/BounceStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetBounceStatisticsError](src/Ahasend/Errors/GetBounceStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BounceStatisticsResponse, GetBounceStatisticsError&gt;&gt; GetBounceStatisticsAsResult(GetBounceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeliverabilityStatisticsResponse&gt; GetDeliverabilityStatistics(GetDeliverabilityStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns transactional deliverability statistics grouped by status

The global statistics role can query all sender domains. A
domain-scoped key is limited to authorized domains and must authorize
every comma-separated value supplied in `sender_domain`.

**Query Parameters:**
- `from_time`: Filter statistics after this date (RFC3339 format)
- `to_time`: Filter statistics before this date (RFC3339 format)
- `sender_domain`: Filter by sender domain
- `recipient_domains`: Filter by recipient domain
- `tags`: Filter by tags (comma-separated)
- `group_by`: Group by time period (hour, day, week, month)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Statistics.GetDeliverabilityStatistics(new GetDeliverabilityStatisticsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        RecipientDomains = "gmail.com,googlemail.com",
    });
    // TODO: Handle 'response' of type DeliverabilityStatisticsResponse
}
catch (ApiException<GetDeliverabilityStatisticsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Statistics.GetDeliverabilityStatisticsAsResult(new GetDeliverabilityStatisticsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    RecipientDomains = "gmail.com,googlemail.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeliverabilityStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeliverabilityStatisticsRequest](src/Ahasend/Requests/Statistics/GetDeliverabilityStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeliverabilityStatisticsResponse](src/Ahasend/Models/DeliverabilityStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetDeliverabilityStatisticsError](src/Ahasend/Errors/GetDeliverabilityStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeliverabilityStatisticsResponse, GetDeliverabilityStatisticsError&gt;&gt; GetDeliverabilityStatisticsAsResult(GetDeliverabilityStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeliveryTimeStatisticsResponse&gt; GetDeliveryTimeStatistics(GetDeliveryTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns transactional delivery time statistics grouped by recipient domain

The global statistics role can query all sender domains. A
domain-scoped key is limited to authorized domains and must authorize
every comma-separated value supplied in `sender_domain`.

**Query Parameters:**
- `from_time`: Filter statistics after this date (RFC3339 format)
- `to_time`: Filter statistics before this date (RFC3339 format)
- `sender_domain`: Filter by sender domain
- `recipient_domains`: Filter by recipient domains
- `tags`: Filter by tags (comma-separated)
- `group_by`: Group by time period (hour, day, week, month)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Statistics.GetDeliveryTimeStatistics(new GetDeliveryTimeStatisticsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        RecipientDomains = "gmail.com,googlemail.com",
    });
    // TODO: Handle 'response' of type DeliveryTimeStatisticsResponse
}
catch (ApiException<GetDeliveryTimeStatisticsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Statistics.GetDeliveryTimeStatisticsAsResult(new GetDeliveryTimeStatisticsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    RecipientDomains = "gmail.com,googlemail.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeliveryTimeStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeliveryTimeStatisticsRequest](src/Ahasend/Requests/Statistics/GetDeliveryTimeStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeliveryTimeStatisticsResponse](src/Ahasend/Models/DeliveryTimeStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetDeliveryTimeStatisticsError](src/Ahasend/Errors/GetDeliveryTimeStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeliveryTimeStatisticsResponse, GetDeliveryTimeStatisticsError&gt;&gt; GetDeliveryTimeStatisticsAsResult(GetDeliveryTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Subaccounts

> Source: [Subaccounts](src/Ahasend/Api/Subaccounts.cs)

<details>
<summary><code>Task&lt;SubAccount&gt; CreateSubAccount(CreateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new sub account under the parent account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.CreateSubAccount(new CreateSubAccountOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateSubAccountRequest { Name = "some example string", Website = "some example string" },
    });
    // TODO: Handle 'response' of type SubAccount
}
catch (ApiException<CreateSubAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.CreateSubAccountAsResult(new CreateSubAccountOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateSubAccountRequest { Name = "some example string", Website = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SubAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubAccountOperationRequest](src/Ahasend/Requests/Subaccounts/CreateSubAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubAccount](src/Ahasend/Models/SubAccount.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateSubAccountError](src/Ahasend/Errors/CreateSubAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SubAccount, CreateSubAccountError&gt;&gt; CreateSubAccountAsResult(CreateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V2AccountsSubAccountsApiKeysResponse&gt; CreateSubAccountApiKey(CreateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an API key owned by the sub account. Parent credentials must belong to the parent account and include `sub-account-api-keys:write`; sub-account credentials cannot manage nested API keys. The returned `secret_key` authenticates as the child account and should be stored immediately.

Bootstrap example:
1. Create the sub account with `POST /v2/accounts/{account_id}/sub-accounts` and a unique `Idempotency-Key`.
2. Create the bootstrap child API key with this endpoint and a different unique `Idempotency-Key`.
3. Store the one-time `secret_key` from the `201` response. Exact idempotent replays within 5 minutes return the same `secret_key`.
4. Use that child secret with the child `sub_account_id` as the `account_id` on ordinary v2 routes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.CreateSubAccountApiKey(new CreateSubAccountApiKeyRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateApiKeyRequest { Label = "Bootstrap key", Scopes = ["messages:send:all", "domains:read"] },
    });
    // TODO: Handle 'response' of type V2AccountsSubAccountsApiKeysResponse
}
catch (ApiException<CreateSubAccountApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.CreateSubAccountApiKeyAsResult(new CreateSubAccountApiKeyRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateApiKeyRequest { Label = "Bootstrap key", Scopes = ["messages:send:all", "domains:read"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type V2AccountsSubAccountsApiKeysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubAccountApiKeyRequest](src/Ahasend/Requests/Subaccounts/CreateSubAccountApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V2AccountsSubAccountsApiKeysResponse](src/Ahasend/Models/V2AccountsSubAccountsApiKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateSubAccountApiKeyError](src/Ahasend/Errors/CreateSubAccountApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;V2AccountsSubAccountsApiKeysResponse, CreateSubAccountApiKeyError&gt;&gt; CreateSubAccountApiKeyAsResult(CreateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteSubAccount(DeleteSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Soft-deletes a sub account under the parent account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.DeleteSubAccount(new DeleteSubAccountRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteSubAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.DeleteSubAccountAsResult(new DeleteSubAccountRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubAccountRequest](src/Ahasend/Requests/Subaccounts/DeleteSubAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteSubAccountError](src/Ahasend/Errors/DeleteSubAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteSubAccountError&gt;&gt; DeleteSubAccountAsResult(DeleteSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteSubAccountApiKey(DeleteSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an API key owned by a sub account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.DeleteSubAccountApiKey(new DeleteSubAccountApiKeyRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteSubAccountApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.DeleteSubAccountApiKeyAsResult(new DeleteSubAccountApiKeyRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubAccountApiKeyRequest](src/Ahasend/Requests/Subaccounts/DeleteSubAccountApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteSubAccountApiKeyError](src/Ahasend/Errors/DeleteSubAccountApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteSubAccountApiKeyError&gt;&gt; DeleteSubAccountApiKeyAsResult(DeleteSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubAccount&gt; GetSubAccount(GetSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a specific sub account under the parent account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.GetSubAccount(new GetSubAccountRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SubAccount
}
catch (ApiException<GetSubAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.GetSubAccountAsResult(new GetSubAccountRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SubAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubAccountRequest](src/Ahasend/Requests/Subaccounts/GetSubAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubAccount](src/Ahasend/Models/SubAccount.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetSubAccountError](src/Ahasend/Errors/GetSubAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SubAccount, GetSubAccountError&gt;&gt; GetSubAccountAsResult(GetSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiKeyModel&gt; GetSubAccountApiKey(GetSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a specific API key owned by a sub account. The `secret_key` field is omitted from read responses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.GetSubAccountApiKey(new GetSubAccountApiKeyRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiKeyModel
}
catch (ApiException<GetSubAccountApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.GetSubAccountApiKeyAsResult(new GetSubAccountApiKeyRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApiKeyModel
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubAccountApiKeyRequest](src/Ahasend/Requests/Subaccounts/GetSubAccountApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiKeyModel](src/Ahasend/Models/ApiKeyModel.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetSubAccountApiKeyError](src/Ahasend/Errors/GetSubAccountApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApiKeyModel, GetSubAccountApiKeyError&gt;&gt; GetSubAccountApiKeyAsResult(GetSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubAccountUsageResponse&gt; GetSubAccountsUsage(GetSubAccountsUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns current billing-period usage and proportional allocated cost for the parent and active sub accounts

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.GetSubAccountsUsage(new GetSubAccountsUsageRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SubAccountUsageResponse
}
catch (ApiException<GetSubAccountsUsageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.GetSubAccountsUsageAsResult(new GetSubAccountsUsageRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SubAccountUsageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubAccountsUsageRequest](src/Ahasend/Requests/Subaccounts/GetSubAccountsUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubAccountUsageResponse](src/Ahasend/Models/SubAccountUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetSubAccountsUsageError](src/Ahasend/Errors/GetSubAccountsUsageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SubAccountUsageResponse, GetSubAccountsUsageError&gt;&gt; GetSubAccountsUsageAsResult(GetSubAccountsUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedApiKeysResponse&gt; ListSubAccountApiKeys(ListSubAccountApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a cursor-paginated list of API keys owned by a sub account. The `secret_key` field is omitted from list responses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.ListSubAccountApiKeys(new ListSubAccountApiKeysRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedApiKeysResponse
}
catch (ApiException<ListSubAccountApiKeysError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.ListSubAccountApiKeysAsResult(new ListSubAccountApiKeysRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedApiKeysResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubAccountApiKeysRequest](src/Ahasend/Requests/Subaccounts/ListSubAccountApiKeysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedApiKeysResponse](src/Ahasend/Models/PaginatedApiKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[ListSubAccountApiKeysError](src/Ahasend/Errors/ListSubAccountApiKeysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedApiKeysResponse, ListSubAccountApiKeysError&gt;&gt; ListSubAccountApiKeysAsResult(ListSubAccountApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedSubAccountsResponse&gt; ListSubAccounts(ListSubAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a cursor-paginated list of sub accounts under the parent account. Soft-deleted sub accounts are not included; usage billed for sub accounts deleted during the current period is reported by the usage endpoint's `removed_sub_accounts` aggregate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.ListSubAccounts(new ListSubAccountsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedSubAccountsResponse
}
catch (ApiException<ListSubAccountsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.ListSubAccountsAsResult(new ListSubAccountsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedSubAccountsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubAccountsRequest](src/Ahasend/Requests/Subaccounts/ListSubAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedSubAccountsResponse](src/Ahasend/Models/PaginatedSubAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[ListSubAccountsError](src/Ahasend/Errors/ListSubAccountsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedSubAccountsResponse, ListSubAccountsError&gt;&gt; ListSubAccountsAsResult(ListSubAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubAccount&gt; SuspendSubAccount(SuspendSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pauses sending on a sub account under the parent account. The status of the sub account becomes `suspended`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.SuspendSubAccount(new SuspendSubAccountOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new SuspendSubAccountRequest { Reason = "some example string" },
    });
    // TODO: Handle 'response' of type SubAccount
}
catch (ApiException<SuspendSubAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.SuspendSubAccountAsResult(new SuspendSubAccountOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new SuspendSubAccountRequest { Reason = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SubAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuspendSubAccountOperationRequest](src/Ahasend/Requests/Subaccounts/SuspendSubAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubAccount](src/Ahasend/Models/SubAccount.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[SuspendSubAccountError](src/Ahasend/Errors/SuspendSubAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SubAccount, SuspendSubAccountError&gt;&gt; SuspendSubAccountAsResult(SuspendSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Domain&gt; UnpauseSubAccountDomain(UnpauseSubAccountDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lifts the pause on a domain of a sub account under the parent account, so that the domain can send again.
The call is idempotent: if sending from the domain is not paused, it changes nothing and returns the domain.
A change of the pause can take some minutes to apply to new email.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.UnpauseSubAccountDomain(new UnpauseSubAccountDomainRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Domain = "example.com",
    });
    // TODO: Handle 'response' of type Domain
}
catch (ApiException<UnpauseSubAccountDomainError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.UnpauseSubAccountDomainAsResult(new UnpauseSubAccountDomainRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Domain = "example.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Domain
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnpauseSubAccountDomainRequest](src/Ahasend/Requests/Subaccounts/UnpauseSubAccountDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Domain](src/Ahasend/Models/Domain.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UnpauseSubAccountDomainError](src/Ahasend/Errors/UnpauseSubAccountDomainError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Domain, UnpauseSubAccountDomainError&gt;&gt; UnpauseSubAccountDomainAsResult(UnpauseSubAccountDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubAccount&gt; UnsuspendSubAccount(UnsuspendSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resumes sending on a paused sub account under the parent account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.UnsuspendSubAccount(new UnsuspendSubAccountRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SubAccount
}
catch (ApiException<UnsuspendSubAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.UnsuspendSubAccountAsResult(new UnsuspendSubAccountRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SubAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnsuspendSubAccountRequest](src/Ahasend/Requests/Subaccounts/UnsuspendSubAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubAccount](src/Ahasend/Models/SubAccount.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UnsuspendSubAccountError](src/Ahasend/Errors/UnsuspendSubAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SubAccount, UnsuspendSubAccountError&gt;&gt; UnsuspendSubAccountAsResult(UnsuspendSubAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubAccount&gt; UpdateSubAccount(UpdateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a sub account's editable settings

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.UpdateSubAccount(new UpdateSubAccountOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateSubAccountRequest { Name = "some example string" },
    });
    // TODO: Handle 'response' of type SubAccount
}
catch (ApiException<UpdateSubAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.UpdateSubAccountAsResult(new UpdateSubAccountOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new UpdateSubAccountRequest { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SubAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubAccountOperationRequest](src/Ahasend/Requests/Subaccounts/UpdateSubAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubAccount](src/Ahasend/Models/SubAccount.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateSubAccountError](src/Ahasend/Errors/UpdateSubAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SubAccount, UpdateSubAccountError&gt;&gt; UpdateSubAccountAsResult(UpdateSubAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiKeyModel&gt; UpdateSubAccountApiKey(UpdateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the label and scopes for an API key owned by a sub account. Updated scopes are validated against the child account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subaccounts.UpdateSubAccountApiKey(new UpdateSubAccountApiKeyRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateApiKeyRequest { Label = "Updated bootstrap key" },
    });
    // TODO: Handle 'response' of type ApiKeyModel
}
catch (ApiException<UpdateSubAccountApiKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Subaccounts.UpdateSubAccountApiKeyAsResult(new UpdateSubAccountApiKeyRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    SubAccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new UpdateApiKeyRequest { Label = "Updated bootstrap key" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApiKeyModel
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubAccountApiKeyRequest](src/Ahasend/Requests/Subaccounts/UpdateSubAccountApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiKeyModel](src/Ahasend/Models/ApiKeyModel.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateSubAccountApiKeyError](src/Ahasend/Errors/UpdateSubAccountApiKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApiKeyModel, UpdateSubAccountApiKeyError&gt;&gt; UpdateSubAccountApiKeyAsResult(UpdateSubAccountApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Suppressions

> Source: [Suppressions](src/Ahasend/Api/Suppressions.cs)

<details>
<summary><code>Task&lt;CreateSuppressionResponse&gt; CreateSuppression(CreateSuppressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new suppression for an email address

**Validation Requirements:**
- `email` must be a valid email address
- `expires_at` must be in RFC3339 format
- `domain` is optional - if not provided, applies to all account domains

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suppressions.CreateSuppression(new CreateSuppressionOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateSuppressionRequest
        {
            Email = "user@example.com",
            ExpiresAt = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        },
    });
    // TODO: Handle 'response' of type CreateSuppressionResponse
}
catch (ApiException<CreateSuppressionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Suppressions.CreateSuppressionAsResult(new CreateSuppressionOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateSuppressionRequest
    {
        Email = "user@example.com",
        ExpiresAt = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSuppressionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSuppressionOperationRequest](src/Ahasend/Requests/Suppressions/CreateSuppressionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSuppressionResponse](src/Ahasend/Models/CreateSuppressionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateSuppressionError](src/Ahasend/Errors/CreateSuppressionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSuppressionResponse, CreateSuppressionError&gt;&gt; CreateSuppressionAsResult(CreateSuppressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteAllSuppressions(DeleteAllSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the account's suppressions, except protected ones. A suppression is
protected when the recipient made the decision themselves, by unsubscribing or by
reporting the message as spam; those are kept. The response message reports how
many were kept when any were.

**Query Parameters:**
- `domain`: Optional domain filter to delete suppressions for specific domain only

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suppressions.DeleteAllSuppressions(new DeleteAllSuppressionsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteAllSuppressionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Suppressions.DeleteAllSuppressionsAsResult(new DeleteAllSuppressionsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAllSuppressionsRequest](src/Ahasend/Requests/Suppressions/DeleteAllSuppressionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteAllSuppressionsError](src/Ahasend/Errors/DeleteAllSuppressionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteAllSuppressionsError&gt;&gt; DeleteAllSuppressionsAsResult(DeleteAllSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteSuppression(DeleteSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes suppressions for an email address

**Query Parameters:**
- `email`: Required email address to delete from suppression list
- `domain`: Optional domain filter to delete suppressions for specific domain only

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suppressions.DeleteSuppression(new DeleteSuppressionRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Email = "user@example.com",
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteSuppressionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Suppressions.DeleteSuppressionAsResult(new DeleteSuppressionRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Email = "user@example.com",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSuppressionRequest](src/Ahasend/Requests/Suppressions/DeleteSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteSuppressionError](src/Ahasend/Errors/DeleteSuppressionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteSuppressionError&gt;&gt; DeleteSuppressionAsResult(DeleteSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedSuppressionsResponse&gt; GetSuppressions(GetSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of suppressions for the account

**Query Parameters:**
- `domain`: Filter by domain (optional)
- `email`: Filter by email (optional)
- `from_time`: Filter suppressions created after this time (RFC3339 format, optional)
- `to_time`: Filter suppressions created before this time (RFC3339 format, optional)
- `limit`: Maximum number of items to return (1-100, default: 100)
- `after`: Pagination cursor for the next page
- `before`: Pagination cursor for the previous page

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suppressions.GetSuppressions(new GetSuppressionsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedSuppressionsResponse
}
catch (ApiException<GetSuppressionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Suppressions.GetSuppressionsAsResult(new GetSuppressionsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedSuppressionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSuppressionsRequest](src/Ahasend/Requests/Suppressions/GetSuppressionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedSuppressionsResponse](src/Ahasend/Models/PaginatedSuppressionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetSuppressionsError](src/Ahasend/Errors/GetSuppressionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedSuppressionsResponse, GetSuppressionsError&gt;&gt; GetSuppressionsAsResult(GetSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Templates

> Source: [Templates](src/Ahasend/Api/Templates.cs)

<details>
<summary><code>Task&lt;Template&gt; CreateTemplate(CreateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transactional template. Its fields go to its draft, as a
dashboard save does, so sends keep failing until it is published: pass
`publish: true` to publish it in the same request, or call Publish
Template.

`content.mjml` makes an `advanced` template and `content.html` an `html`
template. A template with neither must name its `editor`. The editor never
changes after create.

MJML is compiled in strict mode, and HTML must use full `https://` URLs
for its images and stylesheets: the API cannot upload files.

A create with `publish: true` and nothing to publish is refused and
creates nothing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.CreateTemplate(new CreateTemplateOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateTemplateRequest { Name = "some example string" },
    });
    // TODO: Handle 'response' of type Template
}
catch (ApiException<CreateTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.CreateTemplateAsResult(new CreateTemplateOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateTemplateRequest { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Template
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTemplateOperationRequest](src/Ahasend/Requests/Templates/CreateTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Template](src/Ahasend/Models/Template.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateTemplateError](src/Ahasend/Errors/CreateTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Template, CreateTemplateError&gt;&gt; CreateTemplateAsResult(CreateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteTemplate(DeleteTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a transactional template, as the dashboard does. Sends of it fail
from then on, and a second delete answers 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.DeleteTemplate(new DeleteTemplateRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.DeleteTemplateAsResult(new DeleteTemplateRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTemplateRequest](src/Ahasend/Requests/Templates/DeleteTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteTemplateError](src/Ahasend/Errors/DeleteTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteTemplateError&gt;&gt; DeleteTemplateAsResult(DeleteTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Template&gt; DiscardTemplateDraft(DiscardTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discards a template's draft, the changes saved in the dashboard or through
the API that are not published yet. A template with no draft is answered
as it is, so the request can be repeated safely.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.DiscardTemplateDraft(new DiscardTemplateDraftRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Template
}
catch (ApiException<DiscardTemplateDraftError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.DiscardTemplateDraftAsResult(new DiscardTemplateDraftRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Template
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DiscardTemplateDraftRequest](src/Ahasend/Requests/Templates/DiscardTemplateDraftRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Template](src/Ahasend/Models/Template.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DiscardTemplateDraftError](src/Ahasend/Errors/DiscardTemplateDraftError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Template, DiscardTemplateDraftError&gt;&gt; DiscardTemplateDraftAsResult(DiscardTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Template&gt; GetTemplate(GetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one of the account's transactional templates: its published
copy, which is what a send uses, with its content and the variable list
a send has to satisfy. `has_draft` says whether changes are waiting to
be published; Get Template Draft returns them. A campaign design's ID
is not addressable here and answers 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.GetTemplate(new GetTemplateRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Template
}
catch (ApiException<GetTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.GetTemplateAsResult(new GetTemplateRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Template
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemplateRequest](src/Ahasend/Requests/Templates/GetTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Template](src/Ahasend/Models/Template.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetTemplateError](src/Ahasend/Errors/GetTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Template, GetTemplateError&gt;&gt; GetTemplateAsResult(GetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TemplateDraft&gt; GetTemplateDraft(GetTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a template's draft: the changes saved in the dashboard or
through the API that are not published yet. Sends use the published
copy, which Get Template returns, until the draft is published.

A template with no draft answers 404 `template has no draft`; its
`has_draft` is false.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.GetTemplateDraft(new GetTemplateDraftRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TemplateDraft
}
catch (ApiException<GetTemplateDraftError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.GetTemplateDraftAsResult(new GetTemplateDraftRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TemplateDraft
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemplateDraftRequest](src/Ahasend/Requests/Templates/GetTemplateDraftRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TemplateDraft](src/Ahasend/Models/TemplateDraft.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetTemplateDraftError](src/Ahasend/Errors/GetTemplateDraftError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TemplateDraft, GetTemplateDraftError&gt;&gt; GetTemplateDraftAsResult(GetTemplateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TemplateVersionDetail&gt; GetTemplateVersion(GetTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one published version of a template with its content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.GetTemplateVersion(new GetTemplateVersionRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        VersionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TemplateVersionDetail
}
catch (ApiException<GetTemplateVersionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.GetTemplateVersionAsResult(new GetTemplateVersionRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    VersionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TemplateVersionDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemplateVersionRequest](src/Ahasend/Requests/Templates/GetTemplateVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TemplateVersionDetail](src/Ahasend/Models/TemplateVersionDetail.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetTemplateVersionError](src/Ahasend/Errors/GetTemplateVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TemplateVersionDetail, GetTemplateVersionError&gt;&gt; GetTemplateVersionAsResult(GetTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TemplateVersionsResponse&gt; ListTemplateVersions(ListTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a template's published versions, newest first, without their
content. Every publish of a draft makes a version. A template keeps its
50 most recent versions, so the list is not paginated. Get Template
Version returns one version with its content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.ListTemplateVersions(new ListTemplateVersionsRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TemplateVersionsResponse
}
catch (ApiException<ListTemplateVersionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.ListTemplateVersionsAsResult(new ListTemplateVersionsRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TemplateVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTemplateVersionsRequest](src/Ahasend/Requests/Templates/ListTemplateVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TemplateVersionsResponse](src/Ahasend/Models/TemplateVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[ListTemplateVersionsError](src/Ahasend/Errors/ListTemplateVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TemplateVersionsResponse, ListTemplateVersionsError&gt;&gt; ListTemplateVersionsAsResult(ListTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedTemplatesResponse&gt; ListTemplates(ListTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a cursor-paginated list of the account's transactional
templates, newest first. Campaign designs are a different resource and
never appear here. Each template is listed without its `content`; Get
Template returns it.

A template with no design yet is listed like any other; whether it can
be sent is the send's answer, not this one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.ListTemplates(new ListTemplatesRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedTemplatesResponse
}
catch (ApiException<ListTemplatesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.ListTemplatesAsResult(new ListTemplatesRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedTemplatesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTemplatesRequest](src/Ahasend/Requests/Templates/ListTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedTemplatesResponse](src/Ahasend/Models/PaginatedTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[ListTemplatesError](src/Ahasend/Errors/ListTemplatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedTemplatesResponse, ListTemplatesError&gt;&gt; ListTemplatesAsResult(ListTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Template&gt; PublishTemplate(PublishTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes a template's draft, so sends use it, and keeps it as a new
version. The whole draft is published, including changes made in the
dashboard. A template with no draft has nothing to publish and is answered
as it is when its published copy has a body, so the request can be
repeated safely.

The operation takes no request body; one sent is ignored.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.PublishTemplate(new PublishTemplateRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
    });
    // TODO: Handle 'response' of type Template
}
catch (ApiException<PublishTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.PublishTemplateAsResult(new PublishTemplateRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Template
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublishTemplateRequest](src/Ahasend/Requests/Templates/PublishTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Template](src/Ahasend/Models/Template.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[PublishTemplateError](src/Ahasend/Errors/PublishTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Template, PublishTemplateError&gt;&gt; PublishTemplateAsResult(PublishTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Template&gt; RestoreTemplateVersion(RestoreTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores a published version into the template's draft. With
`publish: true` the draft is then published, as Publish Template does;
a version the publish checks refuse is refused before the restore, and
the draft is left as it was.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.RestoreTemplateVersion(new RestoreTemplateVersionOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        VersionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
    });
    // TODO: Handle 'response' of type Template
}
catch (ApiException<RestoreTemplateVersionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.RestoreTemplateVersionAsResult(new RestoreTemplateVersionOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    VersionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Template
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreTemplateVersionOperationRequest](src/Ahasend/Requests/Templates/RestoreTemplateVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Template](src/Ahasend/Models/Template.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[RestoreTemplateVersionError](src/Ahasend/Errors/RestoreTemplateVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Template, RestoreTemplateVersionError&gt;&gt; RestoreTemplateVersionAsResult(RestoreTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Template&gt; UpdateTemplate(UpdateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes a transactional template. Every field but `name` goes to the
template's draft, the same draft the dashboard edits, and sends use the
published copy until the draft is published: pass `publish: true`, or call
Publish Template. A publish publishes the whole draft, including changes
made in the dashboard. A draft that ends up equal to the published copy is
not kept, and a request that changes nothing changes nothing, so the same
request can be repeated safely.

`name` is not drafted: it changes when the request succeeds, as its last
step. A field the request leaves out is neither changed nor checked,
apart from a custom text kept beside a new design (see
`TemplateContentInput`).

When the template changes in the dashboard or through another request
while this one writes it, the request applies its fields again over the
new draft. It answers 503 when that keeps happening; retry it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.UpdateTemplate(new UpdateTemplateOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new UpdateTemplateRequest(),
    });
    // TODO: Handle 'response' of type Template
}
catch (ApiException<UpdateTemplateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Templates.UpdateTemplateAsResult(new UpdateTemplateOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    TemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new UpdateTemplateRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Template
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTemplateOperationRequest](src/Ahasend/Requests/Templates/UpdateTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Template](src/Ahasend/Models/Template.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateTemplateError](src/Ahasend/Errors/UpdateTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Template, UpdateTemplateError&gt;&gt; UpdateTemplateAsResult(UpdateTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Utility

> Source: [Utility](src/Ahasend/Api/Utility.cs)

<details>
<summary><code>Task&lt;SuccessResponse&gt; Ping(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Health check endpoint that returns a simple pong response

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Utility.Ping();
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<PingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Utility.PingAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[PingError](src/Ahasend/Errors/PingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, PingError&gt;&gt; PingAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksApi

> Source: [WebhooksApi](src/Ahasend/Api/WebhooksApi.cs)

<details>
<summary><code>Task&lt;CreatedWebhook&gt; CreateWebhook(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new webhook for event notifications. A `scoped` webhook
requires at least one domain and the key must have write permission for
every supplied domain. A `global` webhook requires
`webhooks:write:all`; supplied domains are accepted but ignored, and
the response contains `domains: []`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.CreateWebhook(new CreateWebhookOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        IdempotencyKey = "user-12345-create-domain-20240101",
        Body = new CreateWebhookRequest
        {
            Name = "some example string",
            Url = "https://example.com",
            Scope = ScopeAhaSendApiV2WebhooksApi.Global,
        },
    });
    // TODO: Handle 'response' of type CreatedWebhook
}
catch (ApiException<CreateWebhookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.CreateWebhookAsResult(new CreateWebhookOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    IdempotencyKey = "user-12345-create-domain-20240101",
    Body = new CreateWebhookRequest
    {
        Name = "some example string",
        Url = "https://example.com",
        Scope = ScopeAhaSendApiV2WebhooksApi.Global,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatedWebhook
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookOperationRequest](src/Ahasend/Requests/WebhooksApi/CreateWebhookOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatedWebhook](src/Ahasend/Models/CreatedWebhook.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[CreateWebhookError](src/Ahasend/Errors/CreateWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatedWebhook, CreateWebhookError&gt;&gt; CreateWebhookAsResult(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a webhook. Access requires the global delete role or a delete
role matching at least one associated domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.DeleteWebhook(new DeleteWebhookRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        WebhookId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteWebhookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.DeleteWebhookAsResult(new DeleteWebhookRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    WebhookId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookRequest](src/Ahasend/Requests/WebhooksApi/DeleteWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/Ahasend/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[DeleteWebhookError](src/Ahasend/Errors/DeleteWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteWebhookError&gt;&gt; DeleteWebhookAsResult(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Webhook&gt; GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a specific webhook by ID. Access requires the global read role
or a read role matching at least one associated domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhook(new GetWebhookRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        WebhookId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Webhook
}
catch (ApiException<GetWebhookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.GetWebhookAsResult(new GetWebhookRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    WebhookId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Webhook
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookRequest](src/Ahasend/Requests/WebhooksApi/GetWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Webhook](src/Ahasend/Models/Webhook.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetWebhookError](src/Ahasend/Errors/GetWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Webhook, GetWebhookError&gt;&gt; GetWebhookAsResult(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedWebhooksResponse&gt; GetWebhooks(GetWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of webhooks for the account

The global read role sees all webhooks. Domain-scoped read roles return
only webhooks associated with at least one authorized domain.

**Query Parameters:**
- `enabled`: Filter by enabled status
- Event filters: `on_reception`, `on_delivered`, `on_transient_error`, `on_failed`, `on_bounced`, `on_suppressed`, `on_opened`, `on_clicked`, `on_suppression_created`, `on_dns_error`
- `limit`: Maximum number of items to return (1-100, default: 100)
- `after`: Pagination cursor for the next page
- `before`: Pagination cursor for the previous page

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhooks(new GetWebhooksRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PaginatedWebhooksResponse
}
catch (ApiException<GetWebhooksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.GetWebhooksAsResult(new GetWebhooksRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedWebhooksResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhooksRequest](src/Ahasend/Requests/WebhooksApi/GetWebhooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedWebhooksResponse](src/Ahasend/Models/PaginatedWebhooksResponse.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[GetWebhooksError](src/Ahasend/Errors/GetWebhooksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedWebhooksResponse, GetWebhooksError&gt;&gt; GetWebhooksAsResult(GetWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Webhook&gt; UpdateWebhook(UpdateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing webhook. Omitted or null fields are unchanged.
Omitted/null `domains` preserves associations, while `[]` clears the
associations of a resulting-scoped webhook. Moving from global to
scoped requires a non-empty `domains` array in the same request. Moving
to global clears associations and ignores supplied domains.

A domain-scoped key must be authorized for the existing webhook and
every newly supplied domain; changing to global requires
`webhooks:write:all`.

**Note:** The webhook secret is not updatable

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.UpdateWebhook(new UpdateWebhookOperationRequest
    {
        AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        WebhookId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateWebhookRequest(),
    });
    // TODO: Handle 'response' of type Webhook
}
catch (ApiException<UpdateWebhookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.UpdateWebhookAsResult(new UpdateWebhookOperationRequest
{
    AccountId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    WebhookId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new UpdateWebhookRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Webhook
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWebhookOperationRequest](src/Ahasend/Requests/WebhooksApi/UpdateWebhookOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Webhook](src/Ahasend/Models/Webhook.cs)</code>

**OnError**: <code>[ApiException](src/Ahasend/Core/Exceptions/ApiException.cs)&lt;[UpdateWebhookError](src/Ahasend/Errors/UpdateWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Webhook, UpdateWebhookError&gt;&gt; UpdateWebhookAsResult(UpdateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

