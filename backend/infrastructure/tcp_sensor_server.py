import socket
import threading

class Server:

    def __init__(self, host, port, backend):
        self.host = host
        self.port = port
        self.backend = backend

    def start(self):

        server = socket.socket(
            socket.AF_INET,
            socket.SOCK_STREAM
        )

        server.setsockopt(
            socket.SOL_SOCKET,
            socket.SO_REUSEADDR,
            1
        )

        server.bind(
            (self.host, self.port)
        )

        server.listen(5)
        server.settimeout(1.0)

        print(
            f"TCP Server baslatildi: "
            f"{self.host}:{self.port}"
        )
        try:
            while True:
                try:
                    client_socket, address = server.accept()

                    thread = threading.Thread(
                        target=self.handle_client,
                        args=(client_socket, address)
                    )

                    thread.daemon = True
                    thread.start()

                except socket.timeout:
                    continue

        except KeyboardInterrupt:
            print("\nTCP Server kapatiliyor...")

        finally:
            server.close()
            print("TCP Server kapatildi.")

    # ==================================================
    # ESP32 BAGLANTISI
    # ==================================================

    def handle_client(
        self,
        client_socket,
        address
    ):

        print(
            f"Yeni baglanti: {address}"
        )

        buffer = ""

        try:

            while True:

                data = client_socket.recv(1024)

                if not data:
                    break

                text = data.decode(
                    "utf-8",
                    errors="ignore"
                )

                buffer += text

                while "\n" in buffer:

                    line, buffer = (
                        buffer.split(
                            "\n",
                            1
                        )
                    )

                    line = line.strip()

                    if not line:
                        continue

                    print(
                        f"[HAM VERI] {line}"
                    )

                    parsed_data = (
                        self.parse_sensor_data(
                            line
                        )
                    )

                    if parsed_data is None:
                        print(
                            "[!] Veri ayristirilamadi."
                        )

                        continue

                    if "error" in parsed_data:

                        print(
                            "[!] ESP32 sensor "
                            "hatasi: "
                            f"{parsed_data['error']}"
                        )

                        continue

                    print(
                        f"[VERI] "
                        f"{parsed_data.get('konum')} "
                        f"// "
                        f"{parsed_data.get('oda')}"
                    )

                    print(
                        f"Sicaklik: "
                        f"{parsed_data.get('sicaklik')} C "
                        f"| "
                        f"Nem: "
                        f"%{parsed_data.get('nem')}"
                    )

                    print(
                        f"MQ2: "
                        f"{parsed_data.get('mq2_analog')} "
                        f"("
                        f"{parsed_data.get('mq2_durum')}"
                        f")"
                    )

                    print(
                        f"MQ8: "
                        f"{parsed_data.get('mq8_analog')} "
                        f"("
                        f"{parsed_data.get('mq8_durum')}"
                        f")"
                    )

                    self.backend.process_sensor_data(
                        parsed_data
                    )

        except Exception as e:

            print(
                f"[!] Baglanti hatasi "
                f"{address}: {e}"
            )

        finally:

            client_socket.close()

            print(
                f"Baglanti kapandi: "
                f"{address}"
            )

    # ==================================================
    # ESP32 VERISINI AYRISTIR
    # ==================================================

    def parse_sensor_data(
        self,
        raw_data
    ):

        try:

            parts = (
                raw_data.strip().split("//")
            )

            if len(parts) < 3:
                return None

            if (
                "ERROR:DHT_FAIL_RESET"
                in raw_data
            ):

                return {
                    "error":
                        "DHT_FAIL_RESET",

                    "raw":raw_data
                }

            data_dict = {

                "konum":parts[0],
                "oda":parts[1],
                "sicaklik":None,
                "nem":None,
                "mq2_analog":None,
                "mq2_durum":None,
                "mq8_analog":None,
                "mq8_durum":None
            }

            for item in parts[2:]:

                if ":" not in item:
                    continue

                key, value = (
                    item.split(
                        ":",
                        1
                    )
                )

                if key == "T":
                    data_dict["sicaklik"] = float(value)

                elif key == "H":
                    data_dict["nem"] = float(value)

                elif key == "MQ2A":
                    data_dict["mq2_analog"] = int(value)

                elif key == "MQ2D":
                    data_dict["mq2_durum"] = value

                elif key == "MQ8A":
                    data_dict["mq8_analog"] = int(value)

                elif key == "MQ8D":
                    data_dict["mq8_durum"] = value

            return data_dict

        except Exception as e:

            print(
                "[!] Veri ayristirma "
                f"hatasi: {e}"
            )

            return None
