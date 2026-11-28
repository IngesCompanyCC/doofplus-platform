using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Repositories;
using IngesCompanyCCPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using IngesCompanyCCPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IngesCompanyCCPlatform.API.Monitoring.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class EquipmentMaintenanceRepository(AppDbContext context)
    : BaseRepository<EquipmentMaintenance>(context), IEquipmentMaintenanceRepository
{
    public async Task<IEnumerable<EquipmentMaintenance>> FindByEquipmentIdAsNoTrackingAsync(
        EquipmentId equipmentId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<EquipmentMaintenance>()
            .AsNoTracking()
            .Where(maintenance => maintenance.EquipmentId == equipmentId)
            .OrderByDescending(maintenance => maintenance.MaintenanceDate)
            .ThenByDescending(maintenance => maintenance.Id)
            .ToListAsync(cancellationToken);
    }
}
