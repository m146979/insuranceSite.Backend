using InsuranceSite.BackEnd.Infrastructure.Services.Authentication;

using Microsoft.AspNetCore.Http;

using Moq;

using System.Security.Claims;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Services.Authentication
{
    public class CurrentUserServiceTests
    {
        private readonly Mock<IHttpContextAccessor> _accessor = new();
        private readonly CurrentUserService _sut;

        public CurrentUserServiceTests()
        {
            _sut = new CurrentUserService(_accessor.Object);
        }

        private static ClaimsPrincipal CreatePrincipal(params Claim[] claims)
        {
            var identity = new ClaimsIdentity(claims, "TestAuth");
            return new ClaimsPrincipal(identity);
        }

        [Fact]
        public void NoHttpContext_ReturnsDefaults()
        {
            _accessor.SetupGet(a => a.HttpContext).Returns((HttpContext?)null);

            Assert.Equal(string.Empty, _sut.UserId);
            Assert.Equal(0, _sut.CorpId);
            Assert.Null(_sut.CurrentSessionId);
            Assert.True(_sut.IsFanavaaranUser);
            Assert.Equal(string.Empty, _sut.User.Uid);
            Assert.Empty(_sut.User.Role);
            Assert.False(_sut.HasRole("admin"));
        }

        [Fact]
        public void SubClaim_ReturnedAsUserId()
        {
            var context = new DefaultHttpContext { User = CreatePrincipal(new Claim("sub", "42")) };
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            Assert.Equal("42", _sut.UserId);
        }

        [Fact]
        public void NameIdentifierClaim_UsedWhenSubMissing()
        {
            var context = new DefaultHttpContext { User = CreatePrincipal(new Claim(ClaimTypes.NameIdentifier, "99")) };
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            Assert.Equal("99", _sut.UserId);
        }

        [Fact]
        public void NoUserClaims_UserIdEmpty()
        {
            var context = new DefaultHttpContext();
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            Assert.Equal(string.Empty, _sut.UserId);
        }

        [Theory]
        [InlineData("7", 7, false)]
        [InlineData("not-a-number", 0, true)]
        [InlineData(null, 0, true)]
        public void CorpIdClaim_ParsedCorrectly(string? corpId, int expected, bool isFanavaaran)
        {
            var claims = corpId == null ? Array.Empty<Claim>() : new[] { new Claim("corpId", corpId) };
            var context = new DefaultHttpContext { User = CreatePrincipal(claims) };
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            Assert.Equal(expected, _sut.CorpId);
            Assert.Equal(isFanavaaran, _sut.IsFanavaaranUser);
        }

        [Theory]
        [InlineData("1001", 1001)]
        [InlineData("abc", null)]
        [InlineData(null, null)]
        public void SessionIdClaim_ParsedCorrectly(string? sessionId, int? expected)
        {
            var claims = sessionId == null ? Array.Empty<Claim>() : new[] { new Claim("session_id", sessionId) };
            var context = new DefaultHttpContext { User = CreatePrincipal(claims) };
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            Assert.Equal(expected, _sut.CurrentSessionId);
        }

        [Fact]
        public void User_ReturnsUidAndDistinctRoles()
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "uid-1"),
                new Claim(ClaimTypes.Role, "admin"),
                new Claim(ClaimTypes.Role, "admin"),
                new Claim("role", "user")
            };
            var context = new DefaultHttpContext { User = CreatePrincipal(claims) };
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            var user = _sut.User;
            Assert.Equal("uid-1", user.Uid);
            Assert.Equal(2, user.Role.Count);
            Assert.Contains("admin", user.Role);
            Assert.Contains("user", user.Role);
        }

        [Fact]
        public void User_NoPrincipal_EmptyDto()
        {
            var context = new DefaultHttpContext();
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            var user = _sut.User;
            Assert.Equal(string.Empty, user.Uid);
            Assert.Empty(user.Role);
        }

        [Fact]
        public void HasRole_InRole_ReturnsTrue()
        {
            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "admin") }, "TestAuth");
            var context = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
            _accessor.SetupGet(a => a.HttpContext).Returns(context);

            Assert.True(_sut.HasRole("admin"));
            Assert.False(_sut.HasRole("superuser"));
        }
    }
}
