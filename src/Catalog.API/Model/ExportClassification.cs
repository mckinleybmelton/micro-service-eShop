using System.Text.Json;
using System.Text.Json.Serialization;

namespace eShop.Catalog.API.Model;

/// <summary>
/// Export-control classification for a catalog item.
/// New items default to <see cref="Controlled"/> until compliance reviews them.
/// </summary>
[JsonConverter(typeof(ExportClassificationJsonConverter))]
public enum ExportClassification
{
    Unrestricted = 0,
    Controlled = 1
}

/// <summary>
/// Serializes classifications as "Unrestricted" / "Controlled" strings for API and events.
/// Missing or unrecognized values map to <see cref="ExportClassification.Controlled"/>.
/// </summary>
public sealed class ExportClassificationJsonConverter : JsonConverter<ExportClassification>
{
    public override ExportClassification Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return ExportClassification.Controlled;

            case JsonTokenType.String:
                {
                    var raw = reader.GetString();
                    if (string.IsNullOrWhiteSpace(raw))
                    {
                        return ExportClassification.Controlled;
                    }

                    if (Enum.TryParse(raw, ignoreCase: true, out ExportClassification parsed)
                        && Enum.IsDefined(parsed))
                    {
                        return parsed;
                    }

                    return ExportClassification.Controlled;
                }

            case JsonTokenType.Number:
                if (reader.TryGetInt32(out var number)
                    && Enum.IsDefined(typeof(ExportClassification), number))
                {
                    return (ExportClassification)number;
                }

                return ExportClassification.Controlled;

            default:
                return ExportClassification.Controlled;
        }
    }

    public override void Write(Utf8JsonWriter writer, ExportClassification value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
