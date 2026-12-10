using System;
using System.Collections.Generic;
using System.Linq;
using PROJEKKKK_PBOO.Models;
using PROJEKKKK_PBOO.Services;

namespace PROJEKKKK_PBOO.Controller
{
    public class PrediksiAyamController
    {
        private readonly IAyamRepository _repository;

        public PrediksiAyamController() : this(new AyamService())
        {
        }

        public PrediksiAyamController(IAyamRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public IReadOnlyList<HasilPrediksiAyam> AmbilRiwayatPrediksi()
        {
            _repository.MuatData();
            List<IGrouping<DateTime, DataAyam>> perTanggal = _repository.AmbilSemua()
                .GroupBy(data => data.Tanggal.Date)
                .OrderBy(grup => grup.Key)
                .ToList();
            List<HasilPrediksiAyam> hasil = new List<HasilPrediksiAyam>();
            List<int> riwayatAyamSakit = new List<int>();
            double? persentaseSebelumnya = null;

            foreach (IGrouping<DateTime, DataAyam> grup in perTanggal)
            {   
                int jumlahBaik = grup.Where(data => data.Status == StatusAyam.Baik).Sum(data => data.Jumlah);
                int jumlahSakit = grup.Where(data => data.Status == StatusAyam.Sakit).Sum(data => data.Jumlah);
                int totalAyam = jumlahBaik + jumlahSakit;
                riwayatAyamSakit.Add(jumlahSakit);
                int awalAcuan = Math.Max(0, riwayatAyamSakit.Count - 3);
                int jumlahDataAcuan = riwayatAyamSakit.Count - awalAcuan;
                double rataRataAyamSakit = riwayatAyamSakit
                    .Skip(awalAcuan)
                    .Take(jumlahDataAcuan)
                    .Average();
                double persentase = totalAyam == 0
                    ? 0
                    : (double)jumlahSakit / totalAyam * 100;
                string statusTren;

                if (totalAyam == 0)
                    statusTren = "Tidak ada ayam hidup";
                else if (!persentaseSebelumnya.HasValue)
                    statusTren = "Data awal";
                else
                    statusTren = new PrediksiAyamSakit(totalAyam, jumlahSakit)
                        .TentukanStatus(persentaseSebelumnya.Value, persentase);

                hasil.Add(new HasilPrediksiAyam
                {
                    Tanggal = grup.Key,
                    TanggalPrediksi = grup.Key.AddDays(1),
                    TotalAyam = totalAyam,
                    JumlahAyamSakit = jumlahSakit,
                    PerkiraanAyamMati = (int)Math.Round(rataRataAyamSakit, MidpointRounding.AwayFromZero),
                    JumlahDataAcuan = jumlahDataAcuan,
                    PersentaseSakit = Math.Round(persentase, 2),
                    StatusTren = statusTren
                });

                if (totalAyam > 0)
                    persentaseSebelumnya = persentase;
            }

            return hasil.AsReadOnly();
        }
    }
}
