using System;
using System.Collections.Generic;

namespace UTANI.Controllers
{
    public class PeriodeTanamController : BaseController
    {
        private readonly Repositories.Periode periodeRepo = new Repositories.Periode();

        public List<Models.PeriodeTanam> AmbilDataPeriode(int? filterIdPeriode = null)
        {
            return periodeRepo.GetAll(filterIdPeriode);
        }

        public List<Models.PeriodeTanam> AmbilDaftarDropdownPeriode()
        {
            return periodeRepo.GetDaftarPeriodeSaja();
        }

        private string NormalisasiTeks(string teks, string fallback = "")
        {
            if (string.IsNullOrWhiteSpace(teks))
                return fallback;

            return string.Join(" ", teks.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }

        private void ValidasiLahanBelumTerpakaiDiPeriode(int idPeriode, int idLahan, int? excludeIdPenanaman = null)
        {
            if (periodeRepo.IsLahanSudahAdaDiPeriode(idPeriode, idLahan, excludeIdPenanaman))
            {
                throw new InvalidOperationException(
                    "Lahan ini sudah terdaftar pada periode tanam tersebut (satu lahan tidak boleh dimasukkan lebih dari sekali dalam satu periode, meski komoditas berbeda)."
                );
            }
        }

        public int TambahPeriodeBaru(
            string namaPeriode,
            string bulanMulaiText,
            string tahunMulaiText,
            string bulanSelesaiText,
            string tahunSelesaiText,
            Models.Lahan lahanTerpilih,
            string komoditas)
        {
            ValidasiAksesPetani();

            if (lahanTerpilih == null || lahanTerpilih.id_lahan <= 0)
                throw new ArgumentException("Pilih lahan terlebih dahulu.");

            if (string.IsNullOrWhiteSpace(komoditas))
                throw new ArgumentException("Komoditas wajib diisi.");

            string namaBersih = NormalisasiTeks(namaPeriode, "Periode Tanam");
            string komoditasBersih = NormalisasiTeks(komoditas);

            BuatObjekDomain(
                0,
                0,
                namaBersih,
                bulanMulaiText,
                tahunMulaiText,
                bulanSelesaiText,
                tahunSelesaiText,
                lahanTerpilih,
                komoditasBersih,
                out Models.PeriodeTanam periode,
                out Models.Penanaman penanaman
            );

            int? idPeriodeAda = periodeRepo.CariIdPeriodeSudahAda(
                periode.NamaPeriode,
                periode.BulanMulai,
                periode.TahunMulai,
                periode.BulanSelesai,
                periode.TahunSelesai
            );

            if (idPeriodeAda.HasValue && idPeriodeAda.Value > 0)
            {
                ValidasiLahanBelumTerpakaiDiPeriode(idPeriodeAda.Value, lahanTerpilih.id_lahan);
                penanaman.IdPeriode = idPeriodeAda.Value;
                periodeRepo.InsertPenanamanKePeriode(penanaman);
                return idPeriodeAda.Value;
            }

            return periodeRepo.InsertPeriodeDanPenanaman(periode, penanaman);
        }

        public void TambahPenanamanKePeriode(
            int idPeriode,
            Models.Lahan lahanTerpilih,
            string komoditas)
        {
            ValidasiAksesPetani();

            if (idPeriode <= 0)
                throw new ArgumentException("Pilih periode tanam terlebih dahulu.");

            if (lahanTerpilih == null || lahanTerpilih.id_lahan <= 0)
                throw new ArgumentException("Pilih lahan terlebih dahulu.");

            if (string.IsNullOrWhiteSpace(komoditas))
                throw new ArgumentException("Komoditas wajib diisi.");

            ValidasiLahanBelumTerpakaiDiPeriode(idPeriode, lahanTerpilih.id_lahan);

            string komoditasBersih = NormalisasiTeks(komoditas);

            Models.Penanaman penanaman = new Models.Penanaman(
                idPeriode,
                lahanTerpilih,
                komoditasBersih,
                CurrentUser
            );

            periodeRepo.InsertPenanamanKePeriode(penanaman);
        }

        public void UbahPeriode(
            int idPeriode,
            int idPenanaman,
            string namaPeriode,
            string bulanMulaiText,
            string tahunMulaiText,
            string bulanSelesaiText,
            string tahunSelesaiText,
            Models.Lahan lahanTerpilih,
            string komoditas)
        {
            ValidasiAksesPetani();

            if (idPeriode <= 0)
                throw new ArgumentException("Pilih data pada tabel terlebih dahulu.");

            if (lahanTerpilih == null || lahanTerpilih.id_lahan <= 0)
                throw new ArgumentException("Pilih lahan terlebih dahulu.");

            if (string.IsNullOrWhiteSpace(komoditas))
                throw new ArgumentException("Komoditas wajib diisi.");

            string namaBersih = NormalisasiTeks(namaPeriode, "Periode Tanam");
            string komoditasBersih = NormalisasiTeks(komoditas);

            BuatObjekDomain(
                idPeriode,
                idPenanaman,
                namaBersih,
                bulanMulaiText,
                tahunMulaiText,
                bulanSelesaiText,
                tahunSelesaiText,
                lahanTerpilih,
                komoditasBersih,
                out Models.PeriodeTanam periode,
                out Models.Penanaman penanaman
            );

            if (idPenanaman > 0)
            {
                ValidasiLahanBelumTerpakaiDiPeriode(idPeriode, lahanTerpilih.id_lahan, idPenanaman);
                periodeRepo.UpdatePeriodeDanPenanaman(periode, penanaman);
            }
            else
            {
                ValidasiLahanBelumTerpakaiDiPeriode(idPeriode, lahanTerpilih.id_lahan);
                periodeRepo.UpdatePeriodeDanPenanaman(periode, null);
                periodeRepo.InsertPenanamanKePeriode(penanaman);
            }
        }

        public void HapusPeriode(int idPeriode)
        {
            ValidasiAksesPetani();

            if (idPeriode <= 0)
                throw new ArgumentException("Pilih data periode pada tabel terlebih dahulu.");

            periodeRepo.DeletePeriode(idPeriode);
        }

        private void BuatObjekDomain(
            int idPeriode,
            int idPenanaman,
            string namaPeriode,
            string bulanMulaiText,
            string tahunMulaiText,
            string bulanSelesaiText,
            string tahunSelesaiText,
            Models.Lahan lahanTerpilih,
            string komoditas,
            out Models.PeriodeTanam periode,
            out Models.Penanaman penanaman)
        {
            int bulanMulai = ParseWajibAngka(bulanMulaiText, "Bulan mulai");
            int tahunMulai = ParseWajibAngka(tahunMulaiText, "Tahun mulai");
            int? bulanSelesai = ParseOpsionalAngka(bulanSelesaiText, "Bulan selesai");
            int? tahunSelesai = ParseOpsionalAngka(tahunSelesaiText, "Tahun selesai");

            periode = new Models.PeriodeTanam(idPeriode, bulanMulai, tahunMulai, namaPeriode)
            {
                BulanSelesai = bulanSelesai,
                TahunSelesai = tahunSelesai
            };

            periode.ValidasiRentangWaktu();

            penanaman = new Models.Penanaman(idPeriode, lahanTerpilih, komoditas, CurrentUser)
            {
                IdPenanaman = idPenanaman
            };
        }

        private int ParseWajibAngka(string teks, string labelField)
        {
            if (string.IsNullOrWhiteSpace(teks))
                throw new ArgumentException(labelField + " wajib diisi.");

            if (!int.TryParse(teks.Trim(), out int nilai))
                throw new ArgumentException(labelField + " harus berupa angka.");

            return nilai;
        }

        private int? ParseOpsionalAngka(string teks, string labelField)
        {
            if (string.IsNullOrWhiteSpace(teks) || teks.Trim() == "-")
                return null;

            if (!int.TryParse(teks.Trim(), out int nilai))
                throw new ArgumentException(labelField + " harus berupa angka atau dikosongkan.");

            return nilai;
        }
    }
}