using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using MapsterMapper;
using InsuranceSite.BackEnd.Common.Messages;


namespace InsuranceSite.BackEnd.Application.Services
{
    internal class HealthCareFacilityUserService : IHealthCareFacilityUserService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public HealthCareFacilityUserService(IMediator mediator, IMapper mapper)
        {
            ArgumentNullException.ThrowIfNull(mediator);
            _mediator = mediator;
            ArgumentNullException.ThrowIfNull(mapper);
            _mapper = mapper;
        }

        public async Task SendPasswordRecoveryTokenAsync(int mcCorpId, int mcId, int userId, string userName, CancellationToken cancellationToken)
        {
            var user = await GetAndValidateUserAsync(mcCorpId, mcId, userId, cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(user.CellphoneNumber))
            {
                throw new BadHttpRequestException("شماره تلفن همراه کاربر ثبت نشده است.");
            }
            await _mediator.Send(new SendPasswordRecoveryToUserRequest
            {
                UserName = userName,
                MobileNo = user.CellphoneNumber
            }, cancellationToken).ConfigureAwait(false);
        }

        public Task<UserMapSubmissionResponseDto> AddUserMapAsync(int mcCorpId, int mcId, int userId, UserMapSubmissionRequestDto requestDto, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(requestDto);
            return AddUserMapCoreAsync(mcCorpId, mcId, userId, requestDto, cancellationToken);
        }

        private async Task<UserMapSubmissionResponseDto> AddUserMapCoreAsync(int mcCorpId, int mcId, int userId, UserMapSubmissionRequestDto requestDto, CancellationToken cancellationToken)
        {
            await ValidateUserExistsAsync(mcCorpId, mcId, userId, cancellationToken).ConfigureAwait(false);

            var request = _mapper.Map<UserMapSubmissionRequest>(requestDto);
            request.ProviderId = (short)mcCorpId;

            var response = await _mediator.Send<UserMapSubmissionResponse>(request, cancellationToken).ConfigureAwait(false);

            // Per WEB-13266 / WEB-28114: also create mapping for EITSupport (applies to medical center users too)
            await CreateEitSupportUserMapAsync(requestDto, (short)mcCorpId, cancellationToken).ConfigureAwait(false);

            return _mapper.Map<UserMapSubmissionResponseDto>(response);
        }

        public Task<UserMapUpdateResponseDto> UpdateUserMapAsync(int mcCorpId, int mcId, int userId, int userMapId, UserMapUpdateRequestDto requestDto, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(requestDto);
            return UpdateUserMapCoreAsync(mcCorpId, mcId, userId, userMapId, requestDto, cancellationToken);
        }

        private async Task<UserMapUpdateResponseDto> UpdateUserMapCoreAsync(int mcCorpId, int mcId, int userId, int userMapId, UserMapUpdateRequestDto requestDto, CancellationToken cancellationToken)
        {
            await ValidateUserExistsAsync(mcCorpId, mcId, userId, cancellationToken).ConfigureAwait(false);

            var request = _mapper.Map<UserMapUpdateRequest>(requestDto);
            request.UserMapId = userMapId;
            request.CorpId = (short)mcCorpId;

            var response = await _mediator.Send<UserMapUpdateResponse>(request, cancellationToken).ConfigureAwait(false);

            // Per WEB-13266 / WEB-28114: also update EITSupport mapping after successful main edit (for medical center too)
            await UpdateEitSupportUserMapAsync(requestDto, (short)mcCorpId, cancellationToken).ConfigureAwait(false);

            return _mapper.Map<UserMapUpdateResponseDto>(response);
        }

        public async Task<List<UserMapBaseResponseDto>> GetUserMapsAsync(int mcCorpId, int mcId, int userId, string userName, CancellationToken cancellationToken)
        {
            await ValidateUserExistsAsync(mcCorpId, mcId, userId, cancellationToken).ConfigureAwait(false);

            var request = new UserMapGetRequest { UserName = userName, CorpId = (short)mcCorpId };
            var result = await _mediator.Send<List<UserMapBaseResponse>>(request, cancellationToken).ConfigureAwait(false);

            // Only return mappings related to the logged-in insurance company (ProviderId == mcCorpId)
            var filtered = result?
                .Where(m => m.ProviderId == (short)mcCorpId)
                .ToList() ?? [];

            return _mapper.Map<List<UserMapBaseResponseDto>>(filtered);
        }

