using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;


namespace InsuranceSite.BackEnd.Services.EitUser
{
    public interface IUserService
    {
        Task<CorpUserInfoResponseDto?> GetUserInfoAsync(
            int userId,
            int corpId,
            byte? appInfoId,
            CancellationToken cancellationToken);
        Task<List<CorpUserResponseDto>> GetAllUsersAsync(short corpId, CancellationToken cancellationToken);
        Task ChangeUserPasswordAsync(ChangePasswordRequestDto request, CancellationToken cancellationToken);
        Task<CreateUserResponseDto> CreateUserAsync(CreateUserRequestDto request, CancellationToken cancellationToken);
        Task<List<UserKindResponseDto>> GetUserKindsAsync(UserKindsRequestDto requestDto, CancellationToken cancellationToken);
        Task<UserMapSubmissionResponseDto> AddUserMapAsync(int userId, short corpId, UserMapSubmissionRequestDto requestDto, CancellationToken cancellationToken);
        Task<UserMapUpdateResponseDto> UpdateUserMapAsync(int userId, int userMapId, short corpId, UserMapUpdateRequestDto requestDto, CancellationToken cancellationToken);
        Task<List<UserMapBaseResponseDto>> GetUserMapsAsync(int userId, string userName, short corpId, CancellationToken cancellationToken);
        Task<List<CorpUserResponseDto>> GetAllUsersBasicInfoAsync(short corpId, CancellationToken cancellationToken);
        Task SendOtpToUserAsync(SendOtpRequestDto request, CancellationToken cancellationToken);
        Task<UserEditResponse> VerifyOtpAndUpdateUserAsync(UserUpdateWithOtpDto request, CancellationToken cancellationToken);
        Task<List<SessionResponseDto>> GetAuthenticationLogHistoryAsync(string username, CancellationToken cancellationToken);
        Task<CorpUserResponse> GetUserInfo(int userId, CancellationToken cancellation);
        Task SendPasswordOtpRecovery(string userName, string mobileNumber, CancellationToken cancellationToken);
        Task<CorpUserResponse> GetApiUserInfo(int userId, CancellationToken cancellation);
    }

}
