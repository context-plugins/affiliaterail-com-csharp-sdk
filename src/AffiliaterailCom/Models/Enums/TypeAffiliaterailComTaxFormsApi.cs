using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAffiliaterailComTaxFormsApi>))]
public sealed class TypeAffiliaterailComTaxFormsApi : OpenStringEnum<TypeAffiliaterailComTaxFormsApi>
{
    private TypeAffiliaterailComTaxFormsApi(string value) : base(value)
    {
    }

    public static readonly TypeAffiliaterailComTaxFormsApi W9 = new("w9");

    public static readonly TypeAffiliaterailComTaxFormsApi W8Ben = new("w8ben");

    public static readonly TypeAffiliaterailComTaxFormsApi W8Bene = new("w8bene");

    public TResult Match<TResult>(Func<TResult> onW9,
        Func<TResult> onW8Ben,
        Func<TResult> onW8Bene,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == W9 => onW9(),
            _ when this == W8Ben => onW8Ben(),
            _ when this == W8Bene => onW8Bene(),
            _ => otherwise(Value)
        };

    public void Match(Action onW9, Action onW8Ben, Action onW8Bene, Action<string> otherwise)
    {
        if (this == W9) onW9();
        else if (this == W8Ben) onW8Ben();
        else if (this == W8Bene) onW8Bene();
        else otherwise(Value);
    }
}
