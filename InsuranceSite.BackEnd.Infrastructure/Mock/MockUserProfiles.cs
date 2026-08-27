namespace InsuranceSite.BackEnd.Infrastructure.Mock;

/// <summary>
/// Resolves mock user corp/role metadata for JIRA Playwright scenarios and dev login.
/// </summary>
public static class MockUserProfiles
{
        private const string AdminRoleConst = "Admin";
    public static int ResolveCorpId(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return 1;

        var key = username.Trim().ToUpperInvariant();

        return key switch
        {
            "dingbinesh_apimanager46" or "fanavaran" => 0,
            "dingbinesh_apimanager21" => 101,
            "mockuser" or "generalsupport" => 1,
            _ => 1
        };
    }

    public static bool IsFanavaran(string? username) => ResolveCorpId(username) == 0;

    public static string[] ResolveRoles(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return [AdminRoleConst];

        var key = username.Trim().ToUpperInvariant();

        return key switch
        {
            "dingbinesh_apimanager46" or "fanavaran" => [AdminRoleConst, "EITSupportUser"],
            "generalsupport" => [AdminRoleConst, "EITSupportUser", "GeneralSupport"],
            _ => [AdminRoleConst]
        };
    }
}