using IngesCompanyCCPlatform.API.Monitoring.Application.Internal.QueryServices;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Queries;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Repositories;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Aggregates;
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.Entities;
using IngesCompanyCCPlatform.API.Shared.Domain.Repositories;

namespace IngesCompanyCCPlatform.API.Tests.Monitoring.Application;

/// <summary>
/// Tests for Monitoring query services.
/// </summary>
public class MonitoringQueryServiceTests
{
    [Fact]
    public async Task AlertQueryServiceGetsAllAlerts()
    {
        var repository = new FakeAlertRepository();
        var service = new AlertQueryService(repository);

        await service.Handle(new GetAllAlertsQuery(), CancellationToken.None);

        Assert.True(repository.ListWasCalled);
    }

    [Fact]
    public async Task AlertQueryServiceFiltersAlertsBySensorCode()
    {
        var repository = new FakeAlertRepository();
        var service = new AlertQueryService(repository);
        var query = new GetAllAlertsBySensorCodeQuery(new SensorCode("SN-001"));

        await service.Handle(query, CancellationToken.None);

        Assert.Equal("SN-001", repository.RequestedSensorCode);
    }

    [Fact]
    public async Task AlertQueryServiceFiltersAlertsByBatchCode()
    {
        var repository = new FakeAlertRepository();
        var service = new AlertQueryService(repository);
        var query = new GetAllAlertsByBatchCodeQuery("BATCH-001");

        await service.Handle(query, CancellationToken.None);

        Assert.Equal("BATCH-001", repository.RequestedBatchCode);
    }
    
    [Fact]
    public async Task AlertQueryServiceGetsAlertById()
    {
        var repository = new FakeAlertRepository();
        var service = new AlertQueryService(repository);

        await service.Handle(new GetAlertByIdQuery(10), CancellationToken.None);

        Assert.Equal(10, repository.RequestedId);
    }

    [Fact]
    public async Task AlertQueryServiceGetsAlertByCode()
    {
        var repository = new FakeAlertRepository();
        var service = new AlertQueryService(repository);
        var code = new AlertCode("ALT-001");

        await service.Handle(new GetAlertByCodeQuery(code), CancellationToken.None);

        Assert.Equal(code, repository.RequestedAlertCode);
    }

    [Fact]
    public async Task EquipmentQueryServiceGetsAllEquipment()
    {
        var repository = new FakeEquipmentRepository();
        var service = CreateEquipmentQueryService(repository);

        await service.Handle(new GetAllEquipmentQuery(), CancellationToken.None);

        Assert.True(repository.ListWasCalled);
    }

    [Fact]
    public async Task EquipmentQueryServiceGetsEquipmentById()
    {
        var repository = new FakeEquipmentRepository();
        var service = CreateEquipmentQueryService(repository);

        await service.Handle(new GetEquipmentByIdQuery(20), CancellationToken.None);

        Assert.Equal(20, repository.RequestedId);
    }

    [Fact]
    public async Task EquipmentQueryServiceGetsEquipmentByCode()
    {
        var repository = new FakeEquipmentRepository();
        var service = CreateEquipmentQueryService(repository);
        var code = new EquipmentCode("EQ-001");

        await service.Handle(new GetEquipmentByCodeQuery(code), CancellationToken.None);

        Assert.Equal(code, repository.RequestedEquipmentCode);
    }

    private static EquipmentQueryService CreateEquipmentQueryService(IEquipmentRepository repository)
    {
        return new EquipmentQueryService(
            repository,
            new FakeEquipmentCalibrationRepository(),
            new FakeEquipmentMaintenanceRepository());
    }

    [Fact]
    public async Task ReadingQueryServiceGetsAllReadings()
    {
        var repository = new FakeReadingRepository();
        var service = new ReadingQueryService(repository);

        await service.Handle(new GetAllReadingsQuery(), CancellationToken.None);

        Assert.True(repository.ListWasCalled);
    }

    [Fact]
    public async Task ReadingQueryServiceFiltersReadingsBySensorCode()
    {
        var repository = new FakeReadingRepository();
        var service = new ReadingQueryService(repository);
        var code = new SensorCode("SN-001");

        await service.Handle(new GetAllReadingsBySensorCodeQuery(code), CancellationToken.None);

        Assert.Equal(code, repository.RequestedSensorCode);
    }

    [Fact]
    public async Task ReadingQueryServiceFiltersReadingsByBatchCode()
    {
        var repository = new FakeReadingRepository();
        var service = new ReadingQueryService(repository);

        await service.Handle(new GetAllReadingsByBatchCodeQuery("BATCH-001"), CancellationToken.None);

        Assert.Equal("BATCH-001", repository.RequestedBatchCode);
    }

