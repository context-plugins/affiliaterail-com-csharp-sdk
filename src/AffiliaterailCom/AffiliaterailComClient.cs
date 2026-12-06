using System.Net.Http;
using AffiliaterailCom.Api;
using AffiliaterailCom.Core;
using AffiliaterailCom.Core.Configuration;
using AffiliaterailCom.Core.Logging;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom;

/// <summary>
/// Operations tagged API keys across 2 of this provider's published API definitions: affiliaterail-com-docs-openapi.json, affiliaterail-com-openapi.json. Each path carries the servers of the definition it was published in.
/// </summary>
public sealed class AffiliaterailComClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AffiliaterailComClient(HttpClient httpClient, AffiliaterailComClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AffiliaterailComClient/2026-08-21 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2026-08-21"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AFFILIATERAIL_COM_LOG"),
            "AffiliaterailComClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public ApiKeys ApiKeys => field ??= new ApiKeys(_rawClient, _server, _auth);

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public Balances Balances => field ??= new Balances(_rawClient, _server, _auth);

    public Clicks Clicks => field ??= new Clicks(_rawClient, _server, _auth);

    public CommissionRules CommissionRules => field ??= new CommissionRules(_rawClient, _server, _auth);

    public Commissions Commissions => field ??= new Commissions(_rawClient, _server, _auth);

    public Coupons Coupons => field ??= new Coupons(_rawClient, _server, _auth);

    public Customers Customers => field ??= new Customers(_rawClient, _server, _auth);

    public Groups Groups => field ??= new Groups(_rawClient, _server, _auth);

    public Links Links => field ??= new Links(_rawClient, _server, _auth);

    public Messaging Messaging => field ??= new Messaging(_rawClient, _server, _auth);

    public Partners Partners => field ??= new Partners(_rawClient, _server, _auth);

    public PayoutBatches PayoutBatches => field ??= new PayoutBatches(_rawClient, _server, _auth);

    public Payouts Payouts => field ??= new Payouts(_rawClient, _server, _auth);

    public Programs Programs => field ??= new Programs(_rawClient, _server, _auth);

    public RecruitAffiliatesWebhooks RecruitAffiliatesWebhooks =>
        field ??= new RecruitAffiliatesWebhooks(_rawClient, _server, _auth);

    public RecruitAffiliatesAi RecruitAffiliatesAi => field ??= new RecruitAffiliatesAi(_rawClient, _server, _auth);

    public Referrals Referrals => field ??= new Referrals(_rawClient, _server, _auth);

    public Reports Reports => field ??= new Reports(_rawClient, _server, _auth);

    public Resources Resources => field ??= new Resources(_rawClient, _server, _auth);

    public Risk Risk => field ??= new Risk(_rawClient, _server, _auth);

    public Sales Sales => field ??= new Sales(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public TaxForms TaxForms => field ??= new TaxForms(_rawClient, _server, _auth);

    public WebhookEndpoints WebhookEndpoints => field ??= new WebhookEndpoints(_rawClient, _server, _auth);
}
