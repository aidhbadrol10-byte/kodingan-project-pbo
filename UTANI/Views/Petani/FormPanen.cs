using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UTANI.Models;
using UTANI.Repositories;

namespace UTANI.Views.Petani
{
    public partial class FormPanen : Form
    {
        private readonly PanenPenjualan panenRepo = new PanenPenjualan();
        private bool isMemuatPeriode = false;

        public FormPanen()
        {
            InitializeComponent();
            AturGridPanen();
            this.Load += FormPanen_Load;
            cbPeriode.SelectedIndexChanged += cbPeriode_SelectedIndexChanged;
        }

        private void FormPanen_Load(object sender, EventArgs e)
        {
            MuatDropdownPeriode();
            MuatDataPanen();
        }

        private void AturGridPanen()
        {
            dgvTotalPanen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTotalPanen.RowHeadersVisible = false;
            dgvTotalPanen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTotalPanen.MultiSelect = false;
            dgvTotalPanen.ReadOnly = true;
            dgvTotalPanen.AllowUserToAddRows = false;
        }

        private void MuatDropdownPeriode()
        {
            isMemuatPeriode = true;

            var items = new List<PeriodeItem>
            {
                new PeriodeItem { IdPeriode = 0, LabelPeriode = "Semua Periode" }
            };

            List<PeriodeItem> daftarPeriode = panenRepo.GetDaftarPeriode() ?? new List<PeriodeItem>();
            foreach (var p in daftarPeriode)
            {
                if (p == null || p.IdPeriode <= 0)
                    continue;

                items.Add(new PeriodeItem
                {
                    IdPeriode = p.IdPeriode,
                    LabelPeriode = p.LabelPeriode
                });
            }

            cbPeriode.DataSource = null;
            cbPeriode.DisplayMember = "LabelPeriode";
            cbPeriode.ValueMember = "IdPeriode";
            cbPeriode.DataSource = items;
            cbPeriode.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPeriode.SelectedIndex = 0;

            isMemuatPeriode = false;
        }

        private void cbPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isMemuatPeriode)
                return;

            MuatDataPanen();
        }

        private void MuatDataPanen()
        {
            int idPeriode = 0;

            if (cbPeriode.SelectedValue is int valInt)
            {
                idPeriode = valInt;
            }
            else if (cbPeriode.SelectedValue != null &&
                     int.TryParse(cbPeriode.SelectedValue.ToString(), out int parsedId))
            {
                idPeriode = parsedId;
            }

            List<PanenRowView> dataPanen = idPeriode > 0
                ? (panenRepo.GetPanenByPeriode(idPeriode) ?? new List<PanenRowView>())
                : (panenRepo.GetAllPanen() ?? new List<PanenRowView>());

            dgvTotalPanen.DataSource = null;
            dgvTotalPanen.DataSource = dataPanen;

            string[] kolomId = { "IdPanen", "IdPeriode", "IdPenanaman", "IdLahan" };
            foreach (string namaKolom in kolomId)
            {
                if (dgvTotalPanen.Columns.Contains(namaKolom))
                    dgvTotalPanen.Columns[namaKolom].Visible = false;
            }

            if (dgvTotalPanen.Columns.Contains("LahanKomoditas"))
                dgvTotalPanen.Columns["LahanKomoditas"].HeaderText = "Lahan & Komoditas";

            if (dgvTotalPanen.Columns.Contains("TanggalPanen"))
                dgvTotalPanen.Columns["TanggalPanen"].HeaderText = "Tanggal Panen";

            if (dgvTotalPanen.Columns.Contains("Jumlah"))
                dgvTotalPanen.Columns["Jumlah"].HeaderText = "Jumlah (kg)";

            dgvTotalPanen.ClearSelection();
        }

        private void sideBar1_Load(object sender, EventArgs e) { }
        private void dgvTotalPanen_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}