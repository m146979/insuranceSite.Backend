using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers;

namespace InsuranceSite.BackEnd.Application.Services
{
    internal interface IHealthCareFacilityUserService
    {
        Task SendPasswordRecoveryTokenAsync(int mcCorpId, int mcId, int userId, string userName, CancellationToken cancellationToken);
        Task<UserMapSubmissionResponseDto> AddUserMapAsync(int mcCorpId, int mcId, int userId, UserMapSubmissionRequestDto requestDto, CancellationToken cancellationToken);
        Task<UserMapUpdateResponseDto> UpdateUserMapAsync(int mcCorpId, int mcId, int userId, int userMapId, UserMapUpdateRequestDto requestDto, CancellationToken cancellationToken);
        Task<List<UserMapBaseResponseDto>> GetUserMapsAsync(int mcCorpId, int mcId, int userId, string userName, CancellationToken cancellationToken);
    }
}

