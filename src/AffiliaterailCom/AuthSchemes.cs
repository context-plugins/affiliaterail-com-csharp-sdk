using AffiliaterailCom.Core;
using AffiliaterailCom.Core.Authentication;
using AffiliaterailCom.Core.Authentication.Bearer;

namespace AffiliaterailCom;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(AffiliaterailComClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("AFFILIATERAIL_COM_BEARER_AUTH"));
    }
}
