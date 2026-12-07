using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using UTANI.Controllers;

namespace UTANI.Views.Petani
{
    public partial class FormPenjualan : Form
    {
        private readonly PeriodeTanamController periodeController = new PeriodeTanamController();
        // Ganti sesuai nama controller penjualan & panen di project kamu, misal:
        // private readonly PenjualanController penjualanController = new PenjualanController();

        private bool isMemuatPeriode = false;
        private int selectedIdPanen = 0; // ID stok panen yang dipilih dari dgvBelumTerjual

        public FormPenjualan()
        {
            InitializeComponent();

            // Pasang event klik baris pada grid stok belum terjual
            dgvBelumTerjual.CellClick += dgvBelumTerjual_CellClick;

            // Sinkronkan ulang saat form muncul kembali dari navigasi sidebar
            this.VisibleChanged += FormPenjualan_VisibleChanged;
        }

        private void FormPenjualan_Load(object sender, EventArgs e)
        {
            MuatDropdownPeriode();
            MuatSemuaDataPenjualan();
        }

        private void FormPenjualan_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible && !this.Disposing)
            {
                int? idTerpilih = AmbilIdPeriodeFilter();
                MuatDropdownPeriode(idTerpilih);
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

        private void MuatSemuaDataPenjualan()
        {
            int? idPeriode = AmbilIdPeriodeFilter();

            // 1. Isi dgvBelumTerjual (stok hasil panen yang masih tersedia)
            // 2. Isi dgvterjual (transaksi penjualan yang sudah tercatat)
            // 3. Isi dgvPendapatanPenjualan (ringkasan total/pendapatan per lahan atau periode)
            // Panggil method controller kamu di sini lalu bind ke masing-masing DataGridView.

            AturTampilanGrid(dgvBelumTerjual);
            AturTampilanGrid(dgvterjual);
            AturTampilanGrid(dgvPendapatanPenjualan);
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
            {
                selectedIdPanen = 0;
                MuatSemuaDataPenjualan();
            }
        }

        private void dgvBelumTerjual_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvBelumTerjual.Rows.Count)
                return;

            var row = dgvBelumTerjual.Rows[e.RowIndex];
            // Isi otomatis tbLahan dan tanggal default dari baris stok panen yang dipilih
            if (row.Cells["Lahan"]?.Value != null)
                tbLahan.Text = row.Cells["Lahan"].Value.ToString();

            if (string.IsNullOrWhiteSpace(tbTanggalPenjualan.Text))
                tbTanggalPenjualan.Text = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (row.Cells["IdPanen"]?.Value != null &&
                int.TryParse(row.Cells["IdPanen"].Value.ToString(), out int idPanen))
            {
                selectedIdPanen = idPanen;
            }
        }

        private void btTambahPenjualan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(tbJumlah.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double jumlah) || jumlah <= 0)
                {
                    MessageBox.Show("Jumlah harus berupa angka lebih dari 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(tbHargaperkg.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal hargaPerKg) || hargaPerKg <= 0)
                {
                    MessageBox.Show("Harga per kg harus berupa angka lebih dari 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Simpan penjualan lewat controller (mengacu ke idPeriode, selectedIdPanen, tbTanggalPenjualan.Text, jumlah, hargaPerKg)
                // Lalu panggil ulang MuatSemuaDataPenjualan() agar stok belum terjual berkurang,
                // item masuk ke dgvterjual, dan dgvPendapatanPenjualan ter-update.

                tbJumlah.Clear();
                tbHargaperkg.Clear();
                MuatSemuaDataPenjualan();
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
        private void tbLahan_TextChanged(object sender, EventArgs e) { }
        private void tbTanggalPenjualan_TextChanged(object sender, EventArgs e) { }
        private void tbJumlah_TextChanged(object sender, EventArgs e) { }
        private void tbHargaperkg_TextChanged(object sender, EventArgs e) { }
    }
}