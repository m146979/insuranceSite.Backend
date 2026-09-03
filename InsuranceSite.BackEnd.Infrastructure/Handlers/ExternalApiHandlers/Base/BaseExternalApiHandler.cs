
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo;

using InsuranceSite.BackEnd.Infrastructure.Annotations;

using InsuranceSite.BackEnd.Common.Exceptions;
using InsuranceSite.BackEnd.Common.Messages;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;

using System.Net;
using System.Globalization;
using System.Reflection;

using System.Text.Json;
using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base
{
    public abstract class BaseExternalApiHandler
    {
        private static readonly JsonSerializerOptions s_camelOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private static readonly JsonSerializerOptions s_caseInsensitiveOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        protected HttpClient HttpClient { get; private set; }
        protected IConfiguration Configuration { get; private set; }
        private readonly IServiceProvider _serviceProvider;
        private readonly IAuthHeadersAccessor? _authHeadersAccessor;

        private string? _apiManagerUrl;

        protected string ApiManagerUrl => _apiManagerUrl ??= GetApiManagerUrl();

        protected BaseExternalApiHandler(
            IConfiguration configuration,
            IEitHttpClientFactory httpClientFactory,
            IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(httpClientFactory);
            HttpClient = httpClientFactory.CreateClient("EitHttpClient");
            Configuration = configuration;
            _serviceProvider = serviceProvider;
            _authHeadersAccessor = serviceProvider.GetService<IAuthHeadersAccessor>();
        }


        private string GetApiManagerUrl()
        {
            var apiManagerUrl = Configuration["ApiManagerUrl"];
            if (string.IsNullOrEmpty(apiManagerUrl))
                throw new InvalidOperationException(CommonMessages.ApiManagerUrlConfigurationNotFound);

            return apiManagerUrl;
        }


        protected Task ValidateRequest<TRequest>(TRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            return ValidateRequestCoreAsync(request, cancellationToken);
        }

        private async Task ValidateRequestCoreAsync<TRequest>(TRequest request, CancellationToken cancellationToken)
        {
            var validator = (IValidator<TRequest>)_serviceProvider.GetService(typeof(IValidator<TRequest>))!;
            if (validator != null)
            {
                ValidationResult result = await validator.ValidateAsync(request, cancellationToken).ConfigureAwait(false);
                if (!result.IsValid)
                    throw new FluentValidation.ValidationException(result.Errors);
            }
        }

        protected Task<TResponse?> SendHttpRequestAsync<TRequest, TResponse>(
            HttpMethod method,
            string baseUrl,
            TRequest request,
            CancellationToken cancellationToken = default)
            where TRequest : class
            where TResponse : class
        {
            ArgumentNullException.ThrowIfNull(request);
            return SendHttpRequestCoreAsync<TRequest, TResponse>(method, baseUrl, request, cancellationToken);
        }

        private async Task<TResponse?> SendHttpRequestCoreAsync<TRequest, TResponse>(
            HttpMethod method,
            string baseUrl,
            TRequest request,
            CancellationToken cancellationToken = default)
            where TRequest : class
            where TResponse : class
        {
            var requestComponents = ExtractRequestComponents(request);
            var url = BuildCompleteUrl(baseUrl, requestComponents);
            using var httpRequest = CreateHttpRequest(method, url, requestComponents.Body);

            AddHeaders(httpRequest, requestComponents.Headers);
            await AddAuthHeadersAsync(httpRequest, requestComponents.Headers).ConfigureAwait(false);

            using var response = await HttpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                HandleHttpError(response.StatusCode, errorContent);
            }

            return await ProcessResponse<TRequest, TResponse>(response, request, cancellationToken).ConfigureAwait(false);
        }

        private static RequestComponents ExtractRequestComponents<TRequest>(TRequest request) where TRequest : class
        {
            var components = new RequestComponents();

            if (request is IDynamicExternalApiRequest dynamicRequest)
            {
                Copy(dynamicRequest.QueryParameters, components.QueryParams);
                Copy(dynamicRequest.HeaderParameters, components.Headers);
                Copy(dynamicRequest.RouteParameters, components.RouteParams);
                Copy(dynamicRequest.BodyParameters, components.Body);
                Copy(dynamicRequest.ODataParameters, components.ODataParams);
            }

            var properties = request.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                var value = property.GetValue(request);
                if (value == null) continue;

                ProcessProperty(property, value, components);
            }

            return components;
        }

        private static void Copy<TValue>(
            IReadOnlyDictionary<string, TValue> source,
            IDictionary<string, TValue> destination)
        {
            foreach (var item in source)
                destination[item.Key] = item.Value;
        }

        private static void ProcessProperty(PropertyInfo property, object value, RequestComponents components)
        {
            var valueString = value.ToString();

            if (property.GetCustomAttribute<BodyParamAttribute>() != null)
            {
                ProcessBodyParam(property.Name, value, components.Body);
            }
            else if (property.GetCustomAttribute<HeaderParamAttribute>() != null)
            {
                components.Headers[property.Name.ToUpperInvariant()] = valueString!;
            }
            else if (property.GetCustomAttribute<UrlParamAttribute>() != null)
            {
                components.RouteParams[property.Name.ToUpperInvariant()] = valueString!;
            }
            else if (property.GetCustomAttribute<ODataFilterAttribute>() != null)
            {
                components.ODataParams["$filter"] = valueString!;
            }
            else if (property.GetCustomAttribute<ODataTopAttribute>() != null)
            {
                components.ODataParams["$top"] = valueString!;
            }
            else if (property.GetCustomAttribute<ODataSkipAttribute>() != null)
            {
                components.ODataParams["$skip"] = valueString!;
            }
            else if (property.GetCustomAttribute<ODataOrderByAttribute>() != null)
            {
                components.ODataParams["$orderby"] = valueString!;
            }
            else if (property.GetCustomAttribute<ODataSelectAttribute>() != null)
            {
                components.ODataParams["$select"] = valueString!;
            }
            else if (property.GetCustomAttribute<ODataExpandAttribute>() != null)
            {
                components.ODataParams["$expand"] = valueString!;
            }
            else if (property.GetCustomAttribute<ODataCountAttribute>() != null)
            {
                components.ODataParams["$count"] = valueString!.ToUpperInvariant();
            }
            else if (property.GetCustomAttribute<QueryStringParamAttribute>() != null)
            {
                ProcessQueryStringParam(property.Name, value, components.QueryParams);
            }
        }

        private static void ProcessBodyParam(string propertyName, object value, Dictionary<string, object> bodyParams)
        {
            if (value is string stringValue)
            {
                if (!string.IsNullOrWhiteSpace(stringValue))
                    bodyParams[propertyName.ToUpperInvariant()] = value;
            }
            else
            {
                bodyParams[propertyName.ToUpperInvariant()] = value;
            }
        }

        private static void ProcessQueryStringParam(string propertyName, object value, Dictionary<string, string> queryParams)
        {
            var paramValue = value switch
            {
                DateTime dt => dt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
                _ => value.ToString()
            };

            queryParams[propertyName.ToUpperInvariant()] = paramValue!;
        }

        private static string BuildCompleteUrl(string baseUrl, RequestComponents components)
        {
            var url = BuildUriWithRouteParams(baseUrl, components.RouteParams);
            return AddQueryParameters(url, components.QueryParams, components.ODataParams);
        }

        private static string BuildUriWithRouteParams(string url, Dictionary<string, string> routeParams)
        {
            return routeParams.Aggregate(url, (current, param) =>
                current.Replace($"{{{param.Key}}}", Uri.EscapeDataString(param.Value), StringComparison.OrdinalIgnoreCase));
        }

        private static string AddQueryParameters(string url, Dictionary<string, string> queryParams, Dictionary<string, string> odataParams)
        {
            var queryStringBuilder = new StringBuilder();

            foreach (var param in queryParams)
                AppendQueryParam(queryStringBuilder, Uri.EscapeDataString(param.Key), Uri.EscapeDataString(param.Value));

            foreach (var param in odataParams)
                AppendQueryParam(queryStringBuilder, param.Key, Uri.EscapeDataString(param.Value));

            if (queryStringBuilder.Length == 0)
                return url;

            var separator = url.Contains('?', StringComparison.Ordinal) ? '&' : '?';
            return $"{url}{separator}{queryStringBuilder}";
        }

        private static void AppendQueryParam(StringBuilder builder, string key, string value)
        {
            if (builder.Length > 0)
                builder.Append('&');
            builder.Append(key).Append('=').Append(value);
        }

        private static HttpRequestMessage CreateHttpRequest(HttpMethod method, string url, Dictionary<string, object> bodyParams)
        {
            var request = new HttpRequestMessage(method, url);

            if (bodyParams.Count > 0 && IsBodyAllowed(method))
            {
                var jsonOptions = s_camelOptions;

                var jsonBody = JsonSerializer.Serialize(bodyParams, jsonOptions);
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            }

            return request;
        }

        private static bool IsBodyAllowed(HttpMethod method) =>
            method == HttpMethod.Post || method == HttpMethod.Put || method == HttpMethod.Patch;

        private static async Task<TResponse?> ProcessResponse<TRequest, TResponse>(HttpResponseMessage response, TRequest request, CancellationToken cancellationToken)
            where TRequest : class
            where TResponse : class
        {
            if (request.GetType().GetCustomAttribute<PdfResponseAttribute>() != null)
            {
                var pdfBytes = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
                return pdfBytes as TResponse;
            }

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (typeof(TResponse).IsAssignableTo(typeof(BaseBooleanResponse)) && !string.IsNullOrWhiteSpace(responseContent))
                return ProcessBooleanResponse<TResponse>(responseContent.Trim('"'));

            if (string.IsNullOrWhiteSpace(responseContent))
                return null;

            var jsonOptions = s_caseInsensitiveOptions;

            return JsonSerializer.Deserialize<TResponse>(responseContent, jsonOptions);
        }

        private static TResponse? ProcessBooleanResponse<TResponse>(string responseContent) where TResponse : class
        {
            if (!bool.TryParse(responseContent, out bool boolValue))
                return null;

            var booleanResponse = Activator.CreateInstance<TResponse>();
            typeof(BaseBooleanResponse).GetProperty("Value")?.SetValue(booleanResponse, boolValue);
            return booleanResponse;
        }

        private sealed record RequestComponents
        {
            public Dictionary<string, string> Headers { get; } = [];
            public Dictionary<string, string> QueryParams { get; } = [];
            public Dictionary<string, string> RouteParams { get; } = [];
            public Dictionary<string, object> Body { get; } = [];
            public Dictionary<string, string> ODataParams { get; } = [];
        }

        private static void AddHeaders(HttpRequestMessage request, Dictionary<string, string> headers)
        {
            foreach (var header in headers)
            {
                if (string.IsNullOrEmpty(header.Value))
                    continue;

                request.Headers.Remove(header.Key);
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        private async Task AddAuthHeadersAsync(
            HttpRequestMessage request,
            Dictionary<string, string> headers)
        {
            if (_authHeadersAccessor == null)
                return;

            void SetHeader(string key, string? value)
            {
                request.Headers.Remove(key);
                if (!string.IsNullOrEmpty(value))
                    request.Headers.TryAddWithoutValidation(key, value);
            }

            headers.TryGetValue("corpid", out var requestCorpId);
            var shouldUseRequestCorpId = !string.IsNullOrWhiteSpace(requestCorpId) && requestCorpId != "0";

            SetHeader("authenticationToken", _authHeadersAccessor.GetAuthenticationToken());
            SetHeader("appToken", _authHeadersAccessor.GetAppToken());
            var corpId = shouldUseRequestCorpId ? requestCorpId : _authHeadersAccessor.GetCorpId();
            SetHeader("corpId", corpId);
            SetHeader("contractId", await _authHeadersAccessor.GetContractId().ConfigureAwait(false));
        }




        protected virtual void HandleHttpError(HttpStatusCode statusCode, string? responseMessage = null)
        {
            bool hasAuthToken = !string.IsNullOrEmpty(_authHeadersAccessor?.GetAuthenticationToken());
            bool hasAppToken = !string.IsNullOrEmpty(_authHeadersAccessor?.GetAppToken());

            if (statusCode == HttpStatusCode.Unauthorized)
            {
                string errorMessage = (!hasAuthToken || !hasAppToken)
                    ? "Authentication failed: Required authentication headers are missing."
                    : GetUnauthorizedMessage(responseMessage);

                throw new ExternalApiException(statusCode, errorMessage);
            }

            string defaultErrorMessage = string.IsNullOrWhiteSpace(responseMessage)
                ? GetDefaultErrorMessage(statusCode)
                : responseMessage;

            throw new ExternalApiException(statusCode, defaultErrorMessage);
        }

        private static string GetUnauthorizedMessage(string? responseMessage) =>
            string.IsNullOrWhiteSpace(responseMessage) ? HttpErrorMessages.Unauthorized : responseMessage;

        private static string GetDefaultErrorMessage(HttpStatusCode statusCode)
        {
            return statusCode switch
            {
                HttpStatusCode.BadRequest => HttpErrorMessages.BadRequest,
                HttpStatusCode.Unauthorized => HttpErrorMessages.Unauthorized,
                HttpStatusCode.Forbidden => HttpErrorMessages.Forbidden,
                HttpStatusCode.NotFound => HttpErrorMessages.NotFound,
                HttpStatusCode.InternalServerError => HttpErrorMessages.InternalServerError,
                HttpStatusCode.NotImplemented => HttpErrorMessages.NotImplemented,
                HttpStatusCode.BadGateway => HttpErrorMessages.BadGateway,
                HttpStatusCode.ServiceUnavailable => HttpErrorMessages.ServiceUnavailable,
                _ => "Unexpected error occurred."
            };
        }
    }
}
