from psycopg2.extras import RealDictCursor


class RoomRepository:
    def get_rooms(self):
        self.ensure_rooms_location_column()

        sql = """
            SELECT
                id,
                oda_adi,
                konum
            FROM odalar
            ORDER BY id;
        """

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(sql)
                rooms = cursor.fetchall()

        return [dict(room) for room in rooms]

    def get_room(self, room_id):
        self.ensure_rooms_location_column()

        sql = """
            SELECT
                id,
                oda_adi,
                konum
            FROM odalar
            WHERE id = %s;
        """

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(sql, (room_id,))
                room = cursor.fetchone()

        if room is None:
            return None

        return dict(room)

    def add_room(self, room_name, konum=None):
        self.ensure_rooms_location_column()
        self.ensure_room_aliases_table()

        room_name = room_name.strip()
        konum = (konum or "").strip()

        if not room_name:
            raise ValueError("Oda adi bos olamaz.")

        duplicate_check_sql = """
            SELECT id
            FROM odalar
            WHERE LOWER(oda_adi) = LOWER(%s)
            UNION ALL
            SELECT room_id AS id
            FROM room_aliases
            WHERE LOWER(alias) = LOWER(%s)
            LIMIT 1;
        """

        insert_sql = """
            INSERT INTO odalar (
                oda_adi,
                konum
            )
            VALUES (%s, %s)
            RETURNING
                id,
                oda_adi,
                konum;
        """

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(duplicate_check_sql, (room_name, room_name))
                existing_room = cursor.fetchone()

                if existing_room is not None:
                    raise ValueError("Bu isimde bir oda zaten mevcut.")

                cursor.execute(insert_sql, (room_name, konum))
                room = cursor.fetchone()

        return dict(room)

    def delete_room(self, room_id):
        self.ensure_rooms_location_column()
        self.ensure_room_aliases_table()

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(
                    """
                        SELECT id, oda_adi, konum
                        FROM odalar
                        WHERE id = %s
                        FOR UPDATE;
                    """,
                    (room_id,)
                )
                deleted_room = cursor.fetchone()

                if deleted_room is None:
                    return None

                cursor.execute(
                    """
                        SELECT alias
                        FROM room_aliases
                        WHERE room_id = %s;
                    """,
                    (room_id,)
                )
                room_names = [deleted_room["oda_adi"]]
                room_names.extend(row["alias"] for row in cursor.fetchall())

                cursor.execute(
                    """
                        DELETE FROM sensor_logs
                        WHERE LOWER(oda) = ANY(%s);
                    """,
                    ([name.lower() for name in room_names],)
                )

                cursor.execute(
                    "DELETE FROM room_aliases WHERE room_id = %s;",
                    (room_id,)
                )

                cursor.execute(
                    "DELETE FROM odalar WHERE id = %s;",
                    (room_id,)
                )

        return dict(deleted_room)

    def sensor_room_exists(self, room_name):
        self.ensure_room_aliases_table()
        room_name = (room_name or "").strip()
        if not room_name:
            return False

        with self.connection() as conn:
            with conn.cursor() as cursor:
                cursor.execute(
                    """
                        SELECT 1
                        FROM odalar
                        WHERE LOWER(oda_adi) = LOWER(%s)
                        UNION ALL
                        SELECT 1
                        FROM room_aliases
                        WHERE LOWER(alias) = LOWER(%s)
                        LIMIT 1;
                    """,
                    (room_name, room_name)
                )
                return cursor.fetchone() is not None

    def update_room(self, room_id, room_name, konum=None):
        self.ensure_rooms_location_column()
        self.ensure_room_aliases_table()

        room_name = room_name.strip()
        konum = (konum or "").strip()

        if not room_name:
            raise ValueError("Oda adi bos olamaz.")

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(
                    """
                        SELECT id
                        FROM odalar
                        WHERE LOWER(oda_adi) = LOWER(%s)
                          AND id <> %s;
                    """,
                    (room_name, room_id)
                )
                if cursor.fetchone() is not None:
                    raise ValueError("Bu isimde bir oda zaten mevcut.")

                cursor.execute(
                    "SELECT oda_adi FROM odalar WHERE id = %s;",
                    (room_id,)
                )
                current_room = cursor.fetchone()
                if current_room is None:
                    return None

                old_room_name = current_room["oda_adi"]
                cursor.execute(
                    """
                        UPDATE odalar
                        SET oda_adi = %s,
                            konum = %s
                        WHERE id = %s
                        RETURNING id, oda_adi, konum;
                    """,
                    (room_name, konum, room_id)
                )
                updated_room = cursor.fetchone()

                if old_room_name != room_name:
                    cursor.execute(
                        """
                            UPDATE sensor_logs
                            SET oda = %s
                            WHERE oda = %s;
                        """,
                        (room_name, old_room_name)
                    )

                    cursor.execute(
                        "DELETE FROM room_aliases WHERE LOWER(alias) = LOWER(%s);",
                        (room_name,)
                    )
                    cursor.execute(
                        """
                            INSERT INTO room_aliases (alias, room_id)
                            VALUES (%s, %s)
                            ON CONFLICT (alias)
                            DO UPDATE SET room_id = EXCLUDED.room_id;
                        """,
                        (old_room_name, room_id)
                    )

        return dict(updated_room)

    def resolve_sensor_room(self, data):
        self.ensure_room_aliases_table()
        room_name = (data.get("oda") or "").strip()
        if not room_name:
            return data

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(
                    """
                        SELECT o.oda_adi, o.konum
                        FROM room_aliases a
                        JOIN odalar o ON o.id = a.room_id
                        WHERE LOWER(a.alias) = LOWER(%s)
                        LIMIT 1;
                    """,
                    (room_name,)
                )
                resolved_room = cursor.fetchone()

        if resolved_room is None:
            return data

        resolved_data = dict(data)
        resolved_data["oda"] = resolved_room["oda_adi"]
        if resolved_room.get("konum"):
            resolved_data["konum"] = resolved_room["konum"]
        return resolved_data
