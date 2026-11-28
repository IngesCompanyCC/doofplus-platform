namespace IngesCompanyCCPlatform.API.Monitoring.Interfaces.Rest.Resources;

public record CalibrationResource(
    int Id,
    DateOnly CalibrationDate,
    string Certificate,
    string PerformedBy,
    DateOnly CalibrationDue);
