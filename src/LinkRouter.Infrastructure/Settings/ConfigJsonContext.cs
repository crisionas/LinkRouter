using System.Text.Json.Serialization;
using LinkRouter.Routing;

namespace LinkRouter.Settings;

[JsonSourceGenerationOptions(
    WriteIndented = true,
    UseStringEnumConverter = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(Config))]
partial class ConfigJsonContext : JsonSerializerContext;
