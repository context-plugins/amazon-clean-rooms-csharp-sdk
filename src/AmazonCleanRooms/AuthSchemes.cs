using AmazonCleanRooms.Core;
using AmazonCleanRooms.Core.Authentication;
using AmazonCleanRooms.Core.Authentication.ApiKey;

namespace AmazonCleanRooms;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCleanRoomsClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLEAN_ROOMS_SIGV4"));
    }
}
