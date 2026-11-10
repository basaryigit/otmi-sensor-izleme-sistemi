from fastapi import APIRouter, HTTPException

from presentation.schemas import ThresholdSettingsUpdate


def create_settings_router(database):
    router = APIRouter(prefix="/api/settings")

    @router.get("/thresholds")
    def get_threshold_settings():
        try:
            settings = database.get_threshold_settings()

            return {
                "status": "ok",
                "settings": settings
            }

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    @router.put("/thresholds")
    def update_threshold_settings(settings: ThresholdSettingsUpdate):
        try:
            updated_settings = database.update_threshold_settings(
                settings.sicaklik_ust_sinir,
                settings.nem_ust_sinir,
                settings.mq2_analog_ust_sinir,
                settings.mq8_analog_ust_sinir
            )

            return {
                "status": "ok",
                "message": "Esik ayarlari kaydedildi",
                "settings": updated_settings
            }

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    return router
