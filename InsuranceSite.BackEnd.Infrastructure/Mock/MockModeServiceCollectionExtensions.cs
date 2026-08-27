using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Extensions;

public static class MockModeServiceCollectionExtensions
{
    public static bool IsMockModeEnabled(this IConfiguration configuration) =>
        configuration.GetValue<bool>("MockMode:Enabled");

    public static bool IsMockApiManagerOnlyEnabled(this IConfiguration configuration) =>
        configuration.GetValue<bool>("MockMode:MockApiManagerOnly");

    public static bool IsAnyMockEnabled(this IConfiguration configuration) =>
        configuration.IsMockModeEnabled() || configuration.IsMockApiManagerOnlyEnabled();
}
