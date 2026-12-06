using System.Net.Http;

namespace AffiliaterailCom.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
