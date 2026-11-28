namespace IngesCompanyCCPlatform.API.Monitoring.Interfaces.Rest.Resources;

public record RecordMaintenanceResource(
    DateOnly MaintenanceDate,
    string PerformedBy,
    string WorkOrder,
    DateOnly NextMaintenance);
