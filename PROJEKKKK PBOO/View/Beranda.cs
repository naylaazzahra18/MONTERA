using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using PROJEKKKK_PBOO.Controller;
using PROJEKKKK_PBOO.Models;
using PROJEKKKK_PBOO.Services;
using PROJEKKKK_PBOO.PrediksiAyam;
using PROJEKKKK_PBOO.Prediksi_Telur;

namespace PROJEKKKK_PBOO.View
{
    public partial class Beranda : Form
    {
        private readonly bool _isOwner;
        private Form? _halamanAktif;
        private readonly PanenController _panenController = new PanenController();
        private readonly PrediksiService _prediksiService = new PrediksiService();
        private readonly AyamService _ayamService = new AyamService();
        private readonly PrediksiAyamController _prediksiAyamController;
        private readonly Label _lblPrediksiAyamSakitValue = new Label();
        private readonly Label _lblPrediksiAyamSakitNote = new Label();
        private readonly Panel _cardPrediksiAyam = new Panel();
        private Button? _menuAktif;

        public Beranda() : this(false)
        {
        }

        public Beranda(bool isOwner)
        {
            InitializeComponent();
            _isOwner = isOwner;
            _prediksiAyamController = new PrediksiAyamController(_ayamService);
            TerapkanPeran();
            HubungkanAksi();
            HapusRiwayatPanenDariDashboard();
            TambahkanKartuPrediksiAyam();
            contentPanel.Resize += (_, _) => AturLayoutKartuDashboard();
            AturLayoutKartuDashboard();
            MuatRingkasan();
        }

        private void HapusRiwayatPanenDariDashboard()
        {
            Control[] kontrolRiwayat =
            {
                lblTabelJudul,
                lblTabelPetunjuk,
                dgvPanenTerbaru,
                lblCatatanKaki
            };

            foreach (Control kontrol in kontrolRiwayat)
            {
                contentPanel.Controls.Remove(kontrol);
                kontrol.Dispose();
            }

            contentPanel.AutoScroll = false;
        }

        private void TambahkanKartuPrediksiAyam()
        {
            _cardPrediksiAyam.BackColor = Color.White;
            _cardPrediksiAyam.Name = "cardPrediksiAyam";
            _cardPrediksiAyam.Padding = new Padding(14, 12, 10, 8);
            _cardPrediksiAyam.Size = new Size(210, 130);

            Label caption = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(105, 121, 139),
                Height = 24,
                Text = "PREDIKSI AYAM SAKIT (%)"
            };
            _lblPrediksiAyamSakitValue.Dock = DockStyle.Top;
            _lblPrediksiAyamSakitValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblPrediksiAyamSakitValue.ForeColor = Color.FromArgb(34, 49, 69);
            _lblPrediksiAyamSakitValue.Height = 48;
            _lblPrediksiAyamSakitValue.Text = "—";
            _lblPrediksiAyamSakitNote.Dock = DockStyle.Fill;
            _lblPrediksiAyamSakitNote.Font = new Font("Segoe UI", 8F);
            _lblPrediksiAyamSakitNote.ForeColor = Color.FromArgb(105, 121, 139);
            _lblPrediksiAyamSakitNote.Text = "Belum ada data monitoring ayam";

            _cardPrediksiAyam.Controls.Add(_lblPrediksiAyamSakitNote);
            _cardPrediksiAyam.Controls.Add(_lblPrediksiAyamSakitValue);
            _cardPrediksiAyam.Controls.Add(caption);
            contentPanel.Controls.Add(_cardPrediksiAyam);
        }

        private void AturLayoutKartuDashboard()
        {
            Panel[] kartu = { cardTotal, cardKualitas, cardRataRata, cardPrediksi, _cardPrediksiAyam };
            const int batasKiri = 26;
            const int jarak = 12;
            const int jumlahKolom = 3;
            const int tinggiKartu = 150;
            const int jarakBaris = 16;
            const int posisiAtasKartu = 176;

            int lebarTersedia = Math.Max(0, contentPanel.ClientSize.Width - (batasKiri * 2));
            int lebarKartu = Math.Max(1, (lebarTersedia - (jarak * (jumlahKolom - 1))) / jumlahKolom);

            for (int i = 0; i < kartu.Length; i++)
            {
                int baris = i / jumlahKolom;
                int indeksKolom = i % jumlahKolom;
                int jumlahKartuPadaBaris = Math.Min(jumlahKolom, kartu.Length - (baris * jumlahKolom));
                int lebarBaris = (jumlahKartuPadaBaris * lebarKartu) + ((jumlahKartuPadaBaris - 1) * jarak);
                int posisiKiri = Math.Max(batasKiri, (contentPanel.ClientSize.Width - lebarBaris) / 2);

                kartu[i].Location = new Point(
                    posisiKiri + indeksKolom * (lebarKartu + jarak),
                    posisiAtasKartu + baris * (tinggiKartu + jarakBaris));
                kartu[i].Size = new Size(lebarKartu, tinggiKartu);
            }
        }

