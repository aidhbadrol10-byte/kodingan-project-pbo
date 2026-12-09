using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using UTANI.Databases;
using UTANI.Models;

namespace UTANI.Repositories
{
    public class PanenPenjualan
    {
        private readonly koneksi db = new koneksi();

        public List<PeriodeItem> GetDaftarPeriode()
        {
            var list = new List<PeriodeItem>();
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id_periode, nama_periode, bulan_mulai, tahun_mulai
                    FROM periode_penanaman
                    ORDER BY tahun_mulai DESC, bulan_mulai DESC, id_periode DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nama = reader.IsDBNull(1) ? "Periode Tanam" : reader.GetString(1);
                        int bulan = reader.GetInt32(2);
                        int tahun = reader.GetInt32(3);

                        list.Add(new PeriodeItem
                        {
                            IdPeriode = id,
                            LabelPeriode = $"{nama} ({bulan:D2}/{tahun})"
                        });
                    }
                }
            }
            return list;
        }

        public List<PanenRowView> GetPanenByPeriode(int idPeriode)
        {
            var list = new List<PanenRowView>();
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        p.id_panen,
                        pn.id_periode,
                        p.id_penanaman,
                        pn.id_lahan,
                        l.nama_lahan || ' - ' || pn.komoditas AS lahan_komoditas,
                        p.tanggal_panen,
                        p.jumlah_kg
                    FROM panen p
                    JOIN penanaman pn ON p.id_penanaman = pn.id_penanaman
                    JOIN lahan l ON pn.id_lahan = l.id_lahan
                    WHERE pn.id_periode = @idPeriode
                    ORDER BY p.tanggal_panen DESC, p.id_panen DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPeriode", idPeriode);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PanenRowView
                            {
                                IdPanen = reader.GetInt32(0),
                                IdPeriode = reader.GetInt32(1),
                                IdPenanaman = reader.GetInt32(2),
                                IdLahan = reader.GetInt32(3),
                                LahanKomoditas = reader.GetString(4),
                                TanggalPanen = reader.GetDateTime(5),
                                Jumlah = reader.GetDecimal(6)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public List<PanenRowView> GetAllPanen()
        {
            var list = new List<PanenRowView>();
            using (var conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = @"
                    SELECT 
                        p.id_panen,
                        pn.id_periode,
                        p.id_penanaman,
                        pn.id_lahan,
                        l.nama_lahan || ' - ' || pn.komoditas AS lahan_komoditas,
                        p.tanggal_panen,
                        p.jumlah_kg
                    FROM panen p
                    JOIN penanaman pn ON p.id_penanaman = pn.id_penanaman
                    JOIN lahan l ON pn.id_lahan = l.id_lahan
                    ORDER BY p.tanggal_panen DESC, p.id_panen DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PanenRowView
                        {
                            IdPanen = reader.GetInt32(0),
                            IdPeriode = reader.GetInt32(1),
                            IdPenanaman = reader.GetInt32(2),
                            IdLahan = reader.GetInt32(3),
                            LahanKomoditas = reader.GetString(4),
                            TanggalPanen = reader.GetDateTime(5),
                            Jumlah = reader.GetDecimal(6)
                        });
                    }
                }
            }
            return list;
        }

        public int CariIdPenanaman(int idPeriode, string namaLahan)
        {
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT pn.id_penanaman
                    FROM penanaman pn
                    JOIN lahan l ON pn.id_lahan = l.id_lahan
                    WHERE pn.id_periode = @idPeriode
                      AND LOWER(TRIM(l.nama_lahan)) = LOWER(TRIM(@namaLahan))
                    LIMIT 1";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPeriode", idPeriode);
                    cmd.Parameters.AddWithValue("@namaLahan", namaLahan);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public void InsertPanen(int idPenanaman, DateTime tanggalPanen, decimal jumlahKg)
        {
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO panen (id_penanaman, tanggal_panen, jumlah_kg)
                    VALUES (@idPenanaman, @tanggalPanen, @jumlahKg)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPenanaman", idPenanaman);
                    cmd.Parameters.AddWithValue("@tanggalPanen", tanggalPanen.Date);
                    cmd.Parameters.AddWithValue("@jumlahKg", jumlahKg);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdatePanen(int idPanen, int idPenanaman, DateTime tanggalPanen, decimal jumlahKg)
        {
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE panen
                    SET id_penanaman = @idPenanaman,
                        tanggal_panen = @tanggalPanen,
                        jumlah_kg = @jumlahKg
                    WHERE id_panen = @idPanen";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPanen", idPanen);
                    cmd.Parameters.AddWithValue("@idPenanaman", idPenanaman);
                    cmd.Parameters.AddWithValue("@tanggalPanen", tanggalPanen.Date);
                    cmd.Parameters.AddWithValue("@jumlahKg", jumlahKg);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeletePanen(int idPanen)
        {
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = "DELETE FROM panen WHERE id_panen = @idPanen";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPanen", idPanen);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public DataTable GetBelumTerjual(int? idPeriode)
        {
            string sql = @"
                SELECT 
                    pn.id_penanaman AS ""IdPenanaman"",
                    l.nama_lahan AS ""Lahan"",
                    pn.komoditas AS ""Komoditas"",
                    COALESCE(p.total_panen, 0) AS ""Total Panen (kg)"",
                    COALESCE(j.total_terjual, 0) AS ""Terjual (kg)"",
                    (COALESCE(p.total_panen, 0) - COALESCE(j.total_terjual, 0)) AS ""Sisa Stok (kg)""
                FROM penanaman pn
                JOIN lahan l ON pn.id_lahan = l.id_lahan
                LEFT JOIN (
                    SELECT id_penanaman, SUM(jumlah_kg) AS total_panen
                    FROM panen
                    GROUP BY id_penanaman
                ) p ON pn.id_penanaman = p.id_penanaman
                LEFT JOIN (
                    SELECT id_penanaman, SUM(jumlah_kg) AS total_terjual
                    FROM penjualan
                    GROUP BY id_penanaman
                ) j ON pn.id_penanaman = j.id_penanaman
                WHERE (COALESCE(p.total_panen, 0) - COALESCE(j.total_terjual, 0)) > 0
                  AND (@idPeriode IS NULL OR pn.id_periode = @idPeriode)
                ORDER BY l.nama_lahan ASC";

            return EksekusiQueryPenjualan(sql, idPeriode);
        }

        public DataTable GetTerjual(int? idPeriode)
        {
            string sql = @"
                SELECT 
                    pj.tanggal AS ""Tanggal"",
                    l.nama_lahan AS ""Lahan"",
                    pn.komoditas AS ""Komoditas"",
                    pj.jumlah_kg AS ""Jumlah (kg)"",
                    pj.harga_per_kg AS ""Harga/kg"",
                    (pj.jumlah_kg * pj.harga_per_kg) AS ""Total""
                FROM penjualan pj
                JOIN penanaman pn ON pj.id_penanaman = pn.id_penanaman
                JOIN lahan l ON pn.id_lahan = l.id_lahan
                WHERE (@idPeriode IS NULL OR pn.id_periode = @idPeriode)
                ORDER BY pj.tanggal DESC, pj.id_penjualan DESC";

            return EksekusiQueryPenjualan(sql, idPeriode);
        }

        public DataTable GetPendapatanPenjualan(int? idPeriode)
        {
            string sql = @"
                SELECT 
                    l.nama_lahan AS ""Lahan"",
                    pn.komoditas AS ""Komoditas"",
                    COALESCE(SUM(pj.jumlah_kg), 0) AS ""Total Terjual (kg)"",
                    COALESCE(SUM(pj.jumlah_kg * pj.harga_per_kg), 0) AS ""Total Pendapatan""
                FROM penjualan pj
                JOIN penanaman pn ON pj.id_penanaman = pn.id_penanaman
                JOIN lahan l ON pn.id_lahan = l.id_lahan
                WHERE (@idPeriode IS NULL OR pn.id_periode = @idPeriode)
                GROUP BY l.nama_lahan, pn.komoditas
                ORDER BY ""Total Pendapatan"" DESC";

            return EksekusiQueryPenjualan(sql, idPeriode);
        }

        public int CariIdPenanamanByLahan(int idLahan, int? idPeriode)
        {
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id_penanaman
                    FROM penanaman
                    WHERE id_lahan = @idLahan
                      AND (@idPeriode IS NULL OR id_periode = @idPeriode)
                    ORDER BY id_penanaman DESC
                    LIMIT 1";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idLahan", idLahan);
                    cmd.Parameters.Add("@idPeriode", NpgsqlTypes.NpgsqlDbType.Integer).Value =
                        idPeriode.HasValue ? (object)idPeriode.Value : DBNull.Value;

                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public void InsertPenjualan(int idPenanaman, DateTime tanggal, decimal jumlahKg, decimal hargaPerKg)
        {
            using (var conn = db.getConnection())
            {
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

        public decimal GetSisaStokSampaiTanggal(int idPenanaman, DateTime tanggalPenjualan)
        {
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        COALESCE((
                            SELECT SUM(jumlah_kg) 
                            FROM panen 
                            WHERE id_penanaman = @idPenanaman 
                              AND tanggal_panen <= @tanggalPenjualan
                        ), 0) -
                        COALESCE((
                            SELECT SUM(jumlah_kg) 
                            FROM penjualan 
                            WHERE id_penanaman = @idPenanaman
                        ), 0)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPenanaman", idPenanaman);
                    cmd.Parameters.AddWithValue("@tanggalPenjualan", tanggalPenjualan.Date);
                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0m;
                }
            }
        }

        public DateTime? GetTanggalPanenPertama(int idPenanaman)
        {
            using (var conn = db.getConnection())
            {
                conn.Open();
                string sql = "SELECT MIN(tanggal_panen) FROM panen WHERE id_penanaman = @idPenanaman";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idPenanaman", idPenanaman);
                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToDateTime(result) : (DateTime?)null;
                }
            }
        }

        private DataTable EksekusiQueryPenjualan(string sql, int? idPeriode)
        {
            var dt = new DataTable();
            using (var conn = db.getConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@idPeriode", NpgsqlTypes.NpgsqlDbType.Integer).Value =
                        idPeriode.HasValue ? (object)idPeriode.Value : DBNull.Value;

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}