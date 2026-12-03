using System;
using System.Security.Cryptography;
using System.Text;
using Npgsql;

namespace PROJEKKKK_PBOO.Services
{
    public static class PostgresDatabase
    {
        private static readonly object SyncRoot = new object();
        private static bool _initialized;

        public static string ConnectionString =>
            Environment.GetEnvironmentVariable("MONTERA_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=PROJEK PBO;Username=postgres;Password=hafidd";

        public static NpgsqlConnection OpenConnection()
        {
            EnsureInitialized();
            NpgsqlConnection connection = new NpgsqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static void EnsureInitialized()
        {
            if (_initialized)
                return;

            lock (SyncRoot)
            {
                if (_initialized)
                    return;

                using NpgsqlConnection connection = new NpgsqlConnection(ConnectionString);
                connection.Open();
                using NpgsqlCommand command = connection.CreateCommand();
                command.CommandText = """
                    CREATE TABLE IF NOT EXISTS akun (
                        username VARCHAR(50) PRIMARY KEY,
                        password_hash VARCHAR(64) NOT NULL,
                        peran VARCHAR(20) NOT NULL CHECK (peran IN ('Owner', 'Karyawan'))
                    );

                    CREATE TABLE IF NOT EXISTS panen (
                        tanggal DATE PRIMARY KEY,
                        jumlah_total INTEGER NOT NULL CHECK (jumlah_total >= 0),
                        telur_baik INTEGER NOT NULL CHECK (telur_baik >= 0),
                        telur_rusak INTEGER NOT NULL CHECK (telur_rusak >= 0),
                        keterangan TEXT NOT NULL DEFAULT '',
                        CONSTRAINT ck_panen_jumlah CHECK (jumlah_total = telur_baik + telur_rusak)
                    );

                    CREATE TABLE IF NOT EXISTS ayam (
                        tanggal DATE NOT NULL,
                        status VARCHAR(10) NOT NULL CHECK (status IN ('Baik', 'Sakit', 'Mati')),
                        jumlah INTEGER NOT NULL CHECK (jumlah > 0),
                        keterangan TEXT NOT NULL DEFAULT '',
                        PRIMARY KEY (tanggal, status)
                    );

                    INSERT INTO akun (username, password_hash, peran)
                    VALUES
                        ('owner', @owner_hash, 'Owner'),
                        ('karyawan', @karyawan_hash, 'Karyawan')
                    ON CONFLICT (username) DO NOTHING;
                    """;
                command.Parameters.AddWithValue("owner_hash", HashPassword("owner123"));
                command.Parameters.AddWithValue("karyawan_hash", HashPassword("karyawan123"));
                command.ExecuteNonQuery();
                _initialized = true;
            }
        }

        public static string HashPassword(string password)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
