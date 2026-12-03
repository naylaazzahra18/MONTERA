using System;

namespace PROJEKKKK_PBOO.Models
{
    // Inharitance 
    public class PrediksiAyamSakit : Prediksi
    {
        public PrediksiAyamSakit(int totalAyam, int ayamSakit)
            : base(totalAyam, ayamSakit) { }

        // Override
        public override double HitungPersentase()
        {
            return Math.Round(base.HitungPersentase(), 2);
        }

        public override string TentukanStatus(double sebelumnya, double sekarang)
        {
            if (sekarang > sebelumnya) return "Meningkat";
            if (sekarang < sebelumnya) return "Menurun";
            return "Stabil";
        }
    }
}

