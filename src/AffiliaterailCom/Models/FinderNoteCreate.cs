using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderNoteCreate
{
    /// <summary>
    /// Plain text, up to 5,000 characters.
    /// </summary>
    [JsonPropertyName("body")]
    [StringLength(5000, MinimumLength = 1)]
    public required string Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A teammate's <c>user_id</c> from <c>GET /team</c>. Leave it out and the note is from whoever made the key, or the account owner if they've left.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author_user_id")]
    public string? AuthorUserId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
