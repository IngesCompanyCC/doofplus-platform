namespace IngesCompanyCCPlatform.API.Monitoring.Interfaces.Rest.Resources;

public record RecordCalibrationResource(
    DateOnly CalibrationDate,
    string Certificate,
    string PerformedBy,
    DateOnly CalibrationDue);
