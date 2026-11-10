from dataclasses import dataclass


@dataclass(frozen=True)
class ThresholdSettings:
    sicaklik_ust_sinir: float = 45.0
    nem_ust_sinir: float = 80.0
    mq2_analog_ust_sinir: int = 1000
    mq8_analog_ust_sinir: int = 1000

    @classmethod
    def from_dict(cls, data):
        if data is None:
            return cls()

        try:
            return cls(
                sicaklik_ust_sinir=float(
                    data["sicaklik_ust_sinir"]
                ),
                nem_ust_sinir=float(
                    data["nem_ust_sinir"]
                ),
                mq2_analog_ust_sinir=int(
                    data["mq2_analog_ust_sinir"]
                ),
                mq8_analog_ust_sinir=int(
                    data["mq8_analog_ust_sinir"]
                )
            )
        except Exception:
            return cls()


@dataclass(frozen=True)
class SensorReading:
    konum: str | None = None
    oda: str | None = None
    sicaklik: float | None = None
    nem: float | None = None
    mq2_analog: int | None = None
    mq2_durum: str | None = None
    mq8_analog: int | None = None
    mq8_durum: str | None = None

    @classmethod
    def from_dict(cls, data):
        data = data or {}

        return cls(
            konum=data.get("konum"),
            oda=data.get("oda") or data.get("oda_adi"),
            sicaklik=data.get("sicaklik"),
            nem=data.get("nem"),
            mq2_analog=data.get("mq2_analog"),
            mq2_durum=data.get("mq2_durum"),
            mq8_analog=data.get("mq8_analog"),
            mq8_durum=data.get("mq8_durum")
        )
