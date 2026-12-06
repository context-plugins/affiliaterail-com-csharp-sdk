using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

/// <summary>
/// The window of the same length immediately before <c>from</c>, in the same response, so no chart needs a second round trip. Null when <c>compare=none</c>.
/// </summary>
public record ReportPeriod
{
    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    [JsonPropertyName("rows")]
    public required IReadOnlyList<ReportRow> Rows
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("totals")]
    public required ReportRow Totals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReportPeriod? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return From.ValueEquals(other.From)
            && To.ValueEquals(other.To)
            && Rows.ValueEquals(other.Rows)
            && Totals.ValueEquals(other.Totals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(From);
        hash.AddValue(To);
        hash.AddValue(Rows);
        hash.AddValue(Totals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
