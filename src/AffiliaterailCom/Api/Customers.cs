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
using AffiliaterailCom.Requests.Customers;

namespace AffiliaterailCom.Api;

public sealed class Customers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Customers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Deleted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteV1CustomersByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Refused once the customer has sales: money that moved stays on the ledger.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Deleted> DeleteV1CustomersById(DeleteV1CustomersByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/customers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Deleted>(),
            DeleteV1CustomersByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Deleted"/> of <see cref="DeleteV1CustomersByIdError"/> instance.</returns>
    /// <remarks>
    /// Refused once the customer has sales: money that moved stays on the ledger.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Deleted, DeleteV1CustomersByIdError>> DeleteV1CustomersByIdAsResult(DeleteV1CustomersByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/customers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Deleted>(),
            DeleteV1CustomersByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List customers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomerList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1CustomersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Six explicit statuses, <c>refunded</c> included. The envelope is the same flat <c>{ data, has_more, total_count }</c> as every other list.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<CustomerList> GetV1Customers(GetV1CustomersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/customers"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("status", request.Status),
                new Param("email", request.Email),
                new Param("external_customer_id", request.ExternalCustomerId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomerList>(),
            GetV1CustomersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List customers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CustomerList"/> of <see cref="GetV1CustomersError"/> instance.</returns>
    /// <remarks>
    /// Six explicit statuses, <c>refunded</c> included. The envelope is the same flat <c>{ data, has_more, total_count }</c> as every other list.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<CustomerList, GetV1CustomersError>> GetV1CustomersAsResult(GetV1CustomersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/customers"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("status", request.Status),
                new Param("email", request.Email),
                new Param("external_customer_id", request.ExternalCustomerId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomerList>(),
            GetV1CustomersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Customer"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1CustomersByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<Customer> GetV1CustomersById(GetV1CustomersByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/customers/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Customer>(),
            GetV1CustomersByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Customer"/> of <see cref="GetV1CustomersByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<Customer, GetV1CustomersByIdError>> GetV1CustomersByIdAsResult(GetV1CustomersByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/customers/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Customer>(),
            GetV1CustomersByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Customer"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1CustomersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Through a click (<c>click_id</c>, the referral's identity carries over and the partner is whoever owns it) or directly to a partner (<c>partner_id</c>, recorded as <c>tracked_by: api</c>). Set <c>external_customer_id</c> so charges you send later match.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Customer> PostV1Customers(PostV1CustomersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/customers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Customer>(),
            PostV1CustomersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Customer"/> of <see cref="PostV1CustomersError"/> instance.</returns>
    /// <remarks>
    /// Through a click (<c>click_id</c>, the referral's identity carries over and the partner is whoever owns it) or directly to a partner (<c>partner_id</c>, recorded as <c>tracked_by: api</c>). Set <c>external_customer_id</c> so charges you send later match.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Customer, PostV1CustomersError>> PostV1CustomersAsResult(PostV1CustomersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/customers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Customer>(),
            PostV1CustomersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Customer"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1CustomersByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <c>partner_id</c> reassigns the customer; the change is recorded as manual attribution and shown to both partners.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Customer> PostV1CustomersById(PostV1CustomersByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/customers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Customer>(),
            PostV1CustomersByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a customer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Customer"/> of <see cref="PostV1CustomersByIdError"/> instance.</returns>
    /// <remarks>
    /// <c>partner_id</c> reassigns the customer; the change is recorded as manual attribution and shown to both partners.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Customer, PostV1CustomersByIdError>> PostV1CustomersByIdAsResult(PostV1CustomersByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/customers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Customer>(),
            PostV1CustomersByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
