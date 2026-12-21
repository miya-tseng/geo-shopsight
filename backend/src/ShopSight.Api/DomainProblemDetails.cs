using Microsoft.AspNetCore.Diagnostics;
using ShopSight.Domain;

namespace ShopSight.Api;

public static class DomainProblemDetails
{
    public static int StatusCodeFor(Exception exception) => exception switch
    {
        DomainException => StatusCodes.Status422UnprocessableEntity,
        _ => StatusCodes.Status500InternalServerError,
    };

    public static void Customize(ProblemDetailsContext context)
    {
        if (context.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error is not DomainException exception)
        {
            return;
        }

        context.ProblemDetails.Detail = exception.Message;
        context.ProblemDetails.Extensions["field"] = exception.Field;
    }
}
