namespace InsuranceSite.BackEnd.Infrastructure.Annotations
{
    /// <summary>
    /// Marks a class as an external API query command.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ExternalApiQueryAttribute : Attribute { }

    /// <summary>
    /// Marks a property as a body parameter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class BodyParamAttribute : Attribute { }

    /// <summary>
    /// Marks a property as a header parameter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class HeaderParamAttribute : Attribute { }

    /// <summary>
    /// Marks a property as a URL path parameter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class UrlParamAttribute : Attribute { }

    /// <summary>
    /// Marks a property as a query string parameter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class QueryStringParamAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ODataFilterAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ODataTopAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ODataSkipAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ODataOrderByAttribute : Attribute { }

    /// <summary>
    /// Marks a property as the OData $select parameter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ODataSelectAttribute : Attribute { }

    /// <summary>
    /// Marks a property as the OData $expand parameter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ODataExpandAttribute : Attribute { }

    /// <summary>
    /// Marks a property as the OData $count parameter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ODataCountAttribute : Attribute { }

}
