using BobaShop.Application.Common.Exceptions;

namespace BobaShop.WebAPI.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception error) when (error is not OperationCanceledException && !context.Response.HasStarted)
        {
            var status = error switch
            {
                ValidationException => 400, UnauthorizedException => 401, ForbiddenException => 403,
                NotFoundException => 404, ConflictException => 409, _ => 500
            };
            if (status == 500) logger.LogError("Unhandled error {Type} for request {TraceId}", error.GetType().Name, context.TraceIdentifier);
            var message = status == 500 ? "Máy chủ gặp lỗi." : error.Message;
            var extra = new Dictionary<string, object?> { ["message"] = message };
            if (error is ValidationException validation) extra["errors"] = validation.Errors;
            await Results.Problem(statusCode: status, title: message, extensions: extra).ExecuteAsync(context);
        }
    }
}
