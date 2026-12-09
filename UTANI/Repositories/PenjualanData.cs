using System;
using System.Data;
using Npgsql;
using UTANI.Databases;

namespace UTANI.Repositories
{
    public class PenjualanData
    {
        private readonly koneksi db = new koneksi();

        private string BuatFilter(int? idPeriode, int? idLahan)
        {
            string filter = "";
            if (idPeriode.HasValue) filter += " AND pn.id_periode = @idPeriode";
            if (idLahan.HasValue) filter += " AND pn.id_lahan = @idLahan";
            return filter;
        }

        private DataTable Isi(string sql, int? idPeriode, int? idLahan)
        {
            var tabel = new DataTable();
            using (var conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (idPeriode.HasValue) cmd.Parameters.AddWithValue("@idPeriode", idPeriode.Value);
                    if (idLahan.HasValue) cmd.Parameters.AddWithValue("@idLahan", idLahan.Value);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(tabel);
                    }
                }
            }
            return tabel;
        }

        public DataTable GetBelumTerjual(int? idPeriode, int? idLahan)
        {
            string sql = @"
                SELECT pn.id_penanaman,
                       pn.id_lahan,
                       l.nama_lahan || ' - ' || pn.komoditas AS ""Lahan"",
                       (SELECT MAX(p.tanggal_panen) FROM panen p
                        WHERE p.id_penanaman = pn.id_penanaman) AS ""Tanggal Panen"",
                       COALESCE((SELECT SUM(p.jumlah_kg) FROM panen p
                                 WHERE p.id_penanaman = pn.id_penanaman), 0) AS ""Total Panen (kg)"",
                       COALESCE((SELECT SUM(j.jumlah_kg) FROM penjualan j
                                 WHERE j.id_penanaman = pn.id_penanaman), 0) AS ""Terjual (kg)"",
                       COALESCE((SELECT SUM(p.jumlah_kg) FROM panen p
                                 WHERE p.id_penanaman = pn.id_penanaman), 0)
                       - COALESCE((SELECT SUM(j.jumlah_kg) FROM penjualan j
                                   WHERE j.id_penanaman = pn.id_penanaman), 0) AS ""Sisa (kg)""
                FROM penanaman pn
                JOIN lahan l ON pn.id_lahan = l.id_lahan
                WHERE 1 = 1 " + BuatFilter(idPeriode, idLahan) + @"
                ORDER BY l.nama_lahan";
            return Isi(sql, idPeriode, idLahan);
        }

        public DataTable GetTerjual(int? idPeriode, int? idLahan)
        {
            string sql = @"
                SELECT j.id_penjualan,
                       l.nama_lahan || ' - ' || pn.komoditas AS ""Lahan"",
                       j.tanggal AS ""Tanggal Penjualan"",
                       j.jumlah_kg AS ""Jumlah (kg)"",
                       j.harga_per_kg AS ""Harga per kg"",
                       j.jumlah_kg * j.harga_per_kg AS ""Total""
                FROM penjualan j
                JOIN penanaman pn ON j.id_penanaman = pn.id_penanaman
                JOIN lahan l ON pn.id_lahan = l.id_lahan
                WHERE 1 = 1 " + BuatFilter(idPeriode, idLahan) + @"
                ORDER BY j.tanggal DESC, j.id_penjualan DESC";
            return Isi(sql, idPeriode, idLahan);
        }

        public DataTable GetPendapatan(int? idPeriode, int? idLahan)
        {
            string sql = @"
                SELECT l.nama_lahan || ' - ' || pn.komoditas AS ""Lahan"",
                       COALESCE((SELECT SUM(j.jumlah_kg) FROM penjualan j
                                 WHERE j.id_penanaman = pn.id_penanaman), 0) AS ""Total Terjual (kg)"",
                       COALESCE((SELECT SUM(j.jumlah_kg * j.harga_per_kg) FROM penjualan j
                                 WHERE j.id_penanaman = pn.id_penanaman), 0) AS ""Total Pendapatan""
                FROM penanaman pn
                JOIN lahan l ON pn.id_lahan = l.id_lahan
                WHERE 1 = 1 " + BuatFilter(idPeriode, idLahan) + @"
                ORDER BY l.nama_lahan";
            return Isi(sql, idPeriode, idLahan);
        }

        public int CariIdPenanaman(int idPeriode, int idLahan)
        {
            using (var conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = @"SELECT id_penanaman FROM penanaman
                               WHERE id_periode = @idPeriode AND id_lahan = @idLahan
                               LIMIT 1";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPeriode", idPeriode);
                    cmd.Parameters.AddWithValue("@idLahan", idLahan);
                    object hasil = cmd.ExecuteScalar();
                    return hasil != null ? Convert.ToInt32(hasil) : 0;
                }
            }
        }

        public decimal GetSisaStok(int idPenanaman)
        {
            using (var conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = @"
                    SELECT COALESCE((SELECT SUM(jumlah_kg) FROM panen WHERE id_penanaman = @id), 0)
                         - COALESCE((SELECT SUM(jumlah_kg) FROM penjualan WHERE id_penanaman = @id), 0)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idPenanaman);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        public void Insert(int idPenanaman, DateTime tanggal, decimal jumlahKg, decimal hargaPerKg)
        {
            using (var conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = @"
                    INSERT INTO penjualan (id_penanaman, tanggal, jumlah_kg, harga_per_kg)
                    VALUES (@idPenanaman, @tanggal, @jumlahKg, @hargaPerKg)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPenanaman", idPenanaman);
                    cmd.Parameters.AddWithValue("@tanggal", tanggal.Date);
                    cmd.Parameters.AddWithValue("@jumlahKg", jumlahKg);
                    cmd.Parameters.AddWithValue("@hargaPerKg", hargaPerKg);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}