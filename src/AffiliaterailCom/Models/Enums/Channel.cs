using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Channel>))]
public sealed class Channel : OpenStringEnum<Channel>
{
    private Channel(string value) : base(value)
    {
    }

    public static readonly Channel Website = new("website");

    public static readonly Channel Youtube = new("youtube");

    public static readonly Channel Podcast = new("podcast");

    public static readonly Channel Instagram = new("instagram");

    public static readonly Channel Tiktok = new("tiktok");

    public TResult Match<TResult>(Func<TResult> onWebsite,
        Func<TResult> onYoutube,
        Func<TResult> onPodcast,
        Func<TResult> onInstagram,
        Func<TResult> onTiktok,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Website => onWebsite(),
            _ when this == Youtube => onYoutube(),
            _ when this == Podcast => onPodcast(),
            _ when this == Instagram => onInstagram(),
            _ when this == Tiktok => onTiktok(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebsite,
        Action onYoutube,
        Action onPodcast,
        Action onInstagram,
        Action onTiktok,
        Action<string> otherwise)
    {
        if (this == Website) onWebsite();
        else if (this == Youtube) onYoutube();
        else if (this == Podcast) onPodcast();
        else if (this == Instagram) onInstagram();
        else if (this == Tiktok) onTiktok();
        else otherwise(Value);
    }
}
