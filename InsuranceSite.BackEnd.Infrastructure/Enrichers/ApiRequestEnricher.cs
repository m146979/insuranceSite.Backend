using Serilog.Core;
using Serilog.Events;

namespace InsuranceSite.BackEnd.Infrastructure.Logging
{
    public class ApiRequestEnricher : ILogEventEnricher
    {
        private readonly string _applicationName;
        private readonly string _environment;

        public ApiRequestEnricher(string applicationName, string environment)
        {
            _applicationName = applicationName;
            _environment = environment;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            ArgumentNullException.ThrowIfNull(logEvent);
            ArgumentNullException.ThrowIfNull(propertyFactory);
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(
                "ApplicationName", _applicationName));

            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(
                "Environment", _environment));
        }
    }
}