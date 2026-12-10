using System;

namespace PROJEKKKK_PBOO.Models
{
    public class HasilPrediksiAyam
    {
        public DateTime Tanggal { get; set; }
        public DateTime TanggalPrediksi { get; set; }
        public int TotalAyam { get; set; }
        public int JumlahAyamSakit { get; set; }
        public int JumlahAyamMati { get; set; }
        public int PerkiraanAyamMati { get; set; }
        public int JumlahDataAcuan { get; set; }
        public double PersentaseSakit { get; set; }
        public string StatusTren { get; set; } = string.Empty;
    }
}
