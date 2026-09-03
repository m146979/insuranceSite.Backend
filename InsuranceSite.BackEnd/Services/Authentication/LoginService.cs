using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Common.Extensions;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Application.Services.Caching;
using InsuranceSite.BackEnd.Common.Messages;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Login;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Login;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    internal sealed class LoginService : ILoginService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<LoginService> _logger;

        public LoginService(
            IMediator mediator,
            IMapper mapper,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            IHttpContextAccessor httpContextAccessor,
            ILogger<LoginService> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _configuration = configuration;
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public Task<IActionResult> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return LoginCoreAsync(request, cancellationToken);
        }

        private async Task<IActionResult> LoginCoreAsync(LoginRequestDto request, CancellationToken cancellationToken)
        {
            var loginRequest = _mapper.Map<LoginRequest>(request);

            var loginResponse = await _mediator.Send<LoginResponse>(loginRequest, cancellationToken).ConfigureAwait(false);

            if (loginResponse == null || string.IsNullOrEmpty(loginResponse.AuthenticationToken))
            {
                _logger.LogWarning("Login failed for user {Username}", request.Username);
                return new BadRequestObjectResult(new { message = CommonMessages.SomethingWasWrongDuringLoginProcess });
            }

            var needChangePassword = byte.TryParse(loginResponse.NeedChangePassword, out var needChange) ? needChange : (byte?)null;

            // Create JWT token and cache auth data
            var tokenRequest = new TokenRequest
            {
                AuthenticationToken = loginResponse.AuthenticationToken,
                UserName = loginResponse.UserName,
                UserId = loginResponse.UserId,
                AppToken = request.AppToken ?? string.Empty,
                CorpId = null,
                CurrentSessionId = null
            };

            var tokenResponse = await _mediator.Send(tokenRequest, cancellationToken).ConfigureAwait(false);

            // Set JWT cookie
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null && tokenResponse != null)
            {
                var cookieDomain = _configuration["Authentication:CookieDomain"].EmptyToNull();
                var cookieName = _environment.IsDevelopment() ? "JwtToken" : "__Host-JwtToken";
                var sessionLifetime = _configuration.GetValue<int>("Authentication:SessionLifetimeMinutes", 60);
                var expires = DateTime.UtcNow.AddMinutes(sessionLifetime);

                // SECURITY: Auth JWT cookie is HttpOnly=true (never readable by JS) and Secure in
                // non-Development. CSRF is mitigated via the XSRF-TOKEN double-submit check.
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = !_environment.IsDevelopment(),
                    SameSite = _environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                    Expires = expires,
                    Path = "/",
                    IsEssential = true,
                    Domain = cookieDomain
                };

                httpContext.Response.Cookies.Append(cookieName, tokenResponse.Token, cookieOptions);
            }

            var responseDto = new LoginResponseDto
            {
                AuthenticationToken = loginResponse.AuthenticationToken,
                NeedPasswordChange = needChangePassword,
                FarsiName = loginResponse.FarsiName,
                UserId = int.TryParse(loginResponse.UserId, out var userId) ? userId : 0,
                UserName = loginResponse.UserName
            };

            return new OkObjectResult(responseDto);
        }
    }
}

