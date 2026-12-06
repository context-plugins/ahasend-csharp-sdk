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
[JsonConverter(typeof(UpdateApiKeyRequestUpdateApiKeyAnyOfConverter))]
public record UpdateApiKeyRequestUpdateApiKeyAnyOf
{
    private readonly Optional<UpdateApiKeyRequest> _updateApiKeyRequestValue;

    private readonly Optional<UpdateApiKeyRequestUpdateApiKey> _updateApiKeyRequestUpdateApiKeyValue;

    private readonly Optional<UpdateApiKeyRequestUpdateApiKeyWithIpAllowList> _updateApiKeyRequestUpdateApiKeyWithIpAllowListValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private UpdateApiKeyRequestUpdateApiKeyAnyOf(Optional<UpdateApiKeyRequest> updateApiKeyRequestValue,
        Optional<UpdateApiKeyRequestUpdateApiKey> updateApiKeyRequestUpdateApiKeyValue,
        Optional<UpdateApiKeyRequestUpdateApiKeyWithIpAllowList> updateApiKeyRequestUpdateApiKeyWithIpAllowListValue,
        Optional<UnknownArm> unknownValue)
    {
        _updateApiKeyRequestValue = updateApiKeyRequestValue;
        _updateApiKeyRequestUpdateApiKeyValue = updateApiKeyRequestUpdateApiKeyValue;
        _updateApiKeyRequestUpdateApiKeyWithIpAllowListValue = updateApiKeyRequestUpdateApiKeyWithIpAllowListValue;
        _unknownValue = unknownValue;
    }

    public static UpdateApiKeyRequestUpdateApiKeyAnyOf UpdateApiKeyRequest(UpdateApiKeyRequest value) =>
        new(Optional<UpdateApiKeyRequest>.Some(value), default, default, default);

    public static UpdateApiKeyRequestUpdateApiKeyAnyOf UpdateApiKeyRequestUpdateApiKey(UpdateApiKeyRequestUpdateApiKey value) =>
        new(default, Optional<UpdateApiKeyRequestUpdateApiKey>.Some(value), default, default);

    public static UpdateApiKeyRequestUpdateApiKeyAnyOf UpdateApiKeyRequestUpdateApiKeyWithIpAllowList(UpdateApiKeyRequestUpdateApiKeyWithIpAllowList value) =>
        new(default, default, Optional<UpdateApiKeyRequestUpdateApiKeyWithIpAllowList>.Some(value), default);

    internal static UpdateApiKeyRequestUpdateApiKeyAnyOf Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetUpdateApiKeyRequest([NotNullWhen(true)] out UpdateApiKeyRequest? value) =>
        _updateApiKeyRequestValue.TryGetValue(out value);

    public bool TryGetUpdateApiKeyRequestUpdateApiKey([NotNullWhen(true)] out UpdateApiKeyRequestUpdateApiKey? value) =>
        _updateApiKeyRequestUpdateApiKeyValue.TryGetValue(out value);

    public bool TryGetUpdateApiKeyRequestUpdateApiKeyWithIpAllowList([NotNullWhen(true)] out UpdateApiKeyRequestUpdateApiKeyWithIpAllowList? value) =>
        _updateApiKeyRequestUpdateApiKeyWithIpAllowListValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator UpdateApiKeyRequestUpdateApiKeyAnyOf(UpdateApiKeyRequest value) =>
        UpdateApiKeyRequest(value);

    public static implicit operator UpdateApiKeyRequestUpdateApiKeyAnyOf(UpdateApiKeyRequestUpdateApiKey value) =>
        UpdateApiKeyRequestUpdateApiKey(value);

    public static implicit operator UpdateApiKeyRequestUpdateApiKeyAnyOf(UpdateApiKeyRequestUpdateApiKeyWithIpAllowList value) =>
        UpdateApiKeyRequestUpdateApiKeyWithIpAllowList(value);

