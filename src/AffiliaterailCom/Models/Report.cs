using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Report
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "report";

    [JsonPropertyName("dimension")]
    public required Dimension Dimension
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-4217
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    /// <summary>
    /// The window of the same length immediately before <c>from</c>, in the same response, so no chart needs a second round trip. Null when <c>compare=none</c>.
    /// </summary>
    [JsonPropertyName("previous_period")]
    public required ReportPeriod? PreviousPeriod { get; init; }

    /// <summary>
    /// Totals against the previous period, basis points and all integers. Null when <c>compare=none</c>.
    /// </summary>
    [JsonPropertyName("delta")]
    public required ReportDelta? Delta { get; init; }

    /// <summary>
    /// How a row's <c>key</c> becomes a filter on the report and list endpoints
    /// </summary>
    [JsonPropertyName("drill_down_config")]
    public required DrillDownConfig DrillDownConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Report? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Dimension.ValueEquals(other.Dimension)
            && Currency.ValueEquals(other.Currency)
            && From.ValueEquals(other.From)
            && To.ValueEquals(other.To)
            && Rows.ValueEquals(other.Rows)
            && Totals.ValueEquals(other.Totals)
            && PreviousPeriod.ValueEquals(other.PreviousPeriod)
            && Delta.ValueEquals(other.Delta)
            && DrillDownConfig.ValueEquals(other.DrillDownConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Dimension);
        hash.AddValue(Currency);
        hash.AddValue(From);
        hash.AddValue(To);
        hash.AddValue(Rows);
        hash.AddValue(Totals);
        hash.AddValue(PreviousPeriod);
        hash.AddValue(Delta);
        hash.AddValue(DrillDownConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
