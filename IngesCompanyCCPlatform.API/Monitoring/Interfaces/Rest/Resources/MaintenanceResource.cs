namespace IngesCompanyCCPlatform.API.Monitoring.Interfaces.Rest.Resources;

public record MaintenanceResource(
    int Id,
    DateOnly MaintenanceDate,
    string PerformedBy,
    string WorkOrder,
    DateOnly NextMaintenance);
