from fastapi import FastAPI

from application.sensor_service import SensorService
from infrastructure.postgres_database import Database
from presentation.room_routes import create_room_router
from presentation.sensor_routes import create_sensor_router
from presentation.settings_routes import create_settings_router
from presentation.system_routes import create_system_router


class API:
    def __init__(self, database=None, backend=None):
        self.database = database or Database()
        self.backend = backend or SensorService(self.database)

        self.app = FastAPI(
            title="OTMI Sensor Izleme Sistemi API",
            description="C# WinForms arayuzu ile sensor sistemi arasindaki REST API",
            version="1.0.0"
        )

        self.register_events()
        self.register_routes()

    def register_events(self):
        @self.app.on_event("startup")
        def api_started():
            print("[API] API baslatildi. Arayuz baglantisi bekleniyor...")

        @self.app.middleware("http")
        async def log_api_requests(request, call_next):
            response = await call_next(request)

            if request.url.path.startswith("/api"):
                print(
                    "[API] Arayuz/API istegi alindi: "
                    f"{request.method} {request.url.path} "
                    f"-> {response.status_code}"
                )

            return response

    def register_routes(self):
        self.app.include_router(
            create_system_router(self.database, self.backend)
        )

        self.app.include_router(
            create_settings_router(self.database)
        )

        self.app.include_router(
            create_room_router(self.database)
        )

        self.app.include_router(
            create_sensor_router(self.database, self.backend)
        )


def create_app(database=None, backend=None):
    api = API(
        database=database,
        backend=backend
    )

    return api.app
