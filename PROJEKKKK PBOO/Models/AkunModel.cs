
using Npgsql;
using PROJEKKKK_PBOO.Services;

namespace PROJEKKKK_PBOO.Models
{
    public enum PeranAkun
    {
        Owner,
        Karyawan
    }

    public class AkunModel
    {
        public PeranAkun? Autentikasi(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            using NpgsqlConnection connection = PostgresDatabase.OpenConnection();
            using NpgsqlCommand command = new NpgsqlCommand(
                "SELECT peran FROM akun WHERE username = @username AND password_hash = @password_hash",
                connection);
            command.Parameters.AddWithValue("username", username.Trim());
            command.Parameters.AddWithValue("password_hash", PostgresDatabase.HashPassword(password));

            object? result = command.ExecuteScalar();
            if (result is string peran && Enum.TryParse(peran, out PeranAkun peranAkun))
                return peranAkun;

            return null;
        }

        public bool ValidasiLogin(string username, string password)
        {
            return Autentikasi(username, password).HasValue;
        }
    }
}
