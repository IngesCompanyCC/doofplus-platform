using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;

namespace IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;

/// <summary>
///     A preventive maintenance registered for a piece of equipment.
/// </summary>
public class EquipmentMaintenance
{
    protected EquipmentMaintenance()
    {
        PerformedBy = string.Empty;
        WorkOrder = string.Empty;
    }

    public EquipmentMaintenance(
        EquipmentId equipmentId,
        DateOnly maintenanceDate,
        string performedBy,
        string workOrder,
        DateOnly nextMaintenance) : this()
    {
        if (string.IsNullOrWhiteSpace(performedBy))
            throw new ArgumentException("The person who performed the maintenance is required.");
        if (string.IsNullOrWhiteSpace(workOrder))
            throw new ArgumentException("The work order is required.");

        EquipmentId = equipmentId;
        MaintenanceDate = maintenanceDate;
        PerformedBy = performedBy.Trim();
        WorkOrder = workOrder.Trim();
        NextMaintenance = nextMaintenance;
    }

    public int Id { get; }
    public EquipmentId EquipmentId { get; private set; }
    public DateOnly MaintenanceDate { get; private set; }
    public string PerformedBy { get; private set; }
    public string WorkOrder { get; private set; }
    public DateOnly NextMaintenance { get; private set; }
}