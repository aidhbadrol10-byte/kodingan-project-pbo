using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using UTANI.Controllers;

namespace UTANI.Views.Petani
{
    public partial class FormPenjualan : Form
    {
        private readonly PeriodeTanamController periodeController = new PeriodeTanamController();
        private readonly LahanComtroller lahanController = new LahanComtroller(); // nama class memang "LahanComtroller"
        private readonly PenjualanController penjualanController = new PenjualanController();

        private bool isMemuatPeriode = false;
        private bool isMemuatLahan = false;

        public FormPenjualan()
        {
            InitializeComponent();

            dgvBelumTerjual.CellClick += dgvBelumTerjual_CellClick;
            this.VisibleChanged += FormPenjualan_VisibleChanged;
        }

        private void FormPenjualan_Load(object sender, EventArgs e)
        {
            MuatDropdownPeriode();
            MuatDropdownLahan();
            MuatSemuaDataPenjualan();
        }

        private void FormPenjualan_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible && !this.Disposing)
            {
                int? idPeriode = AmbilIdPeriodeFilter();
                int? idLahan = AmbilIdLahanTerpilih();

                MuatDropdownPeriode(idPeriode);
                MuatDropdownLahan(idLahan);
                MuatSemuaDataPenjualan();
            }
        }

        private void MuatDropdownPeriode(int? pertahankanId = null)
        {
            isMemuatPeriode = true;

            var daftarPeriode = periodeController.AmbilDaftarDropdownPeriode() ?? new List<Models.PeriodeTanam>();
            var items = new List<KeyValuePair<int, string>>
            {
                new KeyValuePair<int, string>(0, "Semua Periode")
            };
            var sudahAda = new HashSet<int>();

            foreach (var p in daftarPeriode)
            {
                if (p == null || p.IdPeriode <= 0 || sudahAda.Contains(p.IdPeriode))
                    continue;

                sudahAda.Add(p.IdPeriode);
                string nama = string.IsNullOrWhiteSpace(p.NamaPeriode) ? "Periode Tanam" : p.NamaPeriode.Trim();
                items.Add(new KeyValuePair<int, string>(p.IdPeriode, $"{nama} ({p.BulanMulai}/{p.TahunMulai})"));
            }

            comboBoxPeriode.DataSource = null;
            comboBoxPeriode.DataSource = items;
            comboBoxPeriode.DisplayMember = "Value";
            comboBoxPeriode.ValueMember = "Key";
            comboBoxPeriode.DropDownStyle = ComboBoxStyle.DropDownList;

            if (pertahankanId.HasValue && sudahAda.Contains(pertahankanId.Value))
                comboBoxPeriode.SelectedValue = pertahankanId.Value;
            else
                comboBoxPeriode.SelectedIndex = 0;

            isMemuatPeriode = false;
        }

        private void MuatDropdownLahan(int? pertahankanId = null)
        {
            isMemuatLahan = true;

            var daftarLahan = lahanController.AmbilSemuaLahan() ?? new List<Models.Lahan>();
            var items = new List<KeyValuePair<int, string>>();
            var sudahAda = new HashSet<int>();

            foreach (var l in daftarLahan)
            {
                if (l == null || l.id_lahan <= 0 || sudahAda.Contains(l.id_lahan))
                    continue;

                sudahAda.Add(l.id_lahan);
                items.Add(new KeyValuePair<int, string>(l.id_lahan, l.nama_lahan));
            }

            comboBoxLahan.DataSource = null;
            comboBoxLahan.DataSource = items;
            comboBoxLahan.DisplayMember = "Value";
            comboBoxLahan.ValueMember = "Key";
            comboBoxLahan.DropDownStyle = ComboBoxStyle.DropDownList;

            if (pertahankanId.HasValue && sudahAda.Contains(pertahankanId.Value))
                comboBoxLahan.SelectedValue = pertahankanId.Value;
            else
                comboBoxLahan.SelectedIndex = -1;

            isMemuatLahan = false;
        }

        private int? AmbilIdPeriodeFilter()
        {
            if (comboBoxPeriode.SelectedValue != null &&
                int.TryParse(comboBoxPeriode.SelectedValue.ToString(), out int id) &&
                id > 0)
            {
                return id;
            }
            return null;
        }

        private int? AmbilIdLahanTerpilih()
        {
            if (comboBoxLahan.SelectedValue != null &&
                int.TryParse(comboBoxLahan.SelectedValue.ToString(), out int id) &&
                id > 0)
            {
                return id;
            }
            return null;
        }

        private void MuatSemuaDataPenjualan()
        {
            int? idPeriode = AmbilIdPeriodeFilter();
            int? idLahan = AmbilIdLahanTerpilih();

            try
            {
                dgvBelumTerjual.DataSource = penjualanController.AmbilBelumTerjual(idPeriode, idLahan);
                dgvterjual.DataSource = penjualanController.AmbilTerjual(idPeriode, idLahan);
                dgvPendapatanPenjualan.DataSource = penjualanController.AmbilPendapatan(idPeriode, idLahan);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data penjualan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AturTampilanGrid(dgvBelumTerjual);
            AturTampilanGrid(dgvterjual);
            AturTampilanGrid(dgvPendapatanPenjualan);

            SembunyikanKolom(dgvBelumTerjual, "id_penanaman", "id_lahan");
            SembunyikanKolom(dgvterjual, "id_penjualan");

            FormatKolom(dgvBelumTerjual, "Tanggal Panen", "yyyy-MM-dd");
            FormatKolom(dgvBelumTerjual, "Sisa (kg)", "N2");
            FormatKolom(dgvBelumTerjual, "Total Panen (kg)", "N2");
            FormatKolom(dgvBelumTerjual, "Terjual (kg)", "N2");
            FormatKolom(dgvterjual, "Tanggal Penjualan", "yyyy-MM-dd");
            FormatKolom(dgvterjual, "Jumlah (kg)", "N2");
            FormatKolom(dgvterjual, "Harga per kg", "N0");
            FormatKolom(dgvterjual, "Total", "N0");
            FormatKolom(dgvPendapatanPenjualan, "Total Terjual (kg)", "N2");
            FormatKolom(dgvPendapatanPenjualan, "Total Pendapatan", "N0");
        }

        private void SembunyikanKolom(DataGridView dgv, params string[] namaKolom)
        {
            foreach (string nama in namaKolom)
            {
                if (dgv.Columns.Contains(nama))
                    dgv.Columns[nama].Visible = false;
            }
        }

        private void FormatKolom(DataGridView dgv, string namaKolom, string format)
        {
            if (dgv.Columns.Contains(namaKolom))
                dgv.Columns[namaKolom].DefaultCellStyle.Format = format;
        }

        private void AturTampilanGrid(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.ClearSelection();
        }

        private void comboBoxPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isMemuatPeriode)
                MuatSemuaDataPenjualan();
        }

        private void comboBoxLahan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isMemuatLahan) return;
            MuatSemuaDataPenjualan();
        }

        private void dgvBelumTerjual_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvBelumTerjual.Rows.Count)
                return;

            var row = dgvBelumTerjual.Rows[e.RowIndex];

            if (dgvBelumTerjual.Columns.Contains("id_lahan") && row.Cells["id_lahan"].Value != null &&
                int.TryParse(row.Cells["id_lahan"].Value.ToString(), out int idLahan))
            {
                isMemuatLahan = true;
                comboBoxLahan.SelectedValue = idLahan;
                isMemuatLahan = false;
            }

            if (string.IsNullOrWhiteSpace(tbTanggalPenjualan.Text))
                tbTanggalPenjualan.Text = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private void btTambahPenjualan_Click(object sender, EventArgs e)
        {
            try
            {
                penjualanController.TambahPenjualan(
                    AmbilIdPeriodeFilter(),
                    AmbilIdLahanTerpilih(),
                    tbTanggalPenjualan.Text,
                    tbJumlah.Text,
                    tbHargaperkg.Text);

                MessageBox.Show("Penjualan berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                tbTanggalPenjualan.Clear();
                tbJumlah.Clear();
                tbHargaperkg.Clear();
                MuatSemuaDataPenjualan();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah penjualan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sideBar1_Load(object sender, EventArgs e) { }
        private void dgvBelumTerjual_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvterjual_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvPendapatanPenjualan_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void tbTanggalPenjualan_TextChanged(object sender, EventArgs e) { }
        private void tbJumlah_TextChanged(object sender, EventArgs e) { }
        private void tbHargaperkg_TextChanged(object sender, EventArgs e) { }
    }
}