        private async Task ValidateUserExistsAsync(int mcCorpId, int mcId, int userId, CancellationToken cancellationToken)
        {
            await GetAndValidateUserAsync(mcCorpId, mcId, userId, cancellationToken).ConfigureAwait(false);
        }

        private async Task<HealthCareFacilityUserResponse> GetAndValidateUserAsync(int mcCorpId, int mcId, int userId, CancellationToken cancellationToken)
        {
            var request = new HealthCareFacilityUsersRequest(mcCorpId, mcId);
            var users = await _mediator.Send<List<HealthCareFacilityUserResponse>>(request, cancellationToken).ConfigureAwait(false);

            var user = users?.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                throw new BadHttpRequestException(CommonMessages.UserNotFoundOnInsuranceCorp);
            }

            return user;
        }

        private async Task CreateEitSupportUserMapAsync(UserMapSubmissionRequestDto originalRequest, short corpId, CancellationToken cancellationToken)
        {
            var eitSupportApiUserId = await ResolveEitSupportApiUserIdAsync(cancellationToken).ConfigureAwait(false);
            if (!eitSupportApiUserId.HasValue)
                return;

            if (eitSupportApiUserId.Value == originalRequest.APIUserId)
                return;

            var supportRequest = new UserMapSubmissionRequest
            {
                APIUserId = eitSupportApiUserId.Value,
                ProviderId = corpId,
                ProviderUserName = originalRequest.ProviderUserName,
                ProviderPassword = originalRequest.ProviderPassword,
                IsActive = 1
            };

            try
            {
                await _mediator.Send<UserMapSubmissionResponse>(supportRequest, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                // Secondary mapping failure should not affect primary result
            }
        }

        private async Task UpdateEitSupportUserMapAsync(UserMapUpdateRequestDto originalRequest, short corpId, CancellationToken cancellationToken)
        {
            var eitSupportApiUserId = await ResolveEitSupportApiUserIdAsync(cancellationToken).ConfigureAwait(false);
            if (!eitSupportApiUserId.HasValue)
                return;

            const string supportUserName = "EITSupport";
            try
            {
                var listRequest = new UserMapGetRequest
                {
                    UserName = supportUserName,
                    CorpId = corpId
                };

                var tmpAwait = await _mediator.Send<List<UserMapBaseResponse>>(listRequest, cancellationToken).ConfigureAwait(false) ?? [];
                var maps = tmpAwait;

                var supportMap = maps.FirstOrDefault(m =>
                    m.ProviderId == corpId &&
                    m.APIUserId == eitSupportApiUserId.Value);

                supportMap ??= maps.FirstOrDefault(m => m.ProviderId == corpId);

                if (supportMap == null)
                    return;

                var updateReq = new UserMapUpdateRequest
                {
                    UserMapId = supportMap.Id,
                    ProviderPassword = originalRequest.ProviderPassword ?? string.Empty,
                    IsActive = originalRequest.IsActive
                };
                updateReq.CorpId = corpId;

                await _mediator.Send<UserMapUpdateResponse>(updateReq, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                // ignore secondary failure
            }
        }

        private async Task<int?> ResolveEitSupportApiUserIdAsync(CancellationToken cancellationToken)
        {
            try
            {
                // EITSupport API user lives under the EIT/Fanavaran corp (0)
                const short eitCorpId = 0;
                var users = await _mediator.Send<List<CorpUserResponse>>(
                    new CorpUsersRequest { CorpId = eitCorpId },
                    cancellationToken).ConfigureAwait(false);

                if (users == null || users.Count == 0)
                    return null;

                var supportUser = users.FirstOrDefault(u =>
                    string.Equals(u.UserName, "EITSupport", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(u.UserName, "fanavaran", StringComparison.OrdinalIgnoreCase) ||
                    (u.UserName?.Contains("support", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (u.UserName?.Contains("پشتیبان", StringComparison.OrdinalIgnoreCase) ?? false));

                return supportUser?.UserId;
            }
            catch
            {
                return null;
            }
        }
    }
}
