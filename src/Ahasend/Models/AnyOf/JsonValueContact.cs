using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models.AnyOf;

/// <summary>
/// Any recursively nested JSON value stored in a contact attribute
/// </summary>
[JsonConverter(typeof(JsonValueContactConverter))]
public record JsonValueContact
{
    private readonly Optional<bool> _boolValue;

    private readonly Optional<string> _stringValue;

    private readonly Optional<double> _doubleValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private JsonValueContact(Optional<bool> boolValue,
        Optional<string> stringValue,
        Optional<double> doubleValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _boolValue = boolValue;
        _stringValue = stringValue;
        _doubleValue = doubleValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static JsonValueContact Bool(bool value) =>
        new(Optional<bool>.Some(value), default, default, default, default);

    public static JsonValueContact String(string value) =>
        new(default, Optional<string>.Some(value), default, default, default);

    public static JsonValueContact Double(double value) =>
        new(default, default, Optional<double>.Some(value), default, default);

    public static JsonValueContact JsonElement(JsonElement value) =>
        new(default, default, default, Optional<JsonElement>.Some(value), default);

    internal static JsonValueContact Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetBool(out bool value) => _boolValue.TryGetValue(out value);

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetDouble(out double value) => _doubleValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator JsonValueContact(bool value) => Bool(value);

    public static implicit operator JsonValueContact(string value) => String(value);

    public static implicit operator JsonValueContact(double value) => Double(value);

    public TResult Match<TResult>(Func<bool, TResult> onBool,
        Func<string, TResult> onString,
        Func<double, TResult> onDouble,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBool(out var boolValue) => onBool(boolValue),
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetDouble(out var doubleValue) => onDouble(doubleValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(JsonValueContact)} holds no value.")
        };

    public void Match(Action<bool> onBool,
        Action<string> onString,
        Action<double> onDouble,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetBool(out var boolValue)) onBool(boolValue);
        else if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetDouble(out var doubleValue)) onDouble(doubleValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(JsonValueContact)} holds no value.");
    }

    public virtual bool Equals(JsonValueContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetBool(out var value) => other.TryGetBool(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDouble(out var value) => other.TryGetDouble(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJsonElement(out var value) => other.TryGetJsonElement(out var otherValue)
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

        if (TryGetBool(out var boolValue))
        {
            hash.Add(0);
            hash.AddValue(boolValue);
        }
        else if (TryGetString(out var stringValue))
        {
            hash.Add(1);
            hash.AddValue(stringValue);
        }
        else if (TryGetDouble(out var doubleValue))
        {
            hash.Add(2);
            hash.AddValue(doubleValue);
        }
        else if (TryGetJsonElement(out var jsonElementValue))
        {
            hash.Add(3);
            hash.AddValue(jsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(4);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class JsonValueContactConverter : JsonConverter<JsonValueContact>
{
    public override JsonValueContact Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<bool>(root, options, out var boolValue))
        {
            return JsonValueContact.Bool(boolValue);
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return JsonValueContact.String(value);
        }
        if (JsonSerializer.TryDeserialize<double>(root, options, out var doubleValue))
        {
            return JsonValueContact.Double(doubleValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return JsonValueContact.JsonElement(jsonElementValue);
        }
        return JsonValueContact.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, JsonValueContact value, JsonSerializerOptions options)
    {
        if (value.TryGetBool(out var boolValue))
        {
            JsonSerializer.Serialize(writer, boolValue, options);
        }
        else if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetDouble(out var doubleValue))
        {
            JsonSerializer.Serialize(writer, doubleValue, options);
        }
        else if (value.TryGetJsonElement(out var jsonElementValue))
        {
            JsonSerializer.Serialize(writer, jsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(JsonValueContact)} contains no valid value to serialize.");
        }
    }
}
