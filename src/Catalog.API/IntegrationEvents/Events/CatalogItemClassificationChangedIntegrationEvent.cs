namespace eShop.Catalog.API.IntegrationEvents.Events;

// Integration Events notes:
// An Event is “something that has happened in the past”, therefore its name has to be past tense.
// An Integration Event is an event that can cause side effects to other microservices, Bounded-Contexts or external systems.
//
// Field names coordinated with basket→order classification work (MS-15 / GULF-4):
// ProductId, OldClassification, NewClassification as "Unrestricted" | "Controlled" strings.
// Platform logging (§8): always log ProductId (catalog item ID); never log customer PII.
public record CatalogItemClassificationChangedIntegrationEvent(
    int ProductId,
    string OldClassification,
    string NewClassification) : IntegrationEvent;
