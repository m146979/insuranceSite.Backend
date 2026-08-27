using InsuranceSite.BackEnd.Common.Utilities.Web;

namespace InsuranceSite.BackEnd.Middlewares
{
    internal sealed class LogRequestBodyReaderAdapter : LogRequestMiddleware.IRequestBodyReader
    {
        private readonly IRequestBodyReader _inner;

        public LogRequestBodyReaderAdapter(IRequestBodyReader inner)
        {
            ArgumentNullException.ThrowIfNull(inner);
            _inner = inner;
        }

        public bool ShouldCaptureBody(string path) => _inner.ShouldCaptureBody(path);
    }
}
