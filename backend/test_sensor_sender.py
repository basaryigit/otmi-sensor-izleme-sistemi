import random
import socket
import time

from dataclasses import dataclass


SERVER_HOST = "127.0.0.1"
SERVER_PORT = 1201
SEND_INTERVAL_SECONDS = 2
PROTECTED_REAL_ROOM_NAMES = {"ODA_KOMPRESOR_AP0"}

@dataclass(frozen=True)
class MockRoom:
    name: str
    location: str
    scenario: str


class MockRoomProvider:
    mock_rooms = [
        MockRoom("Test Odası 1", "Kırıkkale", "normal"),
        MockRoom("Test Odası 2", "Kırıkkale", "mixed"),
        MockRoom("Test Odası 3", "Kırıkkale", "alarm")
    ]

    def get_mock_rooms(self):
        return list(self.mock_rooms)


class MockSensorDataFactory:
    def create_line(self, room, counter):
        alarm_cycle = counter % 10

        if room.scenario == "alarm":
            return self._build_alarm_line(room)

        if room.scenario == "mixed" and alarm_cycle in (4, 5, 6):
            return self._build_alarm_line(room)

        return self._build_normal_line(room)

    def _build_normal_line(self, room):
        return self._build_line(
            room=room,
            sicaklik=random.uniform(25.0, 38.0),
            nem=random.uniform(35.0, 65.0),
            mq2_analog=random.randint(120, 650),
            mq2_durum="NO_GAS",
            mq8_analog=random.randint(100, 650),
            mq8_durum="NO_GAS"
        )

    def _build_alarm_line(self, room):
        return self._build_line(
            room=room,
            sicaklik=random.uniform(46.0, 58.0),
            nem=random.uniform(82.0, 95.0),
            mq2_analog=random.randint(1100, 1800),
            mq2_durum="GAS_DETECTED",
            mq8_analog=random.randint(1100, 1800),
            mq8_durum="GAS_DETECTED"
        )

    def _build_line(
        self,
        room,
        sicaklik,
        nem,
        mq2_analog,
        mq2_durum,
        mq8_analog,
        mq8_durum
    ):
        return (
            f"{room.location}//{room.name}//"
            f"T:{sicaklik:.1f}//"
            f"H:{nem:.1f}//"
            f"MQ2A:{mq2_analog}//"
            f"MQ2D:{mq2_durum}//"
            f"MQ8A:{mq8_analog}//"
            f"MQ8D:{mq8_durum}\n"
        )


class MockSensorSender:
    def __init__(self, rooms, data_factory):
        protected_rooms = [
            room.name
            for room in rooms
            if room.name.upper() in PROTECTED_REAL_ROOM_NAMES
        ]
        if protected_rooms:
            raise ValueError(
                "Gercek sensor odalari mock listesine eklenemez: "
                + ", ".join(protected_rooms)
            )
        self.rooms = rooms
        self.data_factory = data_factory

    def start(self):
        counter = 0

        self._print_start_message()

        while True:
            try:
                with socket.create_connection(
                    (SERVER_HOST, SERVER_PORT),
                    timeout=5
                ) as client:
                    print("TCP baglantisi kuruldu.")

                    while True:
                        counter += 1
                        self._send_mock_room_data(client, counter)
                        time.sleep(SEND_INTERVAL_SECONDS)

            except KeyboardInterrupt:
                print("\nMock veri gonderimi durduruldu.")
                break

            except Exception as ex:
                print(f"Baglanti/veri gonderme hatasi: {ex}")
                print("3 saniye sonra tekrar denenecek.")
                time.sleep(3)

    def _send_mock_room_data(self, client, counter):
        for room in self.rooms:
            line = self.data_factory.create_line(room, counter)
            client.sendall(line.encode("utf-8"))
            print(line.strip())

    def _print_start_message(self):
        print("Mock sensor verisi gonderiliyor.")
        print(f"Hedef: {SERVER_HOST}:{SERVER_PORT}")
        print("Sadece acikca tanimlanmis 3 mock oda beslenecek.")
        print("Mock odalar:")

        for room in self.rooms:
            print(
                f"- {room.name} | {room.location} | "
                f"senaryo: {room.scenario}"
            )

        print("Durdurmak icin Ctrl+C")


def main():
    rooms = MockRoomProvider().get_mock_rooms()
    data_factory = MockSensorDataFactory()
    sender = MockSensorSender(rooms, data_factory)

    sender.start()


if __name__ == "__main__":
    main()
