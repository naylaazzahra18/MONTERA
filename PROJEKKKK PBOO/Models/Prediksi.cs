using System;

namespace PROJEKKKK_PBOO.Models
{
    public class Prediksi
    {
        private int totalAyam;
        private int ayamSakit;
        public int TotalAyam
        {
            get { return totalAyam; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Jumlah ayam harus lebih dari 0");
                totalAyam = value;
            }
        }
        public int AyamSakit
        {
            get { return ayamSakit; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Ayam sakit tidak boleh negatif");
                ayamSakit = value;
            }
        }
        public Prediksi(int totalAyam, int ayamSakit)
        {
            TotalAyam = totalAyam;
            AyamSakit = ayamSakit;

            if (ayamSakit > totalAyam)
                throw new ArgumentException("Ayam sakit tidak boleh melebihi jumlah ayam");
        }
        public virtual double HitungPersentase()
        {
            return (double)AyamSakit / TotalAyam * 100;
        }

        public virtual string TentukanStatus(double sebelumnya, double sekarang)
        {
            if (sekarang > sebelumnya) return "Meningkat";
            if (sekarang < sebelumnya) return "Menurun";
            return "Stabil";
        }
    }
}