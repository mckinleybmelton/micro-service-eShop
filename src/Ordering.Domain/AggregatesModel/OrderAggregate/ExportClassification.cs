using System.Text.Json;
using System.Text.Json.Serialization;

namespace eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

/// <summary>
/// Export-control classification for a catalog/order line item.
/// Missing or unrecognized values are treated as <see cref="Controlled"/> (fail closed).
/// Values align with CatalogItemClassificationChanged / catalog API: Unrestricted | Controlled.
/// </summary>
[JsonConverter(typeof(ExportClassificationJsonConverter))]
public enum ExportClassification
{
    Unrestricted = 0,
    Controlled = 1
}

public static class ExportClassificationRules
{
    /// <summary>
    /// Resolves an optional inbound classification. Null/missing → Controlled.
    /// </summary>
    public static ExportClassification FromOptional(ExportClassification? value) =>
        value ?? ExportClassification.Controlled;

    /// <summary>
    /// Only explicit Unrestricted is treated as not export-controlled.
    /// </summary>
    public static bool IsExportControlled(ExportClassification value) =>
        value != ExportClassification.Unrestricted;
}

/// <summary>
/// Maps missing, empty, or unrecognized JSON values to <see cref="ExportClassification.Controlled"/>.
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

/// <summary>
/// Nullable companion so omitted JSON properties remain null and can be resolved via
/// <see cref="ExportClassificationRules.FromOptional"/>.
/// </summary>
public sealed class NullableExportClassificationJsonConverter : JsonConverter<ExportClassification?>
{
    private static readonly ExportClassificationJsonConverter Inner = new();

    public override ExportClassification? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        return Inner.Read(ref reader, typeof(ExportClassification), options);
    }

    public override void Write(Utf8JsonWriter writer, ExportClassification? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        Inner.Write(writer, value.Value, options);
    }
}
