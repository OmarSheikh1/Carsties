using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AuctionService.ErrorHandling;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
       logger.LogError(exception,"Unhandled Exception: {Message}",exception.Message);

       var problem = new ProblemDetails
       {
            Status = StatusCodes.Status500InternalServerError,
            Title = "UnExpected Error",
            Detail = httpContext.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment() ? exception.Message : null
       };
       httpContext.Response.StatusCode = problem.Status.Value;
       await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken); 

       return true;
    }
}