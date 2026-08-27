using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.EitUsers
{
    internal sealed class EitUsersProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<CoveredUserMobileNoRequestDto, CoveredUserMobileNoRequest>().TwoWays();
            config.NewConfig<CoveredUserMobileNoResponseDto, CoveredUserMobileNoResponseDto>().TwoWays();
            config.NewConfig<CorpUserInfoResponseDto, CorpUserResponse>().TwoWays();
            config.NewConfig<CorpUserResponseDto, CorpUserResponse>().TwoWays();
            config.NewConfig<ChangePasswordRequestDto, ChangePasswordRequest>().TwoWays();

            config.NewConfig<CreateUserRequestDto, CreateUserRequest>()
                .Map(dest => dest.UserPassword, src => src.Password);

            config.NewConfig<CreateUserRequest, CreateUserRequestDto>()
                .Map(dest => dest.Password, src => src.UserPassword);

            config.NewConfig<CreateUserResponse, CreateUserResponseDto>().TwoWays();

            config.NewConfig<UserKindsRequestDto, UserKindsRequest>().TwoWays();
            config.NewConfig<UserKindResponseDto, UserKindResponse>().TwoWays();
            config.NewConfig<RoleFeaturePermissionDto, RoleFeaturePermission>().TwoWays();

            config.NewConfig<UserMapSubmissionRequestDto, UserMapSubmissionRequest>().TwoWays();
            config.NewConfig<UserMapUpdateRequestDto, UserMapUpdateRequest>().TwoWays();
            config.NewConfig<UserMapBaseResponseDto, UserMapBaseResponse>().TwoWays();
            config.NewConfig<UserMapSubmissionResponseDto, UserMapSubmissionResponse>().TwoWays();
            config.NewConfig<UserMapUpdateResponseDto, UserMapUpdateResponse>().TwoWays();
            config.NewConfig<SessionResponse, SessionResponseDto>().TwoWays();
        }
    }
}
