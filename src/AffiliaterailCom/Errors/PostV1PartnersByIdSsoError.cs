using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class PostV1PartnersByIdSsoError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private PostV1PartnersByIdSsoError(Optional<Error> errorValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
        _jsonElementValue = jsonElementValue;
    }

    private static PostV1PartnersByIdSsoError AsError(Error value) =>
        new(Optional<Error>.Some(value), default, default);

    private static PostV1PartnersByIdSsoError AsJsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    private static PostV1PartnersByIdSsoError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<JsonElement, TResult> onJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PostV1PartnersByIdSsoError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostV1PartnersByIdSsoError)} holds no value.");
    }

    private static Task<PostV1PartnersByIdSsoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 422 or 429 => response.Json<Error>().As(AsError),
            501 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostV1PartnersByIdSsoError> Response { get; } = new(Create);
}
