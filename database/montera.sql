-- Pilih database montera di pgAdmin, lalu jalankan script ini.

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

-- Akun owner dan karyawan dibuat otomatis oleh aplikasi saat pertama kali
-- berhasil terhubung. Kredensial awal: owner/owner123 dan karyawan/karyawan123.
