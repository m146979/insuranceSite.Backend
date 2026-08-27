namespace InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS
{
    public interface ICustomFilterableRequest<TItem>
    {
        Func<TItem, bool>? CustomFilter { get; set; }
    }
}