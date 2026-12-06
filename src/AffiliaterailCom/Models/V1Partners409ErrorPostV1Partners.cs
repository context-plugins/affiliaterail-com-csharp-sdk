using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record V1Partners409ErrorPostV1Partners
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public JsonElement? Error { get; init; }

    [JsonPropertyName("existing")]
    public required Partner Existing
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1Partners409ErrorPostV1Partners? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Error.ValueEquals(other.Error)
            && Existing.ValueEquals(other.Existing)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Error);
        hash.AddValue(Existing);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
