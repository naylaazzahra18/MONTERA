# Setup PostgreSQL MONTERA

1. Pastikan PostgreSQL Server aktif.
2. Buka pgAdmin dan jalankan `01_create_database.sql` saat memilih database `postgres`.
3. Pilih database `montera`, lalu jalankan `montera.sql`.
4. Atur connection string aplikasi melalui environment variable `MONTERA_CONNECTION_STRING`.

Contoh PowerShell:

```powershell
[Environment]::SetEnvironmentVariable('MONTERA_CONNECTION_STRING', 'Host=localhost;Port=5432;Database=montera;Username=postgres;Password=Nay186', 'User')
```

Tutup dan buka kembali Visual Studio setelah mengatur environment variable.

Jika environment variable belum dibuat, aplikasi menggunakan default:

`Host=localhost;Port=5432;Database=montera;Username=postgres;Password=Nay186`

Akun awal dibuat otomatis saat aplikasi pertama kali berhasil terhubung:

- `owner` / `owner123`
- `karyawan` / `karyawan123`

File CSV/JSON lama tidak diimpor dan tetap dibiarkan di folder `Data`.
