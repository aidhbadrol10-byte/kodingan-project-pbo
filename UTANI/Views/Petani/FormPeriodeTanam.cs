using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UTANI.Controllers;

namespace UTANI.Views.Petani
{
    public partial class FormPeriodeTanam : Form
    {
        private readonly PeriodeTanamController periodeController = new PeriodeTanamController();
        private readonly LahanComtroller lahanController = new LahanComtroller();

        private readonly Button btnPilihLahan = new Button();
        private readonly ListBox lbLahan = new ListBox();
        private List<Models.Lahan> daftarLahanCache = new List<Models.Lahan>();
        private Models.Lahan lahanTerpilihSaatIni = null;
        private bool sudahPasangKontrolLahan = false;

        private int selectedIdPeriode = 0;
        private int selectedIdPenanaman = 0;
        private bool isSedangMemuatFilter = false;
        private List<Models.PeriodeTanam> dataDomainSaatIni = new List<Models.PeriodeTanam>();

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
            dgvPeriode.CellClick += dgvPeriode_CellClick;
            this.MouseDown += (s, e) => lbLahan.Visible = false;
        }

        private void FormPeriodeTanam_Load(object sender, EventArgs e)
        {
            PasangKontrolLahan();
            MuatDropdownLahan();
            MuatDropdownPeriode();
            MuatDataTabel();
        }

        private void PasangKontrolLahan()
        {
            if (sudahPasangKontrolLahan)
                return;

            comboBox1.Visible = false;
            comboBox1.Enabled = false;

            Control induk = comboBox1.Parent ?? this;

            btnPilihLahan.Font = comboBox1.Font;
            btnPilihLahan.Size = comboBox1.Size;
            btnPilihLahan.Location = comboBox1.Location;
            btnPilihLahan.BackColor = tbKomoditas.BackColor;
            btnPilihLahan.ForeColor = tbKomoditas.ForeColor;
            btnPilihLahan.FlatStyle = FlatStyle.Flat;
            btnPilihLahan.FlatAppearance.BorderSize = 0;
            btnPilihLahan.FlatAppearance.MouseOverBackColor = tbKomoditas.BackColor;
            btnPilihLahan.FlatAppearance.MouseDownBackColor = tbKomoditas.BackColor;
            btnPilihLahan.TextAlign = ContentAlignment.MiddleLeft;
            btnPilihLahan.Click += (s, e) => ToggleDaftarLahan();
            induk.Controls.Add(btnPilihLahan);
            btnPilihLahan.BringToFront();

            lbLahan.Visible = false;
            lbLahan.IntegralHeight = false;
            lbLahan.Font = comboBox1.Font;
            lbLahan.BackColor = tbKomoditas.BackColor;
            lbLahan.ForeColor = tbKomoditas.ForeColor;
            lbLahan.BorderStyle = BorderStyle.FixedSingle;
            lbLahan.Click += LbLahan_Click;
            this.Controls.Add(lbLahan);

            sudahPasangKontrolLahan = true;
        }

        private void SetLahanTerpilih(Models.Lahan lahan)
        {
            lahanTerpilihSaatIni = lahan;
            btnPilihLahan.Text = lahan != null ? lahan.nama_lahan : "Pilih Lahan";
        }

        private void PilihLahanById(int idLahan)
        {
            if (idLahan <= 0 || daftarLahanCache.Count == 0)
            {
                SetLahanTerpilih(daftarLahanCache.Count > 0 ? daftarLahanCache[0] : null);
                return;
            }

            foreach (Models.Lahan l in daftarLahanCache)
            {
                if (l.id_lahan == idLahan)
                {
                    SetLahanTerpilih(l);
                    return;
                }
            }
        }

        private void MuatDropdownLahan()
        {
            daftarLahanCache = lahanController.AmbilSemuaLahan() ?? new List<Models.Lahan>();

            lbLahan.Items.Clear();
            foreach (Models.Lahan l in daftarLahanCache)
            {
                lbLahan.Items.Add(l.nama_lahan);
            }

            if (daftarLahanCache.Count > 0)
                SetLahanTerpilih(daftarLahanCache[0]);
            else
                SetLahanTerpilih(null);
        }

