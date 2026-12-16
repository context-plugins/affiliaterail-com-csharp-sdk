using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AffiliaterailCom.Core;
using AffiliaterailCom.Core.Exceptions;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Request;
using AffiliaterailCom.Core.Response;
using AffiliaterailCom.Errors;
using AffiliaterailCom.Models;
using AffiliaterailCom.Requests.RecruitAffiliatesAi;

namespace AffiliaterailCom.Api;

public sealed class RecruitAffiliatesAi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RecruitAffiliatesAi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderActivityPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderActivityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// What your team and the product did on a brand, newest first: stage moves, notes, owners, replies, invites and more. Filter by <c>verb</c>, <c>actor</c>, <c>prospect_id</c> and <c>since</c>. A test key sees only lines about sample prospects.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderActivityPage> GetV1FinderActivity(GetV1FinderActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/activity"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("verb", request.Verb),
                new Param("actor", request.Actor),
                new Param("prospect_id", request.ProspectId),
                new Param("since", request.Since?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderActivityPage>(),
            GetV1FinderActivityError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderActivityPage"/> of <see cref="GetV1FinderActivityError"/> instance.</returns>
    /// <remarks>
    /// What your team and the product did on a brand, newest first: stage moves, notes, owners, replies, invites and more. Filter by <c>verb</c>, <c>actor</c>, <c>prospect_id</c> and <c>since</c>. A test key sees only lines about sample prospects.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderActivityPage, GetV1FinderActivityError>> GetV1FinderActivityAsResult(GetV1FinderActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/activity"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("verb", request.Verb),
                new Param("actor", request.Actor),
                new Param("prospect_id", request.ProspectId),
                new Param("since", request.Since?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderActivityPage>(),
            GetV1FinderActivityError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List brands
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderBrandPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderBrandsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every brand of the organization, oldest first. The oldest is the default wherever a <c>brand_id</c> is left out.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderBrandPage> GetV1FinderBrands(GetV1FinderBrandsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/brands"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderBrandPage>(),
            GetV1FinderBrandsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List brands
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderBrandPage"/> of <see cref="GetV1FinderBrandsError"/> instance.</returns>
    /// <remarks>
    /// Every brand of the organization, oldest first. The oldest is the default wherever a <c>brand_id</c> is left out.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderBrandPage, GetV1FinderBrandsError>> GetV1FinderBrandsAsResult(GetV1FinderBrandsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/brands"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderBrandPage>(),
            GetV1FinderBrandsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderBrandDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderBrandsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's profile and its scans: the latest, the one running now if any, and when the next weekly scan is due.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderBrandDetail> GetV1FinderBrandsById(GetV1FinderBrandsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/brands/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderBrandDetail>(),
            GetV1FinderBrandsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderBrandDetail"/> of <see cref="GetV1FinderBrandsByIdError"/> instance.</returns>
    /// <remarks>
    /// The brand's profile and its scans: the latest, the one running now if any, and when the next weekly scan is due.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderBrandDetail, GetV1FinderBrandsByIdError>> GetV1FinderBrandsByIdAsResult(GetV1FinderBrandsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/brands/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderBrandDetail>(),
            GetV1FinderBrandsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List campaigns
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCampaignPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderCampaignsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's campaigns, newest first.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderCampaignPage> GetV1FinderCampaigns(GetV1FinderCampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/campaigns"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignPage>(),
            GetV1FinderCampaignsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List campaigns
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCampaignPage"/> of <see cref="GetV1FinderCampaignsError"/> instance.</returns>
    /// <remarks>
    /// The brand's campaigns, newest first.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCampaignPage, GetV1FinderCampaignsError>> GetV1FinderCampaignsAsResult(GetV1FinderCampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/campaigns"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignPage>(),
            GetV1FinderCampaignsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCampaignDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderCampaignsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One campaign with its numbers: members, enrolled, sent, replied, bounced and unsubscribed.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderCampaignDetail> GetV1FinderCampaignsById(GetV1FinderCampaignsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/campaigns/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            GetV1FinderCampaignsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCampaignDetail"/> of <see cref="GetV1FinderCampaignsByIdError"/> instance.</returns>
    /// <remarks>
    /// One campaign with its numbers: members, enrolled, sent, replied, bounced and unsubscribed.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCampaignDetail, GetV1FinderCampaignsByIdError>> GetV1FinderCampaignsByIdAsResult(GetV1FinderCampaignsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/campaigns/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            GetV1FinderCampaignsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve credit balances
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCredits"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderCreditsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Email and search credits: this period's allowance, what's spent (net of refunds), what's left and when it resets.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderCredits> GetV1FinderCredits(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/credits"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCredits>(),
            GetV1FinderCreditsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve credit balances
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCredits"/> of <see cref="GetV1FinderCreditsError"/> instance.</returns>
    /// <remarks>
    /// Email and search credits: this period's allowance, what's spent (net of refunds), what's left and when it resets.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCredits, GetV1FinderCreditsError>> GetV1FinderCreditsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/credits"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCredits>(),
            GetV1FinderCreditsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List credit ledger entries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCreditEntryPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderCreditsLedgerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every credit spent, refunded or granted, newest first. A refund names the spend it gives back in <c>refund_of</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderCreditEntryPage> GetV1FinderCreditsLedger(GetV1FinderCreditsLedgerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/credits/ledger"),
            [],
            [new Param("kind", request.Kind), new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCreditEntryPage>(),
            GetV1FinderCreditsLedgerError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List credit ledger entries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCreditEntryPage"/> of <see cref="GetV1FinderCreditsLedgerError"/> instance.</returns>
    /// <remarks>
    /// Every credit spent, refunded or granted, newest first. A refund names the spend it gives back in <c>refund_of</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCreditEntryPage, GetV1FinderCreditsLedgerError>> GetV1FinderCreditsLedgerAsResult(GetV1FinderCreditsLedgerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/credits/ledger"),
            [],
            [new Param("kind", request.Kind), new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCreditEntryPage>(),
            GetV1FinderCreditsLedgerError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List deals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderDealPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderDealsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Saved prospects with a deal, best fit first: the Deals view.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderDealPage> GetV1FinderDeals(GetV1FinderDealsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/deals"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderDealPage>(),
            GetV1FinderDealsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List deals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderDealPage"/> of <see cref="GetV1FinderDealsError"/> instance.</returns>
    /// <remarks>
    /// Saved prospects with a deal, best fit first: the Deals view.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderDealPage, GetV1FinderDealsError>> GetV1FinderDealsAsResult(GetV1FinderDealsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/deals"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderDealPage>(),
            GetV1FinderDealsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderDealDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderDealsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One deal with every version of its terms, oldest first.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderDealDetail> GetV1FinderDealsById(GetV1FinderDealsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/deals/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderDealDetail>(),
            GetV1FinderDealsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderDealDetail"/> of <see cref="GetV1FinderDealsByIdError"/> instance.</returns>
    /// <remarks>
    /// One deal with every version of its terms, oldest first.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderDealDetail, GetV1FinderDealsByIdError>> GetV1FinderDealsByIdAsResult(GetV1FinderDealsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/deals/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderDealDetail>(),
            GetV1FinderDealsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List exclusions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderExclusionPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderExclusionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Affiliates the brand already works with, so Discover never offers them. Email addresses marked do not contact are left out of this list.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderExclusionPage> GetV1FinderExclusions(GetV1FinderExclusionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/exclusions"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderExclusionPage>(),
            GetV1FinderExclusionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List exclusions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderExclusionPage"/> of <see cref="GetV1FinderExclusionsError"/> instance.</returns>
    /// <remarks>
    /// Affiliates the brand already works with, so Discover never offers them. Email addresses marked do not contact are left out of this list.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderExclusionPage, GetV1FinderExclusionsError>> GetV1FinderExclusionsAsResult(GetV1FinderExclusionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/exclusions"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderExclusionPage>(),
            GetV1FinderExclusionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List lanes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderLanePage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderLanesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's lanes, by stage and then position. A <b>lane</b> is a column your team adds inside a stage, like "Sent the sample" inside Interested. A card's <c>stage</c> is always one of the nine stages, and <c>lane_id</c> says where it sits inside it.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderLanePage> GetV1FinderLanes(GetV1FinderLanesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/lanes"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("stage", request.Stage),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderLanePage>(),
            GetV1FinderLanesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List lanes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderLanePage"/> of <see cref="GetV1FinderLanesError"/> instance.</returns>
    /// <remarks>
    /// The brand's lanes, by stage and then position. A <b>lane</b> is a column your team adds inside a stage, like "Sent the sample" inside Interested. A card's <c>stage</c> is always one of the nine stages, and <c>lane_id</c> says where it sits inside it.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderLanePage, GetV1FinderLanesError>> GetV1FinderLanesAsResult(GetV1FinderLanesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/lanes"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("stage", request.Stage),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderLanePage>(),
            GetV1FinderLanesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List lists
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderListPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderListsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's lists, oldest first, each with how many saved prospects are on it.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderListPage> GetV1FinderLists(GetV1FinderListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/lists"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderListPage>(),
            GetV1FinderListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List lists
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderListPage"/> of <see cref="GetV1FinderListsError"/> instance.</returns>
    /// <remarks>
    /// The brand's lists, oldest first, each with how many saved prospects are on it.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderListPage, GetV1FinderListsError>> GetV1FinderListsAsResult(GetV1FinderListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/lists"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderListPage>(),
            GetV1FinderListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderNotificationPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderNotificationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A teammate's notification timeline, newest first, up to 100. A key belongs to the organization, not a person, so this reads the account owner's unless <c>user_id</c> names another teammate.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderNotificationPage> GetV1FinderNotifications(GetV1FinderNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/notifications"),
            [],
            [
                new Param("user_id", request.UserId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderNotificationPage>(),
            GetV1FinderNotificationsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderNotificationPage"/> of <see cref="GetV1FinderNotificationsError"/> instance.</returns>
    /// <remarks>
    /// A teammate's notification timeline, newest first, up to 100. A key belongs to the organization, not a person, so this reads the account owner's unless <c>user_id</c> names another teammate.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderNotificationPage, GetV1FinderNotificationsError>> GetV1FinderNotificationsAsResult(GetV1FinderNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/notifications"),
            [],
            [
                new Param("user_id", request.UserId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderNotificationPage>(),
            GetV1FinderNotificationsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve the pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderPipeline"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderPipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's saved prospects by stage, up to 100 cards a stage, with the board's five numbers.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderPipeline> GetV1FinderPipeline(GetV1FinderPipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/pipeline"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("channel", request.Channel),
                new Param("country", request.Country),
                new Param("assignee", request.Assignee),
                new Param("list_id", request.ListId),
                new Param("tag", request.Tag),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderPipeline>(),
            GetV1FinderPipelineError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve the pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderPipeline"/> of <see cref="GetV1FinderPipelineError"/> instance.</returns>
    /// <remarks>
    /// The brand's saved prospects by stage, up to 100 cards a stage, with the board's five numbers.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderPipeline, GetV1FinderPipelineError>> GetV1FinderPipelineAsResult(GetV1FinderPipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/pipeline"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("channel", request.Channel),
                new Param("country", request.Country),
                new Param("assignee", request.Assignee),
                new Param("list_id", request.ListId),
                new Param("tag", request.Tag),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderPipeline>(),
            GetV1FinderPipelineError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderProspectPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderProspectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's prospects in one view (<c>discover</c> by default), with the app's filters and sorts. <c>total_count</c> counts the rows matching the filters. With the one list on, <c>discover</c> holds every row the scans kept, best fit first, and <c>possible</c> is always empty.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderProspectPage> GetV1FinderProspects(GetV1FinderProspectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("view", request.View),
                new Param("channel", request.Channel),
                new Param("fit", request.Fit),
                new Param("search", request.Search),
                new Param("country", request.Country),
                new Param("language", request.Language),
                new Param("competitor", request.Competitor),
                new Param("stage", request.Stage),
                new Param("has_email", request.HasEmail),
                new Param("assignee", request.Assignee),
                new Param("list_id", request.ListId),
                new Param("sort", request.Sort),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderProspectPage>(),
            GetV1FinderProspectsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderProspectPage"/> of <see cref="GetV1FinderProspectsError"/> instance.</returns>
    /// <remarks>
    /// The brand's prospects in one view (<c>discover</c> by default), with the app's filters and sorts. <c>total_count</c> counts the rows matching the filters. With the one list on, <c>discover</c> holds every row the scans kept, best fit first, and <c>possible</c> is always empty.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderProspectPage, GetV1FinderProspectsError>> GetV1FinderProspectsAsResult(GetV1FinderProspectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("view", request.View),
                new Param("channel", request.Channel),
                new Param("fit", request.Fit),
                new Param("search", request.Search),
                new Param("country", request.Country),
                new Param("language", request.Language),
                new Param("competitor", request.Competitor),
                new Param("stage", request.Stage),
                new Param("has_email", request.HasEmail),
                new Param("assignee", request.Assignee),
                new Param("list_id", request.ListId),
                new Param("sort", request.Sort),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderProspectPage>(),
            GetV1FinderProspectsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a prospect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderProspectDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderProspectsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One prospect with the lists it is on.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderProspectDetail> GetV1FinderProspectsById(GetV1FinderProspectsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderProspectDetail>(),
            GetV1FinderProspectsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a prospect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderProspectDetail"/> of <see cref="GetV1FinderProspectsByIdError"/> instance.</returns>
    /// <remarks>
    /// One prospect with the lists it is on.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderProspectDetail, GetV1FinderProspectsByIdError>> GetV1FinderProspectsByIdAsResult(GetV1FinderProspectsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderProspectDetail>(),
            GetV1FinderProspectsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a prospect's activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderActivityPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderProspectsByIdActivityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One prospect's timeline, newest first. Filter by <c>verb</c> and <c>since</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderActivityPage> GetV1FinderProspectsByIdActivity(GetV1FinderProspectsByIdActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/{id}/activity"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("verb", request.Verb),
                new Param("since", request.Since?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderActivityPage>(),
            GetV1FinderProspectsByIdActivityError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a prospect's activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderActivityPage"/> of <see cref="GetV1FinderProspectsByIdActivityError"/> instance.</returns>
    /// <remarks>
    /// One prospect's timeline, newest first. Filter by <c>verb</c> and <c>since</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderActivityPage, GetV1FinderProspectsByIdActivityError>> GetV1FinderProspectsByIdActivityAsResult(GetV1FinderProspectsByIdActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/{id}/activity"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("verb", request.Verb),
                new Param("since", request.Since?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderActivityPage>(),
            GetV1FinderProspectsByIdActivityError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a prospect's notes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderNotePage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderProspectsByIdNotesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The team's notes on one prospect, newest first. A mention of a teammate reads as @Name.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderNotePage> GetV1FinderProspectsByIdNotes(GetV1FinderProspectsByIdNotesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderNotePage>(),
            GetV1FinderProspectsByIdNotesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a prospect's notes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderNotePage"/> of <see cref="GetV1FinderProspectsByIdNotesError"/> instance.</returns>
    /// <remarks>
    /// The team's notes on one prospect, newest first. A mention of a teammate reads as @Name.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderNotePage, GetV1FinderProspectsByIdNotesError>> GetV1FinderProspectsByIdNotesAsResult(GetV1FinderProspectsByIdNotesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderNotePage>(),
            GetV1FinderProspectsByIdNotesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List this key's requests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderRequestPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderRequestsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The last 100 requests this key made to the Recruit Affiliates API, newest first: request id, method, path, status, error code, duration and time. No bodies or query strings are kept.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderRequestPage> GetV1FinderRequests(GetV1FinderRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/requests"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderRequestPage>(),
            GetV1FinderRequestsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List this key's requests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderRequestPage"/> of <see cref="GetV1FinderRequestsError"/> instance.</returns>
    /// <remarks>
    /// The last 100 requests this key made to the Recruit Affiliates API, newest first: request id, method, path, status, error code, duration and time. No bodies or query strings are kept.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderRequestPage, GetV1FinderRequestsError>> GetV1FinderRequestsAsResult(GetV1FinderRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/requests"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderRequestPage>(),
            GetV1FinderRequestsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List saved prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSavedProspectPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderSavedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Saved's three views: <c>saved</c> (default), <c>deals</c> (saved with a deal) and <c>hidden</c> (ruled out, restorable).
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderSavedProspectPage> GetV1FinderSaved(GetV1FinderSavedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/saved"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("view", request.View),
                new Param("channel", request.Channel),
                new Param("fit", request.Fit),
                new Param("search", request.Search),
                new Param("country", request.Country),
                new Param("language", request.Language),
                new Param("competitor", request.Competitor),
                new Param("stage", request.Stage),
                new Param("has_email", request.HasEmail),
                new Param("assignee", request.Assignee),
                new Param("list_id", request.ListId),
                new Param("sort", request.Sort),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSavedProspectPage>(),
            GetV1FinderSavedError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List saved prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSavedProspectPage"/> of <see cref="GetV1FinderSavedError"/> instance.</returns>
    /// <remarks>
    /// Saved's three views: <c>saved</c> (default), <c>deals</c> (saved with a deal) and <c>hidden</c> (ruled out, restorable).
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSavedProspectPage, GetV1FinderSavedError>> GetV1FinderSavedAsResult(GetV1FinderSavedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/saved"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("view", request.View),
                new Param("channel", request.Channel),
                new Param("fit", request.Fit),
                new Param("search", request.Search),
                new Param("country", request.Country),
                new Param("language", request.Language),
                new Param("competitor", request.Competitor),
                new Param("stage", request.Stage),
                new Param("has_email", request.HasEmail),
                new Param("assignee", request.Assignee),
                new Param("list_id", request.ListId),
                new Param("sort", request.Sort),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSavedProspectPage>(),
            GetV1FinderSavedError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List searches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSearchPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderSearchesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's searches, newest first, up to 100, with how far each has got.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderSearchPage> GetV1FinderSearches(GetV1FinderSearchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/searches"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSearchPage>(),
            GetV1FinderSearchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List searches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSearchPage"/> of <see cref="GetV1FinderSearchesError"/> instance.</returns>
    /// <remarks>
    /// The brand's searches, newest first, up to 100, with how far each has got.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSearchPage, GetV1FinderSearchesError>> GetV1FinderSearchesAsResult(GetV1FinderSearchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/searches"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSearchPage>(),
            GetV1FinderSearchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSearch"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderSearchesByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One search and its state: <c>queued</c>, <c>running</c>, <c>done</c>, <c>failed</c> (credit refunded) or <c>stopped_at_ceiling</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderSearch> GetV1FinderSearchesById(GetV1FinderSearchesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/searches/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSearch>(),
            GetV1FinderSearchesByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSearch"/> of <see cref="GetV1FinderSearchesByIdError"/> instance.</returns>
    /// <remarks>
    /// One search and its state: <c>queued</c>, <c>running</c>, <c>done</c>, <c>failed</c> (credit refunded) or <c>stopped_at_ceiling</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSearch, GetV1FinderSearchesByIdError>> GetV1FinderSearchesByIdAsResult(GetV1FinderSearchesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/searches/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSearch>(),
            GetV1FinderSearchesByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSegmentPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The brand's smart segments. A <b>segment</b> is a saved filter over your saved prospects, so who is in it changes as they do. <c>count</c> and <c>with_email</c> are worked out when you ask.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderSegmentPage> GetV1FinderSegments(GetV1FinderSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/segments"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSegmentPage>(),
            GetV1FinderSegmentsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSegmentPage"/> of <see cref="GetV1FinderSegmentsError"/> instance.</returns>
    /// <remarks>
    /// The brand's smart segments. A <b>segment</b> is a saved filter over your saved prospects, so who is in it changes as they do. <c>count</c> and <c>with_email</c> are worked out when you ask.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSegmentPage, GetV1FinderSegmentsError>> GetV1FinderSegmentsAsResult(GetV1FinderSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/segments"),
            [],
            [
                new Param("brand_id", request.BrandId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSegmentPage>(),
            GetV1FinderSegmentsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a segment's members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderProspectPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderSegmentsByIdMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The saved prospects in a segment right now, in the same shape as <c>GET /prospects</c>. A segment that reads <c>owner: me</c> means whoever made the key.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderProspectPage> GetV1FinderSegmentsByIdMembers(GetV1FinderSegmentsByIdMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/segments/{id}/members"),
            [new TemplateParam("id", request.Id)],
            [new Param("sort", request.Sort), new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderProspectPage>(),
            GetV1FinderSegmentsByIdMembersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a segment's members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderProspectPage"/> of <see cref="GetV1FinderSegmentsByIdMembersError"/> instance.</returns>
    /// <remarks>
    /// The saved prospects in a segment right now, in the same shape as <c>GET /prospects</c>. A segment that reads <c>owner: me</c> means whoever made the key.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderProspectPage, GetV1FinderSegmentsByIdMembersError>> GetV1FinderSegmentsByIdMembersAsResult(GetV1FinderSegmentsByIdMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/segments/{id}/members"),
            [new TemplateParam("id", request.Id)],
            [new Param("sort", request.Sort), new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderProspectPage>(),
            GetV1FinderSegmentsByIdMembersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSettings"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderSettingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The plan, the team's seats and the connected inboxes.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderSettings> GetV1FinderSettings(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/settings"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSettings>(),
            GetV1FinderSettingsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSettings"/> of <see cref="GetV1FinderSettingsError"/> instance.</returns>
    /// <remarks>
    /// The plan, the team's seats and the connected inboxes.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSettings, GetV1FinderSettingsError>> GetV1FinderSettingsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/settings"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderSettings>(),
            GetV1FinderSettingsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List your team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderTeamMemberPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Everyone who has joined your team, owners first. Use <c>user_id</c> for a prospect's owner and a note's author; webhook events name people by <c>id</c>. Email addresses are shown only when an owner or an admin made the key.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderTeamMemberPage> GetV1FinderTeam(GetV1FinderTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/team"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderTeamMemberPage>(),
            GetV1FinderTeamError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List your team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderTeamMemberPage"/> of <see cref="GetV1FinderTeamError"/> instance.</returns>
    /// <remarks>
    /// Everyone who has joined your team, owners first. Use <c>user_id</c> for a prospect's owner and a note's author; webhook events name people by <c>id</c>. Email addresses are shown only when an owner or an admin made the key.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderTeamMemberPage, GetV1FinderTeamError>> GetV1FinderTeamAsResult(GetV1FinderTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/team"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderTeamMemberPage>(),
            GetV1FinderTeamError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List threads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderThreadPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderThreadsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Your Mailroom's threads: the ones that need a reply first, then newest first. A <b>thread</b> is one email conversation with one person. Message bodies never come back over the API. A test key gets an empty list.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderThreadPage> GetV1FinderThreads(GetV1FinderThreadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/threads"),
            [],
            [
                new Param("view", request.View),
                new Param("filter", request.Filter),
                new Param("inbox_id", request.InboxId),
                new Param("owner_user_id", request.OwnerUserId),
                new Param("stage", request.Stage),
                new Param("campaign_id", request.CampaignId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderThreadPage>(),
            GetV1FinderThreadsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List threads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderThreadPage"/> of <see cref="GetV1FinderThreadsError"/> instance.</returns>
    /// <remarks>
    /// Your Mailroom's threads: the ones that need a reply first, then newest first. A <b>thread</b> is one email conversation with one person. Message bodies never come back over the API. A test key gets an empty list.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderThreadPage, GetV1FinderThreadsError>> GetV1FinderThreadsAsResult(GetV1FinderThreadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/threads"),
            [],
            [
                new Param("view", request.View),
                new Param("filter", request.Filter),
                new Param("inbox_id", request.InboxId),
                new Param("owner_user_id", request.OwnerUserId),
                new Param("stage", request.Stage),
                new Param("campaign_id", request.CampaignId),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderThreadPage>(),
            GetV1FinderThreadsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a thread
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderThreadDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderThreadsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One thread and its messages, oldest first: who wrote, what kind of reply it was and when. No message bodies: read those in the Mailroom.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderThreadDetail> GetV1FinderThreadsById(GetV1FinderThreadsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/threads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderThreadDetail>(),
            GetV1FinderThreadsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a thread
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderThreadDetail"/> of <see cref="GetV1FinderThreadsByIdError"/> instance.</returns>
    /// <remarks>
    /// One thread and its messages, oldest first: who wrote, what kind of reply it was and when. No message bodies: read those in the Mailroom.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderThreadDetail, GetV1FinderThreadsByIdError>> GetV1FinderThreadsByIdAsResult(GetV1FinderThreadsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/threads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderThreadDetail>(),
            GetV1FinderThreadsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ask in plain words
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderAsk"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderAskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Turn a sentence such as "UK bloggers who write about baby sleep and already work with my rivals" into the filters Discover has, and read the first matches. One model call on the cheap writer model, then a read. Free: it spends no credit and starts no search. It is a POST because the question is a body, not because it changes anything, so a read key may call it.
    /// <para>
    /// <c>understood</c> is what the question set, and only that. <c>not_understood</c> is any part no filter can hold. <c>matched</c> counts every prospect that fits, <c>prospects</c> is the first <c>limit</c> of them, best fit first.
    /// </para>
    /// <para>
    /// When under 10 match and the question had a topic, <c>search_for_the_gap</c> names it: pass it to <c>POST /searches</c> to look for more, which costs a search credit. Asking never does.
    /// </para>
    /// <para>
    /// Answers 404 <c>feature_off</c> while ask isn't switched on for the deployment, and 501 <c>ask_unavailable</c> when this deployment has no model key. A test key reads the sample prospects only.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderAsk> PostV1FinderAsk(PostV1FinderAskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/ask"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderAsk>(),
            PostV1FinderAskError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ask in plain words
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderAsk"/> of <see cref="PostV1FinderAskError"/> instance.</returns>
    /// <remarks>
    /// Turn a sentence such as "UK bloggers who write about baby sleep and already work with my rivals" into the filters Discover has, and read the first matches. One model call on the cheap writer model, then a read. Free: it spends no credit and starts no search. It is a POST because the question is a body, not because it changes anything, so a read key may call it.
    /// <para>
    /// <c>understood</c> is what the question set, and only that. <c>not_understood</c> is any part no filter can hold. <c>matched</c> counts every prospect that fits, <c>prospects</c> is the first <c>limit</c> of them, best fit first.
    /// </para>
    /// <para>
    /// When under 10 match and the question had a topic, <c>search_for_the_gap</c> names it: pass it to <c>POST /searches</c> to look for more, which costs a search credit. Asking never does.
    /// </para>
    /// <para>
    /// Answers 404 <c>feature_off</c> while ask isn't switched on for the deployment, and 501 <c>ask_unavailable</c> when this deployment has no model key. A test key reads the sample prospects only.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderAsk, PostV1FinderAskError>> PostV1FinderAskAsResult(PostV1FinderAskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/ask"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderAsk>(),
            PostV1FinderAskError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderBrand"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderBrandsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each field sent replaces what is there; fields left out are unchanged. Summary, competitors and keywords reach the next weekly scan. Targeting re-scores the brand's prospects before this answers.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderBrand> PostV1FinderBrandsById(PostV1FinderBrandsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/brands/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderBrand>(),
            PostV1FinderBrandsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderBrand"/> of <see cref="PostV1FinderBrandsByIdError"/> instance.</returns>
    /// <remarks>
    /// Each field sent replaces what is there; fields left out are unchanged. Summary, competitors and keywords reach the next weekly scan. Targeting re-scores the brand's prospects before this answers.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderBrand, PostV1FinderBrandsByIdError>> PostV1FinderBrandsByIdAsResult(PostV1FinderBrandsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/brands/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderBrand>(),
            PostV1FinderBrandsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a draft campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCampaignDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderCampaignsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A draft, with who's in checked straight away. Nothing sends: someone reviews and approves the emails, then starts it, in the app.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderCampaignDetail> PostV1FinderCampaigns(PostV1FinderCampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/campaigns"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a draft campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCampaignDetail"/> of <see cref="PostV1FinderCampaignsError"/> instance.</returns>
    /// <remarks>
    /// A draft, with who's in checked straight away. Nothing sends: someone reviews and approves the emails, then starts it, in the app.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsError>> PostV1FinderCampaignsAsResult(PostV1FinderCampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/campaigns"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCampaignDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderCampaignsByIdPauseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Only a running campaign pauses. Nothing more sends until it resumes; everything sent is kept. Pausing a paused campaign changes nothing.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderCampaignDetail> PostV1FinderCampaignsByIdPause(PostV1FinderCampaignsByIdPauseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/campaigns/{id}/pause"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsByIdPauseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCampaignDetail"/> of <see cref="PostV1FinderCampaignsByIdPauseError"/> instance.</returns>
    /// <remarks>
    /// Only a running campaign pauses. Nothing more sends until it resumes; everything sent is kept. Pausing a paused campaign changes nothing.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsByIdPauseError>> PostV1FinderCampaignsByIdPauseAsResult(PostV1FinderCampaignsByIdPauseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/campaigns/{id}/pause"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsByIdPauseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCampaignDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderCampaignsByIdResumeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Only a paused campaign resumes, and only when every check it passed at launch still passes (a 422 <c>preflight_failed</c> names the first that doesn't). The next emails go in the next sending window. Resuming a running campaign changes nothing.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderCampaignDetail> PostV1FinderCampaignsByIdResume(PostV1FinderCampaignsByIdResumeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/campaigns/{id}/resume"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsByIdResumeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCampaignDetail"/> of <see cref="PostV1FinderCampaignsByIdResumeError"/> instance.</returns>
    /// <remarks>
    /// Only a paused campaign resumes, and only when every check it passed at launch still passes (a 422 <c>preflight_failed</c> names the first that doesn't). The next emails go in the next sending window. Resuming a running campaign changes nothing.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsByIdResumeError>> PostV1FinderCampaignsByIdResumeAsResult(PostV1FinderCampaignsByIdResumeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/campaigns/{id}/resume"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsByIdResumeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCampaignDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderCampaignsByIdStopError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// For good: nothing else sends from it. People never reached are cancelled; everything sent is kept. Stopping a stopped campaign changes nothing.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderCampaignDetail> PostV1FinderCampaignsByIdStop(PostV1FinderCampaignsByIdStopRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/campaigns/{id}/stop"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsByIdStopError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCampaignDetail"/> of <see cref="PostV1FinderCampaignsByIdStopError"/> instance.</returns>
    /// <remarks>
    /// For good: nothing else sends from it. People never reached are cancelled; everything sent is kept. Stopping a stopped campaign changes nothing.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsByIdStopError>> PostV1FinderCampaignsByIdStopAsResult(PostV1FinderCampaignsByIdStopRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/campaigns/{id}/stop"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderCampaignDetail>(),
            PostV1FinderCampaignsByIdStopError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderDealDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderDealsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A deal for a saved prospect, from the brand's default offer. Send <c>terms</c> to offer different ones straight away, as the next version. A prospect that already has a deal gets that deal back, with 200 instead of 201.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderDealDetail> PostV1FinderDeals(PostV1FinderDealsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/deals"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderDealDetail>(),
            PostV1FinderDealsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderDealDetail"/> of <see cref="PostV1FinderDealsError"/> instance.</returns>
    /// <remarks>
    /// A deal for a saved prospect, from the brand's default offer. Send <c>terms</c> to offer different ones straight away, as the next version. A prospect that already has a deal gets that deal back, with 200 instead of 201.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderDealDetail, PostV1FinderDealsError>> PostV1FinderDealsAsResult(PostV1FinderDealsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/deals"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderDealDetail>(),
            PostV1FinderDealsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderDealDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderDealsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// New <c>terms</c> are written as the next version; once the terms are agreed they can't change (409 <c>deal_frozen</c>). The verdict, their ask and your notes can always change. Marking terms agreed is done in the app.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderDealDetail> PostV1FinderDealsById(PostV1FinderDealsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/deals/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderDealDetail>(),
            PostV1FinderDealsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderDealDetail"/> of <see cref="PostV1FinderDealsByIdError"/> instance.</returns>
    /// <remarks>
    /// New <c>terms</c> are written as the next version; once the terms are agreed they can't change (409 <c>deal_frozen</c>). The verdict, their ask and your notes can always change. Marking terms agreed is done in the app.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderDealDetail, PostV1FinderDealsByIdError>> PostV1FinderDealsByIdAsResult(PostV1FinderDealsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/deals/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderDealDetail>(),
            PostV1FinderDealsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add exclusions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderExclusionResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderExclusionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds what is new; an entry already on the list is skipped, so sending the same file twice is safe.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderExclusionResult> PostV1FinderExclusions(PostV1FinderExclusionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/exclusions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderExclusionResult>(),
            PostV1FinderExclusionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add exclusions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderExclusionResult"/> of <see cref="PostV1FinderExclusionsError"/> instance.</returns>
    /// <remarks>
    /// Adds what is new; an entry already on the list is skipped, so sending the same file twice is safe.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderExclusionResult, PostV1FinderExclusionsError>> PostV1FinderExclusionsAsResult(PostV1FinderExclusionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/exclusions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderExclusionResult>(),
            PostV1FinderExclusionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderListsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list with the same name (any case) already on the brand is returned as it is, with 200 instead of 201.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderList> PostV1FinderLists(PostV1FinderListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/lists"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderList>(),
            PostV1FinderListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderList"/> of <see cref="PostV1FinderListsError"/> instance.</returns>
    /// <remarks>
    /// A list with the same name (any case) already on the brand is returned as it is, with 200 instead of 201.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderList, PostV1FinderListsError>> PostV1FinderListsAsResult(PostV1FinderListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/lists"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderList>(),
            PostV1FinderListsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add or remove list members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderListMembersResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderListsByIdMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Puts saved prospects on the list (<c>on: true</c>, the default) or takes them off. Prospects that aren't saved, or belong to another brand, are skipped and not counted in <c>changed</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderListMembersResult> PostV1FinderListsByIdMembers(PostV1FinderListsByIdMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/lists/{id}/members"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderListMembersResult>(),
            PostV1FinderListsByIdMembersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add or remove list members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderListMembersResult"/> of <see cref="PostV1FinderListsByIdMembersError"/> instance.</returns>
    /// <remarks>
    /// Puts saved prospects on the list (<c>on: true</c>, the default) or takes them off. Prospects that aren't saved, or belong to another brand, are skipped and not counted in <c>changed</c>.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderListMembersResult, PostV1FinderListsByIdMembersError>> PostV1FinderListsByIdMembersAsResult(PostV1FinderListsByIdMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/lists/{id}/members"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderListMembersResult>(),
            PostV1FinderListsByIdMembersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Move a prospect into a lane
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderLaneResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderPipelineByDiscoveryIdLaneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Moves a saved prospect into a lane of the stage it's in, or back to the stage's main column with <c>lane_id: null</c>. To change stage too, send <c>lane_id</c> to the stage move instead.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderLaneResult> PostV1FinderPipelineByDiscoveryIdLane(PostV1FinderPipelineByDiscoveryIdLaneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/pipeline/{discovery_id}/lane"),
            [new TemplateParam("discovery_id", request.DiscoveryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderLaneResult>(),
            PostV1FinderPipelineByDiscoveryIdLaneError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Move a prospect into a lane
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderLaneResult"/> of <see cref="PostV1FinderPipelineByDiscoveryIdLaneError"/> instance.</returns>
    /// <remarks>
    /// Moves a saved prospect into a lane of the stage it's in, or back to the stage's main column with <c>lane_id: null</c>. To change stage too, send <c>lane_id</c> to the stage move instead.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderLaneResult, PostV1FinderPipelineByDiscoveryIdLaneError>> PostV1FinderPipelineByDiscoveryIdLaneAsResult(PostV1FinderPipelineByDiscoveryIdLaneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/pipeline/{discovery_id}/lane"),
            [new TemplateParam("discovery_id", request.DiscoveryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderLaneResult>(),
            PostV1FinderPipelineByDiscoveryIdLaneError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Move a prospect to a stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderStageResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderPipelineByDiscoveryIdStageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Moves a saved prospect to another stage, and into one of its lanes if you send <c>lane_id</c>. <c>declined</c> and <c>on_hold</c> need a <c>reason</c>. <c>activated</c> is never set by hand: agree the terms and add them to AffiliateRail in the app.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderStageResult> PostV1FinderPipelineByDiscoveryIdStage(PostV1FinderPipelineByDiscoveryIdStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/pipeline/{discovery_id}/stage"),
            [new TemplateParam("discovery_id", request.DiscoveryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderStageResult>(),
            PostV1FinderPipelineByDiscoveryIdStageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Move a prospect to a stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderStageResult"/> of <see cref="PostV1FinderPipelineByDiscoveryIdStageError"/> instance.</returns>
    /// <remarks>
    /// Moves a saved prospect to another stage, and into one of its lanes if you send <c>lane_id</c>. <c>declined</c> and <c>on_hold</c> need a <c>reason</c>. <c>activated</c> is never set by hand: agree the terms and add them to AffiliateRail in the app.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderStageResult, PostV1FinderPipelineByDiscoveryIdStageError>> PostV1FinderPipelineByDiscoveryIdStageAsResult(PostV1FinderPipelineByDiscoveryIdStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/pipeline/{discovery_id}/stage"),
            [new TemplateParam("discovery_id", request.DiscoveryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderStageResult>(),
            PostV1FinderPipelineByDiscoveryIdStageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a prospect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderProspectDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderProspectsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The notes a team keeps on a prospect: who owns it, its tags, a new note, a follow-up date and the do-not-contact mark. Each field sent is written; fields left out are unchanged. <c>note</c> adds a note to the thread rather than replacing one. Stage changes go through the pipeline.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderProspectDetail> PostV1FinderProspectsById(PostV1FinderProspectsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderProspectDetail>(),
            PostV1FinderProspectsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a prospect
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderProspectDetail"/> of <see cref="PostV1FinderProspectsByIdError"/> instance.</returns>
    /// <remarks>
    /// The notes a team keeps on a prospect: who owns it, its tags, a new note, a follow-up date and the do-not-contact mark. Each field sent is written; fields left out are unchanged. <c>note</c> adds a note to the thread rather than replacing one. Stage changes go through the pipeline.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderProspectDetail, PostV1FinderProspectsByIdError>> PostV1FinderProspectsByIdAsResult(PostV1FinderProspectsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderProspectDetail>(),
            PostV1FinderProspectsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add a note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderProspectsByIdNotesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a note to the prospect's thread. The author is <c>author_user_id</c> when you send one, otherwise whoever made the key, or the account owner if they've left. Mentions aren't sent from the API: an @Name stays as text.
    /// <para>
    /// Your team sees it in the app, and a <c>note.added</c> webhook goes out. With a test key, on a sample prospect, the note is written and the webhook goes to your test endpoints only.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderNote> PostV1FinderProspectsByIdNotes(PostV1FinderProspectsByIdNotesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderNote>(),
            PostV1FinderProspectsByIdNotesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add a note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderNote"/> of <see cref="PostV1FinderProspectsByIdNotesError"/> instance.</returns>
    /// <remarks>
    /// Adds a note to the prospect's thread. The author is <c>author_user_id</c> when you send one, otherwise whoever made the key, or the account owner if they've left. Mentions aren't sent from the API: an @Name stays as text.
    /// <para>
    /// Your team sees it in the app, and a <c>note.added</c> webhook goes out. With a test key, on a sample prospect, the note is written and the webhook goes to your test endpoints only.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderNote, PostV1FinderProspectsByIdNotesError>> PostV1FinderProspectsByIdNotesAsResult(PostV1FinderProspectsByIdNotesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderNote>(),
            PostV1FinderProspectsByIdNotesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reveal a prospect's email
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderRevealResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderProspectsByIdRevealEmailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Looks up the email address of one saved prospect. Spends one email credit, only when a usable address comes back: if nothing is found the credit is refunded in the same call, and <c>refunded</c> says so. A prospect already revealed costs nothing.
    /// <para>
    /// Send an <c>Idempotency-Key</c>: a retry with the same key answers the first result and never spends twice.
    /// </para>
    /// <para>
    /// A test key answers a sample address and spends nothing.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderRevealResult> PostV1FinderProspectsByIdRevealEmail(PostV1FinderProspectsByIdRevealEmailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/{id}/reveal_email"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderRevealResult>(),
            PostV1FinderProspectsByIdRevealEmailError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reveal a prospect's email
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderRevealResult"/> of <see cref="PostV1FinderProspectsByIdRevealEmailError"/> instance.</returns>
    /// <remarks>
    /// Looks up the email address of one saved prospect. Spends one email credit, only when a usable address comes back: if nothing is found the credit is refunded in the same call, and <c>refunded</c> says so. A prospect already revealed costs nothing.
    /// <para>
    /// Send an <c>Idempotency-Key</c>: a retry with the same key answers the first result and never spends twice.
    /// </para>
    /// <para>
    /// A test key answers a sample address and spends nothing.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderRevealResult, PostV1FinderProspectsByIdRevealEmailError>> PostV1FinderProspectsByIdRevealEmailAsResult(PostV1FinderProspectsByIdRevealEmailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/{id}/reveal_email"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderRevealResult>(),
            PostV1FinderProspectsByIdRevealEmailError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Hide prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderHideResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderProspectsHideError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Not a fit. Soft, never a delete: the rows move to the <c>hidden</c> view and <c>restore</c> brings them back.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderHideResult> PostV1FinderProspectsHide(PostV1FinderProspectsHideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/hide"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderHideResult>(),
            PostV1FinderProspectsHideError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Hide prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderHideResult"/> of <see cref="PostV1FinderProspectsHideError"/> instance.</returns>
    /// <remarks>
    /// Not a fit. Soft, never a delete: the rows move to the <c>hidden</c> view and <c>restore</c> brings them back.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderHideResult, PostV1FinderProspectsHideError>> PostV1FinderProspectsHideAsResult(PostV1FinderProspectsHideRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/hide"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderHideResult>(),
            PostV1FinderProspectsHideError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restore hidden prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderRestoreResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderProspectsRestoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </remarks>
    public Task<FinderRestoreResult> PostV1FinderProspectsRestore(PostV1FinderProspectsRestoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/restore"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderRestoreResult>(),
            PostV1FinderProspectsRestoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restore hidden prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderRestoreResult"/> of <see cref="PostV1FinderProspectsRestoreError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </remarks>
    public Task<ApiResult<FinderRestoreResult, PostV1FinderProspectsRestoreError>> PostV1FinderProspectsRestoreAsResult(PostV1FinderProspectsRestoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/restore"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderRestoreResult>(),
            PostV1FinderProspectsRestoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Save prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSaveResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderProspectsSaveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Free: saving never spends a credit. Each newly saved prospect gets a deal from the brand's default offer; with no offer yet, <c>needs_offer</c> is true.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderSaveResult> PostV1FinderProspectsSave(PostV1FinderProspectsSaveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/prospects/save"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderSaveResult>(),
            PostV1FinderProspectsSaveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Save prospects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSaveResult"/> of <see cref="PostV1FinderProspectsSaveError"/> instance.</returns>
    /// <remarks>
    /// Free: saving never spends a credit. Each newly saved prospect gets a deal from the brand's default offer; with no offer yet, <c>needs_offer</c> is true.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSaveResult, PostV1FinderProspectsSaveError>> PostV1FinderProspectsSaveAsResult(PostV1FinderProspectsSaveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/prospects/save"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderSaveResult>(),
            PostV1FinderProspectsSaveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start a search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSearch"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderSearchesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Spends one search credit and starts the search in the background. Poll <c>GET /searches/{id}</c>, then read what it found with <c>GET /prospects</c>. If the search can't start, the credit comes back straight away and the search answers <c>failed</c> with <c>credit_refunded: true</c>.
    /// <para>
    /// Send an <c>Idempotency-Key</c>: a retry with the same key answers the first search and never spends twice.
    /// </para>
    /// <para>
    /// A test key answers a <c>queued</c> search that is stored nowhere and never runs. It spends nothing.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderSearch> PostV1FinderSearches(PostV1FinderSearchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/searches"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderSearch>(),
            PostV1FinderSearchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start a search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSearch"/> of <see cref="PostV1FinderSearchesError"/> instance.</returns>
    /// <remarks>
    /// Spends one search credit and starts the search in the background. Poll <c>GET /searches/{id}</c>, then read what it found with <c>GET /prospects</c>. If the search can't start, the credit comes back straight away and the search answers <c>failed</c> with <c>credit_refunded: true</c>.
    /// <para>
    /// Send an <c>Idempotency-Key</c>: a retry with the same key answers the first search and never spends twice.
    /// </para>
    /// <para>
    /// A test key answers a <c>queued</c> search that is stored nowhere and never runs. It spends nothing.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSearch, PostV1FinderSearchesError>> PostV1FinderSearchesAsResult(PostV1FinderSearchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/searches"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderSearch>(),
            PostV1FinderSearchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start a clone search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderSearch"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderSearchesCloneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Clone your best affiliates, step two. Spends one search credit and looks for creators like the ones you send, on the profile you send. Leave <c>profile</c> out and the creators are read again first, free, as <c>POST /searches/clone-profile</c> would.
    /// <para>
    /// Poll <c>GET /searches/{id}</c> like any search. If it can't start, the credit comes back straight away and the search answers <c>failed</c> with <c>credit_refunded: true</c>. A profile with no topic, brand or hashtag is refused with <c>profile_empty</c> before anything is spent.
    /// </para>
    /// <para>
    /// Send an <c>Idempotency-Key</c>: a retry with the same key answers the first search and never spends twice.
    /// </para>
    /// <para>
    /// A test key answers a <c>queued</c> search that is stored nowhere and never runs. It spends nothing.
    /// </para>
    /// <para>
    /// Answers 404 <c>feature_off</c> while clone search isn't switched on for the deployment.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderSearch> PostV1FinderSearchesClone(PostV1FinderSearchesCloneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/searches/clone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderSearch>(),
            PostV1FinderSearchesCloneError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start a clone search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderSearch"/> of <see cref="PostV1FinderSearchesCloneError"/> instance.</returns>
    /// <remarks>
    /// Clone your best affiliates, step two. Spends one search credit and looks for creators like the ones you send, on the profile you send. Leave <c>profile</c> out and the creators are read again first, free, as <c>POST /searches/clone-profile</c> would.
    /// <para>
    /// Poll <c>GET /searches/{id}</c> like any search. If it can't start, the credit comes back straight away and the search answers <c>failed</c> with <c>credit_refunded: true</c>. A profile with no topic, brand or hashtag is refused with <c>profile_empty</c> before anything is spent.
    /// </para>
    /// <para>
    /// Send an <c>Idempotency-Key</c>: a retry with the same key answers the first search and never spends twice.
    /// </para>
    /// <para>
    /// A test key answers a <c>queued</c> search that is stored nowhere and never runs. It spends nothing.
    /// </para>
    /// <para>
    /// Answers 404 <c>feature_off</c> while clone search isn't switched on for the deployment.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderSearch, PostV1FinderSearchesCloneError>> PostV1FinderSearchesCloneAsResult(PostV1FinderSearchesCloneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/searches/clone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderSearch>(),
            PostV1FinderSearchesCloneError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read creators into a clone profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderCloneProfile"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderSearchesCloneProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Clone your best affiliates, step one. Send one to ten creators you already rate, as links or as your own prospects, and get back what they have in common: topics, audience, formats, brands they promote, size and hashtags. Free: no credit is spent.
    /// <para>
    /// Check the profile, edit it if you like, and send it to <c>POST /searches/clone</c>. If <c>searchable</c> is false the profile has nothing to search on, so add a topic, a brand or a hashtag first.
    /// </para>
    /// <para>
    /// A test key reads nobody. It parses the links like a live key and answers a profile with only the platforms filled in.
    /// </para>
    /// <para>
    /// Answers 404 <c>feature_off</c> while clone search isn't switched on for the deployment.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderCloneProfile> PostV1FinderSearchesCloneProfile(PostV1FinderSearchesCloneProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/searches/clone-profile"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderCloneProfile>(),
            PostV1FinderSearchesCloneProfileError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read creators into a clone profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderCloneProfile"/> of <see cref="PostV1FinderSearchesCloneProfileError"/> instance.</returns>
    /// <remarks>
    /// Clone your best affiliates, step one. Send one to ten creators you already rate, as links or as your own prospects, and get back what they have in common: topics, audience, formats, brands they promote, size and hashtags. Free: no credit is spent.
    /// <para>
    /// Check the profile, edit it if you like, and send it to <c>POST /searches/clone</c>. If <c>searchable</c> is false the profile has nothing to search on, so add a topic, a brand or a hashtag first.
    /// </para>
    /// <para>
    /// A test key reads nobody. It parses the links like a live key and answers a profile with only the platforms filled in.
    /// </para>
    /// <para>
    /// Answers 404 <c>feature_off</c> while clone search isn't switched on for the deployment.
    /// </para>
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderCloneProfile, PostV1FinderSearchesCloneProfileError>> PostV1FinderSearchesCloneProfileAsResult(PostV1FinderSearchesCloneProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/searches/clone-profile"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderCloneProfile>(),
            PostV1FinderSearchesCloneProfileError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
