from fastapi import APIRouter, HTTPException

from presentation.schemas import RoomCreate, RoomUpdate


def create_room_router(database):
    router = APIRouter(prefix="/api/rooms")

    @router.get("")
    def get_rooms():
        try:
            rooms = database.get_rooms()

            return {
                "status": "ok",
                "count": len(rooms),
                "rooms": rooms
            }

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    @router.get("/{room_id}")
    def get_room(room_id: int):
        try:
            room = database.get_room(room_id)

            if room is None:
                raise HTTPException(
                    status_code=404,
                    detail="Oda bulunamadi"
                )

            return {
                "status": "ok",
                "room": room
            }

        except HTTPException:
            raise

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    @router.post("")
    def add_room(room: RoomCreate):
        try:
            new_room = database.add_room(
                room.oda_adi,
                room.konum
            )

            return {
                "status": "ok",
                "message": "Oda basariyla eklendi",
                "room": new_room
            }

        except ValueError as e:
            raise HTTPException(
                status_code=400,
                detail=str(e)
            )

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    @router.delete("/{room_id}")
    def delete_room(room_id: int):
        try:
            deleted_room = database.delete_room(room_id)

            if deleted_room is None:
                raise HTTPException(
                    status_code=404,
                    detail="Oda bulunamadi"
                )

            return {
                "status": "ok",
                "message": "Oda basariyla silindi",
                "room": deleted_room
            }

        except HTTPException:
            raise

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    @router.put("/{room_id}")
    def update_room(room_id: int, room: RoomUpdate):
        try:
            updated_room = database.update_room(
                room_id,
                room.oda_adi,
                room.konum
            )

            if updated_room is None:
                raise HTTPException(
                    status_code=404,
                    detail="Oda bulunamadi"
                )

            return {
                "status": "ok",
                "message": "Oda basariyla guncellendi",
                "room": updated_room
            }

        except ValueError as e:
            raise HTTPException(
                status_code=400,
                detail=str(e)
            )

        except HTTPException:
            raise

        except Exception as e:
            raise HTTPException(
                status_code=500,
                detail=str(e)
            )

    return router
