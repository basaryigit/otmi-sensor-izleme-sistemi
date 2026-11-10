from pydantic import BaseModel


class RoomCreate(BaseModel):
    oda_adi: str
    konum: str | None = None


class RoomUpdate(BaseModel):
    oda_adi: str
    konum: str | None = None


class ThresholdSettingsUpdate(BaseModel):
    sicaklik_ust_sinir: float
    nem_ust_sinir: float
    mq2_analog_ust_sinir: int
    mq8_analog_ust_sinir: int
