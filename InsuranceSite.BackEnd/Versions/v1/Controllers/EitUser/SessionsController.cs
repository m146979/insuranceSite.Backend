using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;

using InsuranceSite.BackEnd.Common.Constants;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using MapsterMapper;
using InsuranceSite.BackEnd.Common.Exceptions;
using InsuranceSite.BackEnd.Application.Services.Authentication;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Api.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    internal class SessionsController : EitBaseController
    {
        private new readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;

        public SessionsController(IMediator mediator, IMapper mapper, ICurrentUserService currentUserService) : base(mediator, mapper)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
        }

        [HttpGet("active")]
        public async Task<ActionResult<List<SessionResponse>>> GetActiveSessions(
            [FromQuery] string filter = null!,
            [FromQuery] int? top = null,
            [FromQuery] int? skip = null,
            [FromQuery] string orderBy = null!,
            CancellationToken cancellationToken = default)
        {
            var sessions = await GetFilteredSessionsAsync(filter, top, skip, orderBy, cancellationToken).ConfigureAwait(false);
            var activeSessions = sessions.Where(IsActiveSession).ToList();
            return Ok(activeSessions);
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<SessionResponse>>> GetAllSessions(
            [FromQuery] string filter = null!,
            [FromQuery] int? top = null,
            [FromQuery] int? skip = null,
            [FromQuery] string orderBy = null!,
            CancellationToken cancellationToken = default)
        {
            var sessions = await GetFilteredSessionsAsync(filter, top, skip, orderBy, cancellationToken).ConfigureAwait(false);
            return Ok(sessions);
        }

        [HttpDelete("{sessionId}")]
        public async Task<ActionResult<BaseBooleanResponse>> TerminateSession(
            int sessionId,
            CancellationToken cancellationToken = default)
        {
            var session = await GetSessionByIdAsync(sessionId, cancellationToken).ConfigureAwait(false);

            if (session == null)
            {
                throw new NotFoundException($"Ù†Ø´Ø³Øª Ø¨Ø§ Ø´Ù†Ø§Ø³Ù‡ {sessionId} ÛŒØ§ÙØª Ù†Ø´Ø¯.");
            }

            if (!IsCurrentUserOwner(session))
            {
                throw new ValidationException("Ø§Ù…Ú©Ø§Ù† Ù¾Ø§ÛŒØ§Ù† Ø¯Ø§Ø¯Ù† Ø¨Ù‡ Ù†Ø´Ø³Øª Ø³Ø§ÛŒØ± Ú©Ø§Ø±Ø¨Ø±Ø§Ù† ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯.");
            }

            if (IsCurrentUserSession(session))
            {
                throw new ValidationException("Ø§Ù…Ú©Ø§Ù† Ù¾Ø§ÛŒØ§Ù† Ø¯Ø§Ø¯Ù† Ø¨Ù‡ Ù†Ø´Ø³Øª Ø¬Ø§Ø±ÛŒ ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯.");
            }

            var result = await TerminateSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }

        [HttpGet("{sessionId}")]
        public async Task<ActionResult<SessionResponse>> GetSessionById(
            int sessionId,
            CancellationToken cancellationToken = default)
        {
            var session = await GetSessionByIdAsync(sessionId, cancellationToken).ConfigureAwait(false);

            if (session == null)
            {
                throw new NotFoundException($"Ù†Ø´Ø³Øª Ø¨Ø§ Ø´Ù†Ø§Ø³Ù‡ {sessionId} ÛŒØ§ÙØª Ù†Ø´Ø¯.");
            }

            if (!IsCurrentUserOwner(session))
            {
                throw new ValidationException("Ø¯Ø³ØªØ±Ø³ÛŒ Ø¨Ù‡ Ø§ÛŒÙ† Ù†Ø´Ø³Øª Ø¨Ø±Ø§ÛŒ Ø´Ù…Ø§ Ø§Ù…Ú©Ø§Ù†â€ŒÙ¾Ø°ÛŒØ± Ù†ÛŒØ³Øª.");
            }

            return Ok(session);
        }

        [HttpDelete]
        public async Task<ActionResult<BaseBooleanResponse>> TerminateAllCurrentUserSessions(
            CancellationToken cancellationToken = default)
        {
            var allSessions = await GetAllUserSessionsAsync(cancellationToken).ConfigureAwait(false);

            var sessionsToTerminate = allSessions
                .Where(IsActiveSession)
                .Where(s => !IsCurrentUserSession(s))
                .ToList();

            if (sessionsToTerminate.Count != 0)
            {
                return Ok(new BaseBooleanResponse { Value = true });
            }

            var allSuccessful = await TerminateMultipleSessionsAsync(sessionsToTerminate, cancellationToken).ConfigureAwait(false);
            return Ok(new BaseBooleanResponse { Value = allSuccessful });
        }

        #region Private Methods

        private async Task<List<SessionResponse>> GetFilteredSessionsAsync(
            string filter,
            int? top,
            int? skip,
            string orderBy,
            CancellationToken cancellationToken)
        {
            var query = new GetSessionsODataRequest
            {
                Filter = SanitizeODataExpression(filter),
                Top = top,
                Skip = skip,
                OrderBy = SanitizeODataExpression(orderBy)
            };

            var result = await _mediator.Send<List<SessionResponse>>(query, cancellationToken).ConfigureAwait(false);

            return result
                .Where(IsApiInsightApp)
                .Where(IsCurrentUserOwner)
                .ToList();
        }

        private async Task<List<SessionResponse>> GetAllUserSessionsAsync(CancellationToken cancellationToken)
        {
            var query = new GetSessionsODataRequest();
            var result = await _mediator.Send<List<SessionResponse>>(query, cancellationToken).ConfigureAwait(false);

            return result
                .Where(IsApiInsightApp)
                .Where(IsCurrentUserOwner)
                .ToList();
        }

        private async Task<SessionResponse> GetSessionByIdAsync(int sessionId, CancellationToken cancellationToken)
        {
            var query = new GetSessionsODataRequest
            {
                Filter = $"Id eq {sessionId}"
            };

            var result = await _mediator.Send<List<SessionResponse>>(query, cancellationToken).ConfigureAwait(false);
            var session = result?.FirstOrDefault();

            return session != null && IsApiInsightApp(session) ? session : null!;
        }

        private async Task<BaseBooleanResponse> TerminateSessionAsync(int sessionId, CancellationToken cancellationToken)
        {
            var command = new TerminateSessionRequest
            {
                SessionId = sessionId
            };

            return await _mediator.Send<BaseBooleanResponse>(command, cancellationToken).ConfigureAwait(false);
        }

        private async Task<bool> TerminateMultipleSessionsAsync(
            IEnumerable<SessionResponse> sessions,
            CancellationToken cancellationToken)
        {
            var results = new List<bool>();

            foreach (var session in sessions)
            {
                try
                {
                    var result = await TerminateSessionAsync(session.Id, cancellationToken).ConfigureAwait(false);
                    results.Add(result?.Value ?? false);
                }
                catch (ExternalApiException ex) when (IsCurrentSessionTerminateError(ex))
                {
                    results.Add(true);
                }
            }

            return results.Count > 0 && results.All(r => r);
        }

        private static bool IsActiveSession(SessionResponse session)
        {
            return session.LogoutTime == null;
        }

        private static bool IsApiInsightApp(SessionResponse session)
        {
            return session.ClientAppInfo == AppConstants.ApiInsightAppId;
        }

        private bool IsCurrentUserOwner(SessionResponse session)
        {
            return !string.IsNullOrWhiteSpace(session.UserName) &&
                   !string.IsNullOrWhiteSpace(_currentUserService.User.Data.UserName) &&
                   session.UserName.Equals(_currentUserService.User.Data.UserName, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsCurrentUserSession(SessionResponse session)
        {
            return _currentUserService.CurrentSessionId.HasValue &&
                   session.Id == _currentUserService.CurrentSessionId.Value;
        }



        private static bool IsCurrentSessionTerminateError(ExternalApiException exception)
        {
            return exception.Message.Contains(
                "Ø§Ù…Ú©Ø§Ù† Ù¾Ø§ÛŒØ§Ù† Ø¯Ø§Ø¯Ù† Ø¨Ù‡ Ù†Ø´Ø³Øª Ø¬Ø§Ø±ÛŒ ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯.",
                StringComparison.OrdinalIgnoreCase);
        }





        /// <summary>
        /// Rejects obvious OData/SQL injection payloads before the expression is forwarded
        /// to the upstream ApiManager as a $filter/$orderby value.
        /// </summary>
        private static string SanitizeODataExpression(string? expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return string.Empty;

            if (expression.Length > 500)
                throw new ValidationException("OData filter expression is too long.");

            if (expression.IndexOf(';', StringComparison.Ordinal) >= 0 ||
                expression.Contains("--", StringComparison.Ordinal) ||
                expression.Contains("/*", StringComparison.Ordinal) ||
                expression.Contains("*/", StringComparison.Ordinal) ||
                expression.Contains("%00", StringComparison.Ordinal) ||
                expression.Contains("xp_", StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException("OData filter expression contains unsupported characters.");
            }

            return expression;
        }

        #endregion
    }
}

