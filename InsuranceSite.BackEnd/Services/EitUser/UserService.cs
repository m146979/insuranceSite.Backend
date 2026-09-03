using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.UserInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo;
using InsuranceSite.BackEnd.Common.Constants;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers;
using MapsterMapper;
using InsuranceSite.BackEnd.Common.Messages;

using Microsoft.Extensions.Caching.Memory;

namespace InsuranceSite.BackEnd.Application.Services
{
    internal sealed class UserService : IUserService
    {
        private static readonly System.Text.RegularExpressions.Regex s_usernamePattern = new("^[A-Za-z0-9._@-]{1,100}$", System.Text.RegularExpressions.RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));

        private const int MobileLookupParallelism = 10;
        private static readonly MemoryCacheEntryOptions ShortListCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30),
            Size = 10
        };
        private static readonly MemoryCacheEntryOptions ShortFlagCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1),
            Size = 1
        };
        private static readonly MemoryCacheEntryOptions MediumListCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
            Size = 50
        };
        private static readonly MemoryCacheEntryOptions MediumStringCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
            Size = 2
        };
        private static readonly MemoryCacheEntryOptions MobileCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            Size = 2
        };

        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public UserService(IMediator mediator, IMapper mapper, IMemoryCache cache)
        {
            _mediator = mediator;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<CorpUserInfoResponseDto?> GetUserInfoAsync(
            int userId,
            int corpId,
            byte? appInfoId,
            CancellationToken cancellationToken)
        {
            var response = await _mediator.Send<List<CorpUserResponse>>(
                new CorpUserRequest
                {
                    UserId = userId,
                    CorpId = corpId
                },
                cancellationToken).ConfigureAwait(false);

            if (response == null || response.Count == 0)
                return null;

            var appInfoList = await GetCachedAppInfoListAsync(cancellationToken).ConfigureAwait(false);
            if (appInfoList.Count == 0)
                return null;

            var validApps = BuildValidAppDictionary(appInfoList);

            response = response
                .Where(user => user.DeveloperCorp != 0 && validApps.ContainsKey(user.AppInfoId))
                .ToList();

            if (response.Count == 0)
                return null;

            CorpUserResponse? userInfo;
            if (appInfoId.HasValue)
                userInfo = response.FirstOrDefault(r => r.AppInfoId == (int)appInfoId.Value);
            else
                userInfo = response.FirstOrDefault(r => r.IsActive == 1);

            if (userInfo == null)
                return null;

            var corpName = await GetCachedCorpNameAsync(userInfo.DeveloperCorp, cancellationToken).ConfigureAwait(false);

            var userDto = _mapper.Map<CorpUserInfoResponseDto>(userInfo);
            userDto.DeveloperCorpName = corpName!;

            AssignAppInfo(userDto, validApps);
            await AssignCachedMobileNumberAsync(userDto, cancellationToken).ConfigureAwait(false);

            return userDto;
        }

        public async Task<List<CorpUserResponseDto>> GetAllUsersAsync(short corpId, CancellationToken cancellationToken)
        {
            var cacheKey = $"users-{corpId}";
            if (_cache.TryGetValue(cacheKey, out List<CorpUserResponseDto>? cachedUsers))
                return cachedUsers!;

            var usersTask = _mediator.Send<List<CorpUserResponse>>(
                new CorpUsersRequest { CorpId = corpId },
                cancellationToken);

            var appInfoTask = GetCachedAppInfoListAsync(cancellationToken);

            var response = await usersTask.ConfigureAwait(false);
            var appInfoList = await appInfoTask.ConfigureAwait(false);

            if (response == null || response.Count == 0 || appInfoList.Count == 0)
                return [];

            var validApps = BuildValidAppDictionary(appInfoList);

            response = response
                .Where(r => r.DeveloperCorp != 0)
                .Where(r => validApps.ContainsKey(r.AppInfoId))
                .ToList();

            if (response.Count == 0)
                return [];

            var userDtos = _mapper.Map<List<CorpUserResponseDto>>(response);

            var corpName = await GetCachedCorpNameAsync(corpId, cancellationToken).ConfigureAwait(false);

            foreach (var user in userDtos)
            {
                user.CorpName = corpName!;
                AssignAppInfo(user, validApps);
            }

            await AssignCachedMobileNumbersAsync(userDtos, cancellationToken).ConfigureAwait(false);

            _cache.Set(cacheKey, userDtos, ShortListCacheOptions);

            return userDtos;
        }

        public async Task<CorpUserResponse> GetUserInfo(int userId, CancellationToken cancellation)
        {
            var corpUserResponseList = await _mediator.Send<List<CorpUserResponse>>(
                new CorpUserRequest { UserId = userId }, cancellation).ConfigureAwait(false);

            var response = corpUserResponseList
                .FirstOrDefault(r => r.IsActive == 1 && r.AppInfoId == AppConstants.ApiInsightAppId);

            if (response == null)
                throw new BadHttpRequestException(CommonMessages.UserInformationNotFoundInSystem);

            return response;
        }

        public async Task<CorpUserResponse> GetApiUserInfo(int userId, CancellationToken cancellation)
        {
            var corpUserResponseList = await _mediator.Send<List<CorpUserResponse>>(
                new CorpUserRequest { UserId = userId }, cancellation).ConfigureAwait(false);

            var response = corpUserResponseList
                .FirstOrDefault(r => r.IsActive == 1);

            if (response == null)
                throw new BadHttpRequestException(CommonMessages.UserInformationNotFoundInSystem);

            return response;
        }

        public async Task SendPasswordOtpRecovery(string userName, string mobileNumber, CancellationToken cancellationToken)
        {
            await _mediator.Send(
                new SendPasswordRecoveryToUserRequest
                {
                    UserName = userName,
                    MobileNo = mobileNumber
                },
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<List<CorpUserResponseDto>> GetAllUsersBasicInfoAsync(short corpId, CancellationToken cancellationToken)
        {
            var cacheKey = $"usersBasic-{corpId}";
            if (_cache.TryGetValue(cacheKey, out List<CorpUserResponseDto>? cachedUsers))
                return cachedUsers!;

            var usersTask = _mediator.Send<List<CorpUserResponse>>(
                new CorpUsersRequest { CorpId = corpId },
                cancellationToken);

            var appInfoTask = GetCachedAppInfoListAsync(cancellationToken);

            var response = await usersTask.ConfigureAwait(false);
            var appInfoList = await appInfoTask.ConfigureAwait(false);

            if (response == null || response.Count == 0 || appInfoList.Count == 0)
                return [];

            var validApps = BuildValidAppDictionary(appInfoList);

            response = response
                .Where(r => r.DeveloperCorp != 0)
                .Where(r => validApps.ContainsKey(r.AppInfoId))
                .ToList();

            if (response.Count == 0)
                return [];

            var userDtos = _mapper.Map<List<CorpUserResponseDto>>(response);

            foreach (var user in userDtos)
                AssignAppInfo(user, validApps);

            _cache.Set(cacheKey, userDtos, ShortListCacheOptions);

            return userDtos;
        }

        public Task ChangeUserPasswordAsync(ChangePasswordRequestDto request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ChangeUserPasswordCoreAsync(request, cancellationToken);
        }

        private async Task ChangeUserPasswordCoreAsync(ChangePasswordRequestDto request, CancellationToken cancellationToken)
        {
            var command = new ChangePasswordRequest
            {
                OldPassword = request.OldPassword,
                NewPassword = request.NewPassword
            };

            await _mediator.Send(command, cancellationToken).ConfigureAwait(false);
        }

        public Task<CreateUserResponseDto> CreateUserAsync(CreateUserRequestDto request, CancellationToken cancellationToken)
        {
            var command = _mapper.Map<CreateUserRequest>(request);
            return CreateUserCoreAsync(command, cancellationToken);
        }

        private async Task<CreateUserResponseDto> CreateUserCoreAsync(CreateUserRequest command, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send<CreateUserResponse>(command, cancellationToken).ConfigureAwait(false);
            return _mapper.Map<CreateUserResponseDto>(response);
        }

        public Task<List<UserKindResponseDto>> GetUserKindsAsync(UserKindsRequestDto requestDto, CancellationToken cancellationToken)
        {
            var request = _mapper.Map<UserKindsRequest>(requestDto);
            return GetUserKindsCoreAsync(request, cancellationToken);
        }

        private async Task<List<UserKindResponseDto>> GetUserKindsCoreAsync(UserKindsRequest request, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send<List<UserKindResponse>>(request, cancellationToken).ConfigureAwait(false);
            return _mapper.Map<List<UserKindResponseDto>>(response);
        }

        public Task<UserMapSubmissionResponseDto> AddUserMapAsync(int userId, short corpId, UserMapSubmissionRequestDto requestDto, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(requestDto);
            return AddUserMapCoreAsync(userId, corpId, requestDto, cancellationToken);
        }

        private async Task<UserMapSubmissionResponseDto> AddUserMapCoreAsync(int userId, short corpId, UserMapSubmissionRequestDto requestDto, CancellationToken cancellationToken)
        {
            await ValidateCachedUserExistsAsync(userId, cancellationToken).ConfigureAwait(false);

            var request = _mapper.Map<UserMapSubmissionRequest>(requestDto);
            request.ProviderId = corpId;

            var response = await _mediator.Send<UserMapSubmissionResponse>(request, cancellationToken).ConfigureAwait(false);

            // Per WEB-13266 / WEB-28114: After main user map registration, also register a mapping for EITSupport user
            // using the same ProviderUserName / ProviderPassword, IsActive=1, ProviderId = login corp
            await CreateEitSupportUserMapAsync(requestDto, corpId, cancellationToken).ConfigureAwait(false);

            return _mapper.Map<UserMapSubmissionResponseDto>(response);
        }

        private async Task CreateEitSupportUserMapAsync(UserMapSubmissionRequestDto originalRequest, short corpId, CancellationToken cancellationToken)
        {
            var eitSupportApiUserId = await ResolveEitSupportApiUserIdAsync(cancellationToken).ConfigureAwait(false);
            if (!eitSupportApiUserId.HasValue)
                return;

            // Avoid double mapping the same user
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
                // Do not fail the primary operation if the EITSupport secondary mapping fails
            }
        }

        private async Task<int?> ResolveEitSupportApiUserIdAsync(CancellationToken cancellationToken)
        {
            try
            {
                // EIT / Fanavaran support user is registered under corp 0
                const short eitCorpId = 0;
                var users = await _mediator.Send<List<CorpUserResponse>>(
                    new CorpUsersRequest { CorpId = eitCorpId },
                    cancellationToken).ConfigureAwait(false);

                if (users == null || users.Count == 0)
                    return null;

                // Match by known EITSupport identifiers (username may be "EITSupport", "fanavaran", or contain "support")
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

        private async Task UpdateEitSupportUserMapAsync(UserMapUpdateRequestDto originalRequest, short corpId, CancellationToken cancellationToken)
        {
            var eitSupportApiUserId = await ResolveEitSupportApiUserIdAsync(cancellationToken).ConfigureAwait(false);
            if (!eitSupportApiUserId.HasValue)
                return;

            // Use the list service (api/Global/usermap) with UserName for EITSupport + corpid filter
            // to extract the UserMapId for EITSupport in the logged-in company.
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

                // Prefer exact match on APIUserId + ProviderId (corp)
                var supportMap = maps.FirstOrDefault(m =>
                    m.ProviderId == corpId &&
                    m.APIUserId == eitSupportApiUserId.Value);

                // Fallback: any for the corp if APIUserId not matched yet (e.g. username lookup)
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
                // Secondary EITSupport update should not fail the main operation
            }
        }

        public Task<UserMapUpdateResponseDto> UpdateUserMapAsync(int userId, int userMapId, short corpId, UserMapUpdateRequestDto requestDto, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(requestDto);
            return UpdateUserMapCoreAsync(userId, userMapId, corpId, requestDto, cancellationToken);
        }

        private async Task<UserMapUpdateResponseDto> UpdateUserMapCoreAsync(int userId, int userMapId, short corpId, UserMapUpdateRequestDto requestDto, CancellationToken cancellationToken)
        {
            await ValidateCachedUserExistsAsync(userId, cancellationToken).ConfigureAwait(false);

            var request = _mapper.Map<UserMapUpdateRequest>(requestDto);
            request.UserMapId = userMapId;
            request.CorpId = corpId;

            var response = await _mediator.Send<UserMapUpdateResponse>(request, cancellationToken).ConfigureAwait(false);

            // Per WEB-13266 / WEB-28114: After successful main edit, also edit the EITSupport mapping
            // Find its UserMapId via list for EITSupport in the login company, then update password + IsActive
            await UpdateEitSupportUserMapAsync(requestDto, corpId, cancellationToken).ConfigureAwait(false);

            return _mapper.Map<UserMapUpdateResponseDto>(response);
        }

        public async Task<List<UserMapBaseResponseDto>> GetUserMapsAsync(int userId, string userName, short corpId, CancellationToken cancellationToken)
        {
            await ValidateCachedUserExistsAsync(userId, cancellationToken).ConfigureAwait(false);

            var request = new UserMapGetRequest { UserName = userName };
            var result = await _mediator.Send<List<UserMapBaseResponse>>(request, cancellationToken).ConfigureAwait(false);

            // Only return mappings related to the logged-in insurance company (ProviderId == corpId)
            var filtered = result?
                .Where(m => m.ProviderId == corpId)
                .ToList() ?? [];

            return _mapper.Map<List<UserMapBaseResponseDto>>(filtered);
        }

        private async Task ValidateCachedUserExistsAsync(int userId, CancellationToken cancellationToken)
        {
            var cacheKey = $"userExists-{userId}";

            if (_cache.TryGetValue(cacheKey, out bool exists) && exists)
                return;

            var response = await _mediator.Send<List<CorpUserResponse>>(
                new CorpUserRequest { UserId = userId },
                cancellationToken).ConfigureAwait(false);

            if (response == null || response.Count == 0)
                throw new InvalidOperationException(CommonMessages.UserNotFoundOnInsuranceCorp);

            _cache.Set(cacheKey, true, ShortFlagCacheOptions);
        }

        private async Task<List<ProviderAppBaseInfoResponse>> GetCachedAppInfoListAsync(CancellationToken cancellationToken)
        {
            var cacheKey = "appInfoList";

            if (_cache.TryGetValue(cacheKey, out List<ProviderAppBaseInfoResponse>? list))
                return list!;

            list = await _mediator.Send<List<ProviderAppBaseInfoResponse>>(
                new ProviderAppBaseInfoRequest(),
                cancellationToken).ConfigureAwait(false);

            list = list?
                .Where(a => a.DeveloperCorp != 0)
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .ToList() ?? [];

            _cache.Set(cacheKey, list, MediumListCacheOptions);

            return list;
        }

        private static Dictionary<int, ProviderAppBaseInfoResponse> BuildValidAppDictionary(List<ProviderAppBaseInfoResponse> appInfoList)
        {
            return appInfoList
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .ToDictionary(a => a.Id, a => a);
        }

        private static void AssignAppInfo(
            CorpUserResponseDto user,
            Dictionary<int, ProviderAppBaseInfoResponse> validApps)
        {
            if (validApps.TryGetValue(user.AppInfoId, out var app))
                user.AppInfoName = app.Caption;
        }

        private async Task<string?> GetCachedCorpNameAsync(int corpId, CancellationToken cancellationToken)
        {
            var cacheKey = $"corpName-{corpId}";

            if (_cache.TryGetValue(cacheKey, out string? name))
                return name;

            var query = new GetDeveloperCorpsRequest { CorpId = corpId };
            query.CustomFilter = c => c.Id == corpId;

            var response = await _mediator.Send<List<DeveloperCorpApiResponse>>(query, cancellationToken).ConfigureAwait(false);

            name = response?.FirstOrDefault()?.Title!;

            _cache.Set(cacheKey, name, MediumStringCacheOptions);

            return name;
        }

        private async Task AssignCachedMobileNumbersAsync(
            List<CorpUserResponseDto> users,
            CancellationToken cancellationToken)
        {
            using var semaphore = new SemaphoreSlim(MobileLookupParallelism);

            var tasks = users.Select(async user =>
            {
                await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    await AssignCachedMobileNumberAsync(user, cancellationToken).ConfigureAwait(false);
                }
                finally
                {
                    semaphore.Release();
                }
            });

            try
            {
                await Task.WhenAll(tasks).ConfigureAwait(false);
            }
            catch (Exception)
            {
                // Aggregation is best-effort; individual failures are logged downstream.
            }
        }

        private async Task AssignCachedMobileNumberAsync(CorpUserResponseDto user, CancellationToken cancellationToken)
        {
            var cacheKey = $"mobile-{user.UserName}";

            if (_cache.TryGetValue(cacheKey, out string? mobile))
            {
                user.MobileNo = mobile;
                return;
            }

            var request = new CoveredUserMobileNoRequest { UserName = user.UserName };

            try
            {
                var response = await _mediator.Send<CoveredUserMobileNoResponse>(request, cancellationToken).ConfigureAwait(false);
                user.MobileNo = response.CoveredMobileNo;

                _cache.Set(cacheKey, user.MobileNo, MobileCacheOptions);
            }
            catch
            {
                user.MobileNo = null;
            }
        }

        public async Task SendOtpToUserAsync(SendOtpRequestDto request, CancellationToken cancellationToken)
        {
            var sendOtpRequest = new SendOtpToUserRequest
            {
                UserName = request.UserName,
                CellPhoneNumber = request.CellPhoneNumber
            };
            await _mediator.Send(sendOtpRequest, cancellationToken).ConfigureAwait(false);
        }

        public Task<UserEditResponse> VerifyOtpAndUpdateUserAsync(UserUpdateWithOtpDto request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var hasPhoneNumber = !string.IsNullOrWhiteSpace(request.UpdateInfo?.CellphoneNumber);
            var hasEmail = !string.IsNullOrWhiteSpace(request.UpdateInfo?.EmailAddress);
            var hasOtp = !string.IsNullOrWhiteSpace(request.OtpCodeToVerify);

            if (!hasPhoneNumber && !hasEmail)
                throw new ArgumentException("حداقل یکی از شماره تلفن همراه یا نشانی ایمیل را وارد کنید.");

            if (hasPhoneNumber && !hasOtp)
                throw new ArgumentException("کد تأیید برای تغییر شماره تلفن همراه الزامی است.");

            return VerifyOtpAndUpdateUserCoreAsync(request, cancellationToken);
        }

        private async Task<UserEditResponse> VerifyOtpAndUpdateUserCoreAsync(UserUpdateWithOtpDto request, CancellationToken cancellationToken)
        {
            var verifyRequest = new VerifyUserOtpCodeRequest
            {
                UserName = request.UserName,
                OtpCodeToVerify = request.OtpCodeToVerify
            };

            var verificationResult = await _mediator.Send<VerifyUserOtpCodeResponse>(verifyRequest, cancellationToken).ConfigureAwait(false);

            if (!verificationResult.Value)
                throw new ArgumentException(CommonMessages.OtpIsNotValid);

            var editRequest = new UserEditRequest
            {
                UserName = request.UserName,
                CellphoneNumber = request.UpdateInfo?.CellphoneNumber ?? "",
                EmailAddress = request.UpdateInfo?.EmailAddress ?? ""
            };

            return await _mediator.Send<UserEditResponse>(editRequest, cancellationToken).ConfigureAwait(false);
        }

        public Task<List<SessionResponseDto>> GetAuthenticationLogHistoryAsync(string username, CancellationToken cancellationToken)
        {
            // Username is interpolated into an OData $filter sent to the upstream API.
            // Restrict to safe characters to prevent OData/SQL injection via the expression.
            if (string.IsNullOrWhiteSpace(username) ||
                !s_usernamePattern.IsMatch(username))
            {
                throw new ArgumentException("نام کاربری نامعتبر است.");
            }

            return GetAuthenticationLogHistoryCoreAsync(username, cancellationToken);
        }

        private async Task<List<SessionResponseDto>> GetAuthenticationLogHistoryCoreAsync(string username, CancellationToken cancellationToken)
        {
            var request = new GetSessionsODataRequest
            {
                Filter = $"UserName eq '{username}' and ClientAppinfo eq {AppConstants.ApiInsightAppId}",
                OrderBy = "LoginTime desc"
            };

            var response = await _mediator.Send<List<SessionResponse>>(request, cancellationToken).ConfigureAwait(false);

            return _mapper.Map<List<SessionResponseDto>>(response);
        }
    }
}
