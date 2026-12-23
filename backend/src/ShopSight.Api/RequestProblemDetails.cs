using System.Text.Json.Serialization.Metadata;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using ShopSight.Domain.Shops;

namespace ShopSight.Api;

public static partial class RequestProblemDetails
{
    private static readonly Dictionary<string, string> MissingFieldMessages = new()
    {
        ["closedDays"] = "請提供 closedDays；沒有公休日請傳 []",
        ["timeLimitMinutes"] = "請提供 timeLimitMinutes；不限時請傳 null",
    };

    public static void RequireAmbiguousShopFields(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Type != typeof(ShopDetails))
        {
            return;
        }

        foreach (var property in typeInfo.Properties.Where(property => MissingFieldMessages.ContainsKey(property.Name)))
        {
            property.IsRequired = true;
        }
    }

    public static IActionResult Create(ActionContext context)
    {
        var (detail, field) = Describe(context);
        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateProblemDetails(context.HttpContext, StatusCodes.Status422UnprocessableEntity, detail: detail);
        if (field is not null)
        {
            problem.Extensions["field"] = field;
        }

        return new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status422UnprocessableEntity,
            ContentTypes = { "application/problem+json" },
        };
    }

    private static (string Detail, string? Field) Describe(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .SelectMany(entry => entry.Value!.Errors.Select(error => (entry.Key, Message: error.Exception?.Message ?? error.ErrorMessage)))
            .ToList();

        foreach (var (_, message) in errors)
        {
            if (MissingPropertyPattern().Match(message) is { Success: true } missing)
            {
                var field = missing.Groups[1].Value;
                return (MissingFieldMessages.GetValueOrDefault(field, $"請提供 {field}"), field);
            }
        }

        if (errors.FirstOrDefault(error => error.Key.StartsWith("$.")) is { Key: not null } invalid)
        {
            var field = FieldPattern().Match(invalid.Key).Groups[1].Value;
            return ($"{field} 的格式不正確", field);
        }

        return ("請提供正確的 JSON 店家資料", null);
    }

    [GeneratedRegex(@"missing required properties including: '([^']+)'")]
    private static partial Regex MissingPropertyPattern();

    [GeneratedRegex(@"^\$\.([A-Za-z]+)")]
    private static partial Regex FieldPattern();
}
