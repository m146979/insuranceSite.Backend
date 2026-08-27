namespace InsuranceSite.BackEnd.Application.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class CacheAttribute : Attribute
    {
        public int DurationInDays { get; }

        public CacheAttribute(int durationInDays = 1)
        {
            DurationInDays = durationInDays;
        }
    }
}
