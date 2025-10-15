using Serilog.Core;
using Serilog.Events;

namespace ServiceTemplate
{
    public class SourceContextEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            if (logEvent.Properties.TryGetValue("SourceContext", out var property))
            {
                var scalarValue = property as ScalarValue;
                var value = scalarValue?.Value as string;

                if (value?.StartsWith("ServiceTemplate.") ?? false)
                {
                    var lastElement = value.Split('.').LastOrDefault();
                    if (!string.IsNullOrEmpty(lastElement))
                    {
                        logEvent.AddOrUpdateProperty(new LogEventProperty("SourceContext", new ScalarValue(lastElement)));
                    }
                    return;
                }
            }
        }
    }
}
