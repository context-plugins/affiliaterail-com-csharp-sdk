using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AffiliaterailCom.Core;
using AffiliaterailCom.Core.Exceptions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Request;
using AffiliaterailCom.Core.Response;
using AffiliaterailCom.Errors;
using AffiliaterailCom.Models;
using AffiliaterailCom.Requests.ApiKeys;

namespace AffiliaterailCom.Api;

public sealed class ApiKeys
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ApiKeys(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Require signed requests for this key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InboundSigning"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1InboundSigningError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Applies to the key making the call. With <c>required: true</c>, every later request with this key must carry a valid <c>Rail-Signature</c> header: <c>t=,v1=</c> where the secret is the full API key string. Five-minute tolerance. <c>required: false</c> turns the requirement off; a signature sent voluntarily is always verified either way.
    /// <para>
    /// <b>Scope:</b> <c>write</c>
    /// </para>
    /// </remarks>
    public Task<InboundSigning> PostV1InboundSigning(PostV1InboundSigningRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/inbound_signing"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InboundSigning>(),
            PostV1InboundSigningError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Require signed requests for this key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="InboundSigning"/> of <see cref="PostV1InboundSigningError"/> instance.</returns>
    /// <remarks>
    /// Applies to the key making the call. With <c>required: true</c>, every later request with this key must carry a valid <c>Rail-Signature</c> header: <c>t=,v1=</c> where the secret is the full API key string. Five-minute tolerance. <c>required: false</c> turns the requirement off; a signature sent voluntarily is always verified either way.
    /// <para>
    /// <b>Scope:</b> <c>write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<InboundSigning, PostV1InboundSigningError>> PostV1InboundSigningAsResult(PostV1InboundSigningRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/inbound_signing"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InboundSigning>(),
            PostV1InboundSigningError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
