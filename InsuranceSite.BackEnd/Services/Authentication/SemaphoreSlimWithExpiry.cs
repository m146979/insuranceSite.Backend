
namespace InsuranceSite.BackEnd.Services.Authentication
{
    internal sealed class SemaphoreSlimWithExpiry
    {
        public SemaphoreSlim Semaphore { get; }
        public DateTime LastAccessed { get; set; }
        public TimeSpan Expiry { get; }

        public SemaphoreSlimWithExpiry(int initialCount, int maxCount, TimeSpan expiry)
        {
            Semaphore = new SemaphoreSlim(initialCount, maxCount);
            LastAccessed = DateTime.UtcNow;
            Expiry = expiry;
        }
    }

}