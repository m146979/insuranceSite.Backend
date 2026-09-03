using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.Mock;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Infrastructure.Mock;

using MediatR;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Mock
{
    public class MockModePipelineBehaviorTests
    {
        private static MockModePipelineBehavior<TRequest, TResponse> CreateBehavior<TRequest, TResponse>(
            MockModeOptions options,
            IMockResponseProvider provider)
            where TRequest : notnull =>
            new(Options.Create(options), provider, NullLogger<MockModePipelineBehavior<TRequest, TResponse>>.Instance);

        private sealed class PlainRequest : IRequest<string>
        {
        }

        private sealed class CommandRequest : ICommand
        {
        }

        private sealed class GenericCommandRequest : ICommand<string>
        {
        }

        private sealed class GenericQueryRequest : IQuery<string>
        {
        }

        private sealed class ExternalApiRequest : IExternalApiRequest<string>
        {
        }

        private sealed class Provider : IMockResponseProvider
        {
            private readonly object? _response;
            private readonly bool _hasResponse;

            public Provider(bool hasResponse = false, object? response = null)
            {
                _hasResponse = hasResponse;
                _response = response;
            }

            public bool TryGetResponse<TResponse>(object request, out TResponse response)
            {
                if (_hasResponse && _response is TResponse typed)
                {
                    response = typed;
                    return true;
                }

                response = default!;
                return false;
            }
        }

        [Fact]
        public async Task Handle_NullNext_Throws()
        {
            var behavior = CreateBehavior<PlainRequest, string>(
                new MockModeOptions { Enabled = true }, new Provider());

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => behavior.Handle(new PlainRequest(), null!, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_MockDisabled_PassesThroughToNext()
        {
            var nextCalled = false;
            var behavior = CreateBehavior<PlainRequest, string>(
                new MockModeOptions { Enabled = false }, new Provider());

            var result = await behavior.Handle(
                new PlainRequest(), () => { nextCalled = true; return Task.FromResult("real"); }, CancellationToken.None);

            Assert.True(nextCalled);
            Assert.Equal("real", result);
        }

        [Fact]
        public async Task Handle_EnabledWithMockResponse_ReturnsMock()
        {
            var behavior = CreateBehavior<ExternalApiRequest, string>(
                new MockModeOptions { Enabled = true }, new Provider(true, "mock"));

            var result = await behavior.Handle(
                new ExternalApiRequest(), () => Task.FromResult("real"), CancellationToken.None);

            Assert.Equal("mock", result);
        }

        [Fact]
        public async Task Handle_EnabledWithoutMockResponse_FallsThroughToNext()
        {
            var nextCalled = false;
            var behavior = CreateBehavior<ExternalApiRequest, string>(
                new MockModeOptions { Enabled = true }, new Provider());

            var result = await behavior.Handle(
                new ExternalApiRequest(), () => { nextCalled = true; return Task.FromResult("real"); }, CancellationToken.None);

            Assert.True(nextCalled);
            Assert.Equal("real", result);
        }

        [Fact]
        public async Task Handle_MockApiManagerOnlyDisabledMode_MocksExternalRequestsOnly()
        {
            var behavior = CreateBehavior<ExternalApiRequest, string>(
                new MockModeOptions { Enabled = false, MockApiManagerOnly = true }, new Provider(true, "mock"));

            var result = await behavior.Handle(
                new ExternalApiRequest(), () => Task.FromResult("real"), CancellationToken.None);

            Assert.Equal("mock", result);
        }

        [Fact]
        public async Task Handle_MockApiManagerOnlyDisabledMode_PlainRequestPassesThrough()
        {
            var nextCalled = false;
            var behavior = CreateBehavior<PlainRequest, string>(
                new MockModeOptions { Enabled = false, MockApiManagerOnly = true }, new Provider());

            var result = await behavior.Handle(
                new PlainRequest(), () => { nextCalled = true; return Task.FromResult("real"); }, CancellationToken.None);

            Assert.True(nextCalled);
            Assert.Equal("real", result);
        }

        [Fact]
        public async Task Handle_TokenRequest_IsMockedWhenEnabled()
        {
            var tokenRequest = new TokenRequest { AuthenticationToken = "a", AppToken = "b", UserName = "u", UserId = "1" };
            var behavior = CreateBehavior<TokenRequest, TokenResponse>(
                new MockModeOptions { Enabled = true },
                new Provider(true, new TokenResponse { Token = "mock-jwt" }));

            var result = await behavior.Handle(
                tokenRequest, () => Task.FromResult(new TokenResponse { Token = "real" }), CancellationToken.None);

            Assert.Equal("mock-jwt", result.Token);
        }

        [Fact]
        public async Task Handle_NonGenericCommand_IsMockedWhenEnabled()
        {
            var behavior = CreateBehavior<CommandRequest, string>(
                new MockModeOptions { Enabled = true }, new Provider(true, "mocked-command"));

            var result = await behavior.Handle(
                new CommandRequest(), () => Task.FromResult("real"), CancellationToken.None);

            Assert.Equal("mocked-command", result);
        }

        [Fact]
        public async Task Handle_GenericCommand_IsMockedWhenEnabled()
        {
            var behavior = CreateBehavior<GenericCommandRequest, string>(
                new MockModeOptions { Enabled = true }, new Provider(true, "mocked-generic-command"));

            var result = await behavior.Handle(
                new GenericCommandRequest(), () => Task.FromResult("real"), CancellationToken.None);

            Assert.Equal("mocked-generic-command", result);
        }

        [Fact]
        public async Task Handle_GenericQuery_IsMockedWhenEnabled()
        {
            var behavior = CreateBehavior<GenericQueryRequest, string>(
                new MockModeOptions { Enabled = true }, new Provider(true, "mocked-query"));

            var result = await behavior.Handle(
                new GenericQueryRequest(), () => Task.FromResult("real"), CancellationToken.None);

            Assert.Equal("mocked-query", result);
        }

        [Fact]
        public async Task Handle_PlainRequest_IsNeverMockedWhenEnabled()
        {
            var nextCalled = false;
            var behavior = CreateBehavior<PlainRequest, string>(
                new MockModeOptions { Enabled = true }, new Provider(true, "should-not-be-used"));

            var result = await behavior.Handle(
                new PlainRequest(), () => { nextCalled = true; return Task.FromResult("real"); }, CancellationToken.None);

            Assert.True(nextCalled);
            Assert.Equal("real", result);
        }
    }
}
