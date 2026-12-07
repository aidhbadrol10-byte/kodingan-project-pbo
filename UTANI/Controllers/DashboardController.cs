using System.Collections.Generic;
using UTANI.Repositories;

namespace UTANI.Controllers
{
    public class RingkasanPerLahanRow
    {
        public string Periode { get; set; }
        public string Lahan { get; set; }
        public string Komoditas { get; set; }
        public decimal TotalPanenKg { get; set; }
    }

    public class DashboardRingkasan
    {
        public string NamaPengguna { get; set; }
        public string RolePengguna { get; set; }
        public int JumlahLahan { get; set; }
        public int JumlahPeriode { get; set; }
        public int JumlahPenanaman { get; set; }
        public decimal TotalPanenKg { get; set; }
        public decimal TotalBiaya { get; set; }
        public decimal TotalPendapatan { get; set; }
        public decimal Laba { get; set; }
        public List<RingkasanPerLahanRow> DaftarRingkasanPerLahan { get; set; } = new List<RingkasanPerLahanRow>();
    }

    public class DashboardController : BaseController
    {
        private readonly UTANI.Repositories.Dashboard dashboardRepo = new UTANI.Repositories.Dashboard();

        public List<PeriodeItem> AmbilDaftarPeriodeDashboard()
        {
            return dashboardRepo.GetDaftarPeriode();
        }

        public DashboardRingkasan AmbilRingkasanDashboard(int? idPeriodeTerpilih = null)
        {
            DashboardData data = dashboardRepo.GetRingkasanDashboard(idPeriodeTerpilih);

            List<RingkasanPerLahanRow> rows = new List<RingkasanPerLahanRow>();
            if (data.DaftarRingkasanPerLahan != null)
            {
                foreach (RingkasanPerLahanData item in data.DaftarRingkasanPerLahan)
                {
                    rows.Add(new RingkasanPerLahanRow
                    {
                        Periode = item.Periode,
                        Lahan = item.Lahan,
                        Komoditas = item.Komoditas,
                        TotalPanenKg = item.TotalPanenKg
                    });
                }
            }

            return new DashboardRingkasan
            {
                NamaPengguna = CurrentUser != null ? CurrentUser.nama : "Pengguna",
                RolePengguna = CurrentUser != null ? CurrentUser.role : "buruh_tani",
                JumlahLahan = data.JumlahLahan,
                JumlahPeriode = data.JumlahPeriode,
                JumlahPenanaman = data.JumlahPenanaman,
                TotalPanenKg = data.TotalPanenKg,
                TotalBiaya = data.TotalBiaya,
                TotalPendapatan = data.TotalPendapatan,
                Laba = data.Laba,
                DaftarRingkasanPerLahan = rows
            };
        }
    }
}