    [Fact]
    public async Task ReadingQueryServiceGetsReadingById()
    {
        var repository = new FakeReadingRepository();
        var service = new ReadingQueryService(repository);

        await service.Handle(new GetReadingByIdQuery(30), CancellationToken.None);

        Assert.Equal(30, repository.RequestedId);
    }

    [Fact]
    public async Task SensorQueryServiceGetsAllSensors()
    {
        var repository = new FakeSensorRepository();
        var service = new SensorQueryService(repository);

        await service.Handle(new GetAllSensorsQuery(), CancellationToken.None);

        Assert.True(repository.ListWasCalled);
    }

    [Fact]
    public async Task SensorQueryServiceFiltersSensorsByEquipmentCode()
    {
        var repository = new FakeSensorRepository();
        var service = new SensorQueryService(repository);
        var code = new EquipmentCode("EQ-001");

        await service.Handle(new GetAllSensorsByEquipmentCodeQuery(code), CancellationToken.None);

        Assert.Equal(code, repository.RequestedEquipmentCode);
    }

    [Fact]
    public async Task SensorQueryServiceGetsSensorById()
    {
        var repository = new FakeSensorRepository();
        var service = new SensorQueryService(repository);

        await service.Handle(new GetSensorByIdQuery(40), CancellationToken.None);

        Assert.Equal(40, repository.RequestedId);
    }
    
    
    private class FakeAlertRepository : IAlertRepository
    {
        public bool ListWasCalled { get; private set; }
        public int RequestedId { get; private set; }
        public string? RequestedSensorCode { get; private set; }
        public string? RequestedBatchCode { get; private set; }
        public AlertCode? RequestedAlertCode { get; private set; }

        public Task<IEnumerable<Alert>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
        {
            ListWasCalled = true;
            return Task.FromResult<IEnumerable<Alert>>(Array.Empty<Alert>());
        }

        public Task<IEnumerable<Alert>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<Alert>>(Array.Empty<Alert>());

        public Task<Alert?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<Alert?>(null);

        public Task<Alert?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
        {
            RequestedId = id;
            return Task.FromResult<Alert?>(null);
        }

        public Task<Alert?> FindByCodeAsNoTrackingAsync(AlertCode code, CancellationToken cancellationToken = default)
        {
            RequestedAlertCode = code;
            return Task.FromResult<Alert?>(null);
        }

        public Task<IEnumerable<Alert>> FindAllBySensorCodeAsNoTrackingAsync(string sensorCode, CancellationToken cancellationToken = default)
        {
            RequestedSensorCode = sensorCode;
            return Task.FromResult<IEnumerable<Alert>>(Array.Empty<Alert>());
        }

        public Task<IEnumerable<Alert>> FindAllByBatchCodeAsNoTrackingAsync(string batchCode, CancellationToken cancellationToken = default)
        {
            RequestedBatchCode = batchCode;
            return Task.FromResult<IEnumerable<Alert>>(Array.Empty<Alert>());
        }

