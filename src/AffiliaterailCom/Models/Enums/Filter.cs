using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// One kind of reply
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Filter>))]
public sealed class Filter : OpenStringEnum<Filter>
{
    private Filter(string value) : base(value)
    {
    }

    public static readonly Filter Interested = new("interested");

    public static readonly Filter Questions = new("questions");

    public static readonly Filter NotNow = new("not_now");

    public static readonly Filter Complaints = new("complaints");

    public static readonly Filter WrongPerson = new("wrong_person");

    public static readonly Filter NotInterested = new("not_interested");

    public TResult Match<TResult>(Func<TResult> onInterested,
        Func<TResult> onQuestions,
        Func<TResult> onNotNow,
        Func<TResult> onComplaints,
        Func<TResult> onWrongPerson,
        Func<TResult> onNotInterested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interested => onInterested(),
            _ when this == Questions => onQuestions(),
            _ when this == NotNow => onNotNow(),
            _ when this == Complaints => onComplaints(),
            _ when this == WrongPerson => onWrongPerson(),
            _ when this == NotInterested => onNotInterested(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterested,
        Action onQuestions,
        Action onNotNow,
        Action onComplaints,
        Action onWrongPerson,
        Action onNotInterested,
        Action<string> otherwise)
    {
        if (this == Interested) onInterested();
        else if (this == Questions) onQuestions();
        else if (this == NotNow) onNotNow();
        else if (this == Complaints) onComplaints();
        else if (this == WrongPerson) onWrongPerson();
        else if (this == NotInterested) onNotInterested();
        else otherwise(Value);
    }
}
