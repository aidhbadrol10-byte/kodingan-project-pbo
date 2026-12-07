using System;
using System.Collections.Generic;
using System.Globalization;
using UTANI.Models;
using UTANI.Repositories;

namespace UTANI.Controllers
{
    public class PanenPenjualanController : BaseController
    {
        private readonly Repositories.PanenPenjualan repo = new Repositories.PanenPenjualan();

        public List<PeriodeItem> AmbilDaftarPeriode()
        {
            return repo.GetDaftarPeriode();
        }

        public List<PanenRowView> AmbilPanenByPeriode(int idPeriode)
        {
            if (idPeriode <= 0)
                return new List<PanenRowView>();

            return repo.GetPanenByPeriode(idPeriode);
        }

        public void SimpanPanenDariForm(int idPeriode, string namaLahan, string tanggalText, string jumlahText)
        {
            ValidasiInputPanen(idPeriode, namaLahan, tanggalText, jumlahText,
                out int idPenanaman, out DateTime tanggalPanen, out decimal jumlahKg);

            repo.InsertPanen(idPenanaman, tanggalPanen, jumlahKg);
        }

        public void UbahPanenDariForm(int idPanen, int idPeriode, string namaLahan, string tanggalText, string jumlahText)
        {
            if (idPanen <= 0)
                throw new ArgumentException("Pilih data panen pada tabel terlebih dahulu.");

            ValidasiInputPanen(idPeriode, namaLahan, tanggalText, jumlahText,
                out int idPenanaman, out DateTime tanggalPanen, out decimal jumlahKg);

            repo.UpdatePanen(idPanen, idPenanaman, tanggalPanen, jumlahKg);
        }

        public void HapusPanen(int idPanen)
        {
            if (idPanen <= 0)
                throw new ArgumentException("Pilih data panen pada tabel terlebih dahulu.");

            repo.DeletePanen(idPanen);
        }

        private void ValidasiInputPanen(
            int idPeriode,
            string namaLahan,
            string tanggalText,
            string jumlahText,
            out int idPenanaman,
            out DateTime tanggalPanen,
            out decimal jumlahKg)
        {
            if (idPeriode <= 0)
                throw new ArgumentException("Silakan pilih periode tanam terlebih dahulu.");

            if (string.IsNullOrWhiteSpace(namaLahan))
                throw new ArgumentException("Silakan pilih lahan terlebih dahulu.");

            if (string.IsNullOrWhiteSpace(tanggalText) ||
                !DateTime.TryParseExact(tanggalText.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tanggalPanen))
            {
                throw new ArgumentException("Format tanggal panen harus yyyy-MM-dd (contoh: 2026-11-29).");
            }

            if (string.IsNullOrWhiteSpace(jumlahText) ||
                !decimal.TryParse(jumlahText.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out jumlahKg) ||
                jumlahKg <= 0)
            {
                throw new ArgumentException("Jumlah panen harus berupa angka lebih dari 0.");
            }

            idPenanaman = repo.CariIdPenanaman(idPeriode, namaLahan);
            if (idPenanaman <= 0)
            {
                throw new ArgumentException($"Lahan '{namaLahan}' belum terdaftar pada periode tanam yang dipilih.");
            }
        }
    }
}