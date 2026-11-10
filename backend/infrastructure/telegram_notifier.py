import os
import time
import urllib.parse
import urllib.request

from datetime import datetime


class TelegramNotifier:

    def __init__(
        self,
        bot_token=None,
        chat_id=None,
        cooldown_seconds=None
    ):
        self.bot_token = (
            bot_token
            or os.getenv("TELEGRAM_BOT_TOKEN", "")
        ).strip()

        self.chat_id = (
            chat_id
            or os.getenv("TELEGRAM_CHAT_ID", "")
        ).strip()

        self.cooldown_seconds = int(
            cooldown_seconds
            or os.getenv(
                "TELEGRAM_ALERT_COOLDOWN_SECONDS",
                "300"
            )
        )

        self.last_alert_at = {}
        self.config_warned = False

    def send_alerts(
        self,
        sensor_data,
        warning_messages
    ):
        oda = sensor_data.get("oda") or "-"

        for warning in warning_messages:
            alert_key = f"{oda}|{warning}"
            now = time.time()
            last_sent = self.last_alert_at.get(alert_key)

            if (
                last_sent is not None
                and now - last_sent < self.cooldown_seconds
            ):
                continue

            message = self.build_alert_message(
                sensor_data,
                warning
            )

            if self.send_message(message):
                self.last_alert_at[alert_key] = now

    def build_alert_message(
        self,
        sensor_data,
        warning
    ):
        konum = sensor_data.get("konum") or "-"
        oda = sensor_data.get("oda") or "-"

        return (
            "OTMI SENSOR UYARISI\n"
            f"Konum: {konum}\n"
            f"Oda: {oda}\n"
            f"Uyari: {warning}"
        )

    def send_message(self, message):
        if not self.bot_token or not self.chat_id:
            if not self.config_warned:
                print(
                    "[TELEGRAM] TELEGRAM_BOT_TOKEN veya "
                    "TELEGRAM_CHAT_ID ayarlanmamis."
                )

                self.config_warned = True

            return False

        url = (
            "https://api.telegram.org/bot"
            f"{self.bot_token}"
            "/sendMessage"
        )

        body = urllib.parse.urlencode(
            {
                "chat_id": self.chat_id,
                "text": message
            }
        ).encode("utf-8")

        request = urllib.request.Request(
            url,
            data=body,
            headers={
                "Content-Type":
                    "application/x-www-form-urlencoded"
            },
            method="POST"
        )

        try:
            with urllib.request.urlopen(
                request,
                timeout=5
            ) as response:
                return 200 <= response.status < 300

        except Exception as e:
            print(
                "[TELEGRAM] Mesaj gonderilemedi: "
                f"{e}"
            )

            return False

    def send_test_message(self):
        return self.send_message(
            "OTMI SENSOR SISTEMI\n"
            "Telegram test mesaji basarili."
        )
