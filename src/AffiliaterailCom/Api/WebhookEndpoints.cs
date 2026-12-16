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
using AffiliaterailCom.Requests.WebhookEndpoints;

namespace AffiliaterailCom.Api;

public sealed class WebhookEndpoints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhookEndpoints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Deleted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteV1WebhookEndpointsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </remarks>
    public Task<Deleted> DeleteV1WebhookEndpointsById(DeleteV1WebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Deleted>(),
            DeleteV1WebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Deleted"/> of <see cref="DeleteV1WebhookEndpointsByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </remarks>
    public Task<ApiResult<Deleted, DeleteV1WebhookEndpointsByIdError>> DeleteV1WebhookEndpointsByIdAsResult(DeleteV1WebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Deleted>(),
            DeleteV1WebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhookEndpointList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1WebhookEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The event catalogue, payload examples and signature verification are published at https://app.affiliaterail.com/webhooks/llms.txt.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<WebhookEndpointList> GetV1WebhookEndpoints(GetV1WebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookEndpointList>(),
            GetV1WebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhookEndpointList"/> of <see cref="GetV1WebhookEndpointsError"/> instance.</returns>
    /// <remarks>
    /// The event catalogue, payload examples and signature verification are published at https://app.affiliaterail.com/webhooks/llms.txt.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<WebhookEndpointList, GetV1WebhookEndpointsError>> GetV1WebhookEndpointsAsResult(GetV1WebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookEndpointList>(),
            GetV1WebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhookEndpoint"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1WebhookEndpointsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<WebhookEndpoint> GetV1WebhookEndpointsById(GetV1WebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookEndpoint>(),
            GetV1WebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhookEndpoint"/> of <see cref="GetV1WebhookEndpointsByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<WebhookEndpoint, GetV1WebhookEndpointsByIdError>> GetV1WebhookEndpointsByIdAsResult(GetV1WebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookEndpoint>(),
            GetV1WebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Recent deliveries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1WebhookEndpointsDeliveriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1WebhookEndpointsByIdDeliveriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The last 50 attempts: status, attempt count, response code, and the exact body we sent.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<V1WebhookEndpointsDeliveriesResponse> GetV1WebhookEndpointsByIdDeliveries(GetV1WebhookEndpointsByIdDeliveriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints/{id}/deliveries"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1WebhookEndpointsDeliveriesResponse>(),
            GetV1WebhookEndpointsByIdDeliveriesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Recent deliveries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="V1WebhookEndpointsDeliveriesResponse"/> of <see cref="GetV1WebhookEndpointsByIdDeliveriesError"/> instance.</returns>
    /// <remarks>
    /// The last 50 attempts: status, attempt count, response code, and the exact body we sent.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<V1WebhookEndpointsDeliveriesResponse, GetV1WebhookEndpointsByIdDeliveriesError>> GetV1WebhookEndpointsByIdDeliveriesAsResult(GetV1WebhookEndpointsByIdDeliveriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints/{id}/deliveries"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1WebhookEndpointsDeliveriesResponse>(),
            GetV1WebhookEndpointsByIdDeliveriesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// The event catalogue
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1WebhookEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1WebhookEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every event type an endpoint can subscribe to, with a description and an example payload.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<V1WebhookEventsResponse> GetV1WebhookEvents(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_events"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1WebhookEventsResponse>(),
            GetV1WebhookEventsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// The event catalogue
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="V1WebhookEventsResponse"/> of <see cref="GetV1WebhookEventsError"/> instance.</returns>
    /// <remarks>
    /// Every event type an endpoint can subscribe to, with a description and an example payload.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<V1WebhookEventsResponse, GetV1WebhookEventsError>> GetV1WebhookEventsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_events"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1WebhookEventsResponse>(),
            GetV1WebhookEventsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replay a delivery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1WebhookDeliveriesReplayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1WebhookDeliveriesByIdReplayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Queues a fresh delivery carrying the original payload and the original <c>webhook-id</c>, so a consumer that de-duplicates is unaffected. The original log row stays exactly as it was.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<V1WebhookDeliveriesReplayResponse> PostV1WebhookDeliveriesByIdReplay(PostV1WebhookDeliveriesByIdReplayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_deliveries/{id}/replay"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<V1WebhookDeliveriesReplayResponse>(),
            PostV1WebhookDeliveriesByIdReplayError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replay a delivery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="V1WebhookDeliveriesReplayResponse"/> of <see cref="PostV1WebhookDeliveriesByIdReplayError"/> instance.</returns>
    /// <remarks>
    /// Queues a fresh delivery carrying the original payload and the original <c>webhook-id</c>, so a consumer that de-duplicates is unaffected. The original log row stays exactly as it was.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<V1WebhookDeliveriesReplayResponse, PostV1WebhookDeliveriesByIdReplayError>> PostV1WebhookDeliveriesByIdReplayAsResult(PostV1WebhookDeliveriesByIdReplayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_deliveries/{id}/replay"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<V1WebhookDeliveriesReplayResponse>(),
            PostV1WebhookDeliveriesByIdReplayError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhookEndpoint"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1WebhookEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// HTTPS, public address only. The response carries <c>secret</c> exactly once.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<WebhookEndpoint> PostV1WebhookEndpoints(PostV1WebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WebhookEndpoint>(),
            PostV1WebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhookEndpoint"/> of <see cref="PostV1WebhookEndpointsError"/> instance.</returns>
    /// <remarks>
    /// HTTPS, public address only. The response carries <c>secret</c> exactly once.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<WebhookEndpoint, PostV1WebhookEndpointsError>> PostV1WebhookEndpointsAsResult(PostV1WebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WebhookEndpoint>(),
            PostV1WebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhookEndpoint"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1WebhookEndpointsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </remarks>
    public Task<WebhookEndpoint> PostV1WebhookEndpointsById(PostV1WebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WebhookEndpoint>(),
            PostV1WebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhookEndpoint"/> of <see cref="PostV1WebhookEndpointsByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </remarks>
    public Task<ApiResult<WebhookEndpoint, PostV1WebhookEndpointsByIdError>> PostV1WebhookEndpointsByIdAsResult(PostV1WebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WebhookEndpoint>(),
            PostV1WebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a test event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1WebhookEndpointsPingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1WebhookEndpointsByIdPingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivers a sample event to the endpoint right now, once, and reports what came back. If it can't be sent from here straight away, <c>outcome</c> is <c>pending</c> and <c>response_status</c> is null: the delivery is queued and goes out within five minutes, and its result appears in the delivery log. The delivery lands in the log like any other, so you can see exactly what was sent, and it carries both signature schemes.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<V1WebhookEndpointsPingResponse> PostV1WebhookEndpointsByIdPing(PostV1WebhookEndpointsByIdPingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints/{id}/ping"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V1WebhookEndpointsPingResponse>(),
            PostV1WebhookEndpointsByIdPingError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a test event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="V1WebhookEndpointsPingResponse"/> of <see cref="PostV1WebhookEndpointsByIdPingError"/> instance.</returns>
    /// <remarks>
    /// Delivers a sample event to the endpoint right now, once, and reports what came back. If it can't be sent from here straight away, <c>outcome</c> is <c>pending</c> and <c>response_status</c> is null: the delivery is queued and goes out within five minutes, and its result appears in the delivery log. The delivery lands in the log like any other, so you can see exactly what was sent, and it carries both signature schemes.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<V1WebhookEndpointsPingResponse, PostV1WebhookEndpointsByIdPingError>> PostV1WebhookEndpointsByIdPingAsResult(PostV1WebhookEndpointsByIdPingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints/{id}/ping"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V1WebhookEndpointsPingResponse>(),
            PostV1WebhookEndpointsByIdPingError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate the signing secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhookEndpoint"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1WebhookEndpointsByIdRotateSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deliveries after this call are signed with the new secret, and with the old one as well for 24 hours (two <c>v1=</c> entries in <c>Rail-Signature</c>), so you can swap at your own pace.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<WebhookEndpoint> PostV1WebhookEndpointsByIdRotateSecret(PostV1WebhookEndpointsByIdRotateSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/webhook_endpoints/{id}/rotate_secret"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookEndpoint>(),
            PostV1WebhookEndpointsByIdRotateSecretError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate the signing secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhookEndpoint"/> of <see cref="PostV1WebhookEndpointsByIdRotateSecretError"/> instance.</returns>
    /// <remarks>
    /// Deliveries after this call are signed with the new secret, and with the old one as well for 24 hours (two <c>v1=</c> entries in <c>Rail-Signature</c>), so you can swap at your own pace.
    /// <para>
    /// <b>Scope:</b> <c>webhooks:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<WebhookEndpoint, PostV1WebhookEndpointsByIdRotateSecretError>> PostV1WebhookEndpointsByIdRotateSecretAsResult(PostV1WebhookEndpointsByIdRotateSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/webhook_endpoints/{id}/rotate_secret"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookEndpoint>(),
            PostV1WebhookEndpointsByIdRotateSecretError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
