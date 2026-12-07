using System.Net.Http;

namespace AmazonCleanRooms.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
