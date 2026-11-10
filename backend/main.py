from application.sensor_service import SensorService
from infrastructure.postgres_database import Database
from infrastructure.tcp_sensor_server import Server
from presentation.api import create_app
import threading
import uvicorn


def start_api(database, backend):

    app = create_app(
        database=database,
        backend=backend
    )

    print("[MAIN] REST API baslatiliyor: http://0.0.0.0:8000")

    uvicorn.run(
        app,
        host="0.0.0.0",
        port=8000
    )


def main():

    database = Database()
    database.init_tables()

    backend = SensorService(database)

    api_thread = threading.Thread(
        target=start_api,
        args=(database, backend),
        daemon=True
    )
    api_thread.start()

    server = Server(
        host="0.0.0.0",
        port=1201,
        backend=backend
    )

    server.start()


if __name__ == "__main__":
    main()
