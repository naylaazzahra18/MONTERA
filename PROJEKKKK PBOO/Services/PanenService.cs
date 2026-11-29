using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;
using PROJEKKKK_PBOO.Models;

namespace PROJEKKKK_PBOO.Services
{
    public class PanenService : IPanenRepository
    {
        private readonly List<DataPanen> _daftarPanen = new List<DataPanen>();

        public PanenService()
        {
            MuatData();
        }

        public void MuatData()
        {
            _daftarPanen.Clear();
            using NpgsqlConnection connection = PostgresDatabase.OpenConnection();
            using NpgsqlCommand command = new NpgsqlCommand(
                "SELECT tanggal, jumlah_total, telur_baik, telur_rusak, keterangan FROM panen ORDER BY tanggal",
                connection);
            using NpgsqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                _daftarPanen.Add(new DataPanen
                {
                    Tanggal = reader.GetDateTime(0),
                    JumlahTotal = reader.GetInt32(1),
                    TelurBaik = reader.GetInt32(2),
                    TelurRusak = reader.GetInt32(3),
                    Keterangan = reader.GetString(4)
                });
            }
        }

        public IReadOnlyList<DataPanen> AmbilSemua()
        {
            return _daftarPanen.ToList().AsReadOnly();
        }

        public void Tambah(DataPanen data)
        {
            ArgumentNullException.ThrowIfNull(data);
            using NpgsqlConnection connection = PostgresDatabase.OpenConnection();
            using NpgsqlCommand command = new NpgsqlCommand("""
                INSERT INTO panen (tanggal, jumlah_total, telur_baik, telur_rusak, keterangan)
                VALUES (@tanggal, @jumlah_total, @telur_baik, @telur_rusak, @keterangan)
                """, connection);
            command.Parameters.AddWithValue("tanggal", data.Tanggal.Date);
            command.Parameters.AddWithValue("jumlah_total", data.JumlahTotal);
            command.Parameters.AddWithValue("telur_baik", data.TelurBaik);
            command.Parameters.AddWithValue("telur_rusak", data.TelurRusak);
            command.Parameters.AddWithValue("keterangan", data.Keterangan ?? string.Empty);
            command.ExecuteNonQuery();
            MuatData();
        }

        public void Hapus(DateTime tanggal)
        {
            using NpgsqlConnection connection = PostgresDatabase.OpenConnection();
            using NpgsqlCommand command = new NpgsqlCommand(
                "DELETE FROM panen WHERE tanggal = @tanggal", connection);
            command.Parameters.AddWithValue("tanggal", tanggal.Date);
            command.ExecuteNonQuery();
            MuatData();
        }
    }
}