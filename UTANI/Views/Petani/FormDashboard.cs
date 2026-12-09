using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using UTANI.Controllers;
using UTANI.Models;

namespace UTANI.Views.Petani
{
    public partial class FormDashboard : Form
    {
        private readonly PeriodeTanamController periodeController = new PeriodeTanamController();
        private readonly DashboardController dashboardController = new DashboardController();
        private bool isMemuatPeriode = false;
        private int posisiKiriAwalLaba = 0;

        public FormDashboard()
        {
            InitializeComponent();

            posisiKiriAwalLaba = labelLaba.Left;

            // Teks awal agar ketiga label langsung terlihat meski belum ada data
            labelLahanDitanam.Text = "0";
            labelTotalPanen.Text = "0 kg";
            labelLaba.Text = "Rp 0";

            this.VisibleChanged += FormDashboard_VisibleChanged;
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            AturGridRingkasan();
            MuatDropdownPeriode();
            MuatDataDashboard();
        }

        private void FormDashboard_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible && !this.Disposing)
            {
                int? idPeriodeAktif = AmbilIdPeriodeDipilih();
                MuatDropdownPeriode(idPeriodeAktif);
                MuatDataDashboard();
            }
        }

        private void AturGridRingkasan()
        {
            dgvRingkasanLahan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRingkasanLahan.RowHeadersVisible = false;
            dgvRingkasanLahan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRingkasanLahan.MultiSelect = false;
            dgvRingkasanLahan.ReadOnly = true;
            dgvRingkasanLahan.AllowUserToAddRows = false;
        }

        private void MuatDropdownPeriode(int? pertahankanId = null)
        {
            isMemuatPeriode = true;

            var daftarPeriode = periodeController.AmbilDaftarDropdownPeriode() ?? new List<PeriodeTanam>();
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

        private int? AmbilIdPeriodeDipilih()
        {
            if (comboBoxPeriode.SelectedValue != null &&
                int.TryParse(comboBoxPeriode.SelectedValue.ToString(), out int idPeriode) &&
                idPeriode > 0)
            {
                return idPeriode;
            }

            return null;
        }

        private void comboBoxPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isMemuatPeriode)
            {
                MuatDataDashboard();
            }
        }

        private void MuatDataDashboard()
        {
            int? idPeriode = AmbilIdPeriodeDipilih();
            DashboardRingkasan ringkasan = dashboardController.AmbilRingkasanDashboard(idPeriode);

            labelLahanDitanam.Text = ringkasan.JumlahPenanaman.ToString(CultureInfo.InvariantCulture);
            labelTotalPanen.Text = $"{ringkasan.TotalPanenKg.ToString("0.##", CultureInfo.InvariantCulture)} kg";
            labelLaba.Text = FormatRupiah(ringkasan.Laba);

            SesuaikanUkuranLabelLaba();

            dgvRingkasanLahan.DataSource = null;
            dgvRingkasanLahan.DataSource = ringkasan.DaftarRingkasanPerLahan;
            dgvRingkasanLahan.ClearSelection();
        }

        private void SesuaikanUkuranLabelLaba()
        {
            int lebarMaksimal = 285;

            labelLaba.AutoSize = false;
            labelLaba.BackColor = Color.Transparent;
            labelLaba.Left = posisiKiriAwalLaba - 15;
            labelLaba.Width = lebarMaksimal;
            labelLaba.Height = 75;
            labelLaba.TextAlign = ContentAlignment.MiddleCenter;

            float ukuranFont = 28f;
            int panjang = labelLaba.Text.Length;

            if (panjang > 16)
                ukuranFont = 16f;
            else if (panjang > 13)
                ukuranFont = 20f;
            else if (panjang > 10)
                ukuranFont = 23f;

            labelLaba.Font = new Font(labelLaba.Font.FontFamily, ukuranFont, FontStyle.Bold);
        }

        private string FormatRupiah(decimal nominal)
        {
            var cultureId = new CultureInfo("id-ID");
            return "Rp " + nominal.ToString("N0", cultureId);
        }

        // Event handler bawaan dari Designer (biarkan ada agar tidak error build)
        private void dgvRingkasanLahan_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void labelLahanDitanam_Click(object sender, EventArgs e) { }
        private void labelTotalPanen_Click(object sender, EventArgs e) { }
        private void labelLaba_Click(object sender, EventArgs e) { }
    }
}