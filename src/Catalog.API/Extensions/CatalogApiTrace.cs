namespace eShop.Catalog.API.Extensions;

/// <summary>
/// Platform logging for Catalog compliance-related paths.
/// Every line includes CatalogItemId; never log customer PII.
/// </summary>
internal static partial class CatalogApiTrace
{
    [LoggerMessage(
        EventId = 1,
        EventName = "CatalogItemClassificationChanged",
        Level = LogLevel.Information,
        Message = "Catalog item {CatalogItemId} classification changed from {OldClassification} to {NewClassification}")]
    public static partial void LogCatalogItemClassificationChanged(
        ILogger logger,
        int catalogItemId,
        string oldClassification,
        string newClassification);

    [LoggerMessage(
        EventId = 2,
        EventName = "CatalogItemClassificationEventEnqueued",
        Level = LogLevel.Information,
        Message = "Enqueued CatalogItemClassificationChanged for catalog item {CatalogItemId} (IntegrationEventId: {IntegrationEventId})")]
    public static partial void LogCatalogItemClassificationEventEnqueued(
        ILogger logger,
        int catalogItemId,
        Guid integrationEventId);

    [LoggerMessage(
        EventId = 3,
        EventName = "CatalogIntegrationEventPublishing",
        Level = LogLevel.Information,
        Message = "Publishing integration event {IntegrationEventId} ({IntegrationEventType}) for catalog item {CatalogItemId}")]
    public static partial void LogCatalogIntegrationEventPublishing(
        ILogger logger,
        Guid integrationEventId,
        string integrationEventType,
        int catalogItemId);

    [LoggerMessage(
        EventId = 4,
        EventName = "CatalogIntegrationEventPublishingWithoutItem",
        Level = LogLevel.Information,
        Message = "Publishing integration event {IntegrationEventId} ({IntegrationEventType})")]
    public static partial void LogCatalogIntegrationEventPublishingWithoutItem(
        ILogger logger,
        Guid integrationEventId,
        string integrationEventType);

    [LoggerMessage(
        EventId = 5,
        EventName = "CatalogIntegrationEventPublishFailed",
        Level = LogLevel.Error,
        Message = "Error publishing integration event {IntegrationEventId} ({IntegrationEventType})")]
    public static partial void LogCatalogIntegrationEventPublishFailed(
        ILogger logger,
        Exception exception,
        Guid integrationEventId,
        string integrationEventType);

    [LoggerMessage(
        EventId = 6,
        EventName = "CatalogIntegrationEventSaving",
        Level = LogLevel.Information,
        Message = "Saving catalog changes with integration event {IntegrationEventId} ({IntegrationEventType})")]
    public static partial void LogCatalogIntegrationEventSaving(
        ILogger logger,
        Guid integrationEventId,
        string integrationEventType);

    [LoggerMessage(
        EventId = 7,
        EventName = "CatalogOrderStockCheck",
        Level = LogLevel.Information,
        Message = "Handling stock check for order {OrderId} (IntegrationEventId: {IntegrationEventId})")]
    public static partial void LogCatalogOrderStockCheck(
        ILogger logger,
        int orderId,
        Guid integrationEventId);
}
