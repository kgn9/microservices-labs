using Grpc.Core;

namespace HttpGateway.Middlewares;

public class GrpcExceptionToHttpCodeMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (RpcException e)
        {
            context.Response.Clear();
            context.Response.StatusCode = e.StatusCode switch
            {
                StatusCode.OK => StatusCodes.Status200OK,
                StatusCode.NotFound => StatusCodes.Status404NotFound,

                StatusCode.Aborted => StatusCodes.Status500InternalServerError,
                StatusCode.OutOfRange => StatusCodes.Status500InternalServerError,
                StatusCode.Unimplemented => StatusCodes.Status500InternalServerError,
                StatusCode.Unavailable => StatusCodes.Status500InternalServerError,
                StatusCode.Cancelled => StatusCodes.Status500InternalServerError,
                StatusCode.Unknown => StatusCodes.Status500InternalServerError,
                StatusCode.InvalidArgument => StatusCodes.Status500InternalServerError,
                StatusCode.DeadlineExceeded => StatusCodes.Status500InternalServerError,
                StatusCode.AlreadyExists => StatusCodes.Status500InternalServerError,
                StatusCode.PermissionDenied => StatusCodes.Status500InternalServerError,
                StatusCode.Unauthenticated => StatusCodes.Status500InternalServerError,
                StatusCode.ResourceExhausted => StatusCodes.Status500InternalServerError,
                StatusCode.FailedPrecondition => StatusCodes.Status500InternalServerError,
                StatusCode.Internal => StatusCodes.Status500InternalServerError,
                StatusCode.DataLoss => StatusCodes.Status500InternalServerError,

                _ => StatusCodes.Status500InternalServerError,
            };
        }
    }
}
