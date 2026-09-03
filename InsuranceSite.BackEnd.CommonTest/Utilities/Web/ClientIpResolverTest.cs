using Xunit;

using InsuranceSite.BackEnd.Common.Utilities.Web;

using Microsoft.AspNetCore.Http;

using System.Net;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public class ClientIpResolverTest
    {
        private static readonly string[] SingleProxyList = ["10.0.0.1"];
        private static readonly string[] MultiProxyList = ["10.0.0.1", "192.168.0.1"];
        private static readonly string[] CommaSeparatedProxyList = ["10.0.0.1,10.0.0.2", "192.168.0.1"];

        private static DefaultHttpContext CreateContext(string remoteIp, string? forwardedFor = null)
        {
            var ctx = new DefaultHttpContext();
            ctx.Connection.RemoteIpAddress = IPAddress.Parse(remoteIp);
            if (forwardedFor != null)
                ctx.Request.Headers["X-Forwarded-For"] = forwardedFor;
            return ctx;
        }

        [Fact]
        public void Initialize_NullList_ClearsProxies()
        {
            ClientIpResolver.Initialize(null);
            var ctx = CreateContext("203.0.113.9", "198.51.100.7");
            // Not a trusted proxy -> peer returned directly
            Assert.Equal("203.0.113.9", ClientIpResolver.ResolveString(ctx));
        }

        [Fact]
        public void Resolve_NotTrustedProxy_ReturnsPeerAndIgnoresHeader()
        {
            ClientIpResolver.Initialize(SingleProxyList);
            var ctx = CreateContext("203.0.113.9", "198.51.100.7");
            Assert.Equal("203.0.113.9", ClientIpResolver.ResolveString(ctx));
        }

        [Fact]
        public void Resolve_TrustedProxy_UsesFirstForwardedFor()
        {
            ClientIpResolver.Initialize(MultiProxyList);
            var ctx = CreateContext("10.0.0.1", "198.51.100.7, 203.0.113.5");
            Assert.Equal("198.51.100.7", ClientIpResolver.ResolveString(ctx));
        }

        [Fact]
        public void Resolve_TrustedProxy_NoHeader_ReturnsPeer()
        {
            ClientIpResolver.Initialize(SingleProxyList);
            var ctx = CreateContext("10.0.0.1");
            Assert.Equal("10.0.0.1", ClientIpResolver.ResolveString(ctx));
        }

        [Fact]
        public void Resolve_CommaSeparatedProxyList_Parsed()
        {
            ClientIpResolver.Initialize(CommaSeparatedProxyList);
            var ctx = CreateContext("10.0.0.2", "198.51.100.9");
            Assert.Equal("198.51.100.9", ClientIpResolver.ResolveString(ctx));
        }

        [Fact]
        public void Resolve_NoRemoteAddress_ReturnsNull()
        {
            ClientIpResolver.Initialize(null);
            var ctx = new DefaultHttpContext();
            ctx.Connection.RemoteIpAddress = null!;
            Assert.Null(ClientIpResolver.Resolve(ctx));
        }

        [Fact]
        public void Resolve_NullContext_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() => ClientIpResolver.Resolve(null!));
        }
    }
}
