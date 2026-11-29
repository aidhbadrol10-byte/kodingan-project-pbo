using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UTANI.Controllers;
using UTANI.Models;
using UTANI.Repositories;

namespace UTANI.Views.Buruh_Tani
{
    public partial class FormPanen : Form
    {
        private readonly PanenPenjualanController panenController = new PanenPenjualanController();
        private readonly LahanComtroller lahanController = new LahanComtroller(); // samakan ejaan class dengan folder Controllers
        private bool sedangMemuatPeriode = false;
        private int idPanenDipilih = 0;

        public FormPanen()
        {
            InitializeComponent();
        }

        private void FormPanen_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTanggalPanen.Text))
            {
                tbTanggalPanen.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }

            MuatDaftarPeriode();
            MuatDaftarLahan();

            if (cbPeriode.SelectedValue != null && int.TryParse(cbPeriode.SelectedValue.ToString(), out int idPeriode))
            {
                MuatDataPanen(idPeriode);
            }
        }

        private void MuatDaftarPeriode()
        {
            sedangMemuatPeriode = true;
            try
            {
                List<PeriodeItem> daftarPeriode = panenController.AmbilDaftarPeriode();
                cbPeriode.DataSource = daftarPeriode;
                cbPeriode.DisplayMember = "LabelPeriode";
                cbPeriode.ValueMember = "IdPeriode";
                cbPeriode.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            finally
            {
                sedangMemuatPeriode = false;
            }
        }

        private void MuatDaftarLahan()
        {
            List<Models.Lahan> daftarLahan = lahanController.AmbilSemuaLahan();
            cbLahan.DataSource = daftarLahan;
            cbLahan.DisplayMember = "nama_lahan";
            cbLahan.ValueMember = "id_lahan";
            cbLahan.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void MuatDataPanen(int idPeriode)
        {
            List<PanenRowView> data = panenController.AmbilPanenByPeriode(idPeriode);

            dgvTotalPanen.AutoGenerateColumns = true;
            dgvTotalPanen.DataSource = null;
            dgvTotalPanen.DataSource = data;
            dgvTotalPanen.ReadOnly = true;
            dgvTotalPanen.AllowUserToAddRows = false;
            dgvTotalPanen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTotalPanen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvTotalPanen.Columns["IdPanen"] != null) dgvTotalPanen.Columns["IdPanen"].Visible = false;
            if (dgvTotalPanen.Columns["IdPeriode"] != null) dgvTotalPanen.Columns["IdPeriode"].Visible = false;
            if (dgvTotalPanen.Columns["IdPenanaman"] != null) dgvTotalPanen.Columns["IdPenanaman"].Visible = false;
            if (dgvTotalPanen.Columns["IdLahan"] != null) dgvTotalPanen.Columns["IdLahan"].Visible = false;

            if (dgvTotalPanen.Columns["LahanKomoditas"] != null) dgvTotalPanen.Columns["LahanKomoditas"].HeaderText = "Lahan & Komoditas";
            if (dgvTotalPanen.Columns["TanggalPanen"] != null)
            {
                dgvTotalPanen.Columns["TanggalPanen"].HeaderText = "Tanggal Panen";
                dgvTotalPanen.Columns["TanggalPanen"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvTotalPanen.Columns["Jumlah"] != null)
            {
                dgvTotalPanen.Columns["Jumlah"].HeaderText = "Jumlah Panen";
                dgvTotalPanen.Columns["Jumlah"].DefaultCellStyle.Format = "N0";
            }
        }

        private void cbPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuatPeriode || cbPeriode.SelectedValue == null)
                return;

            if (int.TryParse(cbPeriode.SelectedValue.ToString(), out int idPeriode))
            {
                MuatDataPanen(idPeriode);
            }
        }

        private void btTambahPanen_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbPeriode.SelectedValue == null || !int.TryParse(cbPeriode.SelectedValue.ToString(), out int idPeriode))
                    throw new ArgumentException("Silakan pilih periode tanam terlebih dahulu.");

                if (cbLahan.SelectedItem == null)
                    throw new ArgumentException("Silakan pilih lahan terlebih dahulu.");

                string lahanDipilih = cbLahan.Text;

                panenController.SimpanPanenDariForm(
                    idPeriode,
                    lahanDipilih,
                    tbTanggalPanen.Text,
                    tbJumlah.Text
                );

                MessageBox.Show(
                    "Data panen berhasil disimpan!",
                    "Sukses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ResetInput();
                MuatDataPanen(idPeriode);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data panen: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btUbah_Click(object sender, EventArgs e)
        {
            try
            {
                if (idPanenDipilih == 0)
                    throw new ArgumentException("Silakan pilih data panen pada tabel terlebih dahulu.");

                if (cbPeriode.SelectedValue == null || !int.TryParse(cbPeriode.SelectedValue.ToString(), out int idPeriode))
                    throw new ArgumentException("Silakan pilih periode tanam terlebih dahulu.");

                if (cbLahan.SelectedItem == null)
                    throw new ArgumentException("Silakan pilih lahan terlebih dahulu.");

                string lahanDipilih = cbLahan.Text;

                panenController.UbahPanenDariForm(
                    idPanenDipilih,
                    idPeriode,
                    lahanDipilih,
                    tbTanggalPanen.Text,
                    tbJumlah.Text
                );

                MessageBox.Show(
                    "Data panen berhasil diubah!",
                    "Sukses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ResetInput();
                MuatDataPanen(idPeriode);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah data panen: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btHapus_Click(object sender, EventArgs e)
        {
            try
            {
                if (idPanenDipilih == 0)
                    throw new ArgumentException("Silakan pilih data panen pada tabel terlebih dahulu.");

                if (cbPeriode.SelectedValue == null || !int.TryParse(cbPeriode.SelectedValue.ToString(), out int idPeriode))
                    throw new ArgumentException("Silakan pilih periode tanam terlebih dahulu.");

                DialogResult konfirmasi = MessageBox.Show(
                    "Yakin ingin menghapus data panen ini?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (konfirmasi != DialogResult.Yes)
                    return;

                panenController.HapusPanen(idPanenDipilih);

                MessageBox.Show(
                    "Data panen berhasil dihapus!",
                    "Sukses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ResetInput();
                MuatDataPanen(idPeriode);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus data panen: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTotalPanen_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTotalPanen.Rows[e.RowIndex];
            if (row.DataBoundItem is PanenRowView item)
            {
                idPanenDipilih = item.IdPanen;
                cbLahan.SelectedValue = item.IdLahan;
                tbTanggalPanen.Text = item.TanggalPanen.ToString("yyyy-MM-dd");
                tbJumlah.Text = item.Jumlah.ToString();
            }
        }

        private void ResetInput()
        {
            idPanenDipilih = 0;
            if (cbLahan.Items.Count > 0)
                cbLahan.SelectedIndex = 0;
            tbTanggalPanen.Text = DateTime.Now.ToString("yyyy-MM-dd");
            tbJumlah.Clear();
        }

        private void sideBar1_Load(object sender, EventArgs e)
        {
        }

        private void cbLahan_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void tbJumlah_TextChanged(object sender, EventArgs e)
        {
        }

        private void tbTanggalPanen_TextChanged(object sender, EventArgs e)
        {
        }
    }
}