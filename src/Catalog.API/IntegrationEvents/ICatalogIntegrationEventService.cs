namespace eShop.Catalog.API.IntegrationEvents;

public interface ICatalogIntegrationEventService
{
    Task SaveEventAndCatalogContextChangesAsync(IntegrationEvent evt);
    Task SaveEventsAndCatalogContextChangesAsync(IEnumerable<IntegrationEvent> events);
    Task PublishThroughEventBusAsync(IntegrationEvent evt);
}
