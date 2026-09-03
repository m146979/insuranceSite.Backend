using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.BimegozarCodes
{
    /// <summary>
    /// Resolves the logged-in person from BimeApi (national code + birth date),
    /// then aggregates the distinct بیمه گذار codes they hold policies for.
    /// </summary>
    public class MyBimegozarCodesRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<MyBimegozarCodesRequest, MyBimegozarCodesResponse>(
            configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat PartyInquiryByUniqueIdentifierRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.PartyInquiryByUniqueIdentifierRoute);
        protected override Task<MyBimegozarCodesResponse> ProcessRequest(
            MyBimegozarCodesRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<MyBimegozarCodesResponse> ProcessRequestAsync(
            MyBimegozarCodesRequest request,
            CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);

            // 1) Resolve person by national code + birth date → party/customer id
            var partyUrl = string.Format(CultureInfo.InvariantCulture, PartyInquiryByUniqueIdentifierRouteCompositeFormat, baseUrl);
            var parties = await SendHttpRequestAsync<PartyInquiryByUniqueIdentifierRequest, List<PartyInquiryByUniqueIdentifierResponse>>(
                HttpMethod.Get, partyUrl, request.PartyInquiry, cancellationToken).ConfigureAwait(false);

            var party = parties?.FirstOrDefault();
            if (party == null || (party.Id == null && party.PartyId == null))
                return new MyBimegozarCodesResponse();

            var birthDate = FormatShamsiBirthDate(party.BirthYear, party.BirthMonth, party.BirthDay);

            // 2) The party id resolved above is the customer code itself
            var ownCode = party.Id ?? party.PartyId;
            var options = new List<BimegozarCodeOption>
            {
                new()
                {
                    Code = ownCode!.Value.ToString(CultureInfo.InvariantCulture),
                    BirthDate = birthDate,
                    FullName = $"{party.Name} {party.LastName}".Trim()
                }
            };

            var resp = new MyBimegozarCodesResponse();
            foreach (var o in options)
                resp.BimegozarCodes.Add(o);
            return resp;
        }

        private static string? FormatShamsiBirthDate(short? year, byte? month, byte? day)
        {
            if (year == null || month == null || day == null)
                return null;

            return $"{year:D4}/{month:D2}/{day:D2}";
        }
    }
}
