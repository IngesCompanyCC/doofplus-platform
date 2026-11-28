using IngesCompanyCCPlatform.API.Monitoring.Application.CommandServices;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Aggregates;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Commands;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Errors;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Repositories;
using IngesCompanyCCPlatform.API.Shared.Application.Model;
using IngesCompanyCCPlatform.API.Shared.Domain.Repositories;

namespace IngesCompanyCCPlatform.API.Monitoring.Application.Internal.CommandServices;

/// <summary>
///     Command service of the equipment.
/// </summary>
public class EquipmentCommandService(
    IEquipmentRepository equipmentRepository,
    ISensorRepository sensorRepository,
    IEquipmentCalibrationRepository equipmentCalibrationRepository,
    IEquipmentMaintenanceRepository equipmentMaintenanceRepository,
    IUnitOfWork unitOfWork) : IEquipmentCommandService
{
    /// <inheritdoc />
    public async Task<Result<Equipment>> Handle(CreateEquipmentCommand command, CancellationToken cancellationToken)
    {
        if (await equipmentRepository.ExistsByCodeAsync(command.Code, cancellationToken))
            return Result<Equipment>.Failure(EquipmentErrors.DuplicateCode, MonitoringError.DuplicateEquipmentCode);

        var equipment = new Equipment(command);
        await equipmentRepository.AddAsync(equipment, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Equipment>.Success(equipment);
    }

    /// <inheritdoc />
    public async Task<Result<Equipment>> Handle(UpdateEquipmentCommand command, CancellationToken cancellationToken)
    {
        var equipment = await equipmentRepository.FindByIdAsync(command.EquipmentId, cancellationToken);
        if (equipment is null)
            return Result<Equipment>.Failure(EquipmentErrors.NotFoundById(command.EquipmentId),
                MonitoringError.EquipmentNotFound);

        equipment.Update(command);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Equipment>.Success(equipment);
    }

    /// <inheritdoc />
    public async Task<Result<Equipment>> Handle(DeleteEquipmentCommand command, CancellationToken cancellationToken)
    {
        var equipment = await equipmentRepository.FindByIdAsync(command.EquipmentId, cancellationToken);
        if (equipment is null)
            return Result<Equipment>.Failure(EquipmentErrors.NotFoundById(command.EquipmentId),
                MonitoringError.EquipmentNotFound);
        if (await sensorRepository.ExistsAssignedToBatchByEquipmentCodeAsync(equipment.Code, cancellationToken))
            return Result<Equipment>.Failure(EquipmentErrors.InUse, MonitoringError.EquipmentInUse);

        equipmentRepository.Remove(equipment);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Equipment>.Success(equipment);
    }

    /// <inheritdoc />
    public async Task<Result<EquipmentCalibration>> Handle(
        RecordCalibrationCommand command,
        CancellationToken cancellationToken)
    {
        var equipment = await equipmentRepository.FindByIdAsync(command.EquipmentId, cancellationToken);
        if (equipment is null)
            return Result<EquipmentCalibration>.Failure(
                EquipmentErrors.NotFoundById(command.EquipmentId),
                MonitoringError.EquipmentNotFound);

        var calibration = new EquipmentCalibration(
            new EquipmentId(command.EquipmentId),
            command.CalibrationDate,
            command.Certificate,
            command.PerformedBy,
            command.CalibrationDue);

        equipment.RecordCalibration(command.Certificate, command.CalibrationDue);
        await equipmentCalibrationRepository.AddAsync(calibration, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<EquipmentCalibration>.Success(calibration);
    }

    /// <inheritdoc />
    public async Task<Result<EquipmentMaintenance>> Handle(
        RecordMaintenanceCommand command,
        CancellationToken cancellationToken)
    {
        var equipment = await equipmentRepository.FindByIdAsync(command.EquipmentId, cancellationToken);
        if (equipment is null)
            return Result<EquipmentMaintenance>.Failure(
                EquipmentErrors.NotFoundById(command.EquipmentId),
                MonitoringError.EquipmentNotFound);

        var maintenance = new EquipmentMaintenance(
            new EquipmentId(command.EquipmentId),
            command.MaintenanceDate,
            command.PerformedBy,
            command.WorkOrder,
            command.NextMaintenance);

        equipment.RecordMaintenance(command.PerformedBy, command.WorkOrder, command.NextMaintenance);
        await equipmentMaintenanceRepository.AddAsync(maintenance, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<EquipmentMaintenance>.Success(maintenance);
    }
}
