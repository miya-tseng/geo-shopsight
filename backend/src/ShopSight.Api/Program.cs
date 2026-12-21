using Microsoft.AspNetCore.Diagnostics;
using ShopSight.Domain;
using ShopSight.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    if (context.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error is DomainException exception)
    {
        context.ProblemDetails.Detail = exception.Message;
        context.ProblemDetails.Extensions["code"] = exception.Code;
    }
});
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = exception => exception is DomainException ? StatusCodes.Status400BadRequest : StatusCodes.Status500InternalServerError,
});
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    await app.Services.MigrateDatabaseAsync();
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "ShopSight API"));
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
