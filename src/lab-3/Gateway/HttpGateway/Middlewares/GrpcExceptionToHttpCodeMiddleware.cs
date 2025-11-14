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
            context.Response.StatusCode = (int)e.StatusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(e.Status.Detail);
        }
    }
}
