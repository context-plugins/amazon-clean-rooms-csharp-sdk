using System.Threading;
using System.Threading.Tasks;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
