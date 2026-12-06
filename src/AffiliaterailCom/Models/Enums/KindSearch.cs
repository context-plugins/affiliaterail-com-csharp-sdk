using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindSearch>))]
public sealed class KindSearch : OpenStringEnum<KindSearch>
{
    private KindSearch(string value) : base(value)
    {
    }

    public static readonly KindSearch Email = new("email");

    public static readonly KindSearch Search = new("search");

    public TResult Match<TResult>(Func<TResult> onEmail, Func<TResult> onSearch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == Search => onSearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action onSearch, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == Search) onSearch();
        else otherwise(Value);
    }
}
