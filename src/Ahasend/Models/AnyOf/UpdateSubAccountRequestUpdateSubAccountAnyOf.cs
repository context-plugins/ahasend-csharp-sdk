using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models.AnyOf;

/// <summary>
/// At least one non-null field must be provided, and at least one provided value must differ from the current value. Omitted or null fields are left unchanged.
/// </summary>
[JsonConverter(typeof(UpdateSubAccountRequestUpdateSubAccountAnyOfConverter))]
public record UpdateSubAccountRequestUpdateSubAccountAnyOf
{
    private readonly Optional<UpdateSubAccountRequest> _updateSubAccountRequestValue;

    private readonly Optional<UpdateSubAccountRequestUpdateSubAccount> _updateSubAccountRequestUpdateSubAccountValue;

    private readonly Optional<UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit> _updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private UpdateSubAccountRequestUpdateSubAccountAnyOf(Optional<UpdateSubAccountRequest> updateSubAccountRequestValue,
        Optional<UpdateSubAccountRequestUpdateSubAccount> updateSubAccountRequestUpdateSubAccountValue,
        Optional<UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit> updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue,
        Optional<UnknownArm> unknownValue)
    {
        _updateSubAccountRequestValue = updateSubAccountRequestValue;
        _updateSubAccountRequestUpdateSubAccountValue = updateSubAccountRequestUpdateSubAccountValue;
        _updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue =
            updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue;
        _unknownValue = unknownValue;
    }

    public static UpdateSubAccountRequestUpdateSubAccountAnyOf UpdateSubAccountRequest(UpdateSubAccountRequest value) =>
        new(Optional<UpdateSubAccountRequest>.Some(value), default, default, default);

    public static UpdateSubAccountRequestUpdateSubAccountAnyOf UpdateSubAccountRequestUpdateSubAccount(UpdateSubAccountRequestUpdateSubAccount value) =>
        new(default, Optional<UpdateSubAccountRequestUpdateSubAccount>.Some(value), default, default);

