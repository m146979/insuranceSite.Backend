namespace InsuranceSite.BackEnd.Application.Mock;

public class MockModeOptions
{
    public const string SectionName = "MockMode";

    public bool Enabled { get; set; }

    /// <summary>
    /// When true (and <see cref="Enabled"/> is false), only external ApiManager HTTP handlers are mocked.
    /// SQL, Elasticsearch, and local services remain real.
    /// </summary>
    public bool MockApiManagerOnly { get; set; }
}