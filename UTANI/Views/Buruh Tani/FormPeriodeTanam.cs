using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UTANI.Controllers;

namespace UTANI.Views.Buruh_Tani
{
    public partial class FormPeriodeTanam : Form
    {
        private readonly PeriodeTanamController periodeController = new PeriodeTanamController();
        private bool sedangMemuatCombo = false;

        private class PeriodeItem
        {
            public int? IdPeriode { get; set; }
            public string NamaPeriode { get; set; }
        }

        private class PeriodeTanamRow
        {
            public int No { get; set; }
            public int IdPeriode { get; set; }
            public int IdPenanaman { get; set; }
            public int IdLahan { get; set; }
            public string NamaPeriode { get; set; }
            public int BulanMulai { get; set; }
            public int TahunMulai { get; set; }
            public string BulanSelesai { get; set; }
            public string TahunSelesai { get; set; }
            public string Lahan { get; set; }
            public string Komoditas { get; set; }
        }

        public FormPeriodeTanam()
        {
            InitializeComponent();
        }

        private void FormPeriodeTanam_Load(object sender, EventArgs e)
        {
            MuatComboBoxPeriode();
            MuatDataTabel();
        }

        private void MuatComboBoxPeriode()
        {
            try
            {
                sedangMemuatCombo = true;

                List<PeriodeItem> items = new List<PeriodeItem>
                {
                    new PeriodeItem { IdPeriode = null, NamaPeriode = "Semua Periode" }
                };

                List<Models.PeriodeTanam> daftarPeriode = periodeController.AmbilDataPeriode(null);
                foreach (Models.PeriodeTanam p in daftarPeriode)
                {
                    items.Add(new PeriodeItem
                    {
                        IdPeriode = p.IdPeriode,
                        NamaPeriode = p.NamaPeriode
                    });
                }

                cbPeriode.DisplayMember = "NamaPeriode";
                cbPeriode.ValueMember = "IdPeriode";
                cbPeriode.DataSource = items;
                cbPeriode.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar periode: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                sedangMemuatCombo = false;
            }
        }

        private void cbPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuatCombo || cbPeriode.SelectedItem == null)
                return;

            PeriodeItem terpilih = cbPeriode.SelectedItem as PeriodeItem;
            MuatDataTabel(terpilih?.IdPeriode);
        }

        private void MuatDataTabel(int? filterIdPeriode = null)
        {
            try
            {
                List<Models.PeriodeTanam> daftarPeriode = periodeController.AmbilDataPeriode(filterIdPeriode);
                List<PeriodeTanamRow> rows = new List<PeriodeTanamRow>();

                int nomor = 1;
                foreach (Models.PeriodeTanam p in daftarPeriode)
                {
                    if (p.DaftarPenanaman != null && p.DaftarPenanaman.Count > 0)
                    {
                        foreach (Models.Penanaman pn in p.DaftarPenanaman)
                        {
                            rows.Add(new PeriodeTanamRow
                            {
                                No = nomor++,
                                IdPeriode = p.IdPeriode,
                                IdPenanaman = pn.IdPenanaman,
                                IdLahan = pn.IdLahan,
                                NamaPeriode = p.NamaPeriode,
                                BulanMulai = p.BulanMulai,
                                TahunMulai = p.TahunMulai,
                                BulanSelesai = p.BulanSelesai.HasValue ? p.BulanSelesai.Value.ToString() : "-",
                                TahunSelesai = p.TahunSelesai.HasValue ? p.TahunSelesai.Value.ToString() : "-",
                                Lahan = pn.NamaLahan,
                                Komoditas = pn.Komoditas
                            });
                        }
                    }
                    else
                    {
                        rows.Add(new PeriodeTanamRow
                        {
                            No = nomor++,
                            IdPeriode = p.IdPeriode,
                            IdPenanaman = 0,
                            IdLahan = 0,
                            NamaPeriode = p.NamaPeriode,
                            BulanMulai = p.BulanMulai,
                            TahunMulai = p.TahunMulai,
                            BulanSelesai = p.BulanSelesai.HasValue ? p.BulanSelesai.Value.ToString() : "-",
                            TahunSelesai = p.TahunSelesai.HasValue ? p.TahunSelesai.Value.ToString() : "-",
                            Lahan = "-",
                            Komoditas = "-"
                        });
                    }
                }

                dgvPeriodeTanam.Columns.Clear();
                dgvPeriodeTanam.DataSource = null;
                dgvPeriodeTanam.DataSource = rows;

                dgvPeriodeTanam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPeriodeTanam.RowHeadersVisible = false;
                dgvPeriodeTanam.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPeriodeTanam.MultiSelect = false;
                dgvPeriodeTanam.ReadOnly = true;
                dgvPeriodeTanam.AllowUserToAddRows = false;

                if (dgvPeriodeTanam.Columns.Count > 0)
                {
                    string[] kolomSembunyi = { "IdPeriode", "IdPenanaman", "IdLahan" };
                    foreach (string col in kolomSembunyi)
                    {
                        if (dgvPeriodeTanam.Columns.Contains(col))
                            dgvPeriodeTanam.Columns[col].Visible = false;
                    }

                    if (dgvPeriodeTanam.Columns.Contains("No"))
                    {
                        dgvPeriodeTanam.Columns["No"].HeaderText = "No";
                        dgvPeriodeTanam.Columns["No"].FillWeight = 25;
                    }

                    if (dgvPeriodeTanam.Columns.Contains("NamaPeriode"))
                        dgvPeriodeTanam.Columns["NamaPeriode"].HeaderText = "Nama Periode";

                    if (dgvPeriodeTanam.Columns.Contains("BulanMulai"))
                        dgvPeriodeTanam.Columns["BulanMulai"].HeaderText = "Bulan Mulai";

                    if (dgvPeriodeTanam.Columns.Contains("TahunMulai"))
                        dgvPeriodeTanam.Columns["TahunMulai"].HeaderText = "Tahun Mulai";

                    if (dgvPeriodeTanam.Columns.Contains("BulanSelesai"))
                        dgvPeriodeTanam.Columns["BulanSelesai"].HeaderText = "Bulan Selesai";

                    if (dgvPeriodeTanam.Columns.Contains("TahunSelesai"))
                        dgvPeriodeTanam.Columns["TahunSelesai"].HeaderText = "Tahun Selesai";

                    if (dgvPeriodeTanam.Columns.Contains("Lahan"))
                        dgvPeriodeTanam.Columns["Lahan"].HeaderText = "Lahan";

                    if (dgvPeriodeTanam.Columns.Contains("Komoditas"))
                        dgvPeriodeTanam.Columns["Komoditas"].HeaderText = "Komoditas";
                }

                dgvPeriodeTanam.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data periode tanam: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sideBar1_Load(object sender, EventArgs e)
        {
        }

        private void dgvPeriodeTanam_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}