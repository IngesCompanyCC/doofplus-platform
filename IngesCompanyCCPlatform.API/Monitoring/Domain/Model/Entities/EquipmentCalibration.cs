using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;

namespace IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;

public class EquipmentCalibration
{
    protected EquipmentCalibration()
    {
        Certificate = string.Empty;
        PerformedBy = string.Empty;
    }

    public EquipmentCalibration(
        EquipmentId equipmentId,
        DateOnly calibrationDate,
        string certificate,
        string performedBy,
        DateOnly calibrationDue) : this()
    {
        if (string.IsNullOrWhiteSpace(certificate))
            throw new ArgumentException("The calibration certificate is required.");
        if (string.IsNullOrWhiteSpace(performedBy))
            throw new ArgumentException("The person who performed the calibration is required.");

        EquipmentId = equipmentId;
        CalibrationDate = calibrationDate;
        Certificate = certificate.Trim();
        PerformedBy = performedBy.Trim();
        CalibrationDue = calibrationDue;
    }

    public int Id { get; }
    public EquipmentId EquipmentId { get; private set; }
    public DateOnly CalibrationDate { get; private set; }
    public string Certificate { get; private set; }
    public string PerformedBy { get; private set; }
    public DateOnly CalibrationDue { get; private set; }
}