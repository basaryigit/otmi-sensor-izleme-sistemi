import psycopg2
import os

from contextlib import contextmanager


class DatabaseConnection:
    def __init__(self):
        self.config = {
            "dbname": os.getenv("POSTGRES_DB", "sensor_db"),
            "user": os.getenv("POSTGRES_USER", "postgres"),
            "password": os.getenv("POSTGRES_PASSWORD", ""),
            "host": os.getenv("POSTGRES_HOST", "localhost"),
            "port": os.getenv("POSTGRES_PORT", "5432")
        }

    def connect(self):
        return psycopg2.connect(**self.config)

    @contextmanager
    def connection(self):
        conn = self.connect()

        try:
            yield conn
            conn.commit()

        except Exception:
            conn.rollback()
            raise

        finally:
            conn.close()

    def test_connection(self):
        try:
            with self.connection() as conn:
                with conn.cursor() as cursor:
                    cursor.execute("SELECT 1;")
                    cursor.fetchone()

            return True

        except Exception as e:
            print(f"[DB] PostgreSQL baglanti hatasi: {e}")
            return False
