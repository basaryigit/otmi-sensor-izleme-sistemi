from domain.models import SensorReading, ThresholdSettings


def is_gas_detected(durum):
    if durum is None:
        return False

    if durum == "":
        return False

    return durum.upper() != "NO_GAS"


def get_sensor_warning_messages(data, settings):
    reading = SensorReading.from_dict(data)
    settings = ThresholdSettings.from_dict(settings)

    uyari_mesajlari = []

    if (
        reading.sicaklik is not None
        and reading.sicaklik >= settings.sicaklik_ust_sinir
    ):
        uyari_mesajlari.append(
            "Sicaklik: "
            f"{reading.sicaklik:.1f} C"
        )

    if (
        reading.nem is not None
        and reading.nem >= settings.nem_ust_sinir
    ):
        uyari_mesajlari.append(
            "Nem: "
            f"{reading.nem:.1f} %"
        )

    if is_gas_detected(reading.mq2_durum):
        uyari_mesajlari.append(
            "MQ2: "
            f"{reading.mq2_durum}"
        )

    if (
        reading.mq2_analog is not None
        and reading.mq2_analog >=
        settings.mq2_analog_ust_sinir
    ):
        uyari_mesajlari.append(
            "MQ2 analog: "
            f"{reading.mq2_analog}"
        )

    if is_gas_detected(reading.mq8_durum):
        uyari_mesajlari.append(
            "MQ8: "
            f"{reading.mq8_durum}"
        )

    if (
        reading.mq8_analog is not None
        and reading.mq8_analog >=
        settings.mq8_analog_ust_sinir
    ):
        uyari_mesajlari.append(
            "MQ8 analog: "
            f"{reading.mq8_analog}"
        )

    return uyari_mesajlari


def has_sensor_warning(data, settings):
    return len(
        get_sensor_warning_messages(
            data,
            settings
        )
    ) > 0
