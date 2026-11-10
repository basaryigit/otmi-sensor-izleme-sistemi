from fastapi import APIRouter, HTTPException, Query


def create_sensor_router(database, backend):
    router = APIRouter(prefix="/api/sensors")

    @router.get("/latest")
    def get_latest_sensor_data():
        try:
            data = backend.get_latest_sensor_data()

            return {
                "status": "ok",
                "count": len(data),
                "data": data
            }

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    @router.get("/recent")
    def get_recent_sensor_logs(
        limit: int = Query(default=20, ge=1, le=500)
    ):
        try:
            data = database.get_recent_sensor_logs(limit)

            return {
                "status": "ok",
                "count": len(data),
                "data": data
            }

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    @router.get("/history/{room_id}")
    def get_sensor_history(
        room_id: int,
        limit: int = Query(default=100, ge=1, le=1000)
    ):
        try:
            data = database.get_sensor_history(room_id, limit)

            if data is None:
                raise HTTPException(
                    status_code=404,
                    detail="Oda bulunamadi"
                )

            return {
                "status": "ok",
                "room_id": room_id,
                "count": len(data),
                "data": data
            }

        except HTTPException:
            raise

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    return router
