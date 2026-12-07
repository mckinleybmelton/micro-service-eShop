using eShop.Catalog.API.Extensions;

namespace eShop.Catalog.API.IntegrationEvents;

public sealed class CatalogIntegrationEventService(ILogger<CatalogIntegrationEventService> logger,
    IEventBus eventBus,
    CatalogContext catalogContext,
    IIntegrationEventLogService integrationEventLogService)
    : ICatalogIntegrationEventService, IDisposable
{
    private volatile bool disposedValue;

    public async Task PublishThroughEventBusAsync(IntegrationEvent evt)
    {
        try
        {
            LogPublishing(evt);

            await integrationEventLogService.MarkEventAsInProgressAsync(evt.Id);
            await eventBus.PublishAsync(evt);
            await integrationEventLogService.MarkEventAsPublishedAsync(evt.Id);
        }
        catch (Exception ex)
        {
            CatalogApiTrace.LogCatalogIntegrationEventPublishFailed(
                logger,
                ex,
                evt.Id,
                evt.GetType().Name);
            await integrationEventLogService.MarkEventAsFailedAsync(evt.Id);
        }
    }

    public Task SaveEventAndCatalogContextChangesAsync(IntegrationEvent evt) =>
        SaveEventsAndCatalogContextChangesAsync([evt]);

    public async Task SaveEventsAndCatalogContextChangesAsync(IEnumerable<IntegrationEvent> events)
    {
        var eventList = events as IList<IntegrationEvent> ?? events.ToList();

        foreach (var evt in eventList)
        {
            CatalogApiTrace.LogCatalogIntegrationEventSaving(logger, evt.Id, evt.GetType().Name);

            if (evt is CatalogItemClassificationChangedIntegrationEvent classificationChanged)
            {
                CatalogApiTrace.LogCatalogItemClassificationChanged(
                    logger,
                    classificationChanged.ProductId,
                    classificationChanged.OldClassification,
                    classificationChanged.NewClassification);
                CatalogApiTrace.LogCatalogItemClassificationEventEnqueued(
                    logger,
                    classificationChanged.ProductId,
                    classificationChanged.Id);
            }
        }

        //Use of an EF Core resiliency strategy when using multiple DbContexts within an explicit BeginTransaction():
        //See: https://docs.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency            
        await ResilientTransaction.New(catalogContext).ExecuteAsync(async () =>
        {
            // Achieving atomicity between original catalog database operation and the IntegrationEventLog thanks to a local transaction
            await catalogContext.SaveChangesAsync();
            foreach (var evt in eventList)
            {
                await integrationEventLogService.SaveEventAsync(evt, catalogContext.Database.CurrentTransaction);
            }
        });
    }

    private void LogPublishing(IntegrationEvent evt)
    {
        if (evt is CatalogItemClassificationChangedIntegrationEvent classificationChanged)
        {
            CatalogApiTrace.LogCatalogIntegrationEventPublishing(
                logger,
                evt.Id,
                evt.GetType().Name,
                classificationChanged.ProductId);
            return;
        }

        // Structured fields only — never dump event payloads (order events may include buyer names).
        CatalogApiTrace.LogCatalogIntegrationEventPublishingWithoutItem(
            logger,
            evt.Id,
            evt.GetType().Name);
    }

    private void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                (integrationEventLogService as IDisposable)?.Dispose();
            }

            disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
