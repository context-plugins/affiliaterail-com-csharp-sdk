using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum GenerateCommission = new("generate_commission");

    public static readonly ActionEnum SwitchGroup = new("switch_group");

    public TResult Match<TResult>(Func<TResult> onGenerateCommission,
        Func<TResult> onSwitchGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GenerateCommission => onGenerateCommission(),
            _ when this == SwitchGroup => onSwitchGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGenerateCommission, Action onSwitchGroup, Action<string> otherwise)
    {
        if (this == GenerateCommission) onGenerateCommission();
        else if (this == SwitchGroup) onSwitchGroup();
        else otherwise(Value);
    }
}
