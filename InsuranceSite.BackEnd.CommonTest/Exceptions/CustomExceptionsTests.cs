using System.Net;
using System.Runtime.Serialization;

using InsuranceSite.BackEnd.Common.Exceptions;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Exceptions
{
    public class CustomExceptionsTests
    {
        [Theory]
        [InlineData(typeof(ValidationException))]
        [InlineData(typeof(NotFoundException))]
        [InlineData(typeof(UnauthorizedException))]
        [InlineData(typeof(SqlException))]
        [InlineData(typeof(ForbiddenException))]
        [InlineData(typeof(CorpIdValidationException))]
        public void Parameterless_Constructors_CreateInstances(Type exceptionType)
        {
            var instance = (Exception)Activator.CreateInstance(exceptionType)!;
            Assert.NotNull(instance);
        }

        [Theory]
        [InlineData(typeof(ValidationException))]
        [InlineData(typeof(NotFoundException))]
        [InlineData(typeof(UnauthorizedException))]
        [InlineData(typeof(SqlException))]
        [InlineData(typeof(ForbiddenException))]
        [InlineData(typeof(CorpIdValidationException))]
        public void Message_Constructor_PreservesMessage(Type exceptionType)
        {
            const string message = "custom message";
            var instance = (Exception)Activator.CreateInstance(exceptionType, message)!;
            Assert.Equal(message, instance.Message);
        }

        [Theory]
        [InlineData(typeof(ValidationException))]
        [InlineData(typeof(NotFoundException))]
        [InlineData(typeof(UnauthorizedException))]
        [InlineData(typeof(SqlException))]
        [InlineData(typeof(ForbiddenException))]
        [InlineData(typeof(CorpIdValidationException))]
        public void MessageAndInner_Constructor_PreservesBoth(Type exceptionType)
        {
            const string message = "custom message";
            var inner = new InvalidOperationException("inner");
            var instance = (Exception)Activator.CreateInstance(exceptionType, message, inner)!;
            Assert.Equal(message, instance.Message);
            Assert.Same(inner, instance.InnerException);
        }

        [Fact]
        public void ExternalApiException_WithStatusCode_ExposesStatusCode()
        {
            var ex = new ExternalApiException(HttpStatusCode.BadGateway, "upstream down");
            Assert.Equal(HttpStatusCode.BadGateway, ex.StatusCode);
            Assert.Equal("upstream down", ex.Message);
        }

        [Fact]
        public void ExternalApiException_WithStatusCodeAndInner_ExposesBoth()
        {
            var inner = new TimeoutException();
            var ex = new ExternalApiException(HttpStatusCode.GatewayTimeout, "timeout", inner);
            Assert.Equal(HttpStatusCode.GatewayTimeout, ex.StatusCode);
            Assert.Same(inner, ex.InnerException);
        }

        [Fact]
        public void ExternalApiException_GetObjectData_StoresStatusCode()
        {
            var ex = new ExternalApiException(HttpStatusCode.Conflict, "conflict");
            var info = new SerializationInfo(typeof(ExternalApiException), new FormatterConverter());
            var context = new StreamingContext();

            ex.GetObjectData(info, context);

            Assert.Equal(HttpStatusCode.Conflict, (HttpStatusCode)info.GetValue(nameof(ExternalApiException.StatusCode), typeof(HttpStatusCode))!);
        }

        private sealed class TestExternalApiException : ExternalApiException
        {
            public TestExternalApiException(SerializationInfo info, StreamingContext context)
                : base(info, context)
            {
            }
        }

        [Fact]
        public void ExternalApiException_SerializationConstructor_RestoresStatusCode()
        {
            var ex = new ExternalApiException(HttpStatusCode.Conflict, "conflict");
            var info = new SerializationInfo(typeof(ExternalApiException), new FormatterConverter());
            var context = new StreamingContext();
            ex.GetObjectData(info, context);

            var restored = new TestExternalApiException(info, context);

            Assert.Equal(HttpStatusCode.Conflict, restored.StatusCode);
        }
    }
}
