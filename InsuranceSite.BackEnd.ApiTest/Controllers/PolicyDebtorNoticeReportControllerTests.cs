using MediatR;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;

using InsuranceSite.BackEnd.Services.Fiscal;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Fiscal;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PolicyDebtorNotice;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Controllers
{
    public class PolicyDebtorNoticeReportControllerTests
    {
        private readonly Mock<IPolicyDebtorNoticeReportService> _reportService = new();
        private readonly PolicyDebtorNoticeReportController _sut;

        public PolicyDebtorNoticeReportControllerTests()
        {
            _sut = new PolicyDebtorNoticeReportController(
                _reportService.Object,
                new Mock<IMediator>().Object,
                new Mock<IMapper>().Object);
        }

        [Fact]
        public async Task GetDebtorNoticeInstallmentsReport_MissingIds_ReturnsBadRequest()
        {
            var result = await _sut.GetDebtorNoticeInstallmentsReport(
                new DebtorNoticeInstallmentsReportRequestDto(), CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
            _reportService.Verify(
                s => s.GetDebtorNoticeInstallmentsReportAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task GetDebtorNoticeInstallmentsReport_ValidIds_CallsService()
        {
            var ok = new OkObjectResult(new { report = true });
            _reportService.Setup(s => s.GetDebtorNoticeInstallmentsReportAsync(1, 2, 3, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ok);
            var dto = new DebtorNoticeInstallmentsReportRequestDto { PolicyId = 1, CustomerId = 2, DebtorNoticeId = 3 };

            var result = await _sut.GetDebtorNoticeInstallmentsReport(dto, CancellationToken.None);

            Assert.Same(ok, result);
        }
    }
}
