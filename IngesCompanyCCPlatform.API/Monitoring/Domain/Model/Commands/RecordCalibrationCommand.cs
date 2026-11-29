namespace IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Commands;

public record RecordCalibrationCommand(
    int EquipmentId,
    DateOnly CalibrationDate,
    string Certificate,
    string PerformedBy,
    DateOnly CalibrationDue);
