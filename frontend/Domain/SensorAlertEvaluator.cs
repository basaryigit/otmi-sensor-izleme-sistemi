namespace otmi_arayuz.Domain;

public sealed class SensorAlertEvaluator
{
    public bool IsSensorActive(SensorData? sensor)
    {
        if (sensor == null || !sensor.sensor_aktif)
        {
            return false;
        }

        if (sensor.live_age_seconds is > 12)
        {
            return false;
        }

        return sensor.veri_guncel is not false;
    }

    public bool IsGasStatusDangerous(string? status)
    {
        return !string.IsNullOrWhiteSpace(status) &&
               !string.Equals(status, "NO_GAS", StringComparison.OrdinalIgnoreCase);
    }

    public bool HasAlert(SensorData? sensor, ThresholdSettings settings)
    {
        return GetAlertMessages(sensor, settings).Count > 0;
    }

    public IReadOnlyList<string> GetAlertMessages(
        SensorData? sensor,
        ThresholdSettings settings)
    {
        List<string> messages = [];
        if (!IsSensorActive(sensor) || sensor == null)
        {
            return messages;
        }

        if (sensor.sicaklik >= settings.sicaklik_ust_sinir)
        {
            messages.Add($"Sicaklik: {sensor.sicaklik.Value:0.0} C");
        }

        if (sensor.nem >= settings.nem_ust_sinir)
        {
            messages.Add($"Nem: {sensor.nem.Value:0.0} %");
        }

        if (IsGasStatusDangerous(sensor.mq2_durum))
        {
            messages.Add($"MQ2: {sensor.mq2_durum}");
        }

        if (sensor.mq2_analog >= settings.mq2_analog_ust_sinir)
        {
            messages.Add($"MQ2 analog: {sensor.mq2_analog.Value}");
        }

        if (IsGasStatusDangerous(sensor.mq8_durum))
        {
            messages.Add($"MQ8: {sensor.mq8_durum}");
        }

        if (sensor.mq8_analog >= settings.mq8_analog_ust_sinir)
        {
            messages.Add($"MQ8 analog: {sensor.mq8_analog.Value}");
        }

        return messages;
    }
}