        private void ToggleDaftarLahan()
        {
            if (lbLahan.Visible)
            {
                lbLahan.Visible = false;
                return;
            }

            if (daftarLahanCache == null || daftarLahanCache.Count == 0)
                return;

            Control induk = btnPilihLahan.Parent ?? this;
            Point posDiForm = this.PointToClient(induk.PointToScreen(btnPilihLahan.Location));

            int tinggiItem = lbLahan.ItemHeight > 0 ? lbLahan.ItemHeight : 22;
            int tinggiIdeal = Math.Min(daftarLahanCache.Count, 4) * tinggiItem + 6;

            int y = posDiForm.Y + btnPilihLahan.Height;
            int ruangBawah = Math.Max(tinggiItem + 6, this.ClientSize.Height - y - 8);
            int tinggiDipakai = Math.Min(tinggiIdeal, ruangBawah);

            int x = Math.Max(4, Math.Min(posDiForm.X, this.ClientSize.Width - btnPilihLahan.Width - 4));

            if (lahanTerpilihSaatIni != null)
            {
                int idxAktif = daftarLahanCache.FindIndex(xItem => xItem.id_lahan == lahanTerpilihSaatIni.id_lahan);
                if (idxAktif >= 0 && idxAktif < lbLahan.Items.Count)
                    lbLahan.SelectedIndex = idxAktif;
            }

            lbLahan.Size = new Size(btnPilihLahan.Width, tinggiDipakai);
            lbLahan.Location = new Point(x, y);
            lbLahan.Visible = true;
            lbLahan.BringToFront();
        }

        private void LbLahan_Click(object sender, EventArgs e)
        {
            int idx = lbLahan.SelectedIndex;
            if (idx >= 0 && idx < daftarLahanCache.Count)
            {
                SetLahanTerpilih(daftarLahanCache[idx]);
            }
            lbLahan.Visible = false;
        }

        private void MuatDropdownPeriode()
        {
            isSedangMemuatFilter = true;

            List<Models.PeriodeTanam> daftarPeriode = periodeController.AmbilDaftarDropdownPeriode();
            List<KeyValuePair<int, string>> itemFilter = new List<KeyValuePair<int, string>>();
            HashSet<int> idSudahMasuk = new HashSet<int>();

            itemFilter.Add(new KeyValuePair<int, string>(0, "Semua Periode"));

            foreach (Models.PeriodeTanam p in daftarPeriode)
            {
                if (p == null || p.IdPeriode <= 0 || idSudahMasuk.Contains(p.IdPeriode))
                    continue;

                idSudahMasuk.Add(p.IdPeriode);
                string namaBersih = string.IsNullOrWhiteSpace(p.NamaPeriode) ? "Periode Tanam" : p.NamaPeriode.Trim();
                string label = $"{namaBersih} ({p.BulanMulai}/{p.TahunMulai})";
                itemFilter.Add(new KeyValuePair<int, string>(p.IdPeriode, label));
            }

            cbPeriode.DataSource = null;
            cbPeriode.DataSource = itemFilter;
            cbPeriode.DisplayMember = "Value";
            cbPeriode.ValueMember = "Key";
            cbPeriode.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPeriode.IntegralHeight = false;
            cbPeriode.DropDownHeight = 90;

            isSedangMemuatFilter = false;
        }

