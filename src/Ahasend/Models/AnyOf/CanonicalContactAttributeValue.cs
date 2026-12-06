using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ahasend.Core.Extensions;
using Ahasend.Core.Models;

namespace Ahasend.Models.AnyOf;

/// <summary>
/// A non-null contact attribute value. The account's declared attribute
/// definition selects the accepted member: <c>string</c> accepts a JSON string,
/// <c>number</c> a finite JSON number, <c>boolean</c> a JSON boolean, <c>date</c> a strict
/// ISO <c>YYYY-MM-DD</c> string, and <c>timestamp</c> an RFC3339 string. The server
/// rejects values whose JSON type or format does not match that definition.
/// </summary>
[JsonConverter(typeof(CanonicalContactAttributeValueConverter))]
public record CanonicalContactAttributeValue
{
    private readonly Optional<DateTimeOffset> _dateValue;

    private readonly Optional<bool> _boolValue;

    private readonly Optional<string> _stringValue;

    private readonly Optional<double> _doubleValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CanonicalContactAttributeValue(Optional<DateTimeOffset> dateValue,
        Optional<bool> boolValue,
        Optional<string> stringValue,
        Optional<double> doubleValue,
        Optional<UnknownArm> unknownValue)
    {
        _dateValue = dateValue;
        _boolValue = boolValue;
        _stringValue = stringValue;
        _doubleValue = doubleValue;
        _unknownValue = unknownValue;
    }

    public static CanonicalContactAttributeValue Date(DateTimeOffset value) =>
        new(Optional<DateTimeOffset>.Some(value), default, default, default, default);

    public static CanonicalContactAttributeValue Bool(bool value) =>
        new(default, Optional<bool>.Some(value), default, default, default);

    public static CanonicalContactAttributeValue String(string value) =>
        new(default, default, Optional<string>.Some(value), default, default);

    public static CanonicalContactAttributeValue Double(double value) =>
        new(default, default, default, Optional<double>.Some(value), default);

    internal static CanonicalContactAttributeValue Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDate(out DateTimeOffset value) => _dateValue.TryGetValue(out value);

    public bool TryGetBool(out bool value) => _boolValue.TryGetValue(out value);

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetDouble(out double value) => _doubleValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CanonicalContactAttributeValue(DateTimeOffset value) => Date(value);

    public static implicit operator CanonicalContactAttributeValue(bool value) => Bool(value);

    public static implicit operator CanonicalContactAttributeValue(string value) => String(value);

    public static implicit operator CanonicalContactAttributeValue(double value) => Double(value);

    public TResult Match<TResult>(Func<DateTimeOffset, TResult> onDate,
        Func<bool, TResult> onBool,
        Func<string, TResult> onString,
        Func<double, TResult> onDouble,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDate(out var dateValue) => onDate(dateValue),
            _ when TryGetBool(out var boolValue) => onBool(boolValue),
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetDouble(out var doubleValue) => onDouble(doubleValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(CanonicalContactAttributeValue)} holds no value.")
        };

    public void Match(Action<DateTimeOffset> onDate,
        Action<bool> onBool,
        Action<string> onString,
        Action<double> onDouble,
        Action<JsonElement> otherwise)
    {
        if (TryGetDate(out var dateValue)) onDate(dateValue);
        else if (TryGetBool(out var boolValue)) onBool(boolValue);
        else if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetDouble(out var doubleValue)) onDouble(doubleValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(CanonicalContactAttributeValue)} holds no value.");
    }

    public virtual bool Equals(CanonicalContactAttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDate(out var value) => other.TryGetDate(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetBool(out var value) => other.TryGetBool(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDouble(out var value) => other.TryGetDouble(out var otherValue)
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

        if (TryGetDate(out var dateValue))
        {
            hash.Add(0);
            hash.AddValue(dateValue);
        }
        else if (TryGetBool(out var boolValue))
        {
            hash.Add(1);
            hash.AddValue(boolValue);
        }
        else if (TryGetString(out var stringValue))
        {
            hash.Add(2);
            hash.AddValue(stringValue);
        }
        else if (TryGetDouble(out var doubleValue))
        {
            hash.Add(3);
            hash.AddValue(doubleValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(4);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CanonicalContactAttributeValueConverter : JsonConverter<CanonicalContactAttributeValue>
{
    public override CanonicalContactAttributeValue Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DateTimeOffset>(root, options, out var dateValue))
        {
            return CanonicalContactAttributeValue.Date(dateValue);
        }
        if (JsonSerializer.TryDeserialize<bool>(root, options, out var boolValue))
        {
            return CanonicalContactAttributeValue.Bool(boolValue);
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return CanonicalContactAttributeValue.String(value);
        }
        if (JsonSerializer.TryDeserialize<double>(root, options, out var doubleValue))
        {
            return CanonicalContactAttributeValue.Double(doubleValue);
        }
        return CanonicalContactAttributeValue.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        CanonicalContactAttributeValue value,
        JsonSerializerOptions options)
    {
        if (value.TryGetDate(out var dateValue))
        {
            JsonSerializer.Serialize(writer, dateValue, options);
        }
        else if (value.TryGetBool(out var boolValue))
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
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(CanonicalContactAttributeValue)} contains no valid value to serialize.");
        }
    }
}
