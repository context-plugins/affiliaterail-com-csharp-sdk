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
using AffiliaterailCom.Requests.Reports;

namespace AffiliaterailCom.Api;

public sealed class Reports
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Reports(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Run a report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Report"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1ReportsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Clicks, leads, customers, sales, refunds, revenue and commissions, cut by <c>dimension</c> over an inclusive range. Rows keyed <c>direct</c> are money that arrived without a partner; filtering by partner, group or tag reports that slice of the partner programme and excludes direct money. The window of the same length immediately before <c>from</c> rides along as <c>previous_period</c> with a basis-point <c>delta</c>, so a chart never needs two round trips; pass <c>compare=none</c> to skip it. <c>drill_down_config</c> says how a row's key becomes a filter.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<Report> GetV1Reports(GetV1ReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/reports"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("dimension", request.Dimension),
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("partner_id", request.PartnerId),
                new Param("group_id", request.GroupId),
                new Param("tag_id", request.TagId),
                new Param("granularity", request.Granularity),
                new Param("compare", request.Compare),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Report>(),
            GetV1ReportsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Run a report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Report"/> of <see cref="GetV1ReportsError"/> instance.</returns>
    /// <remarks>
    /// Clicks, leads, customers, sales, refunds, revenue and commissions, cut by <c>dimension</c> over an inclusive range. Rows keyed <c>direct</c> are money that arrived without a partner; filtering by partner, group or tag reports that slice of the partner programme and excludes direct money. The window of the same length immediately before <c>from</c> rides along as <c>previous_period</c> with a basis-point <c>delta</c>, so a chart never needs two round trips; pass <c>compare=none</c> to skip it. <c>drill_down_config</c> says how a row's key becomes a filter.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<Report, GetV1ReportsError>> GetV1ReportsAsResult(GetV1ReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/reports"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("dimension", request.Dimension),
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("partner_id", request.PartnerId),
                new Param("group_id", request.GroupId),
                new Param("tag_id", request.TagId),
                new Param("granularity", request.Granularity),
                new Param("compare", request.Compare),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Report>(),
            GetV1ReportsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
