using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using UTANI.Controllers;
using UTANI.Models;
using UTANI.Repositories;

namespace UTANI.Views.Petani
{
    public partial class FormPenjualan : Form
    {
        private readonly PeriodeTanamController periodeController = new PeriodeTanamController();
        private readonly LahanComtroller lahanController = new LahanComtroller();
        private readonly PanenPenjualan panenPenjualanRepo = new PanenPenjualan();

        private bool isMemuatPeriode = false;
        private bool isMemuatLahan = false;
        private int selectedIdPenanaman = 0;

        public FormPenjualan()
        {
            InitializeComponent();

            dgvBelumTerjual.CellClick += dgvBelumTerjual_CellClick;
            this.VisibleChanged += FormPenjualan_VisibleChanged;
        }

        private void FormPenjualan_Load(object sender, EventArgs e)
        {
            // Samakan warna kotak Lahan dengan latar belakang TextBox di sebelahnya
            comboBoxLahan.FlatStyle = FlatStyle.Flat;
            comboBoxLahan.BackColor = tbTanggalPenjualan.BackColor;
            comboBoxLahan.ForeColor = tbTanggalPenjualan.ForeColor;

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
            try
            {
                int? idPeriode = AmbilIdPeriodeFilter();

                dgvBelumTerjual.DataSource = panenPenjualanRepo.GetBelumTerjual(idPeriode);
                dgvterjual.DataSource = panenPenjualanRepo.GetTerjual(idPeriode);
                dgvPendapatanPenjualan.DataSource = panenPenjualanRepo.GetPendapatanPenjualan(idPeriode);

                AturTampilanGrid(dgvBelumTerjual);
                AturTampilanGrid(dgvterjual);
                AturTampilanGrid(dgvPendapatanPenjualan);

                if (dgvBelumTerjual.Columns.Contains("IdPenanaman"))
                    dgvBelumTerjual.Columns["IdPenanaman"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data penjualan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            {
                selectedIdPenanaman = 0;
                MuatSemuaDataPenjualan();
            }
        }

        private void comboBoxLahan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isMemuatLahan) return;
            selectedIdPenanaman = 0;
        }

        private void dgvBelumTerjual_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvBelumTerjual.Rows.Count)
                return;

            var row = dgvBelumTerjual.Rows[e.RowIndex];

            if (dgvBelumTerjual.Columns.Contains("Lahan") && row.Cells["Lahan"]?.Value != null)
            {
                string namaLahan = row.Cells["Lahan"].Value.ToString();
                isMemuatLahan = true;
                comboBoxLahan.SelectedIndex = comboBoxLahan.FindStringExact(namaLahan);
                isMemuatLahan = false;
            }

            if (string.IsNullOrWhiteSpace(tbTanggalPenjualan.Text))
                tbTanggalPenjualan.Text = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (dgvBelumTerjual.Columns.Contains("IdPenanaman") && row.Cells["IdPenanaman"]?.Value != null &&
                int.TryParse(row.Cells["IdPenanaman"].Value.ToString(), out int idPenanaman))
            {
                selectedIdPenanaman = idPenanaman;
            }
        }

        private void btTambahPenjualan_Click(object sender, EventArgs e)
        {
            try
            {
                int? idLahan = AmbilIdLahanTerpilih();
                if (!idLahan.HasValue)
                {
                    MessageBox.Show("Pilih lahan terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!DateTime.TryParse(tbTanggalPenjualan.Text.Trim(), out DateTime tanggal))
                {
                    MessageBox.Show("Format tanggal tidak valid (contoh: 2026-12-10).", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(tbJumlah.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal jumlah) || jumlah <= 0)
                {
                    MessageBox.Show("Jumlah harus berupa angka lebih dari 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(tbHargaperkg.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal hargaPerKg) || hargaPerKg <= 0)
                {
                    MessageBox.Show("Harga per kg harus berupa angka lebih dari 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? idPeriode = AmbilIdPeriodeFilter();
                int idPenanaman = selectedIdPenanaman > 0
                    ? selectedIdPenanaman
                    : panenPenjualanRepo.CariIdPenanamanByLahan(idLahan.Value, idPeriode);

                if (idPenanaman <= 0)
                {
                    MessageBox.Show("Data penanaman untuk lahan/periode ini tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime? tglPanenPertama = panenPenjualanRepo.GetTanggalPanenPertama(idPenanaman);
                if (!tglPanenPertama.HasValue)
                {
                    MessageBox.Show("Belum ada hasil panen untuk lahan ini. Input hasil panen terlebih dahulu di menu Panen.", "Belum Ada Panen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (tanggal.Date < tglPanenPertama.Value.Date)
                {
                    MessageBox.Show($"Tanggal penjualan ({tanggal:dd/MM/yyyy}) tidak boleh sebelum tanggal panen pertama ({tglPanenPertama.Value:dd/MM/yyyy}).", "Tanggal Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal sisaStok = panenPenjualanRepo.GetSisaStokSampaiTanggal(idPenanaman, tanggal);
                if (sisaStok <= 0)
                {
                    MessageBox.Show("Stok hasil panen sampai tanggal tersebut kosong (0 kg).", "Stok Kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (jumlah > sisaStok)
                {
                    MessageBox.Show($"Jumlah penjualan ({jumlah} kg) melebihi sisa stok yang tersedia pada tanggal tersebut ({sisaStok} kg).", "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                panenPenjualanRepo.InsertPenjualan(idPenanaman, tanggal, jumlah, hargaPerKg);

                MessageBox.Show("Data penjualan berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                selectedIdPenanaman = 0;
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