using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// Default <c>fit</c>: best score first
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sort>))]
public sealed class Sort : OpenStringEnum<Sort>
{
    private Sort(string value) : base(value)
    {
    }

    public static readonly Sort Fit = new("fit");

    public static readonly Sort Audience = new("audience");

    public static readonly Sort Relevance = new("relevance");

    public static readonly Sort Published = new("published");

    public static readonly Sort Discovered = new("discovered");

    public TResult Match<TResult>(Func<TResult> onFit,
        Func<TResult> onAudience,
        Func<TResult> onRelevance,
        Func<TResult> onPublished,
        Func<TResult> onDiscovered,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fit => onFit(),
            _ when this == Audience => onAudience(),
            _ when this == Relevance => onRelevance(),
            _ when this == Published => onPublished(),
            _ when this == Discovered => onDiscovered(),
            _ => otherwise(Value)
        };

    public void Match(Action onFit,
        Action onAudience,
        Action onRelevance,
        Action onPublished,
        Action onDiscovered,
        Action<string> otherwise)
    {
        if (this == Fit) onFit();
        else if (this == Audience) onAudience();
        else if (this == Relevance) onRelevance();
        else if (this == Published) onPublished();
        else if (this == Discovered) onDiscovered();
        else otherwise(Value);
    }
}
