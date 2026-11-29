using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;
using PROJEKKKK_PBOO.Models;

namespace PROJEKKKK_PBOO.Services
{
    public class AyamService : IAyamRepository
    {
        private readonly List<DataAyam> _daftarData = new List<DataAyam>();

        public AyamService()
        {
            MuatData();
        }

        public void MuatData()
        {
            _daftarData.Clear();
            using NpgsqlConnection connection = PostgresDatabase.OpenConnection();
            using NpgsqlCommand command = new NpgsqlCommand(
                "SELECT tanggal, status, jumlah, keterangan FROM ayam ORDER BY tanggal DESC, status",
                connection);
            using NpgsqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                _daftarData.Add(new DataAyam
                {
                    Tanggal = reader.GetDateTime(0),
                    Status = Enum.Parse<StatusAyam>(reader.GetString(1)),
                    Jumlah = reader.GetInt32(2),
                    Keterangan = reader.GetString(3)
                });
            }
        }

        public IReadOnlyList<DataAyam> AmbilSemua()
        {
            return _daftarData.OrderByDescending(data => data.Tanggal).ToList().AsReadOnly();
        }

        public void Tambah(DataAyam data)
        {
            ArgumentNullException.ThrowIfNull(data);
            TambahBanyak(new[] { data });
        }

        public void TambahBanyak(IReadOnlyList<DataAyam> data)
        {
            ArgumentNullException.ThrowIfNull(data);
            if (data.Any(item => item == null))
                throw new ArgumentException("Data ayam tidak boleh berisi nilai kosong.", nameof(data));

            using NpgsqlConnection connection = PostgresDatabase.OpenConnection();
            using NpgsqlTransaction transaction = connection.BeginTransaction();
            try
            {
                foreach (DataAyam item in data)
                {
                    using NpgsqlCommand command = new NpgsqlCommand("""
                        INSERT INTO ayam (tanggal, status, jumlah, keterangan)
                        VALUES (@tanggal, @status, @jumlah, @keterangan)
                        """, connection, transaction);
                    command.Parameters.AddWithValue("tanggal", item.Tanggal.Date);
                    command.Parameters.AddWithValue("status", item.Status.ToString());
                    command.Parameters.AddWithValue("jumlah", item.Jumlah);
                    command.Parameters.AddWithValue("keterangan", item.Keterangan ?? string.Empty);
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }

            MuatData();
        }

        public void Hapus(DateTime tanggal, StatusAyam status)
        {
            using NpgsqlConnection connection = PostgresDatabase.OpenConnection();
            using NpgsqlCommand command = new NpgsqlCommand(
                "DELETE FROM ayam WHERE tanggal = @tanggal AND status = @status", connection);
            command.Parameters.AddWithValue("tanggal", tanggal.Date);
            command.Parameters.AddWithValue("status", status.ToString());
            command.ExecuteNonQuery();
            MuatData();
        }
    }
}