using System;
using System.Data;
using System.Globalization;

namespace UTANI.Controllers
{
    public class PenjualanController : BaseController
    {
        private readonly Repositories.PenjualanData repo = new Repositories.PenjualanData();

        public DataTable AmbilBelumTerjual(int? idPeriode, int? idLahan)
        {
            return repo.GetBelumTerjual(idPeriode, idLahan);
        }

        public DataTable AmbilTerjual(int? idPeriode, int? idLahan)
        {
            return repo.GetTerjual(idPeriode, idLahan);
        }

        public DataTable AmbilPendapatan(int? idPeriode, int? idLahan)
        {
            return repo.GetPendapatan(idPeriode, idLahan);
        }

        public void TambahPenjualan(int? idPeriode, int? idLahan, string tanggalText, string jumlahText, string hargaText)
        {
            ValidasiAksesPetani();

            if (!idPeriode.HasValue)
                throw new ArgumentException("Pilih periode tanam terlebih dahulu (bukan 'Semua Periode').");

            if (!idLahan.HasValue)
                throw new ArgumentException("Pilih lahan terlebih dahulu.");

            if (string.IsNullOrWhiteSpace(tanggalText) ||
                !DateTime.TryParseExact(tanggalText.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime tanggal))
            {
                throw new ArgumentException("Format tanggal harus yyyy-MM-dd (contoh: 2026-11-29).");
            }

            if (!decimal.TryParse((jumlahText ?? "").Trim().Replace(',', '.'), NumberStyles.Any,
                                  CultureInfo.InvariantCulture, out decimal jumlah) || jumlah <= 0)
            {
                throw new ArgumentException("Jumlah harus berupa angka lebih dari 0.");
            }

            if (!decimal.TryParse((hargaText ?? "").Trim().Replace(',', '.'), NumberStyles.Any,
                                  CultureInfo.InvariantCulture, out decimal harga) || harga <= 0)
            {
                throw new ArgumentException("Harga per kg harus berupa angka lebih dari 0.");
            }

            int idPenanaman = repo.CariIdPenanaman(idPeriode.Value, idLahan.Value);
            if (idPenanaman <= 0)
                throw new ArgumentException("Lahan ini belum terdaftar pada periode tanam yang dipilih.");

            decimal sisa = repo.GetSisaStok(idPenanaman);
            if (jumlah > sisa)
                throw new ArgumentException("Jumlah melebihi stok panen yang belum terjual (sisa " + sisa + " kg).");

            repo.Insert(idPenanaman, tanggal, jumlah, harga);
        }
    }
}