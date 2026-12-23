using System.Text.Json.Serialization.Metadata;
using ShopSight.Api;
using ShopSight.Application.HealthChecks;
using ShopSight.Application.Shops;
using ShopSight.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.TypeInfoResolver =
        (options.JsonSerializerOptions.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver())
            .WithAddedModifier(RequestProblemDetails.RequireAmbiguousShopFields))
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = RequestProblemDetails.Create);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = DomainProblemDetails.Customize);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ShopService>();
builder.Services.AddScoped<HealthCheckService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions { StatusCodeSelector = DomainProblemDetails.StatusCodeFor });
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
