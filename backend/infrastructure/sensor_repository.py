from psycopg2.extras import RealDictCursor

class SensorRepository:
    def save_sensor_data(self, data):
        sql = """
            INSERT INTO sensor_logs (
                timestamp,
                konum,oda,
                sicaklik,nem,
                mq2_analog,mq2_durum,
                mq8_analog,mq8_durum
            )
            VALUES (
                NOW(),
                %s,%s,%s,%s,%s,%s,%s,%s
            )
            RETURNING id;
        """
        with self.connection() as conn:
            with conn.cursor() as cursor:
                oda = data.get("oda")
                konum = data.get("konum")

                cursor.execute("""
                    ALTER TABLE odalar
                    ADD COLUMN IF NOT EXISTS konum VARCHAR(100);
                """)

                cursor.execute(
                    sql,
                    (
                        data.get("konum"),data.get("oda"),
                        data.get("sicaklik"),data.get("nem"),
                        data.get("mq2_analog"),data.get("mq2_durum"),
                        data.get("mq8_analog"),data.get("mq8_durum")
                    )
                )
                sensor_id = cursor.fetchone()[0]
        return sensor_id

    def get_latest_sensor_data(self):
        sql = """
            SELECT
                o.id AS room_id,
                o.oda_adi,
                s.id AS sensor_log_id,
                s.timestamp + INTERVAL '3 hours' AS timestamp,
                EXTRACT(
                    EPOCH FROM (NOW() - s.timestamp)
                ) AS sensor_age_seconds,
                s.konum,
                s.sicaklik,s.nem,
                s.mq2_analog,s.mq2_durum,
                s.mq8_analog,s.mq8_durum
            FROM odalar o
            LEFT JOIN LATERAL (
                SELECT
                    sl.id,sl.timestamp,sl.konum,
                    sl.sicaklik,sl.nem,
                    sl.mq2_analog,sl.mq2_durum,
                    sl.mq8_analog,sl.mq8_durum
                FROM sensor_logs sl
                WHERE sl.oda = o.oda_adi
                ORDER BY
                    sl.timestamp DESC,
                    sl.id DESC
                LIMIT 1
            ) s ON TRUE
            ORDER BY o.id;
        """
        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(sql)
                rows = cursor.fetchall()
        return [dict(row) for row in rows]

    def get_sensor_history(self, room_id, limit=100):
        limit = self._clamp_limit(limit, min_value=1, max_value=1000)
        room = self.get_room(room_id)

        if room is None:
            return None

        sql = """
            SELECT
                id,
                timestamp + INTERVAL '3 hours' AS timestamp,
                konum,oda,
                sicaklik,nem,
                mq2_analog,mq2_durum,
                mq8_analog,mq8_durum
            FROM sensor_logs
            WHERE oda = %s
            ORDER BY
                timestamp DESC,
                id DESC
            LIMIT %s;
        """

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(sql, (room["oda_adi"], limit))
                rows = cursor.fetchall()

        return [dict(row) for row in rows]

    def get_recent_sensor_logs(self, limit=20):
        limit = self._clamp_limit(limit, min_value=1, max_value=500)

        sql = """
            SELECT
                id,
                timestamp + INTERVAL '3 hours' AS timestamp,
                konum,oda,
                sicaklik,nem,
                mq2_analog,mq2_durum,
                mq8_analog,mq8_durum
            FROM sensor_logs
            ORDER BY
                timestamp DESC,
                id DESC
            LIMIT %s;
        """

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(sql, (limit,))
                rows = cursor.fetchall()

        return [dict(row) for row in rows]

    def _clamp_limit(self, value, min_value, max_value):
        if value < min_value:
            return min_value

        if value > max_value:
            return max_value

        return value
