namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base
{
    public interface IDynamicExternalApiRequest
    {
        Dictionary<string, string> QueryParameters { get; }
        Dictionary<string, string> HeaderParameters { get; }
        Dictionary<string, string> RouteParameters { get; }
        Dictionary<string, object> BodyParameters { get; }
        Dictionary<string, string> ODataParameters { get; }
    }
}