        private void TerapkanPeran()
        {
            lblAktor.Text = _isOwner
                ? "●  OWNER\n "
                : "●  KARYAWAN\n";
            lblJudul.Text = _isOwner
                ? "Dashboard Owner MONTERA"
                : "Dashboard Karyawan MONTERA";
            btnMonitoringAyam.Visible = true;
            btnPrediksiAyam.Visible = _isOwner;
            btnPrediksiTelur.Visible = _isOwner;
            Text = _isOwner
                ? "MONTERA | Dashboard Owner"
                : "MONTERA | Dashboard Karyawan";
            lblWaktu.Text = DateTime.Now.ToString("dd MMM yyyy  |  HH:mm", CultureInfo.GetCultureInfo("id-ID"));
        }

        private void HubungkanAksi()
        {
            _menuAktif = btnDashboard;
            btnKeluar.Click += (_, _) => Close();
            btnKembali.Click += (_, _) =>
            {
                AturMenuAktif(btnDashboard);
                TampilkanDashboard();
            };
            btnInputPanen.Click += (_, _) =>
            {
                AturMenuAktif(btnMonitoringPanen);
                BukaMonitoringPanen();
            };
            btnMonitoringPanen.Click += (_, _) =>
            {
                AturMenuAktif(btnMonitoringPanen);
                BukaMonitoringPanen();
            };
            btnPrediksiTelur.Click += (_, _) =>
            {
                AturMenuAktif(btnPrediksiTelur);
                BukaPrediksiTelur();
            };
            btnPrediksiAyam.Click += (_, _) =>
            {
                AturMenuAktif(btnPrediksiAyam);
                BukaPrediksiAyam();
            };
            btnMonitoringAyam.Click += (_, _) =>
            {
                AturMenuAktif(btnMonitoringAyam);
                BukaMonitoringAyam();
            };
            btnDashboard.Click += (_, _) =>
            {
                AturMenuAktif(btnDashboard);
                TampilkanDashboard();
            };

            Button[] tombolMenu =
            {
                btnDashboard,
                btnMonitoringPanen,
                btnMonitoringAyam,
                btnPrediksiAyam,
                btnPrediksiTelur
            };

            foreach (Button tombol in tombolMenu)
            {
                tombol.UseVisualStyleBackColor = false;
                tombol.MouseEnter += (_, _) =>
                {
                    tombol.BackColor = Color.FromArgb(0, 111, 77);
                    tombol.ForeColor = Color.White;
                };
                tombol.MouseLeave += (_, _) =>
                {
                    bool aktif = tombol == _menuAktif;
                    tombol.BackColor = aktif ? Color.FromArgb(0, 111, 77) : Color.White;
                    tombol.ForeColor = aktif
                        ? Color.White
                        : Color.FromArgb(34, 49, 69);
                };
            }
        }

