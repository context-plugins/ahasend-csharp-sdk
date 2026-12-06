using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Ahasend.Core.ErrorResponse;
using Ahasend.Core.Models;
using Ahasend.Models;

namespace Ahasend.Errors;

public sealed class SendEmailError : ApiError
{
    private readonly Optional<AccessDeniedResponse> _accessDeniedResponseValue;

    private readonly Optional<BadRequestResponse> _badRequestResponseValue;

    private SendEmailError(Optional<AccessDeniedResponse> accessDeniedResponseValue,
        Optional<BadRequestResponse> badRequestResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedResponseValue = accessDeniedResponseValue;
        _badRequestResponseValue = badRequestResponseValue;
    }

    private static SendEmailError AsAccessDeniedResponse(AccessDeniedResponse value) =>
        new(Optional<AccessDeniedResponse>.Some(value), default, default);

    private static SendEmailError AsBadRequestResponse(BadRequestResponse value) =>
        new(default, Optional<BadRequestResponse>.Some(value), default);

    private static SendEmailError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedResponse([NotNullWhen(true)] out AccessDeniedResponse? value) =>
        _accessDeniedResponseValue.TryGetValue(out value);

    public bool TryGetBadRequestResponse([NotNullWhen(true)] out BadRequestResponse? value) =>
        _badRequestResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedResponse, TResult> onAccessDeniedResponse,
        Func<BadRequestResponse, TResult> onBadRequestResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedResponse(out var accessDeniedResponseValue) => onAccessDeniedResponse(
                accessDeniedResponseValue),
            _ when TryGetBadRequestResponse(out var badRequestResponseValue) => onBadRequestResponse(
                badRequestResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SendEmailError)} holds no value.")
        };

    public void Match(Action<AccessDeniedResponse> onAccessDeniedResponse,
        Action<BadRequestResponse> onBadRequestResponse,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedResponse(out var accessDeniedResponseValue)) onAccessDeniedResponse(
            accessDeniedResponseValue);
        else if (TryGetBadRequestResponse(out var badRequestResponseValue)) onBadRequestResponse(
            badRequestResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SendEmailError)} holds no value.");
    }

    private static Task<SendEmailError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestResponse>().As(AsBadRequestResponse),
            403 => response.Json<AccessDeniedResponse>().As(AsAccessDeniedResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SendEmailError> Response { get; } = new(Create);
}
