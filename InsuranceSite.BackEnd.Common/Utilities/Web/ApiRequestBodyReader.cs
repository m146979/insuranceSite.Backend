using Microsoft.AspNetCore.Http;
using Serilog;
using System.Text;


namespace InsuranceSite.BackEnd.Common.Utilities.Web
{
    public class ApiRequestBodyReader : IRequestBodyReader
    {
        private static readonly string[] SensitiveRoutes = { "/authentication/login", "/user/password" };

        public bool ShouldCaptureBody(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;

            return !SensitiveRoutes.Any(route =>
                path.Contains(route, StringComparison.OrdinalIgnoreCase));
        }

        public Task<string> ReadBodyAsync(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            return ReadBodyCoreAsync(context);
        }

        private static async Task<string> ReadBodyCoreAsync(HttpContext context)
        {
            try
            {
                var request = context.Request;

                if (request.ContentLength == null || request.ContentLength == 0)
                    return string.Empty;

                request.EnableBuffering();

                using var reader = new StreamReader(
                    request.Body,
                    encoding: Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    bufferSize: 2048,
                    leaveOpen: true);

                var body = await reader.ReadToEndAsync(CancellationToken.None).ConfigureAwait(false);

                request.Body.Position = 0;

                return body;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to read request body");
                return "[Error reading request body]";
            }
        }
    }
}
