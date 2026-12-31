namespace Microsoft.PowerToys.Telemetry
{
    using System;

    /// <summary>Minimal stand-in for the upstream ETW trace helper.</summary>
    public class ETWTrace : IDisposable
    {
        public void Dispose() { }
    }
}
