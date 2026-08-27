using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BimegozarCodes;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.BimegozarCodes
{
    internal sealed class BimegozarCodesProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<MyBimegozarCodesRequestDto, PartyInquiryByUniqueIdentifierRequest>()
                .Map(dest => dest.NationalCode, src => src.NationalCode)
                .Map(dest => dest.BirthYear, src => src.BirthYear)
                .Map(dest => dest.BirthMonth, src => src.BirthMonth)
                .Map(dest => dest.BirthDay, src => src.BirthDay);

            config.NewConfig<BimegozarCodeOption, BimegozarCodeOptionDto>();

            config.NewConfig<MyBimegozarCodesResponse, MyBimegozarCodesResponseDto>();
        }
    }
}

