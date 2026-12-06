using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>topic</c>: who writes about a subject. <c>competitor</c>: who promotes a competitor. <c>lookalike</c>: YouTube channels like one you name.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFinderSearchCreate>))]
public sealed class TypeFinderSearchCreate : OpenStringEnum<TypeFinderSearchCreate>
{
    private TypeFinderSearchCreate(string value) : base(value)
    {
    }

    public static readonly TypeFinderSearchCreate Topic = new("topic");

    public static readonly TypeFinderSearchCreate Competitor = new("competitor");

    public static readonly TypeFinderSearchCreate Lookalike = new("lookalike");

    public TResult Match<TResult>(Func<TResult> onTopic,
        Func<TResult> onCompetitor,
        Func<TResult> onLookalike,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Topic => onTopic(),
            _ when this == Competitor => onCompetitor(),
            _ when this == Lookalike => onLookalike(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopic, Action onCompetitor, Action onLookalike, Action<string> otherwise)
    {
        if (this == Topic) onTopic();
        else if (this == Competitor) onCompetitor();
        else if (this == Lookalike) onLookalike();
        else otherwise(Value);
    }
}
