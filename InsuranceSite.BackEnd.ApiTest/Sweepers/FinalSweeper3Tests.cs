using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Services.Authentication;
using InsuranceSite.BackEnd.Services.Fiscal;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BimegozarCodes;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Fiscal.PremiumInstallment;

using MapsterMapper;
using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Sweepers
{
    public class FinalSweeper3Tests
    {
        // ---------- BimegozarCodeService ----------
        [Fact]
        public async Task BimegozarCodeService_Success_ReturnsOk()
        {
            var mediator = new Mock<IMediator>();
            var mapper = new Mock<IMapper>();
            var requestDto = new MyBimegozarCodesRequestDto();
            mapper.Setup(m => m.Map<PartyInquiryByUniqueIdentifierRequest>(requestDto))
                .Returns(new PartyInquiryByUniqueIdentifierRequest());
            mediator.Setup(m => m.Send<MyBimegozarCodesResponse>(It.IsAny<MyBimegozarCodesRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new MyBimegozarCodesResponse());
            mapper.Setup(m => m.Map<MyBimegozarCodesResponseDto>(It.IsAny<MyBimegozarCodesResponse>()))
                .Returns(new MyBimegozarCodesResponseDto());

            var sut = new BimegozarCodeService(mediator.Object, mapper.Object, NullLogger<BimegozarCodeService>.Instance);
            var result = await sut.GetMyBimegozarCodesAsync(requestDto, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task BimegozarCodeService_NullResponse_ReturnsBadRequest()
        {
            var mediator = new Mock<IMediator>();
            var mapper = new Mock<IMapper>();
            mapper.Setup(m => m.Map<PartyInquiryByUniqueIdentifierRequest>(It.IsAny<MyBimegozarCodesRequestDto>()))
                .Returns(new PartyInquiryByUniqueIdentifierRequest());
            mediator.Setup(m => m.Send<MyBimegozarCodesResponse>(It.IsAny<MyBimegozarCodesRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((MyBimegozarCodesResponse)null!);

            var sut = new BimegozarCodeService(mediator.Object, mapper.Object, NullLogger<BimegozarCodeService>.Instance);
            var result = await sut.GetMyBimegozarCodesAsync(new MyBimegozarCodesRequestDto(), CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // ---------- PremiumInstallmentService ----------
        [Fact]
        public async Task PremiumInstallmentService_Success_ReturnsOk()
        {
            var mediator = new Mock<IMediator>();
            var mapper = new Mock<IMapper>();
            var requestDto = new PremiumInstallmentListRequestDto();
            mapper.Setup(m => m.Map<PremiumInstallmentListRequest>(requestDto))
                .Returns(new PremiumInstallmentListRequest());
            mediator.Setup(m => m.Send<List<PremiumInstallmentResponse>>(It.IsAny<PremiumInstallmentListRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);
            mapper.Setup(m => m.Map<List<PremiumInstallmentResponseDto>>(It.IsAny<List<PremiumInstallmentResponse>>()))
                .Returns([]);

            var sut = new PremiumInstallmentService(mediator.Object, mapper.Object, NullLogger<PremiumInstallmentService>.Instance);
            var result = await sut.GetPremiumInstallmentsAsync(requestDto, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task PremiumInstallmentService_NullResponse_ReturnsBadRequest()
        {
            var mediator = new Mock<IMediator>();
            var mapper = new Mock<IMapper>();
            mapper.Setup(m => m.Map<PremiumInstallmentListRequest>(It.IsAny<PremiumInstallmentListRequestDto>()))
                .Returns(new PremiumInstallmentListRequest());
            mediator.Setup(m => m.Send<List<PremiumInstallmentResponse>>(It.IsAny<PremiumInstallmentListRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((List<PremiumInstallmentResponse>)null!);

            var sut = new PremiumInstallmentService(mediator.Object, mapper.Object, NullLogger<PremiumInstallmentService>.Instance);
            var result = await sut.GetPremiumInstallmentsAsync(new PremiumInstallmentListRequestDto(), CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // ---------- DTO direct touches (types the generic sweeper could not construct) ----------
        [Fact]
        public void GlobalInsuranceCorpsResponse_PropertiesTouch()
        {
            var response = new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps.GlobalInsuranceCorpsResponse
            {
                Id = 1,
                Name = "n",
                Title = "t",
                Type = 2,
                IsActive = 3,
                IsAPIConsumer = true,
                IsAPIProvider = false,
                hasMcpreauth = (byte)1
            };

            Assert.Equal(1, response.Id);
            Assert.Equal("n", response.Name);
            Assert.Equal("t", response.Title);
            Assert.Equal(2, response.Type);
            Assert.Equal(3, response.IsActive);
            Assert.True(response.IsAPIConsumer);
            Assert.False(response.IsAPIProvider);
            Assert.Equal((byte)1, response.hasMcpreauth);
            Assert.NotNull(response.CorpApiVerList);

            var apiVer = new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps.CorpApiVer
            {
                CorpId = 1,
                FromDate = "1400",
                Id = 2,
                IsActive = 1,
                ToDate = "1401",
                Ver = "v1"
            };
            Assert.Equal(2, apiVer.Id);
            Assert.Equal("v1", apiVer.Ver);
        }

        [Fact]
        public void TokenRequestDto_PropertiesTouch()
        {
            var mainAssembly = typeof(InsuranceSite.BackEnd.Middlewares.CorpIdValidationMiddleware).Assembly;
            var type = mainAssembly.GetTypes().First(t => t.Name == "TokenRequestDto");
            var instance = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type);

            var authProp = type.GetProperty("AuthenticationToken")!;
            authProp.SetValue(instance, "auth");
            Assert.Equal("auth", authProp.GetValue(instance));

            var userNameProp = type.GetProperty("UserName")!;
            userNameProp.SetValue(instance, "user.a");
            Assert.Equal("user.a", userNameProp.GetValue(instance));

            var userIdProp = type.GetProperty("UserId")!;
            userIdProp.SetValue(instance, "42");
            Assert.Equal("42", userIdProp.GetValue(instance));

            var appTokenProp = type.GetProperty("AppToken")!;
            appTokenProp.SetValue(instance, "app");
            Assert.Equal("app", appTokenProp.GetValue(instance));

            var corpIdProp = type.GetProperty("CorpId")!;
            corpIdProp.SetValue(instance, 7);
            Assert.Equal(7, corpIdProp.GetValue(instance));
        }
    }
}
