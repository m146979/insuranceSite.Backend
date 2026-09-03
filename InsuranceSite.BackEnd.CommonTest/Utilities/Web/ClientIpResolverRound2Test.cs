using InsuranceSite.BackEnd.Common.Utilities.Web;

using Microsoft.AspNetCore.Http;

using System.Net;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public sealed class ClientIpResolverRound2Test : IDisposable
    {
        private static readonly string[] TrustedProxyList = ["10.0.0.1", "10.0.0.2"];

        public ClientIpResolverRound2Test()
        {
            ClientIpResolver.Initialize(null);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            ClientIpResolver.Initialize(null);
        }

        [Fact]
        public void Resolve_NullContext_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ClientIpResolver.Resolve(null!));
        }

        [Fact]
        public void Resolve_NoRemoteIp_ReturnsNull()
        {
            var context = new DefaultHttpContext();
            Assert.Null(ClientIpResolver.Resolve(context));
        }

        [Fact]
        public void Resolve_UntrustedPeer_IgnoresForwardedFor()
        {
            ClientIpResolver.Initialize(["10.0.0.1"]);
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.5");
            context.Request.Headers["X-Forwarded-For"] = "8.8.8.8";

            var resolved = ClientIpResolver.Resolve(context);

            Assert.Equal(IPAddress.Parse("203.0.113.5"), resolved);
        }

        [Fact]
        public void Resolve_TrustedProxy_UsesFirstForwardedForEntry()
        {
            ClientIpResolver.Initialize(["10.0.0.1"]);
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.1");
            context.Request.Headers["X-Forwarded-For"] = "198.51.100.7, 10.0.0.2";

            Assert.Equal(IPAddress.Parse("198.51.100.7"), ClientIpResolver.Resolve(context));
        }

        [Fact]
        public void Resolve_TrustedProxy_EmptyForwardedFor_FallsBackToPeer()
        {
            ClientIpResolver.Initialize(["10.0.0.1"]);
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.1");
            context.Request.Headers["X-Forwarded-For"] = "";

            Assert.Equal(IPAddress.Parse("10.0.0.1"), ClientIpResolver.Resolve(context));
        }

        [Fact]
        public void Resolve_TrustedProxy_GarbageForwardedFor_FallsBackToPeer()
        {
            ClientIpResolver.Initialize(["10.0.0.1"]);
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.1");
            context.Request.Headers["X-Forwarded-For"] = "not-an-ip , also-bad";

            Assert.Equal(IPAddress.Parse("10.0.0.1"), ClientIpResolver.Resolve(context));
        }

        [Fact]
        public void Initialize_ParsesCommaSeparatedListsAndSkipsInvalidEntries()
        {
            var mixedEntries = new[] { "10.0.0.1, 10.0.0.2", "invalid-entry", "", "  " };
            ClientIpResolver.Initialize(mixedEntries);
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.2");
            context.Request.Headers["X-Forwarded-For"] = "198.51.100.7";

            Assert.Equal(IPAddress.Parse("198.51.100.7"), ClientIpResolver.Resolve(context));
        }

        [Fact]
        public void Initialize_Null_ClearsTrustedProxies()
        {
            ClientIpResolver.Initialize(["10.0.0.1"]);
            ClientIpResolver.Initialize(null);

            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.1");
            context.Request.Headers["X-Forwarded-For"] = "198.51.100.7";

            Assert.Equal(IPAddress.Parse("10.0.0.1"), ClientIpResolver.Resolve(context));
        }

        [Fact]
        public void ResolveString_NoRemoteIp_ReturnsUnknown()
        {
            var context = new DefaultHttpContext();
            Assert.Equal("unknown", ClientIpResolver.ResolveString(context));
        }

        [Fact]
        public void ResolveString_ReturnsIpText()
        {
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("192.0.2.9");

            Assert.Equal("192.0.2.9", ClientIpResolver.ResolveString(context));
        }
    }
}
