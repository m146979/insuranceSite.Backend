using System.Net;
using InsuranceSite.BackEnd.Common.Exceptions;

namespace InsuranceSite.BackEnd.CommonTest.Exceptions
{
    public sealed class CustomExceptionTests
    {
        public static IEnumerable<object[]> ExceptionTypes()
        {
            yield return new object[] { typeof(ValidationException) };
            yield return new object[] { typeof(NotFoundException) };
            yield return new object[] { typeof(UnauthorizedException) };
            yield return new object[] { typeof(SqlException) };
            yield return new object[] { typeof(ForbiddenException) };
            yield return new object[] { typeof(CorpIdValidationException) };
            yield return new object[] { typeof(ExternalApiException) };
        }

        [Theory]
        [MemberData(nameof(ExceptionTypes))]
        public void StandardConstructors_AreAvailable(Type exceptionType)
        {
            var parameterless = (Exception)Activator.CreateInstance(exceptionType)!;
            Assert.NotNull(parameterless);

            var withMessage = (Exception)Activator.CreateInstance(exceptionType, "message")!;
            Assert.Equal("message", withMessage.Message);

            var inner = new InvalidOperationException("inner");
            var withInner = (Exception)Activator.CreateInstance(exceptionType, "message", inner)!;
            Assert.Equal("message", withInner.Message);
            Assert.Same(inner, withInner.InnerException);
        }

        [Fact]
        public void ExternalApiException_StatusCodeConstructors_PreserveStatusCode()
        {
            var simple = new ExternalApiException(HttpStatusCode.BadGateway, "gateway error");
            Assert.Equal(HttpStatusCode.BadGateway, simple.StatusCode);
            Assert.Equal("gateway error", simple.Message);

            var inner = new InvalidOperationException("inner");
            var withInner = new ExternalApiException(HttpStatusCode.NotFound, "not found", inner);
            Assert.Equal(HttpStatusCode.NotFound, withInner.StatusCode);
            Assert.Equal("not found", withInner.Message);
            Assert.Same(inner, withInner.InnerException);
        }
    }
}
