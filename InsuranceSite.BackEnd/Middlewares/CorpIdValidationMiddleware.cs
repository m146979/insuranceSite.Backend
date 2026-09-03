
using InsuranceSite.BackEnd.Extensions;
using System.Globalization;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Serilog;
using System.Buffers;
using System.Text.Json;

namespace InsuranceSite.BackEnd.Middlewares;

internal sealed class CorpIdValidationMiddleware : IMiddleware
{
    private const string CorpIdPropertyName = "corpId";
    private const string CorpIdQueryKey = "corpId";
    private const int MaxBodyBytesForCorpIdValidation = 1_048_576;

    private readonly IAuthHeadersAccessor _authHeadersAccessor;
    private readonly ICorpIdValidationService _corpIdValidationService;

    public CorpIdValidationMiddleware(
    IAuthHeadersAccessor authHeadersAccessor,
        ICorpIdValidationService corpIdValidationService)
    {
        _authHeadersAccessor = authHeadersAccessor;
        _corpIdValidationService = corpIdValidationService;
    }

    public Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        return InvokeCoreAsync(context, next);
    }

    private async Task InvokeCoreAsync(HttpContext context, RequestDelegate next)
    {
        if (context.ShouldSkipSecurityValidation() ||
            context.Request.Path.StartsWithSegments("/health", StringComparison.Ordinal) ||
            context.Request.Path.StartsWithSegments("/status", StringComparison.Ordinal))
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        try
        {
            if (!await ValidateCorpIdAsync(context).ConfigureAwait(false))
            {
                return;
            }
        }
        catch (OperationCanceledException ex)
        {
            Log.Debug(ex, "Request aborted during CorpId validation.");
            return;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Unhandled error in CorpId validation middleware.");
            await WriteProblemAsync(
                context,
                statusCode: StatusCodes.Status500InternalServerError,
                title: "خطای سرور",
                detail: "خطا در اعتبارسنجی شناسه شرکت").ConfigureAwait(false);
            return;
        }

        await next(context).ConfigureAwait(false);
    }

    private async Task<bool> ValidateCorpIdAsync(HttpContext context)
    {
        var jwtCorpId = _authHeadersAccessor.GetCorpId();
        if (string.IsNullOrWhiteSpace(jwtCorpId))
            return true;

        if (TryGetCorpIdFromQuery(context, out var queryCorpId))
        {
            var result = await _corpIdValidationService.GetValidationResultAsync(jwtCorpId, queryCorpId!, "query string").ConfigureAwait(false);
            if (!result.IsValid)
            {
                await WriteValidationProblemAsync(context, result).ConfigureAwait(false);
                return false;
            }
        }

        if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsDelete(context.Request.Method))
        {
            var contentLength = context.Request.ContentLength;
            if (IsJsonContent(context.Request.ContentType)
                && contentLength is > 0 and <= MaxBodyBytesForCorpIdValidation)
            {
                context.Request.EnableBuffering();

                try
                {
                    using var document = await JsonDocument.ParseAsync(
                        context.Request.Body,
                        new JsonDocumentOptions { AllowTrailingCommas = true },
                        context.RequestAborted).ConfigureAwait(false);

                    context.Request.Body.Position = 0;

                    var root = document.RootElement;

                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        if (TryGetCorpIdFromObject(root, out var bodyCorpId))
                        {
                            var result = await _corpIdValidationService.GetValidationResultAsync(jwtCorpId, bodyCorpId!, "request body").ConfigureAwait(false);
                            if (!result.IsValid)
                            {
                                await WriteValidationProblemAsync(context, result).ConfigureAwait(false);
                                return false;
                            }
                        }
                    }
                    else if (root.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in root.EnumerateArray())
                        {
                            if (item.ValueKind == JsonValueKind.Object && TryGetCorpIdFromObject(item, out var itemCorpId))
                            {
                                var result = await _corpIdValidationService.GetValidationResultAsync(jwtCorpId, itemCorpId!, "request body").ConfigureAwait(false);
                                if (!result.IsValid)
                                {
                                    await WriteValidationProblemAsync(context, result).ConfigureAwait(false);
                                    return false;
                                }
                            }
                        }
                    }
                }
                catch (JsonException jex)
                {
                    Log.Warning(jex, "Invalid JSON body during CorpId validation.");
                    await WriteProblemAsync(
                        context,
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "درخواست نامعتبر",
                        detail: "بدنه JSON نامعتبر است.").ConfigureAwait(false);
                    return false;
                }
            }
        }

        return true;
    }

    private static bool TryGetCorpIdFromQuery(HttpContext context, out string? corpId)
    {
        corpId = null;
        if (context.Request.Query.TryGetValue(CorpIdQueryKey, out var values))
        {
            var candidate = values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
            if (!string.IsNullOrWhiteSpace(candidate))
            {
                corpId = candidate;
                return true;
            }
        }
        return false;
    }

    private static bool TryGetCorpIdFromObject(JsonElement element, out string? corpId)
    {
        corpId = null;
        if (element.ValueKind != JsonValueKind.Object)
            return false;

        if (element.TryGetProperty(CorpIdPropertyName, out var corpIdElement))
        {
            var s = corpIdElement.ValueKind switch
            {
                JsonValueKind.String => corpIdElement.GetString(),
                JsonValueKind.Number => corpIdElement.TryGetInt64(out var n) ? n.ToString(CultureInfo.InvariantCulture) : corpIdElement.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => corpIdElement.GetRawText()
            };

            if (!string.IsNullOrWhiteSpace(s))
            {
                corpId = s;
                return true;
            }
        }
        return false;
    }

    private static bool IsJsonContent(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return false;

        if (MediaTypeHeaderValue.TryParse(contentType, out var mt))
        {
            var mediaType = mt.MediaType.Value?.Trim() ?? string.Empty;
            if (mediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase))
                return true;

            if (mediaType.StartsWith("application/", StringComparison.OrdinalIgnoreCase) &&
                mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static async Task WriteValidationProblemAsync(
        HttpContext context,
        FluentValidation.Results.ValidationResult validationResult)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var problem = new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "دسترسی غیرمجاز",
            Detail = "خطا در اعتبارسنجی شناسه شرکت"
        };

        problem.Extensions["errors"] = validationResult.Errors.Select(e => new
        {
            property = e.PropertyName,
            message = e.ErrorMessage,
            code = e.ErrorCode
        });

        await context.Response.WriteAsJsonAsync(problem, context.RequestAborted).ConfigureAwait(false);
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var problem = new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        await context.Response.WriteAsJsonAsync(problem, context.RequestAborted).ConfigureAwait(false);
    }
}
