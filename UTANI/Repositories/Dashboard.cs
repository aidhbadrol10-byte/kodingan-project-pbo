using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using UTANI.Models;

namespace UTANI.Repositories
{
    public class RingkasanPerLahanData
    {
        public string Periode { get; set; }
        public string Lahan { get; set; }
        public string Komoditas { get; set; }
        public decimal TotalPanenKg { get; set; }
    }

    public class DashboardData
    {
        public int JumlahLahan { get; set; }
        public int JumlahPeriode { get; set; }
        public int JumlahPenanaman { get; set; }
        public decimal TotalPanenKg { get; set; }
        public decimal TotalBiaya { get; set; }
        public decimal TotalPendapatan { get; set; }
        public decimal Laba { get; set; }
        public List<RingkasanPerLahanData> DaftarRingkasanPerLahan { get; set; } = new List<RingkasanPerLahanData>();
    }

    public class Dashboard
    {
        private readonly Lahan lahanRepo = new Lahan();
        private readonly Periode periodeRepo = new Periode();
        private readonly PanenPenjualan panenRepo = new PanenPenjualan();
        private readonly Biaya biayaRepo = new Biaya();

        public List<PeriodeItem> GetDaftarPeriode()
        {
            return panenRepo.GetDaftarPeriode() ?? new List<PeriodeItem>();
        }

        public DashboardData GetRingkasanDashboard(int? idPeriodeTerpilih = null)
        {
            List<Models.Lahan> daftarLahan = lahanRepo.GetAll() ?? new List<Models.Lahan>();
            List<PeriodeTanam> semuaPeriode = periodeRepo.GetAll(null) ?? new List<PeriodeTanam>();

            bool semuaPeriodeDipilih = !idPeriodeTerpilih.HasValue || idPeriodeTerpilih.Value <= 0;
            int? filterPeriodeSql = semuaPeriodeDipilih ? (int?)null : idPeriodeTerpilih.Value;

            List<PeriodeTanam> periodeDifilter = !semuaPeriodeDipilih
                ? (periodeRepo.GetAll(idPeriodeTerpilih.Value) ?? new List<PeriodeTanam>())
                : semuaPeriode;

            int jumlahPenanamanPeriode = 0;
            foreach (PeriodeTanam p in periodeDifilter)
            {
                if (p.DaftarPenanaman != null)
                    jumlahPenanamanPeriode += p.DaftarPenanaman.Count;
            }

            List<PanenRowView> daftarPanen = !semuaPeriodeDipilih
                ? (panenRepo.GetPanenByPeriode(idPeriodeTerpilih.Value) ?? new List<PanenRowView>())
                : (panenRepo.GetAllPanen() ?? new List<PanenRowView>());

            decimal totalPanenKg = 0m;
            Dictionary<string, decimal> panenPerLahan = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (PanenRowView row in daftarPanen)
            {
                decimal kgRow = AmbilDecimalPanen(row);
                string namaLahanRow = AmbilNamaLahanPanen(row);

                totalPanenKg += kgRow;

                if (!string.IsNullOrWhiteSpace(namaLahanRow))
                {
                    string kunciLahan = namaLahanRow.Trim();
                    if (!panenPerLahan.ContainsKey(kunciLahan))
                        panenPerLahan[kunciLahan] = 0m;

                    panenPerLahan[kunciLahan] += kgRow;
                }
            }

            decimal totalBiaya = 0m;
            if (semuaPeriodeDipilih)
            {
                var periodeSudahDihitung = new HashSet<int>();
                foreach (PeriodeTanam p in semuaPeriode)
                {
                    if (p == null || p.IdPeriode <= 0 || !periodeSudahDihitung.Add(p.IdPeriode))
                        continue;

                    List<BiayaRowView> daftarBiaya = biayaRepo.GetByPeriode(p.IdPeriode) ?? new List<BiayaRowView>();
                    foreach (BiayaRowView b in daftarBiaya)
                    {
                        totalBiaya += b.TotalBiaya;
                    }
                }
            }
            else
            {
                List<BiayaRowView> daftarBiaya = biayaRepo.GetByPeriode(idPeriodeTerpilih.Value) ?? new List<BiayaRowView>();
                foreach (BiayaRowView b in daftarBiaya)
                {
                    totalBiaya += b.TotalBiaya;
                }
            }

            decimal totalPendapatan = 0m;
            DataTable dtPendapatan = panenRepo.GetPendapatanPenjualan(filterPeriodeSql);
            if (dtPendapatan != null && dtPendapatan.Columns.Contains("Total Pendapatan"))
            {
                foreach (DataRow row in dtPendapatan.Rows)
                {
                    if (row["Total Pendapatan"] != DBNull.Value)
                        totalPendapatan += Convert.ToDecimal(row["Total Pendapatan"]);
                }
            }

            decimal laba = totalPendapatan - totalBiaya;

            List<RingkasanPerLahanData> listRingkasan = new List<RingkasanPerLahanData>();
            foreach (PeriodeTanam p in periodeDifilter)
            {
                if (p.DaftarPenanaman != null && p.DaftarPenanaman.Count > 0)
                {
                    foreach (Penanaman pn in p.DaftarPenanaman)
                    {
                        string namaLahan = string.IsNullOrWhiteSpace(pn.NamaLahan) ? "-" : pn.NamaLahan;
                        decimal kgLahan = panenPerLahan.ContainsKey(namaLahan) ? panenPerLahan[namaLahan] : 0m;

                        listRingkasan.Add(new RingkasanPerLahanData
                        {
                            Periode = p.NamaPeriode,
                            Lahan = namaLahan,
                            Komoditas = string.IsNullOrWhiteSpace(pn.Komoditas) ? "-" : pn.Komoditas,
                            TotalPanenKg = kgLahan
                        });
                    }
                }
                else
                {
                    listRingkasan.Add(new RingkasanPerLahanData
                    {
                        Periode = p.NamaPeriode,
                        Lahan = "-",
                        Komoditas = "-",
                        TotalPanenKg = 0m
                    });
                }
            }

            return new DashboardData
            {
                JumlahLahan = daftarLahan.Count,
                JumlahPeriode = semuaPeriode.Count,
                JumlahPenanaman = jumlahPenanamanPeriode,
                TotalPanenKg = totalPanenKg,
                TotalBiaya = totalBiaya,
                TotalPendapatan = totalPendapatan,
                Laba = laba,
                DaftarRingkasanPerLahan = listRingkasan
            };
        }

