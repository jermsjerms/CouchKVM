// Minimal stand-ins for the upstream Settings.UI.Library typed property wrappers.
using System.Text.Json.Serialization;

namespace Microsoft.PowerToys.Settings.UI.Library
{
    public class StringProperty : ICmdLineRepresentable
    {
        [JsonPropertyName("value")]
        public string Value { get; set; }

        public StringProperty(string value) { Value = value; }
        public StringProperty() { }

        public static bool TryParseFromCmd(string cmd, out object result) { result = cmd; return true; }
        public bool TryToCmdRepresentable(out string result) { result = Value; return true; }
    }

    public class BoolProperty : ICmdLineRepresentable
    {
        [JsonPropertyName("value")]
        public bool Value { get; set; }

        public BoolProperty(bool value) { Value = value; }
        public BoolProperty() { }

        public static bool TryParseFromCmd(string cmd, out object result) { result = bool.Parse(cmd); return true; }
        public bool TryToCmdRepresentable(out string result) { result = Value.ToString(); return true; }
    }

    public class IntProperty : ICmdLineRepresentable
    {
        [JsonPropertyName("value")]
        public int Value { get; set; }

        public IntProperty(int value) { Value = value; }
        public IntProperty() { }

        public static bool TryParseFromCmd(string cmd, out object result) { result = int.Parse(cmd); return true; }
        public bool TryToCmdRepresentable(out string result) { result = Value.ToString(); return true; }
    }
}
