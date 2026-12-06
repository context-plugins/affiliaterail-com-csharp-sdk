using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindAffiliaterailComResourcesApi>))]
public sealed class KindAffiliaterailComResourcesApi : OpenStringEnum<KindAffiliaterailComResourcesApi>
{
    private KindAffiliaterailComResourcesApi(string value) : base(value)
    {
    }

    public static readonly KindAffiliaterailComResourcesApi File = new("file");

    public static readonly KindAffiliaterailComResourcesApi Link = new("link");

    public TResult Match<TResult>(Func<TResult> onFile, Func<TResult> onLink, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == File => onFile(),
            _ when this == Link => onLink(),
            _ => otherwise(Value)
        };

    public void Match(Action onFile, Action onLink, Action<string> otherwise)
    {
        if (this == File) onFile();
        else if (this == Link) onLink();
        else otherwise(Value);
    }
}