        private void AturMenuAktif(Button menuAktif)
        {
            _menuAktif = menuAktif;
            Button[] tombolMenu =
            {
                btnDashboard,
                btnMonitoringPanen,
                btnMonitoringAyam,
                btnPrediksiAyam,
                btnPrediksiTelur
            };

            foreach (Button tombol in tombolMenu)
            {
                bool aktif = tombol == menuAktif;
                tombol.BackColor = aktif ? Color.FromArgb(0, 111, 77) : Color.White;
                tombol.ForeColor = aktif ? Color.White : Color.FromArgb(34, 49, 69);
                tombol.Font = new Font("Segoe UI", 9F, aktif ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void MuatRingkasan()
        {
            List<DataPanen> data = _panenController.AmbilSemuaData()
                .OrderByDescending(item => item.Tanggal)
                .ToList();
            List<HasilPrediksi> prediksi = _prediksiService.BuatRiwayatPrediksi(data);
            IReadOnlyList<HasilPrediksiAyam> prediksiAyam = _prediksiAyamController.AmbilRiwayatPrediksi();
            int jumlahHari = data.Count;
            int total = data.Sum(item => item.JumlahTotal);
            int baik = data.Sum(item => item.TelurBaik);
            int rusak = data.Sum(item => item.TelurRusak);
            double kualitas = total == 0 ? 0 : (double)baik / total * 100;
            int rataHarian = jumlahHari == 0
                ? 0
                : (int)Math.Round((double)total / jumlahHari, MidpointRounding.AwayFromZero);
            CultureInfo lokal = CultureInfo.GetCultureInfo("id-ID");

            lblTotalValue.Text = total.ToString("N0", lokal);
            lblKualitasValue.Text = jumlahHari == 0 ? "—" : kualitas.ToString("F1", lokal) + "%";
            lblRataValue.Text = jumlahHari == 0 ? "—" : rataHarian.ToString("N0", lokal);

            HasilPrediksiAyam? prediksiAyamTerbaru = prediksiAyam
                .OrderByDescending(item => item.Tanggal)
                .FirstOrDefault();
            _lblPrediksiAyamSakitValue.Text = prediksiAyamTerbaru == null
                ? "—"
                : prediksiAyamTerbaru.PersentaseSakit.ToString("F1", lokal) + "%";
            _lblPrediksiAyamSakitNote.Text = prediksiAyamTerbaru == null
                ? "Belum ada data monitoring ayam"
                : $"{prediksiAyamTerbaru.Tanggal:dd MMM yyyy} • {prediksiAyamTerbaru.StatusTren}";

            if (prediksi.Count == 0)
            {
                lblPrediksiValue.Text = "—";
                lblPrediksiNote.Text = "Belum ada data panen";
                lblStatusData.Text = "Belum ada data. Mulai dengan mencatat panen pertama.";
            }
            else
            {
                HasilPrediksi terbaru = prediksi
                    .OrderByDescending(item => item.TanggalPanen)
                    .First();
                lblPrediksiValue.Text = terbaru.PerkiraanTelurBaik.ToString("N0", lokal);
                lblPrediksiNote.Text = "butir • " + terbaru.TanggalPrediksi.ToString("dd MMM yyyy", lokal);
                lblStatusData.Text = $"●  {jumlahHari} hari tercatat     •     {baik:N0} telur baik     •     {rusak:N0} telur rusak";
            }

        }

        private void BukaMonitoringPanen()
        {
            TampilkanHalaman(new MonitoringPanen(), "Monitoring Panen");
        }

        private void BukaPrediksiAyam()
        {
            TampilkanHalaman(new PROJEKKKK_PBOO.PrediksiAyam.PrediksiAyamSakit(), "Prediksi Kesehatan Ayam");
        }

        private void BukaMonitoringAyam()
        {
            TampilkanHalaman(new MonitoringAyam(), "Monitoring Ayam");
        }

        private void BukaPrediksiTelur()
        {
            TampilkanHalaman(new PrediksiTelur(), "Prediksi Produksi Telur");
        }

        private void TampilkanHalaman(Form halaman, string judul)
        {
            if (_halamanAktif != null)
            {
                panelHalamanKonten.Controls.Remove(_halamanAktif);
                _halamanAktif.Dispose();
            }

            _halamanAktif = halaman;
            halaman.TopLevel = false;
            halaman.FormBorderStyle = FormBorderStyle.None;
            halaman.WindowState = FormWindowState.Normal;
            halaman.MinimumSize = System.Drawing.Size.Empty;
            halaman.ShowInTaskbar = false;
            halaman.Dock = DockStyle.Fill;
            panelHalamanKonten.Controls.Add(halaman);
            lblHalaman.Text = judul;
            panelHalaman.Visible = true;
            panelHalaman.BringToFront();
            halaman.Show();
        }

        private void TampilkanDashboard()
        {
            if (_halamanAktif != null)
            {
                panelHalamanKonten.Controls.Remove(_halamanAktif);
                _halamanAktif.Dispose();
                _halamanAktif = null;
            }

            panelHalaman.Visible = false;
            MuatRingkasan();
        }

        private void lblLive_Click(object sender, EventArgs e)
        {

        }
    }
}
