using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace UniSatCom.Retailer.Api;

public sealed class FoundationExceptionHandler(ILogger<FoundationExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var traceId = httpContext.TraceIdentifier;
        logger.LogError("Unhandled foundation request failure. TraceId={TraceId} ExceptionType={ExceptionType}", traceId, exception.GetType().Name);
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "The request could not be completed.",
            Extensions = { ["traceId"] = traceId }
        }, cancellationToken);
        return true;
    }
}
