using Microsoft.AspNetCore.Diagnostics;
using ShopSight.Application.HealthChecks;
using ShopSight.Domain;
using ShopSight.Domain.HealthChecks;

namespace ShopSight.Api;

public static class DomainProblemDetails
{
    public static int StatusCodeFor(Exception exception) => exception switch
    {
        HealthCheckTooFrequentException => StatusCodes.Status429TooManyRequests,
        AnswersUnavailableException => StatusCodes.Status503ServiceUnavailable,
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
        if (exception.Field is not null)
        {
            context.ProblemDetails.Extensions["field"] = exception.Field;
        }
    }
}
