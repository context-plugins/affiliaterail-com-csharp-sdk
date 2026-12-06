using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models.AnyOf;

/// <summary>
/// A comparison <c>{ field, op, value }</c> or a group <c>{ all: [...] }</c>, <c>{ any: [...] }</c>, <c>{ not: ... }</c>. Numeric ranges are inclusive.
/// </summary>
[JsonConverter(typeof(ConditionRuleBranchAnyOfConverter))]
public record ConditionRuleBranchAnyOf
{
    private readonly Optional<Condition> _conditionValue;

    private readonly Optional<ConditionRuleBranch> _conditionRuleBranchValue;

    private readonly Optional<ConditionRuleBranchWithAny> _conditionRuleBranchWithAnyValue;

    private readonly Optional<ConditionRuleBranchWithNot> _conditionRuleBranchWithNotValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ConditionRuleBranchAnyOf(Optional<Condition> conditionValue,
        Optional<ConditionRuleBranch> conditionRuleBranchValue,
        Optional<ConditionRuleBranchWithAny> conditionRuleBranchWithAnyValue,
        Optional<ConditionRuleBranchWithNot> conditionRuleBranchWithNotValue,
        Optional<UnknownArm> unknownValue)
    {
        _conditionValue = conditionValue;
        _conditionRuleBranchValue = conditionRuleBranchValue;
        _conditionRuleBranchWithAnyValue = conditionRuleBranchWithAnyValue;
        _conditionRuleBranchWithNotValue = conditionRuleBranchWithNotValue;
        _unknownValue = unknownValue;
    }

    public static ConditionRuleBranchAnyOf Condition(Condition value) =>
        new(Optional<Condition>.Some(value), default, default, default, default);

    public static ConditionRuleBranchAnyOf ConditionRuleBranch(ConditionRuleBranch value) =>
        new(default, Optional<ConditionRuleBranch>.Some(value), default, default, default);

    public static ConditionRuleBranchAnyOf ConditionRuleBranchWithAny(ConditionRuleBranchWithAny value) =>
        new(default, default, Optional<ConditionRuleBranchWithAny>.Some(value), default, default);

    public static ConditionRuleBranchAnyOf ConditionRuleBranchWithNot(ConditionRuleBranchWithNot value) =>
        new(default, default, default, Optional<ConditionRuleBranchWithNot>.Some(value), default);

    internal static ConditionRuleBranchAnyOf Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCondition([NotNullWhen(true)] out Condition? value) => _conditionValue.TryGetValue(out value);

    public bool TryGetConditionRuleBranch([NotNullWhen(true)] out ConditionRuleBranch? value) =>
        _conditionRuleBranchValue.TryGetValue(out value);

    public bool TryGetConditionRuleBranchWithAny([NotNullWhen(true)] out ConditionRuleBranchWithAny? value) =>
        _conditionRuleBranchWithAnyValue.TryGetValue(out value);

    public bool TryGetConditionRuleBranchWithNot([NotNullWhen(true)] out ConditionRuleBranchWithNot? value) =>
        _conditionRuleBranchWithNotValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ConditionRuleBranchAnyOf(Condition value) => Condition(value);

    public static implicit operator ConditionRuleBranchAnyOf(ConditionRuleBranch value) => ConditionRuleBranch(value);

    public static implicit operator ConditionRuleBranchAnyOf(ConditionRuleBranchWithAny value) =>
        ConditionRuleBranchWithAny(value);

    public static implicit operator ConditionRuleBranchAnyOf(ConditionRuleBranchWithNot value) =>
        ConditionRuleBranchWithNot(value);

