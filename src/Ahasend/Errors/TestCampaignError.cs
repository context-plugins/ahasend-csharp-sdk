using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Ahasend.Core.ErrorResponse;
using Ahasend.Core.Models;
using Ahasend.Models;

namespace Ahasend.Errors;

public sealed class TestCampaignError : ApiError
{
    private readonly Optional<CampaignNotReady> _campaignNotReadyValue;

    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private TestCampaignError(Optional<CampaignNotReady> campaignNotReadyValue,
        Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _campaignNotReadyValue = campaignNotReadyValue;
        _errorResponseModelValue = errorResponseModelValue;
    }

    private static TestCampaignError AsCampaignNotReady(CampaignNotReady value) =>
        new(Optional<CampaignNotReady>.Some(value), default, default);

    private static TestCampaignError AsErrorResponseModel(ErrorResponseModel value) =>
        new(default, Optional<ErrorResponseModel>.Some(value), default);

    private static TestCampaignError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetCampaignNotReady([NotNullWhen(true)] out CampaignNotReady? value) =>
        _campaignNotReadyValue.TryGetValue(out value);

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CampaignNotReady, TResult> onCampaignNotReady,
        Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCampaignNotReady(out var campaignNotReadyValue) => onCampaignNotReady(campaignNotReadyValue),
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(TestCampaignError)} holds no value.")
        };

    public void Match(Action<CampaignNotReady> onCampaignNotReady,
        Action<ErrorResponseModel> onErrorResponseModel,
        Action<RawError> otherwise)
    {
        if (TryGetCampaignNotReady(out var campaignNotReadyValue)) onCampaignNotReady(campaignNotReadyValue);
        else if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(
            errorResponseModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(TestCampaignError)} holds no value.");
    }

    private static Task<TestCampaignError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CampaignNotReady>().As(AsCampaignNotReady),
            401 or 403 or 404 or 409 or 422 or 429 or 500 or 502 or 503 => response.Json<ErrorResponseModel>().As(
                AsErrorResponseModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<TestCampaignError> Response { get; } = new(Create);
}
