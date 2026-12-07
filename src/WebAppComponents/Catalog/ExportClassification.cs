using System.Text.Json;
using System.Text.Json.Serialization;

namespace eShop.WebAppComponents.Catalog;

/// <summary>
/// Export-control classification mirrored from Catalog (CatalogItemClassificationChanged contract).
/// Values: Unrestricted | Controlled. Missing/unknown resolve to Controlled when carried to the basket.
/// </summary>
[JsonConverter(typeof(ExportClassificationJsonConverter))]
public enum ExportClassification
{
    Unrestricted = 0,
    Controlled = 1
}

public static class ExportClassificationRules
{
    public static ExportClassification FromOptional(ExportClassification? value) =>
        value ?? ExportClassification.Controlled;

    /// <summary>
    /// When carry is disabled, returns null so the field is omitted from the order payload.
    /// When enabled, stamps an explicit value (defaulting missing catalog values to Controlled).
    /// </summary>
    public static ExportClassification? ResolveForBasket(ExportClassification? catalogValue, bool carryEnabled) =>
        carryEnabled ? FromOptional(catalogValue) : null;
}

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
