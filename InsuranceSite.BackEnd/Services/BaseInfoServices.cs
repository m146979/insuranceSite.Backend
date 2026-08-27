using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;
using InsuranceSite.BackEnd.Common.Constants;


namespace InsuranceSite.BackEnd.Services
{
    internal interface IBaseInfoServices
    {
        Task<List<ProviderAppBaseInfoResponse>> GetWebApps(int? corpId, CancellationToken cancellationToken);
    }
    internal class BaseInfoServices: IBaseInfoServices
    {
        private readonly IMediator _mediator;

        public BaseInfoServices(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<List<ProviderAppBaseInfoResponse>> GetWebApps(int? corpId, CancellationToken cancellationToken)
        {
            var query = new ProviderAppBaseInfoRequest();
            if (corpId.HasValue && corpId.Value > 0)
                query.CorpId = corpId.Value;

            query.CustomFilter = r => (r.IsCIICodingEnabled == null || r.IsCIICodingEnabled != 1) && r.DeveloperCorp != 0 && r.ClientAppTypeID == AppConstants.WebAppClientAppTypeId;
            var response = await _mediator.Send<List<ProviderAppBaseInfoResponse>>(query, cancellationToken).ConfigureAwait(false);
            return response;
        }
    }
}

