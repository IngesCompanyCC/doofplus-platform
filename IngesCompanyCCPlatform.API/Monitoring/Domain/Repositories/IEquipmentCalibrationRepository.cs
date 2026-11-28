using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;
using IngesCompanyCCPlatform.API.Shared.Domain.Repositories;

namespace IngesCompanyCCPlatform.API.Monitoring.Domain.Repositories;

public interface IEquipmentCalibrationRepository : IBaseRepository<EquipmentCalibration>
{
    Task<IEnumerable<EquipmentCalibration>> FindByEquipmentIdAsNoTrackingAsync(
        EquipmentId equipmentId,
        CancellationToken cancellationToken = default);
}
