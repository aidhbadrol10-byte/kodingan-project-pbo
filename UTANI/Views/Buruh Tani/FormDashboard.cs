using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UTANI.Controllers;
using UTANI.Models;
using UTANI.Repositories;

namespace UTANI.Views.Buruh_Tani
{
    public partial class FormDashboard : Form
    {
        private readonly DashboardController dashboardController = new DashboardController();
        private bool sedangMemuatCombo = false;

        public FormDashboard()
        {
            InitializeComponent();
            AturTampilanLabelRingkasan();
        }

        private void AturTampilanLabelRingkasan()
        {
            labelLahanDitanam.Font = new Font("Tahoma", 28F, FontStyle.Bold, GraphicsUnit.Point);
            labelLahanDitanam.Location = new Point(585, 385);

            labelTotalPanen.Font = new Font("Tahoma", 28F, FontStyle.Bold, GraphicsUnit.Point);
            labelTotalPanen.Location = new Point(1310, 385);
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            AturTampilanLabelRingkasan();
            MuatPeriode();
            MuatDataDashboard();
        }

        private void MuatPeriode()
        {
            try
            {
                sedangMemuatCombo = true;

                List<PeriodeItem> daftarPeriode = dashboardController.AmbilDaftarPeriodeDashboard()
                    ?? new List<PeriodeItem>();

                comboBoxPeriode.DataSource = null;
                comboBoxPeriode.DisplayMember = "LabelPeriode";
                comboBoxPeriode.ValueMember = "IdPeriode";
                comboBoxPeriode.DataSource = daftarPeriode;

                if (daftarPeriode.Count > 0)
                {
                    comboBoxPeriode.SelectedIndex = 0;
                }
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

        private void comboBoxPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuatCombo)
                return;

            MuatDataDashboard();
        }

        private int? AmbilIdPeriodeTerpilih()
        {
            if (comboBoxPeriode.SelectedItem is PeriodeItem item && item.IdPeriode > 0)
            {
                return item.IdPeriode;
            }

            if (comboBoxPeriode.SelectedValue is int idInt && idInt > 0)
            {
                return idInt;
            }

            if (comboBoxPeriode.SelectedValue != null &&
                int.TryParse(comboBoxPeriode.SelectedValue.ToString(), out int parsedId) &&
                parsedId > 0)
            {
                return parsedId;
            }

            return null;
        }

        private void MuatDataDashboard()
        {
            try
            {
                int? idPeriode = AmbilIdPeriodeTerpilih();
                DashboardRingkasan data = dashboardController.AmbilRingkasanDashboard(idPeriode);

                int jumlahLahanDitanam = data != null ? data.JumlahPenanaman : 0;
                decimal totalPanenKg = data != null ? data.TotalPanenKg : 0m;

                labelLahanDitanam.Text = $"{jumlahLahanDitanam} Lahan Ditanam";
                labelTotalPanen.Text = $"{totalPanenKg:0.##} Kg";

                List<RingkasanPerLahanRow> rows = data?.DaftarRingkasanPerLahan ?? new List<RingkasanPerLahanRow>();

                dgvRingkasanPerLahan.DataSource = null;
                dgvRingkasanPerLahan.DataSource = rows;

                if (dgvRingkasanPerLahan.Columns.Contains("Periode"))
                    dgvRingkasanPerLahan.Columns["Periode"].HeaderText = "Periode";
                if (dgvRingkasanPerLahan.Columns.Contains("Lahan"))
                    dgvRingkasanPerLahan.Columns["Lahan"].HeaderText = "Lahan";
                if (dgvRingkasanPerLahan.Columns.Contains("Komoditas"))
                    dgvRingkasanPerLahan.Columns["Komoditas"].HeaderText = "Komoditas";
                if (dgvRingkasanPerLahan.Columns.Contains("TotalPanenKg"))
                    dgvRingkasanPerLahan.Columns["TotalPanenKg"].HeaderText = "Total Panen (Kg)";

                dgvRingkasanPerLahan.ClearSelection();
            }
            catch (Exception ex)
            {
                labelLahanDitanam.Text = "0 Lahan Ditanam";
                labelTotalPanen.Text = "0 Kg";

                MessageBox.Show("Gagal memuat data dashboard: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sideBar1_Load(object sender, EventArgs e)
        {
        }

        private void dgvRingkasanPerLahan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void labelLahanDitanam_Click(object sender, EventArgs e)
        {
        }

        private void labelTotalPanen_Click(object sender, EventArgs e)
        {
        }
    }
}