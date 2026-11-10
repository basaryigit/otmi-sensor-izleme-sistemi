from infrastructure.database_connection import DatabaseConnection
from infrastructure.room_repository import RoomRepository
from infrastructure.schema_manager import SchemaManager
from infrastructure.sensor_repository import SensorRepository
from infrastructure.settings_repository import SettingsRepository


class Database(
    DatabaseConnection,
    SchemaManager,
    RoomRepository,
    SensorRepository,
    SettingsRepository
):
    pass
