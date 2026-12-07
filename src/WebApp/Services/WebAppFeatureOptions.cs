namespace eShop.WebApp.Services;

public class WebAppFeatureOptions
{
    public const string SectionName = "FeatureFlags";

    /// <summary>
    /// When true, basket line items stamped from Catalog carry ExportClassification into CreateOrder.
    /// Off by default.
    /// </summary>
    public bool CarryExportClassification { get; set; }
}
