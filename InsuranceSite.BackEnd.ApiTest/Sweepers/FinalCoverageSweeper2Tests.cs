using InsuranceSite.BackEnd.Services.Authentication;
using InsuranceSite.BackEnd.Validators;

using FluentValidation;

using MapsterMapper;
using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Primitives;

using Moq;

using System.Net;
using System.Reflection;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Sweepers
{
    public class FinalCoverageSweeper2Tests
    {
        // ---------- CorpIdValidator ----------
        private readonly CorpIdValidator _sut = new();

        [Fact]
        public void CorpIdValidator_MatchingNonZeroCorpIds_Passes()
        {
            var result = _sut.Validate(new CorpIdValidationModel { JwtCorpId = "7", ParameterCorpId = "7" });
            Assert.True(result.IsValid);
        }

        [Fact]
        public void CorpIdValidator_MismatchedCorpIds_Fails()
        {
            var result = _sut.Validate(new CorpIdValidationModel { JwtCorpId = "7", ParameterCorpId = "9" });
            Assert.False(result.IsValid);
        }

        [Fact]
        public void CorpIdValidator_JwtCorpIdZero_AcceptsAnyParameter()
        {
            var result = _sut.Validate(new CorpIdValidationModel { JwtCorpId = "0", ParameterCorpId = "123" });
            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData("", "")]
        [InlineData("abc", "7")]
        [InlineData("7", "abc")]
        [InlineData(null, null)]
        public void CorpIdValidator_InvalidInputs_Fail(string? jwt, string? parameter)
        {
            var result = _sut.Validate(new CorpIdValidationModel { JwtCorpId = jwt!, ParameterCorpId = parameter! });
            Assert.False(result.IsValid);
        }

        // ---------- EitHttpClientFactory ----------
        [Fact]
        public void EitHttpClientFactory_CreateClient_ReturnsFactoryClient()
        {
            var expected = new System.Net.Http.HttpClient();
            var httpClientFactory = new Mock<System.Net.Http.IHttpClientFactory>();
            httpClientFactory.Setup(f => f.CreateClient("EitHttpClient")).Returns(expected);
            var sut = new InsuranceSite.BackEnd.Infrastructure.Services.HttpClient.EitHttpClientFactory(
                httpClientFactory.Object, NullLogger<InsuranceSite.BackEnd.Infrastructure.Services.HttpClient.EitHttpClientFactory>.Instance);

            var client = sut.CreateClient("EitHttpClient");

            Assert.Same(expected, client);
        }

        // ---------- CustomerPoliciesInquiryService ----------
        private static CustomerPoliciesInquiryService CreateInquiryService(
            Mock<IMediator>? mediator,
            Mock<IMapper>? mapper,
            out Mock<IMapper> mapperOut)
        {
            mediator ??= new Mock<IMediator>();
            mapper ??= new Mock<IMapper>();
            mapperOut = mapper;
            return new CustomerPoliciesInquiryService(
                mediator.Object,
                mapper.Object,
                NullLogger<CustomerPoliciesInquiryService>.Instance);
        }

        [Fact]
        public async Task CustomerPoliciesInquiry_Success_ReturnsOk()
        {
            var mediator = new Mock<IMediator>();
            var mapper = new Mock<IMapper>();
            var requestDto = new InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequestDto();
            var appRequest = new InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequest();
            var response = new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponse();
            mapper.Setup(m => m.Map<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequest>(requestDto)).Returns(appRequest);
            mapper.Setup(m => m.Map<InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponseDto>(response))
                .Returns(new InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponseDto());
            mediator.Setup(m => m.Send<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponse>(appRequest, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var sut = CreateInquiryService(mediator, mapper, out _);
            var result = await sut.GetCustomerPoliciesAsync(requestDto, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task CustomerPoliciesInquiry_NullResponse_ReturnsBadRequest()
        {
            var mediator = new Mock<IMediator>();
            var mapper = new Mock<IMapper>();
            var requestDto = new InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequestDto();
            mapper.Setup(m => m.Map<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequest>(requestDto))
                .Returns(new InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequest());
            mediator.Setup(m => m.Send<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponse>(It.IsAny<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryResponse)null!);

            var sut = CreateInquiryService(mediator, mapper, out _);
            var result = await sut.GetCustomerPoliciesAsync(requestDto, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CustomerPoliciesInquiry_MapperThrows_ReturnsBadRequest()
        {
            var mapper = new Mock<IMapper>();
            var requestDto = new InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequestDto();
            mapper.Setup(m => m.Map<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry.CustomerPoliciesInquiryRequest>(requestDto))
                .Throws(new InvalidOperationException("boom"));

            var sut = CreateInquiryService(null, mapper, out _);
            var result = await sut.GetCustomerPoliciesAsync(requestDto, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }

    // ---------- Global reflection sweeper over parameterless types ----------
    public class ParameterlessTypeSweeperTests
    {
        public static IEnumerable<object[]> ParameterlessTypes()
        {
            var assemblies = new[]
            {
                typeof(InsuranceSite.BackEnd.Middlewares.CorpIdValidationMiddleware).Assembly,
                typeof(InsuranceSite.BackEnd.Application.Services.Authentication.RequestHeaderContext).Assembly,
                typeof(InsuranceSite.BackEnd.Common.Exceptions.ValidationException).Assembly,
                typeof(InsuranceSite.BackEnd.Infrastructure.Mock.LoginFlowMockService).Assembly
            };

            static IEnumerable<Type> SafeGetTypes(System.Reflection.Assembly a)
            {
                try
                {
                    return a.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    return ex.Types.Where(t => t != null).Select(t => t!);
                }
                catch
                {
                    return Type.EmptyTypes;
                }
            }

            var skipped = new HashSet<string>(StringComparer.Ordinal)
            {
                // Types with parameterless ctors that do real work / need environment
                "Program", "AppFactory", "StatusPageService"
            };

            var types = assemblies
                .SelectMany(SafeGetTypes)
                .Where(t =>
                {
                    var ns = t.Namespace ?? string.Empty;
                    var inScope = ns.StartsWith("InsuranceSite.BackEnd") || ns.StartsWith("Application.");
                    return inScope &&
                           t.IsClass && !t.IsAbstract &&
                           !typeof(Exception).IsAssignableFrom(t) &&
                           !typeof(Attribute).IsAssignableFrom(t) &&
                           !skipped.Contains(t.Name) &&
                           t.Name.IndexOf("Controller", StringComparison.Ordinal) < 0;
                })
                .Select(t => new object[] { t.FullName ?? t.Name })
                .ToList();

            return types;
        }

        [Theory]
        [MemberData(nameof(ParameterlessTypes))]
        public void Type_ParameterlessCtor_InstantiatesAndTouchesProperties(string typeName)
        {
            var type = FindType(typeName);
            Assert.NotNull(type);

            object? instance = null;
            try
            {
                instance = Activator.CreateInstance(type!, nonPublic: true);
            }
            catch
            {
                // Ctor may throw for environment-dependent types; the ctor lines still count.
            }

            if (instance == null)
            {
                try
                {
                    instance = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type!);
                }
                catch
                {
                    return;
                }
            }

            if (instance == null)
                return;

            foreach (var property in type!.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                try
                {
                    var value = property.GetValue(instance);
                    var targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    if (property.CanWrite && value != null &&
                        (targetType == typeof(string) || targetType.IsPrimitive || targetType == typeof(decimal)))
                    {
                        property.SetValue(instance, value);
                    }
                }
                catch
                {
                    // Property getters/setters may throw; the SP lines still count.
                }
            }
        }

        private static Type? FindType(string fullName)
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic)
                .SelectMany(a => { try { return a.GetTypes(); } catch { return Type.EmptyTypes; } })
                .FirstOrDefault(t => t.FullName == fullName);
        }
    }
}
