from application.alert_service import AlertService
from application.sensor_activity import SensorActivityTracker
from infrastructure.telegram_notifier import TelegramNotifier


class SensorService:

    SENSOR_TIMEOUT_SECONDS = 10

    def __init__(
        self,
        database,
        notifier=None,
        alert_service=None,
        activity_tracker=None
    ):
        self.database = database
        self.notifier = notifier or TelegramNotifier()
        self.alert_service = (
            alert_service
            or AlertService(database)
        )
        self.activity_tracker = (
            activity_tracker
            or SensorActivityTracker(
                self.SENSOR_TIMEOUT_SECONDS
            )
        )

    # =========================================================
    # SENSOR VERISINI ISLE
    # =========================================================

    def process_sensor_data(self, data):
        incoming_room = (data.get("oda") or "").strip()
        if not self.database.sensor_room_exists(incoming_room):
            print(
                f"[YOK SAYILDI] Kayitli olmayan oda: {incoming_room or '-'}"
            )
            return {
                "sensor_id": None,
                "tehlikeli": False,
                "ignored": True
            }

        data = self.database.resolve_sensor_room(data)
        oda = data.get("oda")

        print(f"Veri isleniyor: {oda}")

        uyari_mesajlari = (
            self.get_sensor_warning_messages(data)
        )

        tehlikeli_durum = len(uyari_mesajlari) > 0

        sensor_id = self.database.save_sensor_data(data)

        self.activity_tracker.mark_seen(oda)

        if tehlikeli_durum:
            print(
                f"[UYARI] {oda} icin "
                "sakincali sensor durumu tespit edildi."
            )

            self.notifier.send_alerts(
                data,
                uyari_mesajlari
            )
        else:
            print(
                f"[NORMAL] {oda} sensor durumu normal."
            )

        return {
            "sensor_id": sensor_id,
            "tehlikeli": tehlikeli_durum
        }

    # =========================================================
    # TEHLIKE KONTROLU
    # =========================================================

    def check_sensor_status(self, data):
        return self.alert_service.has_sensor_warning(
            data
        )

    def get_sensor_warning_messages(self, data):
        return (
            self.alert_service
            .get_sensor_warning_messages(data)
        )

    # =========================================================
    # TELEGRAM TEST
    # =========================================================

    def send_test_telegram_message(self):
        return self.notifier.send_test_message()

    # =========================================================
    # SENSOR AKTIF MI?
    # =========================================================

    def sensor_aktif_mi(self, timestamp):
        return self.activity_tracker.is_active_timestamp(
            timestamp
        )

    # =========================================================
    # ODA ISLEMLERI
    # =========================================================

    def get_rooms(self):
        return self.database.get_rooms()

    def get_room(self, room_id):
        return self.database.get_room(room_id)

    def add_room(self, room_name):
        return self.database.add_room(room_name)

    def delete_room(self, room_id):
        return self.database.delete_room(room_id)

    # =========================================================
    # SON SENSOR VERILERI
    # =========================================================

    def get_latest_sensor_data(self):
        sensorler = (
            self.database
            .get_latest_sensor_data()
        )

        if sensorler is None:
            return []

        return [
            self.activity_tracker
            .prepare_latest_sensor_data(
                sensor,
                self.check_sensor_status
            )
            for sensor in sensorler
        ]

    # =========================================================
    # SON KAYITLAR
    # =========================================================

    def get_recent_sensor_logs(
        self,
        limit=20
    ):
        return (
            self.database
            .get_recent_sensor_logs(
                limit
            )
        )

    # =========================================================
    # SENSOR GECMISI
    # =========================================================

    def get_sensor_history(
        self,
        room_id,
        limit=100
    ):
        return (
            self.database
            .get_sensor_history(
                room_id,
                limit
            )
        )