        public Task<bool> ExistsByCodeAsync(AlertCode code, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        public Task AddAsync(Alert entity, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Update(Alert entity) { }
        public void Remove(Alert entity) { }
    }

    private class FakeEquipmentRepository : IEquipmentRepository
    {
        public bool ListWasCalled { get; private set; }
        public int RequestedId { get; private set; }
        public EquipmentCode? RequestedEquipmentCode { get; private set; }

        public Task<IEnumerable<Equipment>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
        {
            ListWasCalled = true;
            return Task.FromResult<IEnumerable<Equipment>>(Array.Empty<Equipment>());
        }

        public Task<IEnumerable<Equipment>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<Equipment>>(Array.Empty<Equipment>());

        public Task<Equipment?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<Equipment?>(null);

        public Task<Equipment?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
        {
            RequestedId = id;
            return Task.FromResult<Equipment?>(null);
        }

        public Task<Equipment?> FindByCodeAsNoTrackingAsync(EquipmentCode code, CancellationToken cancellationToken = default)
        {
            RequestedEquipmentCode = code;
            return Task.FromResult<Equipment?>(null);
        }

        public Task<bool> ExistsByCodeAsync(EquipmentCode code, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        public Task AddAsync(Equipment entity, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Update(Equipment entity) { }
        public void Remove(Equipment entity) { }
    }

    private class FakeEquipmentCalibrationRepository : IEquipmentCalibrationRepository
    {
        public Task<IEnumerable<EquipmentCalibration>> FindByEquipmentIdAsNoTrackingAsync(
            EquipmentId equipmentId,
            CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<EquipmentCalibration>>(Array.Empty<EquipmentCalibration>());

        public Task<IEnumerable<EquipmentCalibration>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<EquipmentCalibration>>(Array.Empty<EquipmentCalibration>());

        public Task<IEnumerable<EquipmentCalibration>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<EquipmentCalibration>>(Array.Empty<EquipmentCalibration>());

        public Task<EquipmentCalibration?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<EquipmentCalibration?>(null);

        public Task<EquipmentCalibration?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<EquipmentCalibration?>(null);

        public Task AddAsync(EquipmentCalibration entity, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Update(EquipmentCalibration entity) { }
        public void Remove(EquipmentCalibration entity) { }
    }

    private class FakeEquipmentMaintenanceRepository : IEquipmentMaintenanceRepository
    {
        public Task<IEnumerable<EquipmentMaintenance>> FindByEquipmentIdAsNoTrackingAsync(
            EquipmentId equipmentId,
            CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<EquipmentMaintenance>>(Array.Empty<EquipmentMaintenance>());

        public Task<IEnumerable<EquipmentMaintenance>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<EquipmentMaintenance>>(Array.Empty<EquipmentMaintenance>());

        public Task<IEnumerable<EquipmentMaintenance>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<EquipmentMaintenance>>(Array.Empty<EquipmentMaintenance>());

        public Task<EquipmentMaintenance?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<EquipmentMaintenance?>(null);

        public Task<EquipmentMaintenance?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<EquipmentMaintenance?>(null);

        public Task AddAsync(EquipmentMaintenance entity, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Update(EquipmentMaintenance entity) { }
        public void Remove(EquipmentMaintenance entity) { }
    }

    private class FakeReadingRepository : IReadingRepository
    {
        public bool ListWasCalled { get; private set; }
        public int RequestedId { get; private set; }
        public SensorCode? RequestedSensorCode { get; private set; }
        public string? RequestedBatchCode { get; private set; }

        public Task<IEnumerable<Reading>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
        {
            ListWasCalled = true;
            return Task.FromResult<IEnumerable<Reading>>(Array.Empty<Reading>());
        }

        public Task<IEnumerable<Reading>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<Reading>>(Array.Empty<Reading>());

        public Task<Reading?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<Reading?>(null);

        public Task<Reading?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
        {
            RequestedId = id;
            return Task.FromResult<Reading?>(null);
        }

        public Task<IEnumerable<Reading>> FindAllBySensorCodeAsNoTrackingAsync(SensorCode sensorCode, CancellationToken cancellationToken = default)
        {
            RequestedSensorCode = sensorCode;
            return Task.FromResult<IEnumerable<Reading>>(Array.Empty<Reading>());
        }

        public Task<IEnumerable<Reading>> FindAllByBatchCodeAsNoTrackingAsync(string batchCode, CancellationToken cancellationToken = default)
        {
            RequestedBatchCode = batchCode;
            return Task.FromResult<IEnumerable<Reading>>(Array.Empty<Reading>());
        }

        public Task AddAsync(Reading entity, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Update(Reading entity) { }
        public void Remove(Reading entity) { }
    }

    private class FakeSensorRepository : ISensorRepository
    {
        public bool ListWasCalled { get; private set; }
        public int RequestedId { get; private set; }
        public EquipmentCode? RequestedEquipmentCode { get; private set; }

        public Task<IEnumerable<Sensor>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
        {
            ListWasCalled = true;
            return Task.FromResult<IEnumerable<Sensor>>(Array.Empty<Sensor>());
        }

        public Task<IEnumerable<Sensor>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IEnumerable<Sensor>>(Array.Empty<Sensor>());

        public Task<Sensor?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<Sensor?>(null);

        public Task<Sensor?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
        {
            RequestedId = id;
            return Task.FromResult<Sensor?>(null);
        }

        public Task<IEnumerable<Sensor>> FindAllByEquipmentCodeAsNoTrackingAsync(EquipmentCode equipmentCode, CancellationToken cancellationToken = default)
        {
            RequestedEquipmentCode = equipmentCode;
            return Task.FromResult<IEnumerable<Sensor>>(Array.Empty<Sensor>());
        }

        public Task<bool> ExistsByCodeAsync(SensorCode code, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        public Task<bool> ExistsByDeviceIdAsync(DeviceId deviceId, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        public Task<Sensor?> FindByCodeAsNoTrackingAsync(SensorCode code, CancellationToken cancellationToken = default)
            => Task.FromResult<Sensor?>(null);

        public Task<Sensor?> FindByDeviceIdAsNoTrackingAsync(DeviceId deviceId, CancellationToken cancellationToken = default)
            => Task.FromResult<Sensor?>(null);

        public Task<bool> ExistsAssignedToBatchByEquipmentCodeAsync(EquipmentCode equipmentCode, CancellationToken cancellationToken = default)
            => Task.FromResult(false);

        public Task AddAsync(Sensor entity, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public void Update(Sensor entity) { }
        public void Remove(Sensor entity) { }
    }


}