namespace eShop.Catalog.API.Configuration;

public class CatalogFeatureOptions
{
    public const string SectionName = "FeatureFlags";

    /// <summary>
    /// When enabled, staff classification updates publish <c>CatalogItemClassificationChanged</c>.
    /// Off by default.
    /// </summary>
    public bool CatalogItemClassificationChanged { get; set; }
}
