using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using UTANI.Databases;

namespace UTANI.Repositories
{
    public class Periode
    {
        private readonly koneksi db = new koneksi();

        public int? CariIdPeriodeSudahAda(
            string namaPeriode,
            int bulanMulai,
            int tahunMulai,
            int? bulanSelesai,
            int? tahunSelesai)
        {
            string query = @"
                SELECT id_periode
                FROM periode_penanaman
                WHERE LOWER(TRIM(nama_periode)) = LOWER(TRIM(@nama_periode))
                  AND bulan_mulai = @bulan_mulai
                  AND tahun_mulai = @tahun_mulai
                  AND COALESCE(bulan_selesai, -1) = COALESCE(@bulan_selesai, -1)
                  AND COALESCE(tahun_selesai, -1) = COALESCE(@tahun_selesai, -1)
                ORDER BY id_periode ASC
                LIMIT 1;";

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama_periode", namaPeriode ?? "");
                    cmd.Parameters.AddWithValue("@bulan_mulai", bulanMulai);
                    cmd.Parameters.AddWithValue("@tahun_mulai", tahunMulai);
                    cmd.Parameters.AddWithValue("@bulan_selesai",
                        bulanSelesai.HasValue ? (object)bulanSelesai.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@tahun_selesai",
                        tahunSelesai.HasValue ? (object)tahunSelesai.Value : DBNull.Value);

                    object hasil = cmd.ExecuteScalar();
                    if (hasil == null || hasil == DBNull.Value)
                        return null;

                    return Convert.ToInt32(hasil);
                }
            }
        }

        public bool IsLahanSudahAdaDiPeriode(int idPeriode, int idLahan, int? excludeIdPenanaman = null)
        {
            if (idPeriode <= 0 || idLahan <= 0)
                return false;

            string query = @"
                SELECT COUNT(1)
                FROM penanaman
                WHERE id_periode = @id_periode
                  AND id_lahan = @id_lahan";

            if (excludeIdPenanaman.HasValue && excludeIdPenanaman.Value > 0)
            {
                query += " AND id_penanaman <> @exclude_id_penanaman";
            }

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_periode", idPeriode);
                    cmd.Parameters.AddWithValue("@id_lahan", idLahan);

                    if (excludeIdPenanaman.HasValue && excludeIdPenanaman.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("@exclude_id_penanaman", excludeIdPenanaman.Value);
                    }

                    int jumlah = Convert.ToInt32(cmd.ExecuteScalar());
                    return jumlah > 0;
                }
            }
        }

        public List<Models.PeriodeTanam> GetAll(int? filterIdPeriode = null)
        {
            List<Models.PeriodeTanam> list = new List<Models.PeriodeTanam>();

            string query = @"
                SELECT 
                    pp.id_periode,
                    pp.nama_periode,
                    pp.bulan_mulai,
                    pp.tahun_mulai,
                    pp.bulan_selesai,
                    pp.tahun_selesai,
                    p.id_penanaman,
                    p.id_lahan,
                    p.komoditas,
                    l.nama_lahan,
                    l.luas_lahan,
                    l.lokasi,
                    l.keterangan
                FROM periode_penanaman pp
                LEFT JOIN penanaman p ON pp.id_periode = p.id_periode
                LEFT JOIN lahan l ON p.id_lahan = l.id_lahan";

            if (filterIdPeriode.HasValue && filterIdPeriode.Value > 0)
            {
                query += " WHERE pp.id_periode = @id_periode";
            }

            query += " ORDER BY pp.id_periode DESC, p.id_penanaman ASC";

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    if (filterIdPeriode.HasValue && filterIdPeriode.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("@id_periode", filterIdPeriode.Value);
                    }

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int idPeriode = Convert.ToInt32(reader["id_periode"]);
                            string namaPeriode = reader["nama_periode"] == DBNull.Value
                                ? "Periode Tanam"
                                : reader["nama_periode"].ToString().Trim();
                            int bulanMulai = Convert.ToInt32(reader["bulan_mulai"]);
                            int tahunMulai = Convert.ToInt32(reader["tahun_mulai"]);

                            Models.PeriodeTanam item = new Models.PeriodeTanam(
                                idPeriode,
                                bulanMulai,
                                tahunMulai,
                                namaPeriode
                            )
                            {
                                BulanSelesai = reader["bulan_selesai"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["bulan_selesai"]),
                                TahunSelesai = reader["tahun_selesai"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["tahun_selesai"])
                            };

                            if (reader["id_penanaman"] != DBNull.Value && reader["id_lahan"] != DBNull.Value)
                            {
                                Models.Lahan lahanObj = new Models.Lahan
                                {
                                    id_lahan = Convert.ToInt32(reader["id_lahan"]),
                                    nama_lahan = reader["nama_lahan"] == DBNull.Value
                                        ? "-"
                                        : reader["nama_lahan"].ToString().Trim(),
                                    luas_lahan = reader["luas_lahan"] == DBNull.Value
                                        ? 0
                                        : Convert.ToDouble(reader["luas_lahan"]),
                                    lokasi = reader["lokasi"] == DBNull.Value
                                        ? ""
                                        : reader["lokasi"].ToString(),
                                    keterangan = reader["keterangan"] == DBNull.Value
                                        ? ""
                                        : reader["keterangan"].ToString()
                                };

                                string komoditasText = reader["komoditas"] == DBNull.Value
                                    ? "-"
                                    : reader["komoditas"].ToString().Trim();

                                int idPenanamanDb = Convert.ToInt32(reader["id_penanaman"]);
                                item.TambahPenanaman(lahanObj, komoditasText);
                                if (item.DaftarPenanaman.Count > 0)
                                {
                                    item.DaftarPenanaman[item.DaftarPenanaman.Count - 1].IdPenanaman = idPenanamanDb;
                                }
                            }

                            list.Add(item);
                        }
                    }
                }
            }

            return list;
        }

        public List<Models.PeriodeTanam> GetDaftarPeriodeSaja()
        {
            List<Models.PeriodeTanam> list = new List<Models.PeriodeTanam>();

            string query = @"
                SELECT DISTINCT
                    id_periode,
                    TRIM(nama_periode) AS nama_periode,
                    bulan_mulai,
                    tahun_mulai,
                    bulan_selesai,
                    tahun_selesai
                FROM periode_penanaman
                ORDER BY id_periode DESC";

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Models.PeriodeTanam periode = new Models.PeriodeTanam(
                            Convert.ToInt32(reader["id_periode"]),
                            Convert.ToInt32(reader["bulan_mulai"]),
                            Convert.ToInt32(reader["tahun_mulai"]),
                            reader["nama_periode"] == DBNull.Value
                                ? "Periode Tanam"
                                : reader["nama_periode"].ToString().Trim()
                        )
                        {
                            BulanSelesai = reader["bulan_selesai"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(reader["bulan_selesai"]),
                            TahunSelesai = reader["tahun_selesai"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(reader["tahun_selesai"])
                        };

                        list.Add(periode);
                    }
                }
            }

            return list;
        }

        public int InsertPeriodeDanPenanaman(Models.PeriodeTanam periode, Models.Penanaman penanaman)
        {
            string insertPeriodeSql = @"
                INSERT INTO periode_penanaman (nama_periode, bulan_mulai, tahun_mulai, bulan_selesai, tahun_selesai)
                VALUES (@nama_periode, @bulan_mulai, @tahun_mulai, @bulan_selesai, @tahun_selesai)
                RETURNING id_periode;";

            string insertPenanamanSql = @"
                INSERT INTO penanaman (id_periode, id_lahan, komoditas)
                VALUES (@id_periode, @id_lahan, @komoditas)
                RETURNING id_penanaman;";

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlTransaction trx = conn.BeginTransaction())
                {
                    try
                    {
                        int idPeriodeBaru;

                        using (NpgsqlCommand cmdPeriode = new NpgsqlCommand(insertPeriodeSql, conn, trx))
                        {
                            cmdPeriode.Parameters.AddWithValue("@nama_periode", periode.NamaPeriode);
                            cmdPeriode.Parameters.AddWithValue("@bulan_mulai", periode.BulanMulai);
                            cmdPeriode.Parameters.AddWithValue("@tahun_mulai", periode.TahunMulai);
                            cmdPeriode.Parameters.AddWithValue("@bulan_selesai",
                                periode.BulanSelesai.HasValue ? (object)periode.BulanSelesai.Value : DBNull.Value);
                            cmdPeriode.Parameters.AddWithValue("@tahun_selesai",
                                periode.TahunSelesai.HasValue ? (object)periode.TahunSelesai.Value : DBNull.Value);

                            idPeriodeBaru = Convert.ToInt32(cmdPeriode.ExecuteScalar());
                        }

                        using (NpgsqlCommand cmdTanam = new NpgsqlCommand(insertPenanamanSql, conn, trx))
                        {
                            cmdTanam.Parameters.AddWithValue("@id_periode", idPeriodeBaru);
                            cmdTanam.Parameters.AddWithValue("@id_lahan", penanaman.IdLahan);
                            cmdTanam.Parameters.AddWithValue("@komoditas", penanaman.Komoditas);

                            penanaman.IdPenanaman = Convert.ToInt32(cmdTanam.ExecuteScalar());
                        }

                        periode.IdPeriode = idPeriodeBaru;
                        penanaman.IdPeriode = idPeriodeBaru;

                        trx.Commit();
                        return idPeriodeBaru;
                    }
                    catch
                    {
                        trx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void InsertPenanamanKePeriode(Models.Penanaman penanaman)
        {
            string query = @"
                INSERT INTO penanaman (id_periode, id_lahan, komoditas)
                VALUES (@id_periode, @id_lahan, @komoditas)
                RETURNING id_penanaman;";

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_periode", penanaman.IdPeriode);
                    cmd.Parameters.AddWithValue("@id_lahan", penanaman.IdLahan);
                    cmd.Parameters.AddWithValue("@komoditas", penanaman.Komoditas);

                    penanaman.IdPenanaman = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdatePeriodeDanPenanaman(Models.PeriodeTanam periode, Models.Penanaman penanaman)
        {
            string updatePeriodeSql = @"
                UPDATE periode_penanaman
                SET nama_periode = @nama_periode,
                    bulan_mulai = @bulan_mulai,
                    tahun_mulai = @tahun_mulai,
                    bulan_selesai = @bulan_selesai,
                    tahun_selesai = @tahun_selesai
                WHERE id_periode = @id_periode;";

            string updatePenanamanSql = @"
                UPDATE penanaman
                SET id_lahan = @id_lahan,
                    komoditas = @komoditas
                WHERE id_penanaman = @id_penanaman;";

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlTransaction trx = conn.BeginTransaction())
                {
                    try
                    {
                        using (NpgsqlCommand cmdPeriode = new NpgsqlCommand(updatePeriodeSql, conn, trx))
                        {
                            cmdPeriode.Parameters.AddWithValue("@id_periode", periode.IdPeriode);
                            cmdPeriode.Parameters.AddWithValue("@nama_periode", periode.NamaPeriode);
                            cmdPeriode.Parameters.AddWithValue("@bulan_mulai", periode.BulanMulai);
                            cmdPeriode.Parameters.AddWithValue("@tahun_mulai", periode.TahunMulai);
                            cmdPeriode.Parameters.AddWithValue("@bulan_selesai",
                                periode.BulanSelesai.HasValue ? (object)periode.BulanSelesai.Value : DBNull.Value);
                            cmdPeriode.Parameters.AddWithValue("@tahun_selesai",
                                periode.TahunSelesai.HasValue ? (object)periode.TahunSelesai.Value : DBNull.Value);

                            cmdPeriode.ExecuteNonQuery();
                        }

                        if (penanaman != null && penanaman.IdPenanaman > 0)
                        {
                            using (NpgsqlCommand cmdTanam = new NpgsqlCommand(updatePenanamanSql, conn, trx))
                            {
                                cmdTanam.Parameters.AddWithValue("@id_penanaman", penanaman.IdPenanaman);
                                cmdTanam.Parameters.AddWithValue("@id_lahan", penanaman.IdLahan);
                                cmdTanam.Parameters.AddWithValue("@komoditas", penanaman.Komoditas);

                                cmdTanam.ExecuteNonQuery();
                            }
                        }

                        trx.Commit();
                    }
                    catch
                    {
                        trx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void DeletePeriode(int idPeriode)
        {
            string query = "DELETE FROM periode_penanaman WHERE id_periode = @id_periode";

            using (NpgsqlConnection conn = db.getConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_periode", idPeriode);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}