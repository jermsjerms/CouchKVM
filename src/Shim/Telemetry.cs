using System;

namespace Microsoft.PowerToys.Telemetry
{
    public enum SeverityLevel
    {
        Information = 0,
        Warning = 1,
        Error = 2,
    }

    public enum PartA_PrivTags
    {
        ProductAndServiceUsage = 0,
    }

    public interface IEvent
    {
        PartA_PrivTags PartA_PrivTags { get; }
    }

    public abstract class EventBase : IEvent
    {
        public PartA_PrivTags PartA_PrivTags => PartA_PrivTags.ProductAndServiceUsage;
    }

    public static class Telemetry
    {
        public static bool Log(IEvent telemetryEvent) => true;
    }
}

namespace Microsoft.PowerToys.Telemetry.Events
{
    public static class Events
    {
        public static bool Log(IEvent telemetryEvent) => true;
    }
}

namespace MouseWithoutBorders.Telemetry
{
    public class PowerToysTelemetry
    {
        public static readonly PowerToysTelemetry Log = new PowerToysTelemetry();
        public void WriteEvent<T>(T telemetryEvent) where T : Microsoft.PowerToys.Telemetry.IEvent { }
    }
}

