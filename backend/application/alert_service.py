from domain.alert_rules import get_sensor_warning_messages


class AlertService:

    def __init__(self, database):
        self.database = database

    def get_sensor_warning_messages(self, sensor_data):
        settings = self.get_threshold_settings_safe()

        return get_sensor_warning_messages(
            sensor_data,
            settings
        )

    def has_sensor_warning(self, sensor_data):
        return (
            len(
                self.get_sensor_warning_messages(
                    sensor_data
                )
            )
            > 0
        )

    def get_threshold_settings_safe(self):
        try:
            return (
                self.database
                .get_threshold_settings()
            )

        except Exception as e:
            print(
                "[ALERT_SERVICE] Esik ayarlari okunamadi, "
                f"varsayilanlar kullaniliyor: {e}"
            )

            return None
