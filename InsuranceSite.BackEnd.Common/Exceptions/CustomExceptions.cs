using System.Net;

namespace InsuranceSite.BackEnd.Common.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException()
        {
        }

        public ValidationException(string message) : base(message)
        {

        }

        public ValidationException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
    public class NotFoundException : Exception
    {
        public NotFoundException()
        {
        }

        public NotFoundException(string message) : base(message)
        {

        }

        public NotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException()
        {
        }

        public UnauthorizedException(string message) : base(message)
        {

        }

        public UnauthorizedException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
    public class SqlException : Exception
    {
        public SqlException()
        {
        }

        public SqlException(string message) : base(message)
        {

        }

        public SqlException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
    public class ForbiddenException : Exception
    {
        public ForbiddenException()
        {
        }

        public ForbiddenException(string message) : base(message)
        {

        }

        public ForbiddenException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }


    public class ExternalApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public ExternalApiException()
        {
        }

        public ExternalApiException(string message) : base(message)
        {
        }

        public ExternalApiException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public ExternalApiException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }

        public ExternalApiException(HttpStatusCode statusCode, string message, Exception innerException) : base(message, innerException)
        {
            StatusCode = statusCode;
        }
    }
    public class CorpIdValidationException : Exception
    {
        public CorpIdValidationException()
        {
        }

        public CorpIdValidationException(string message) : base(message) { }

        public CorpIdValidationException(string message, Exception innerException) : base(message, innerException) { }
    }


}