    public TResult Match<TResult>(Func<Condition, TResult> onCondition,
        Func<ConditionRuleBranch, TResult> onConditionRuleBranch,
        Func<ConditionRuleBranchWithAny, TResult> onConditionRuleBranchWithAny,
        Func<ConditionRuleBranchWithNot, TResult> onConditionRuleBranchWithNot,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCondition(out var conditionValue) => onCondition(conditionValue),
            _ when TryGetConditionRuleBranch(out var conditionRuleBranchValue) => onConditionRuleBranch(
                conditionRuleBranchValue),
            _ when TryGetConditionRuleBranchWithAny(
                out var conditionRuleBranchWithAnyValue) => onConditionRuleBranchWithAny(
                conditionRuleBranchWithAnyValue),
            _ when TryGetConditionRuleBranchWithNot(
                out var conditionRuleBranchWithNotValue) => onConditionRuleBranchWithNot(
                conditionRuleBranchWithNotValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ConditionRuleBranchAnyOf)} holds no value.")
        };

    public void Match(Action<Condition> onCondition,
        Action<ConditionRuleBranch> onConditionRuleBranch,
        Action<ConditionRuleBranchWithAny> onConditionRuleBranchWithAny,
        Action<ConditionRuleBranchWithNot> onConditionRuleBranchWithNot,
        Action<JsonElement> otherwise)
    {
        if (TryGetCondition(out var conditionValue)) onCondition(conditionValue);
        else if (TryGetConditionRuleBranch(out var conditionRuleBranchValue)) onConditionRuleBranch(
            conditionRuleBranchValue);
        else if (TryGetConditionRuleBranchWithAny(
            out var conditionRuleBranchWithAnyValue)) onConditionRuleBranchWithAny(conditionRuleBranchWithAnyValue);
        else if (TryGetConditionRuleBranchWithNot(
            out var conditionRuleBranchWithNotValue)) onConditionRuleBranchWithNot(conditionRuleBranchWithNotValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ConditionRuleBranchAnyOf)} holds no value.");
    }

    public virtual bool Equals(ConditionRuleBranchAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCondition(out var value) => other.TryGetCondition(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetConditionRuleBranch(out var value) => other.TryGetConditionRuleBranch(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetConditionRuleBranchWithAny(out var value) => other.TryGetConditionRuleBranchWithAny(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetConditionRuleBranchWithNot(out var value) => other.TryGetConditionRuleBranchWithNot(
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

        if (TryGetCondition(out var conditionValue))
        {
            hash.Add(0);
            hash.AddValue(conditionValue);
        }
        else if (TryGetConditionRuleBranch(out var conditionRuleBranchValue))
        {
            hash.Add(1);
            hash.AddValue(conditionRuleBranchValue);
        }
        else if (TryGetConditionRuleBranchWithAny(out var conditionRuleBranchWithAnyValue))
        {
            hash.Add(2);
            hash.AddValue(conditionRuleBranchWithAnyValue);
        }
        else if (TryGetConditionRuleBranchWithNot(out var conditionRuleBranchWithNotValue))
        {
            hash.Add(3);
            hash.AddValue(conditionRuleBranchWithNotValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(4);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ConditionRuleBranchAnyOfConverter : JsonConverter<ConditionRuleBranchAnyOf>
{
    public override ConditionRuleBranchAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Condition>(root, options, out var conditionValue))
        {
            return ConditionRuleBranchAnyOf.Condition(conditionValue);
        }
        if (JsonSerializer.TryDeserialize<ConditionRuleBranch>(root, options, out var conditionRuleBranchValue))
        {
            return ConditionRuleBranchAnyOf.ConditionRuleBranch(conditionRuleBranchValue);
        }
        if (JsonSerializer.TryDeserialize<ConditionRuleBranchWithAny>(
            root,
            options,
            out var conditionRuleBranchWithAnyValue))
        {
            return ConditionRuleBranchAnyOf.ConditionRuleBranchWithAny(conditionRuleBranchWithAnyValue);
        }
        if (JsonSerializer.TryDeserialize<ConditionRuleBranchWithNot>(
            root,
            options,
            out var conditionRuleBranchWithNotValue))
        {
            return ConditionRuleBranchAnyOf.ConditionRuleBranchWithNot(conditionRuleBranchWithNotValue);
        }
        return ConditionRuleBranchAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ConditionRuleBranchAnyOf value, JsonSerializerOptions options)
    {
        if (value.TryGetCondition(out var conditionValue))
        {
            JsonSerializer.Serialize(writer, conditionValue, options);
        }
        else if (value.TryGetConditionRuleBranch(out var conditionRuleBranchValue))
        {
            JsonSerializer.Serialize(writer, conditionRuleBranchValue, options);
        }
        else if (value.TryGetConditionRuleBranchWithAny(out var conditionRuleBranchWithAnyValue))
        {
            JsonSerializer.Serialize(writer, conditionRuleBranchWithAnyValue, options);
        }
        else if (value.TryGetConditionRuleBranchWithNot(out var conditionRuleBranchWithNotValue))
        {
            JsonSerializer.Serialize(writer, conditionRuleBranchWithNotValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ConditionRuleBranchAnyOf)} contains no valid value to serialize.");
        }
    }
}
