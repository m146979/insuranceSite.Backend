using InsuranceSite.BackEnd.Common.Exceptions;

using System.Net;
using System.Runtime.Serialization;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Exceptions
{
    public class ExternalApiExceptionRound2Test
    {
        [Fact]
        public void Ctor_WithStatusCodeAndMessage_SetsProperties()
        {
            var ex = new ExternalApiException(HttpStatusCode.BadGateway, "gateway down");

            Assert.Equal(HttpStatusCode.BadGateway, ex.StatusCode);
            Assert.Equal("gateway down", ex.Message);
        }

        [Fact]
        public void Ctor_WithInnerException_SetsInner()
        {
            var inner = new InvalidOperationException("inner");
            var ex = new ExternalApiException(HttpStatusCode.Conflict, "outer", inner);

            Assert.Same(inner, ex.InnerException);
            Assert.Equal(HttpStatusCode.Conflict, ex.StatusCode);
        }

        [Fact]
        public void Ctor_MessageOnly_NullStatusCode()
        {
            var ex = new ExternalApiException("plain");

            Assert.Equal(0, (int)ex.StatusCode);
        }

        [Fact]
        public void GetObjectData_WritesStatusCode()
        {
            var ex = new ExternalApiException(HttpStatusCode.ServiceUnavailable, "unavailable");
            var info = new SerializationInfo(typeof(ExternalApiException), new FormatterConverter());
            var context = new StreamingContext();

            ex.GetObjectData(info, context);

            Assert.Equal(HttpStatusCode.ServiceUnavailable,
                (HttpStatusCode)info.GetValue(nameof(ExternalApiException.StatusCode), typeof(HttpStatusCode))!);
        }

        [Fact]
        public void SerializationConstructor_RestoresStatusCode()
        {
            var original = new ExternalApiException(HttpStatusCode.NotImplemented, "not implemented");
            var info = new SerializationInfo(typeof(ExternalApiException), new FormatterConverter());
            var context = new StreamingContext();
            original.GetObjectData(info, context);

            var ctor = typeof(ExternalApiException).GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null,
                new[] { typeof(SerializationInfo), typeof(StreamingContext) },
                null);
            Assert.NotNull(ctor);

            var restored = (ExternalApiException)ctor!.Invoke(new object[] { info, context });

            Assert.Equal(HttpStatusCode.NotImplemented, restored.StatusCode);
        }
    }
}
