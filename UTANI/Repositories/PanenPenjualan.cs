using System;
using System.Collections.Generic;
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
                if (conn.State != System.Data.ConnectionState.Open)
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
    }
}