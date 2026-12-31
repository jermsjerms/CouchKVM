// Minimal stand-in: JSON serialization context for Native AOT compatibility.
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Microsoft.PowerToys.Settings.UI.Library
{
    [JsonSourceGenerationOptions(
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        IncludeFields = true)]
    [JsonSerializable(typeof(MouseWithoutBordersSettings))]
    [JsonSerializable(typeof(MouseWithoutBordersProperties))]
    [JsonSerializable(typeof(BoolProperty))]
    [JsonSerializable(typeof(StringProperty))]
    [JsonSerializable(typeof(IntProperty))]

    [JsonSerializable(typeof(GenericProperty<HashSet<string>>))]
    [JsonSerializable(typeof(HotkeySettings))]
    [JsonSerializable(typeof(SettingPath))]
    public partial class SettingsSerializationContext : JsonSerializerContext
    {
    }
}
