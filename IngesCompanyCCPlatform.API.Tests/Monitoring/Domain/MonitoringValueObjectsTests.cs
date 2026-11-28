
using IngesCompanyCCPlatform.API.Monitoring.Domain.Model.ValueObjects;

namespace IngesCompanyCCPlatform.API.Tests.Monitoring.Domain;

/// <summary>
///     Tests of the value objects of Monitoring: codes, identifiers and enumerations.
/// </summary>
public class MonitoringValueObjectsTests
{
    [Theory]
    [InlineData("ALT-26031")]
    [InlineData("ALERT26031")]
    public void AValidAlertCodeIsKept(string value)
    {
        Assert.Equal(value, new AlertCode(value).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ALT 26031")]
    [InlineData("-ALT")]
    [InlineData("ALT--26031")]
    public void AnInvalidAlertCodeIsRejected(string value)
    {
        Assert.Throws<ArgumentException>(() => new AlertCode(value));
    }

    [Fact]
    public void AnAlertCodeLongerThanFiftyCharactersIsRejected()
    {
        var value = new string('A', 51);

        Assert.Throws<ArgumentException>(() => new AlertCode(value));
    }

    [Theory]
    [InlineData("EQ-26031")]
    [InlineData("EQUIPMENT26031")]
    public void AValidEquipmentCodeIsKept(string value)
    {
        Assert.Equal(value, new EquipmentCode(value).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("EQ 26031")]
    [InlineData("-EQ")]
    [InlineData("EQ--26031")]
    public void AnInvalidEquipmentCodeIsRejected(string value)
    {
        Assert.Throws<ArgumentException>(() => new EquipmentCode(value));
    }

    [Fact]
    public void AnEquipmentCodeLongerThanThirtyCharactersIsRejected()
    {
        var value = new string('A', 31);

        Assert.Throws<ArgumentException>(() => new EquipmentCode(value));
    }

    [Theory]
    [InlineData("SN-26031")]
    [InlineData("SENSOR26031")]
    public void AValidSensorCodeIsKept(string value)
    {
        Assert.Equal(value, new SensorCode(value).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("SN 26031")]
    [InlineData("-SN")]
    [InlineData("SN--26031")]
    public void AnInvalidSensorCodeIsRejected(string value)
    {
        Assert.Throws<ArgumentException>(() => new SensorCode(value));
    }

    [Fact]
    public void ASensorCodeLongerThanThirtyCharactersIsRejected()
    {
        var value = new string('A', 31);

        Assert.Throws<ArgumentException>(() => new SensorCode(value));
    }

    [Theory]
    [InlineData("tb-7f3a2c91-coat02-temp")]
    [InlineData("DEVICE123")]
    public void AValidDeviceIdIsKept(string value)
    {
        Assert.Equal(value, new DeviceId(value).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("DEVICE 123")]
    [InlineData("-DEVICE")]
    [InlineData("DEVICE--123")]
    public void AnInvalidDeviceIdIsRejected(string value)
    {
        Assert.Throws<ArgumentException>(() => new DeviceId(value));
    }

    [Fact]
    public void ADeviceIdLongerThanOneHundredCharactersIsRejected()
    {
        var value = new string('A', 101);

        Assert.Throws<ArgumentException>(() => new DeviceId(value));
    }

    [Fact]
    public void AlertIdSupportsImplicitConversions()
    {
        AlertId id = 10;
        int value = id;

        Assert.Equal(10, value);
        Assert.Equal("10", id.ToString());
    }

    [Fact]
    public void EquipmentIdSupportsImplicitConversions()
    {
        EquipmentId id = 20;
        int value = id;

        Assert.Equal(20, value);
        Assert.Equal("20", id.ToString());
    }

    [Fact]
    public void ReadingIdSupportsImplicitConversions()
    {
        ReadingId id = 30;
        int value = id;

        Assert.Equal(30, value);
        Assert.Equal("30", id.ToString());
    }

    [Fact]
    public void SensorIdSupportsImplicitConversions()
    {
        SensorId id = 40;
        int value = id;

        Assert.Equal(40, value);
        Assert.Equal("40", id.ToString());
    }

    [Fact]
    public void AlertEnumsContainTheirExpectedValues()
    {
        Assert.Equal(
            new[] { EAlertSeverity.Warning, EAlertSeverity.Critical },
            Enum.GetValues<EAlertSeverity>());

        Assert.Equal(
            new[] { EAlertStatus.Open, EAlertStatus.Acknowledged, EAlertStatus.UnderInvestigation },
            Enum.GetValues<EAlertStatus>());
    }

    [Fact]
    public void EquipmentAndSensorEnumsContainTheirExpectedValues()
    {
        Assert.Equal(
            new[] { ECalibrationStatus.Fit, ECalibrationStatus.Due, ECalibrationStatus.NotFit },
            Enum.GetValues<ECalibrationStatus>());

        Assert.Equal(
            new[] { ESensorStatus.Active, ESensorStatus.Offline },
            Enum.GetValues<ESensorStatus>());

        Assert.Equal(
            new[] { ESensorType.Temperature, ESensorType.Humidity, ESensorType.Pressure },
            Enum.GetValues<ESensorType>());
    }
}