        private decimal AmbilDecimalPanen(PanenRowView row)
        {
            if (row == null)
                return 0m;

            string[] kandidatProperti = { "JumlahKg", "Jumlah_Kg", "JumlahPanen", "Jumlah_Panen", "Jumlah", "TotalKg", "BeratKg", "Berat" };
            object nilai = AmbilNilaiProperti(row, kandidatProperti);
            if (nilai == null)
                return 0m;

            if (nilai is decimal decVal) return decVal;
            if (nilai is double dblVal) return Convert.ToDecimal(dblVal);
            if (nilai is float fltVal) return Convert.ToDecimal(fltVal);
            if (nilai is int intVal) return intVal;
            if (nilai is long lngVal) return lngVal;

            if (decimal.TryParse(nilai.ToString(), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal parsed))
                return parsed;

            if (decimal.TryParse(nilai.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out parsed))
                return parsed;

            return 0m;
        }

        private string AmbilNamaLahanPanen(PanenRowView row)
        {
            if (row == null)
                return "";

            string[] kandidatProperti = { "NamaLahan", "Nama_Lahan", "Lahan", "Nama", "LahanKomoditas" };
            object nilai = AmbilNilaiProperti(row, kandidatProperti);
            if (nilai == null)
                return "";

            string teks = nilai.ToString();
            int idxStrip = teks.IndexOf(" - ", StringComparison.Ordinal);
            return idxStrip > 0 ? teks.Substring(0, idxStrip).Trim() : teks.Trim();
        }

        private object AmbilNilaiProperti(object target, string[] namaProperti)
        {
            Type tipe = target.GetType();
            foreach (string nama in namaProperti)
            {
                PropertyInfo prop = tipe.GetProperty(nama, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (prop != null)
                    return prop.GetValue(target, null);
            }
            return null;
        }
    }
}