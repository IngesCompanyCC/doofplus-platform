using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;
using IngesCompanyCCPlatform.API.Shared.Domain.Repositories;

namespace IngesCompanyCCPlatform.API.Monitoring.Domain.Repositories;

public interface IEquipmentMaintenanceRepository : IBaseRepository<EquipmentMaintenance>
{
    Task<IEnumerable<EquipmentMaintenance>> FindByEquipmentIdAsNoTrackingAsync(
        EquipmentId equipmentId,
        CancellationToken cancellationToken = default);
}
