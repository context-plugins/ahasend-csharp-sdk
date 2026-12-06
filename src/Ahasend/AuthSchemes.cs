using Ahasend.Core;
using Ahasend.Core.Authentication;
using Ahasend.Core.Authentication.ApiKey;
using Ahasend.Core.Authentication.Bearer;

namespace Ahasend;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme ApiKey { get; }

    public AuthSchemes(AhasendClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("AHASEND_BEARER_AUTH"));
        ApiKey =
            ApiKeyHeaderScheme.Create(
                "ApiKey",
                "X-Api-Key",
                options.ApiKeyProvider,
                options.ApiKey ?? EnvironmentVariables.Get("AHASEND_API_KEY"));
    }
}
