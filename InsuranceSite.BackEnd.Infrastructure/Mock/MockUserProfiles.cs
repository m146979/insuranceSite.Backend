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

            // Keys are compared against the upper-cased username, so the pattern
            // literals must be upper-case too (case-insensitive matching by contract).
            var key = username.Trim().ToUpperInvariant();

            return key switch
            {
                "DINGBINESH_APIMANAGER46" or "FANAVARAN" => 0,
                "DINGBINESH_APIMANAGER21" => 101,
                "MOCKUSER" or "GENERALSUPPORT" => 1,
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
                "DINGBINESH_APIMANAGER46" or "FANAVARAN" => [AdminRoleConst, "EITSupportUser"],
                "GENERALSUPPORT" => [AdminRoleConst, "EITSupportUser", "GeneralSupport"],
                _ => [AdminRoleConst]
            };
        }
    }