using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Login;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Login;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Login
{
    internal class LoginProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<LoginRequest, LoginRequestDto>().TwoWays();

            config.NewConfig<LoginResponseDto, LoginResponse>()
                .Map(dest => dest.UserId, src => src.UserId.ToString(CultureInfo.InvariantCulture))
                .Map(dest => dest.NeedChangePassword, src => src.NeedPasswordChange.HasValue ? src.NeedPasswordChange.Value.ToString(CultureInfo.InvariantCulture) : string.Empty);

            config.NewConfig<LoginResponse, LoginResponseDto>()
                .Map(dest => dest.UserId, src => SafeToInt(src.UserId))
                .Map(dest => dest.NeedPasswordChange, src => SafeToNullableByte(src.NeedChangePassword));
        }

        private static int SafeToInt(string? value)
        {
            return int.TryParse(value, out var result) ? result : 0;
        }

        private static byte? SafeToNullableByte(string? value)
        {
            return byte.TryParse(value, out var result) ? result : null;
        }
    }
}
