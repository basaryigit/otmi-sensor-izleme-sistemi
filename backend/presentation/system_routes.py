from fastapi import APIRouter, HTTPException


def create_system_router(database, backend):
    router = APIRouter(prefix="/api")

    @router.get("/test")
    def test():
        return {
            "status": "ok",
            "message": "API calisiyor"
        }

    @router.get("/database/test")
    def database_test():
        if database.test_connection():
            return {
                "status": "ok",
                "message": "PostgreSQL baglantisi basarili"
            }

        raise HTTPException(
            status_code=500,
            detail="PostgreSQL baglantisi kurulamadi"
        )

    @router.get("/telegram/test")
    def telegram_test():
        try:
            sent = backend.send_test_telegram_message()

            if sent:
                return {
                    "status": "ok",
                    "message": "Telegram test mesaji gonderildi"
                }

            raise HTTPException(
                status_code=500,
                detail=(
                    "Telegram mesaji gonderilemedi. "
                    "Token/chat_id ayarlarini ve internet "
                    "baglantisini kontrol edin."
                )
            )

        except HTTPException:
            raise

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    return router
