namespace InsuranceSite.BackEnd.Application.Mock;

/// <summary>
/// Permission IDs referenced by the React frontend routes and navigation.
/// Used to seed mock users with full dashboard access.
/// </summary>
public static class MockPermissions
{
    public static readonly IReadOnlyList<int> All =
    [
        341711, // Home
        341713, // Users section
        341714, // Create user
        341715, // User list
        341717,
        341718,
        343124,
        343109, // Reports section
        343110,
        343111, // Damage reports
        343112, // Product / policy reports
        343113, // Pre-auth reports
        343164, // Provider apps
        343641, // Active sessions
        343642, // Auth log history
        343643, // App products
        343645, // Healthcare facilities
        344182,
        344184,
        344185, // Healthcare facility users
        344249, // Service activation
    ];
}