        private void MuatDataTabel()
        {
            try
            {
                int? filterId = null;
                if (cbPeriode.SelectedValue != null &&
                    int.TryParse(cbPeriode.SelectedValue.ToString(), out int val) &&
                    val > 0)
                {
                    filterId = val;
                }

                dataDomainSaatIni = periodeController.AmbilDataPeriode(filterId);
                List<PeriodeTanamRow> rows = new List<PeriodeTanamRow>();

                int nomor = 1;
                foreach (Models.PeriodeTanam p in dataDomainSaatIni)
                {
                    if (p.DaftarPenanaman.Count > 0)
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

                dgvPeriode.Columns.Clear();
                dgvPeriode.DataSource = null;
                dgvPeriode.DataSource = rows;

                dgvPeriode.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPeriode.RowHeadersVisible = false;
                dgvPeriode.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPeriode.MultiSelect = false;
                dgvPeriode.ReadOnly = true;
                dgvPeriode.AllowUserToAddRows = false;

                if (dgvPeriode.Columns.Count > 0)
                {
                    string[] kolomSembunyi = { "IdPeriode", "IdPenanaman", "IdLahan" };
                    foreach (string col in kolomSembunyi)
                    {
                        if (dgvPeriode.Columns.Contains(col))
                            dgvPeriode.Columns[col].Visible = false;
                    }

                    // Saat periode spesifik dipilih, tampilkan hanya daftar lahan dan komoditasnya
                    if (filterId.HasValue && filterId.Value > 0)
                    {
                        string[] kolomPeriodeBerulang = { "NamaPeriode", "BulanMulai", "TahunMulai", "BulanSelesai", "TahunSelesai" };
                        foreach (string col in kolomPeriodeBerulang)
                        {
                            if (dgvPeriode.Columns.Contains(col))
                                dgvPeriode.Columns[col].Visible = false;
                        }
                    }

                    if (dgvPeriode.Columns.Contains("No"))
                    {
                        dgvPeriode.Columns["No"].HeaderText = "No";
                        dgvPeriode.Columns["No"].FillWeight = 25;
                    }

                    if (dgvPeriode.Columns.Contains("NamaPeriode"))
                        dgvPeriode.Columns["NamaPeriode"].HeaderText = "Nama Periode";

                    if (dgvPeriode.Columns.Contains("BulanMulai"))
                        dgvPeriode.Columns["BulanMulai"].HeaderText = "Bulan Mulai";

                    if (dgvPeriode.Columns.Contains("TahunMulai"))
                        dgvPeriode.Columns["TahunMulai"].HeaderText = "Tahun Mulai";

                    if (dgvPeriode.Columns.Contains("BulanSelesai"))
                        dgvPeriode.Columns["BulanSelesai"].HeaderText = "Bulan Selesai";

                    if (dgvPeriode.Columns.Contains("TahunSelesai"))
                        dgvPeriode.Columns["TahunSelesai"].HeaderText = "Tahun Selesai";

                    if (dgvPeriode.Columns.Contains("Lahan"))
                        dgvPeriode.Columns["Lahan"].HeaderText = "Lahan";

                    if (dgvPeriode.Columns.Contains("Komoditas"))
                        dgvPeriode.Columns["Komoditas"].HeaderText = "Komoditas";
                }

                dgvPeriode.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data periode tanam: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Models.Lahan AmbilLahanTerpilih()
        {
            return lahanTerpilihSaatIni;
        }

        private void ResetInput()
        {
            selectedIdPeriode = 0;
            selectedIdPenanaman = 0;
            lbLahan.Visible = false;
            tbNama.Clear();
            tbBM.Clear();
            tbTM.Clear();
            tbBS.Clear();
            tbTS.Clear();
            tbKomoditas.Clear();
            SetLahanTerpilih(daftarLahanCache.Count > 0 ? daftarLahanCache[0] : null);
            dgvPeriode.ClearSelection();
        }

        private void PilihBaris(int rowIndex)
        {
            lbLahan.Visible = false;

            if (rowIndex >= 0 && rowIndex < dgvPeriode.Rows.Count)
            {
                PeriodeTanamRow row = dgvPeriode.Rows[rowIndex].DataBoundItem as PeriodeTanamRow;
                if (row != null)
                {
                    selectedIdPeriode = row.IdPeriode;
                    selectedIdPenanaman = row.IdPenanaman;

                    tbNama.Text = row.NamaPeriode;
                    tbBM.Text = row.BulanMulai.ToString();
                    tbTM.Text = row.TahunMulai.ToString();
                    tbBS.Text = row.BulanSelesai == "-" ? "" : row.BulanSelesai;
                    tbTS.Text = row.TahunSelesai == "-" ? "" : row.TahunSelesai;
                    tbKomoditas.Text = row.Komoditas == "-" ? "" : row.Komoditas;

                    if (row.IdLahan > 0)
                        PilihLahanById(row.IdLahan);
                }
            }
        }

        private void dgvPeriode_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            PilihBaris(e.RowIndex);
        }

        private void dgvPeriode_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PilihBaris(e.RowIndex);
        }

        private void btBiaya_Click(object sender, EventArgs e)
        {
            lbLahan.Visible = false;

            try
            {
                Models.Lahan lahanDipilih = AmbilLahanTerpilih();

                periodeController.TambahPeriodeBaru(
                    tbNama.Text,
                    tbBM.Text,
                    tbTM.Text,
                    tbBS.Text,
                    tbTS.Text,
                    lahanDipilih,
                    tbKomoditas.Text
                );

                MessageBox.Show("Data periode tanam dan penanaman berhasil disimpan.",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetInput();
                MuatDropdownPeriode();
                MuatDataTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btUbah_Click(object sender, EventArgs e)
        {
            lbLahan.Visible = false;

            if (selectedIdPeriode <= 0)
            {
                MessageBox.Show("Pilih baris pada tabel terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Models.Lahan lahanDipilih = AmbilLahanTerpilih();

                periodeController.UbahPeriode(
                    selectedIdPeriode,
                    selectedIdPenanaman,
                    tbNama.Text,
                    tbBM.Text,
                    tbTM.Text,
                    tbBS.Text,
                    tbTS.Text,
                    lahanDipilih,
                    tbKomoditas.Text
                );

                MessageBox.Show("Data periode tanam berhasil diperbarui.",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetInput();
                MuatDropdownPeriode();
                MuatDataTabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btHapus_Click(object sender, EventArgs e)
        {
            lbLahan.Visible = false;

            if (selectedIdPeriode <= 0)
            {
                MessageBox.Show("Pilih baris pada tabel terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Menghapus periode ini juga akan menghapus data penanaman terkait. Lanjutkan?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                try
                {
                    periodeController.HapusPeriode(selectedIdPeriode);

                    MessageBox.Show("Data periode tanam berhasil dihapus.",
                        "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ResetInput();
                    MuatDropdownPeriode();
                    MuatDataTabel();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cbPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isSedangMemuatFilter)
            {
                MuatDataTabel();
            }
        }

        private void sideBar1_Load(object sender, EventArgs e)
        {
        }

        private void tbNama_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbBM_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbBS_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbTM_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbTS_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbKomoditas_TextChanged(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}