using System.Windows.Forms;
using UTANI.Views;

namespace UTANI.Views.Petani
{
    partial class FormDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDashboard));
            this.sideBar1 = new UTANI.Views.SideBar();
            this.comboBoxPeriode = new System.Windows.Forms.ComboBox();
            this.dgvRingkasanLahan = new System.Windows.Forms.DataGridView();
            this.labelLahanDitanam = new System.Windows.Forms.Label();
            this.labelTotalPanen = new System.Windows.Forms.Label();
            this.labelLaba = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRingkasanLahan)).BeginInit();
            this.SuspendLayout();
            // 
            // sideBar1
            // 
            this.sideBar1.BackColor = System.Drawing.Color.Transparent;
            this.sideBar1.Location = new System.Drawing.Point(2, 287);
            this.sideBar1.Name = "sideBar1";
            this.sideBar1.Size = new System.Drawing.Size(457, 756);
            this.sideBar1.TabIndex = 0;
            // 
            // comboBoxPeriode
            // 
            this.comboBoxPeriode.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxPeriode.FormattingEnabled = true;
            this.comboBoxPeriode.Location = new System.Drawing.Point(1417, 117);
            this.comboBoxPeriode.Name = "comboBoxPeriode";
            this.comboBoxPeriode.Size = new System.Drawing.Size(401, 41);
            this.comboBoxPeriode.TabIndex = 1;
            this.comboBoxPeriode.SelectedIndexChanged += new System.EventHandler(this.comboBoxPeriode_SelectedIndexChanged);
            // 
            // dgvRingkasanLahan
            // 
            this.dgvRingkasanLahan.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvRingkasanLahan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRingkasanLahan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRingkasanLahan.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvRingkasanLahan.Location = new System.Drawing.Point(572, 633);
            this.dgvRingkasanLahan.Name = "dgvRingkasanLahan";
            this.dgvRingkasanLahan.Size = new System.Drawing.Size(1236, 364);
            this.dgvRingkasanLahan.TabIndex = 5;
            this.dgvRingkasanLahan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRingkasanLahan_CellContentClick);
            // 
            // labelLahanDitanam
            // 
            this.labelLahanDitanam.AutoSize = true;
            this.labelLahanDitanam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.labelLahanDitanam.Font = new System.Drawing.Font("Tahoma", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLahanDitanam.Location = new System.Drawing.Point(612, 373);
            this.labelLahanDitanam.Name = "labelLahanDitanam";
            this.labelLahanDitanam.Size = new System.Drawing.Size(0, 77);
            this.labelLahanDitanam.TabIndex = 6;
            this.labelLahanDitanam.Click += new System.EventHandler(this.labelLahanDitanam_Click);
            // 
            // labelTotalPanen
            // 
            this.labelTotalPanen.AutoSize = true;
            this.labelTotalPanen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.labelTotalPanen.Font = new System.Drawing.Font("Tahoma", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalPanen.Location = new System.Drawing.Point(1089, 373);
            this.labelTotalPanen.Name = "labelTotalPanen";
            this.labelTotalPanen.Size = new System.Drawing.Size(0, 77);
            this.labelTotalPanen.TabIndex = 7;
            this.labelTotalPanen.Click += new System.EventHandler(this.labelTotalPanen_Click);
            // 
            // labelLaba
            // 
            this.labelLaba.AutoSize = true;
            this.labelLaba.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.labelLaba.Font = new System.Drawing.Font("Tahoma", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLaba.Location = new System.Drawing.Point(1545, 373);
            this.labelLaba.Name = "labelLaba";
            this.labelLaba.Size = new System.Drawing.Size(0, 77);
            this.labelLaba.TabIndex = 8;
            this.labelLaba.Click += new System.EventHandler(this.labelLaba_Click);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.labelLaba);
            this.Controls.Add(this.labelTotalPanen);
            this.Controls.Add(this.labelLahanDitanam);
            this.Controls.Add(this.dgvRingkasanLahan);
            this.Controls.Add(this.comboBoxPeriode);
            this.Controls.Add(this.sideBar1);
            this.DoubleBuffered = true;
            this.Name = "FormDashboard";
            this.Text = "FormDashboard";
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRingkasanLahan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SideBar sideBar1;
        private ComboBox comboBoxPeriode;
        private DataGridView dgvRingkasanLahan;
        private Label labelLahanDitanam;
        private Label labelTotalPanen;
        private Label labelLaba;
    }
}