using Microsoft.AspNetCore.Http;

using System.Net;

namespace InsuranceSite.BackEnd.Common.Utilities.Web
{
    /// <summary>
    /// Resolves the real client IP for a request without trusting spoofable headers blindly.
    ///
    /// Rules:
    ///  - If the direct peer (Connection.RemoteIpAddress) is NOT a configured trusted proxy,
    ///    the peer's address is returned and X-Forwarded-For is ignored entirely.
    ///  - If the direct peer IS a trusted proxy, the first X-Forwarded-For entry is used
    ///    (the proxy is trusted to have appended/validated the chain).
    ///
    /// Configure the trusted proxy list via "Security:KnownProxies" (list of IPs) so that
    /// rate-limit partition keys, audit fields (EndUserIP) and diagnostics cannot be
    /// manipulated by end clients.
    /// </summary>
    public static class ClientIpResolver
    {
        private static readonly HashSet<IPAddress> TrustedProxies = [];
        private static readonly object Sync = new();

        public static void Initialize(IEnumerable<string>? proxyAddresses)
        {
            lock (Sync)
            {
                TrustedProxies.Clear();
                if (proxyAddresses == null)
                    return;

                foreach (var entry in proxyAddresses)
                {
                    if (string.IsNullOrWhiteSpace(entry))
                        continue;

                    // Accept both one-IP-per-entry and comma-separated lists (e.g. from env vars).
                    foreach (var candidate in entry.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (IPAddress.TryParse(candidate, out var ip))
                            TrustedProxies.Add(ip);
                    }
                }
            }
        }

        /// <summary>Returns the resolved client IP, or null when no remote address is available.</summary>
        public static IPAddress? Resolve(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            var remoteIp = context.Connection.RemoteIpAddress;
            if (remoteIp == null)
                return null;

            bool fromTrustedProxy;
            lock (Sync)
            {
                fromTrustedProxy = TrustedProxies.Contains(remoteIp);
            }

            if (!fromTrustedProxy)
                return remoteIp;

            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwardedFor))
            {
                var candidates = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var candidate in candidates)
                {
                    if (IPAddress.TryParse(candidate.Trim(), out var clientIp))
                        return clientIp;
                }
            }

            return remoteIp;
        }

        /// <summary>Returns the resolved client IP as a string, or "unknown".</summary>
        public static string ResolveString(HttpContext context)
        {
            return Resolve(context)?.ToString() ?? "unknown";
        }
    }
}