    public static UpdateSubAccountRequestUpdateSubAccountAnyOf UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit value) =>
        new(default, default, Optional<UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit>.Some(value), default);

    internal static UpdateSubAccountRequestUpdateSubAccountAnyOf Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetUpdateSubAccountRequest([NotNullWhen(true)] out UpdateSubAccountRequest? value) =>
        _updateSubAccountRequestValue.TryGetValue(out value);

    public bool TryGetUpdateSubAccountRequestUpdateSubAccount([NotNullWhen(true)] out UpdateSubAccountRequestUpdateSubAccount? value) =>
        _updateSubAccountRequestUpdateSubAccountValue.TryGetValue(out value);

    public bool TryGetUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit([NotNullWhen(true)] out UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit? value) =>
        _updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator UpdateSubAccountRequestUpdateSubAccountAnyOf(UpdateSubAccountRequest value) =>
        UpdateSubAccountRequest(value);

    public static implicit operator UpdateSubAccountRequestUpdateSubAccountAnyOf(UpdateSubAccountRequestUpdateSubAccount value) =>
        UpdateSubAccountRequestUpdateSubAccount(value);

    public static implicit operator UpdateSubAccountRequestUpdateSubAccountAnyOf(UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit value) =>
        UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(value);

    public TResult Match<TResult>(Func<UpdateSubAccountRequest, TResult> onUpdateSubAccountRequest,
        Func<UpdateSubAccountRequestUpdateSubAccount, TResult> onUpdateSubAccountRequestUpdateSubAccount,
        Func<UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit, TResult> onUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetUpdateSubAccountRequest(out var updateSubAccountRequestValue) => onUpdateSubAccountRequest(
                updateSubAccountRequestValue),
            _ when TryGetUpdateSubAccountRequestUpdateSubAccount(
                out var updateSubAccountRequestUpdateSubAccountValue) => onUpdateSubAccountRequestUpdateSubAccount(
                updateSubAccountRequestUpdateSubAccountValue),
            _ when TryGetUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
                out var updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue) => onUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
                updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(UpdateSubAccountRequestUpdateSubAccountAnyOf)} holds no value.")
        };

    public void Match(Action<UpdateSubAccountRequest> onUpdateSubAccountRequest,
        Action<UpdateSubAccountRequestUpdateSubAccount> onUpdateSubAccountRequestUpdateSubAccount,
        Action<UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit> onUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit,
        Action<JsonElement> otherwise)
    {
        if (TryGetUpdateSubAccountRequest(out var updateSubAccountRequestValue)) onUpdateSubAccountRequest(
            updateSubAccountRequestValue);
        else if (TryGetUpdateSubAccountRequestUpdateSubAccount(
            out var updateSubAccountRequestUpdateSubAccountValue)) onUpdateSubAccountRequestUpdateSubAccount(
            updateSubAccountRequestUpdateSubAccountValue);
        else if (TryGetUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
            out var updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue)) onUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
            updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(UpdateSubAccountRequestUpdateSubAccountAnyOf)} holds no value.");
    }

    public virtual bool Equals(UpdateSubAccountRequestUpdateSubAccountAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetUpdateSubAccountRequest(out var value) => other.TryGetUpdateSubAccountRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUpdateSubAccountRequestUpdateSubAccount(
                out var value) => other.TryGetUpdateSubAccountRequestUpdateSubAccount(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
                out var value) => other.TryGetUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetUpdateSubAccountRequest(out var updateSubAccountRequestValue))
        {
            hash.Add(0);
            hash.AddValue(updateSubAccountRequestValue);
        }
        else if (TryGetUpdateSubAccountRequestUpdateSubAccount(out var updateSubAccountRequestUpdateSubAccountValue))
        {
            hash.Add(1);
            hash.AddValue(updateSubAccountRequestUpdateSubAccountValue);
        }
        else if (TryGetUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
            out var updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue))
        {
            hash.Add(2);
            hash.AddValue(updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class UpdateSubAccountRequestUpdateSubAccountAnyOfConverter : JsonConverter<UpdateSubAccountRequestUpdateSubAccountAnyOf>
{
    public override UpdateSubAccountRequestUpdateSubAccountAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<UpdateSubAccountRequest>(root, options, out var updateSubAccountRequestValue))
        {
            return UpdateSubAccountRequestUpdateSubAccountAnyOf.UpdateSubAccountRequest(updateSubAccountRequestValue);
        }
        if (JsonSerializer.TryDeserialize<UpdateSubAccountRequestUpdateSubAccount>(
            root,
            options,
            out var updateSubAccountRequestUpdateSubAccountValue))
        {
            return UpdateSubAccountRequestUpdateSubAccountAnyOf.UpdateSubAccountRequestUpdateSubAccount(
                updateSubAccountRequestUpdateSubAccountValue);
        }
        if (JsonSerializer.TryDeserialize<UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit>(
            root,
            options,
            out var updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue))
        {
            return UpdateSubAccountRequestUpdateSubAccountAnyOf.UpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
                updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue);
        }
        return UpdateSubAccountRequestUpdateSubAccountAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        UpdateSubAccountRequestUpdateSubAccountAnyOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetUpdateSubAccountRequest(out var updateSubAccountRequestValue))
        {
            JsonSerializer.Serialize(writer, updateSubAccountRequestValue, options);
        }
        else if (value.TryGetUpdateSubAccountRequestUpdateSubAccount(
            out var updateSubAccountRequestUpdateSubAccountValue))
        {
            JsonSerializer.Serialize(writer, updateSubAccountRequestUpdateSubAccountValue, options);
        }
        else if (value.TryGetUpdateSubAccountRequestUpdateSubAccountWithMonthlyCredit(
            out var updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue))
        {
            JsonSerializer.Serialize(writer, updateSubAccountRequestUpdateSubAccountWithMonthlyCreditValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(UpdateSubAccountRequestUpdateSubAccountAnyOf)} contains no valid value to serialize.");
        }
    }
}
