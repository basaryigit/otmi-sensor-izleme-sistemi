from psycopg2.extras import RealDictCursor


class SettingsRepository:
    def _ensure_threshold_settings_table(self):
        with self.connection() as conn:
            with conn.cursor() as cursor:
                cursor.execute("""
                    CREATE TABLE IF NOT EXISTS esik_ayarlari (
                        id INTEGER PRIMARY KEY DEFAULT 1,
                        sicaklik_ust_sinir REAL NOT NULL DEFAULT 45,
                        nem_ust_sinir REAL NOT NULL DEFAULT 80,
                        mq2_analog_ust_sinir INTEGER NOT NULL DEFAULT 1000,
                        mq8_analog_ust_sinir INTEGER NOT NULL DEFAULT 1000,
                        updated_at TIMESTAMP NOT NULL DEFAULT NOW(),
                        CONSTRAINT tek_esik_satiri CHECK (id = 1)
                    );
                """)

                cursor.execute("""
                    INSERT INTO esik_ayarlari (id)
                    VALUES (1)
                    ON CONFLICT (id)
                    DO NOTHING;
                """)

    def get_threshold_settings(self):
        self._ensure_threshold_settings_table()

        sql = """
            SELECT
                sicaklik_ust_sinir,
                nem_ust_sinir,
                mq2_analog_ust_sinir,
                mq8_analog_ust_sinir,
                updated_at
            FROM esik_ayarlari
            WHERE id = 1;
        """

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(sql)
                settings = cursor.fetchone()

        return dict(settings)

    def update_threshold_settings(
        self,
        sicaklik_ust_sinir,
        nem_ust_sinir,
        mq2_analog_ust_sinir,
        mq8_analog_ust_sinir
    ):
        self._ensure_threshold_settings_table()

        sql = """
            UPDATE esik_ayarlari
            SET
                sicaklik_ust_sinir = %s,
                nem_ust_sinir = %s,
                mq2_analog_ust_sinir = %s,
                mq8_analog_ust_sinir = %s,
                updated_at = NOW()
            WHERE id = 1
            RETURNING
                sicaklik_ust_sinir,
                nem_ust_sinir,
                mq2_analog_ust_sinir,
                mq8_analog_ust_sinir,
                updated_at;
        """

        with self.connection() as conn:
            with conn.cursor(cursor_factory=RealDictCursor) as cursor:
                cursor.execute(
                    sql,
                    (
                        sicaklik_ust_sinir,
                        nem_ust_sinir,
                        mq2_analog_ust_sinir,
                        mq8_analog_ust_sinir
                    )
                )

                settings = cursor.fetchone()

        return dict(settings)
