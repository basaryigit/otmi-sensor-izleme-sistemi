from datetime import datetime


class SensorActivityTracker:

    def __init__(self, timeout_seconds=10):
        self.timeout_seconds = timeout_seconds
        self.last_seen_by_room = {}

    def mark_seen(self, room_name):
        if room_name:
            self.last_seen_by_room[room_name] = (
                datetime.now()
            )

    def is_active_timestamp(self, timestamp):
        if timestamp is None:
            return False

        try:
            if timestamp.tzinfo is not None:
                now = datetime.now(timestamp.tzinfo)
            else:
                now = datetime.now()

            difference = now - timestamp

            return (
                difference.total_seconds()
                <= self.timeout_seconds
            )

        except Exception as e:
            print(
                "[SENSOR_ACTIVITY] Sensor aktiflik "
                f"kontrol hatasi: {e}"
            )

            return False

    def prepare_latest_sensor_data(
        self,
        sensor,
        warning_checker
    ):
        sensor_data = dict(sensor)

        timestamp = sensor_data.get(
            "timestamp"
        )
        sensor_age_seconds = sensor_data.get(
            "sensor_age_seconds"
        )
        room_name = sensor_data.get(
            "oda_adi"
        ) or sensor_data.get(
            "oda"
        )
        last_seen = self.last_seen_by_room.get(
            room_name
        )

        if sensor_age_seconds is not None:
            sensor_data["sensor_age_seconds"] = float(
                sensor_age_seconds
            )

        if last_seen is not None:
            live_age_seconds = (
                datetime.now() - last_seen
            ).total_seconds()
            sensor_data["live_age_seconds"] = (
                live_age_seconds
            )
            sensor_data["sensor_aktif"] = (
                live_age_seconds
                <= self.timeout_seconds
            )
        else:
            sensor_data["live_age_seconds"] = None
            sensor_data["sensor_aktif"] = False

        print(
            "[SENSOR_ACTIVITY] Sensor durum: "
            f"{room_name} aktif="
            f"{sensor_data['sensor_aktif']} "
            f"live_age="
            f"{sensor_data['live_age_seconds']}"
        )

        sensor_data["son_veri_zamani"] = timestamp
        sensor_data["baglanti_durumu"] = (
            "BAGLI"
            if sensor_data["sensor_aktif"]
            else "BAGLANTI_YOK"
        )
        sensor_data["veri_guncel"] = sensor_data[
            "sensor_aktif"
        ]

        if not sensor_data["sensor_aktif"]:
            sensor_data["sicaklik"] = None
            sensor_data["nem"] = None
            sensor_data["mq2_analog"] = None
            sensor_data["mq2_durum"] = None
            sensor_data["mq8_analog"] = None
            sensor_data["mq8_durum"] = None

        sensor_data["tehlikeli"] = warning_checker(
            sensor_data
        )

        return sensor_data
