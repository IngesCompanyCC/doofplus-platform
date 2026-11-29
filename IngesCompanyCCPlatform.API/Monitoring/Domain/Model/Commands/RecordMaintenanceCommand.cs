namespace IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Commands;

public record RecordMaintenanceCommand(
    int EquipmentId,
    DateOnly MaintenanceDate,
    string PerformedBy,
    string WorkOrder,
    DateOnly NextMaintenance);
