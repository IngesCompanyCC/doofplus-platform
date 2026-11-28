using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Repositories;
using IngesCompanyCCPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using IngesCompanyCCPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IngesCompanyCCPlatform.API.Monitoring.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class EquipmentCalibrationRepository(AppDbContext context)
    : BaseRepository<EquipmentCalibration>(context), IEquipmentCalibrationRepository
{
    public async Task<IEnumerable<EquipmentCalibration>> FindByEquipmentIdAsNoTrackingAsync(
        EquipmentId equipmentId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<EquipmentCalibration>()
            .AsNoTracking()
            .Where(calibration => calibration.EquipmentId == equipmentId)
            .OrderByDescending(calibration => calibration.CalibrationDate)
            .ThenByDescending(calibration => calibration.Id)
            .ToListAsync(cancellationToken);
    }
}