    public TResult Match<TResult>(Func<UpdateApiKeyRequest, TResult> onUpdateApiKeyRequest,
        Func<UpdateApiKeyRequestUpdateApiKey, TResult> onUpdateApiKeyRequestUpdateApiKey,
        Func<UpdateApiKeyRequestUpdateApiKeyWithIpAllowList, TResult> onUpdateApiKeyRequestUpdateApiKeyWithIpAllowList,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetUpdateApiKeyRequest(out var updateApiKeyRequestValue) => onUpdateApiKeyRequest(
                updateApiKeyRequestValue),
            _ when TryGetUpdateApiKeyRequestUpdateApiKey(
                out var updateApiKeyRequestUpdateApiKeyValue) => onUpdateApiKeyRequestUpdateApiKey(
                updateApiKeyRequestUpdateApiKeyValue),
            _ when TryGetUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
                out var updateApiKeyRequestUpdateApiKeyWithIpAllowListValue) => onUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
                updateApiKeyRequestUpdateApiKeyWithIpAllowListValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(UpdateApiKeyRequestUpdateApiKeyAnyOf)} holds no value.")
        };

    public void Match(Action<UpdateApiKeyRequest> onUpdateApiKeyRequest,
        Action<UpdateApiKeyRequestUpdateApiKey> onUpdateApiKeyRequestUpdateApiKey,
        Action<UpdateApiKeyRequestUpdateApiKeyWithIpAllowList> onUpdateApiKeyRequestUpdateApiKeyWithIpAllowList,
        Action<JsonElement> otherwise)
    {
        if (TryGetUpdateApiKeyRequest(out var updateApiKeyRequestValue)) onUpdateApiKeyRequest(
            updateApiKeyRequestValue);
        else if (TryGetUpdateApiKeyRequestUpdateApiKey(
            out var updateApiKeyRequestUpdateApiKeyValue)) onUpdateApiKeyRequestUpdateApiKey(
            updateApiKeyRequestUpdateApiKeyValue);
        else if (TryGetUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
            out var updateApiKeyRequestUpdateApiKeyWithIpAllowListValue)) onUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
            updateApiKeyRequestUpdateApiKeyWithIpAllowListValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(UpdateApiKeyRequestUpdateApiKeyAnyOf)} holds no value.");
    }

    public virtual bool Equals(UpdateApiKeyRequestUpdateApiKeyAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetUpdateApiKeyRequest(out var value) => other.TryGetUpdateApiKeyRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUpdateApiKeyRequestUpdateApiKey(out var value) => other.TryGetUpdateApiKeyRequestUpdateApiKey(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
                out var value) => other.TryGetUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(out var otherValue)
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

        if (TryGetUpdateApiKeyRequest(out var updateApiKeyRequestValue))
        {
            hash.Add(0);
            hash.AddValue(updateApiKeyRequestValue);
        }
        else if (TryGetUpdateApiKeyRequestUpdateApiKey(out var updateApiKeyRequestUpdateApiKeyValue))
        {
            hash.Add(1);
            hash.AddValue(updateApiKeyRequestUpdateApiKeyValue);
        }
        else if (TryGetUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
            out var updateApiKeyRequestUpdateApiKeyWithIpAllowListValue))
        {
            hash.Add(2);
            hash.AddValue(updateApiKeyRequestUpdateApiKeyWithIpAllowListValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class UpdateApiKeyRequestUpdateApiKeyAnyOfConverter : JsonConverter<UpdateApiKeyRequestUpdateApiKeyAnyOf>
{
    public override UpdateApiKeyRequestUpdateApiKeyAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<UpdateApiKeyRequest>(root, options, out var updateApiKeyRequestValue))
        {
            return UpdateApiKeyRequestUpdateApiKeyAnyOf.UpdateApiKeyRequest(updateApiKeyRequestValue);
        }
        if (JsonSerializer.TryDeserialize<UpdateApiKeyRequestUpdateApiKey>(
            root,
            options,
            out var updateApiKeyRequestUpdateApiKeyValue))
        {
            return UpdateApiKeyRequestUpdateApiKeyAnyOf.UpdateApiKeyRequestUpdateApiKey(
                updateApiKeyRequestUpdateApiKeyValue);
        }
        if (JsonSerializer.TryDeserialize<UpdateApiKeyRequestUpdateApiKeyWithIpAllowList>(
            root,
            options,
            out var updateApiKeyRequestUpdateApiKeyWithIpAllowListValue))
        {
            return UpdateApiKeyRequestUpdateApiKeyAnyOf.UpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
                updateApiKeyRequestUpdateApiKeyWithIpAllowListValue);
        }
        return UpdateApiKeyRequestUpdateApiKeyAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        UpdateApiKeyRequestUpdateApiKeyAnyOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetUpdateApiKeyRequest(out var updateApiKeyRequestValue))
        {
            JsonSerializer.Serialize(writer, updateApiKeyRequestValue, options);
        }
        else if (value.TryGetUpdateApiKeyRequestUpdateApiKey(out var updateApiKeyRequestUpdateApiKeyValue))
        {
            JsonSerializer.Serialize(writer, updateApiKeyRequestUpdateApiKeyValue, options);
        }
        else if (value.TryGetUpdateApiKeyRequestUpdateApiKeyWithIpAllowList(
            out var updateApiKeyRequestUpdateApiKeyWithIpAllowListValue))
        {
            JsonSerializer.Serialize(writer, updateApiKeyRequestUpdateApiKeyWithIpAllowListValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(UpdateApiKeyRequestUpdateApiKeyAnyOf)} contains no valid value to serialize.");
        }
    }
}
