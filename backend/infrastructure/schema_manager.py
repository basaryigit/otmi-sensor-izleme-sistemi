class SchemaManager:
    def init_tables(self):
        with self.connection() as conn:
            with conn.cursor() as cursor:
                cursor.execute("""
                    CREATE TABLE IF NOT EXISTS sensor_logs (
                        id SERIAL PRIMARY KEY,
                        timestamp TIMESTAMP NOT NULL DEFAULT NOW(),
                        konum VARCHAR(100),
                        oda VARCHAR(100),
                        sicaklik REAL,
                        nem REAL,
                        mq2_analog INTEGER,
                        mq2_durum VARCHAR(50),
                        mq8_analog INTEGER,
                        mq8_durum VARCHAR(50)
                    );
                """)

                cursor.execute("""
                    CREATE TABLE IF NOT EXISTS odalar (
                        id SERIAL PRIMARY KEY,
                        oda_adi VARCHAR(100) NOT NULL UNIQUE
                    );
                """)

        self.ensure_rooms_location_column()
        self.ensure_room_aliases_table()
        self._ensure_threshold_settings_table()

        print("[DB] Veritabani tablolari hazir.")

    def ensure_room_aliases_table(self):
        with self.connection() as conn:
            with conn.cursor() as cursor:
                cursor.execute("""
                    CREATE TABLE IF NOT EXISTS room_aliases (
                        alias VARCHAR(100) PRIMARY KEY,
                        room_id INTEGER NOT NULL
                            REFERENCES odalar(id)
                            ON DELETE CASCADE
                    );
                """)

    def ensure_rooms_location_column(self):
        with self.connection() as conn:
            with conn.cursor() as cursor:
                cursor.execute("""
                    ALTER TABLE odalar
                    ADD COLUMN IF NOT EXISTS konum VARCHAR(100);
                """)

                cursor.execute("""
                    UPDATE odalar o
                    SET konum = son.konum
                    FROM (
                        SELECT DISTINCT ON (oda)
                            oda,
                            konum
                        FROM sensor_logs
                        WHERE konum IS NOT NULL
                          AND konum <> ''
                        ORDER BY
                            oda,
                            timestamp DESC,
                            id DESC
                    ) son
                    WHERE o.oda_adi = son.oda
                      AND (
                          o.konum IS NULL
                          OR o.konum = ''
                      );
                """)
