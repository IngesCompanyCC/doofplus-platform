using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Aggregates;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Commands;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;

namespace IngesCompanyCCPlatform.API.Tests.Monitoring.Domain;

public class MonitoringAggregatesTests
{
    [Fact]
    public void RegisteringACalibrationShouldSetEquipmentFitAndUpdateItsDueDate()
    {
        var equipment = CreateEquipment();
        var calibrationDue = new DateOnly(2027, 1, 31);

        equipment.RecordCalibration("CERT-001", calibrationDue);

        Assert.Equal(ECalibrationStatus.Fit, equipment.CalibrationStatus);
        Assert.Equal(calibrationDue, equipment.CalibrationDue);
    }

    [Fact]
    public void EquipmentWithPastCalibrationDueShouldBeNotFit()
    {
        var equipment = CreateEquipment();
        equipment.RecordCalibration("CERT-001", new DateOnly(2026, 11, 20));

        equipment.RefreshCalibrationStatus(new DateOnly(2026, 11, 28));

        Assert.Equal(ECalibrationStatus.NotFit, equipment.CalibrationStatus);
    }

    [Fact]
    public void RegisteringAMaintenanceShouldUpdateNextMaintenance()
    {
        var equipment = CreateEquipment();
        var nextMaintenance = new DateOnly(2027, 2, 28);

        equipment.RecordMaintenance("Ana Supervisor", "WO-001", nextMaintenance);

        Assert.Equal(nextMaintenance, equipment.NextMaintenance);
        Assert.Equal("Ana Supervisor", equipment.MaintenanceOwner);
        Assert.Equal("WO-001", equipment.WorkOrder);
    }

    [Fact]
    public void EquipmentWithPastNextMaintenanceShouldBeOverdue()
    {
        var equipment = CreateEquipment();
        equipment.RecordMaintenance("Ana Supervisor", "WO-001", new DateOnly(2026, 11, 20));

        Assert.True(equipment.IsMaintenanceOverdue(new DateOnly(2026, 11, 28)));
    }

    private static Equipment CreateEquipment()
    {
        return new Equipment(new CreateEquipmentCommand(
            new EquipmentCode("EQ-MIX-01"),
            "High-shear mixer",
            "MIX-100",
            "Ate - Line 02",
            ECalibrationStatus.Fit,
            new DateOnly(2026, 12, 31),
            "CERT-INITIAL",
            new DateOnly(2027, 1, 31),
            "Maintenance team",
            "WO-INITIAL",
            "Operational"));
    }
}
