namespace UTANI.Views.Petani
{
    partial class FormPenjualan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPenjualan));
            this.sideBar1 = new UTANI.Views.SideBar();
            this.comboBoxPeriode = new System.Windows.Forms.ComboBox();
            this.dgvBelumTerjual = new System.Windows.Forms.DataGridView();
            this.dgvterjual = new System.Windows.Forms.DataGridView();
            this.dgvPendapatanPenjualan = new System.Windows.Forms.DataGridView();
            this.tbLahan = new System.Windows.Forms.TextBox();
            this.tbTanggalPenjualan = new System.Windows.Forms.TextBox();
            this.tbJumlah = new System.Windows.Forms.TextBox();
            this.tbHargaperkg = new System.Windows.Forms.TextBox();
            this.btTambahPenjualan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBelumTerjual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvterjual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendapatanPenjualan)).BeginInit();
            this.SuspendLayout();
            // 
            // sideBar1
            // 
            this.sideBar1.BackColor = System.Drawing.Color.Transparent;
            this.sideBar1.Location = new System.Drawing.Point(0, 286);
            this.sideBar1.Name = "sideBar1";
            this.sideBar1.Size = new System.Drawing.Size(457, 756);
            this.sideBar1.TabIndex = 0;
            // 
            // comboBoxPeriode
            // 
            this.comboBoxPeriode.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxPeriode.FormattingEnabled = true;
            this.comboBoxPeriode.Location = new System.Drawing.Point(1417, 123);
            this.comboBoxPeriode.Name = "comboBoxPeriode";
            this.comboBoxPeriode.Size = new System.Drawing.Size(408, 41);
            this.comboBoxPeriode.TabIndex = 2;
            this.comboBoxPeriode.SelectedIndexChanged += new System.EventHandler(this.comboBoxPeriode_SelectedIndexChanged);
            // 
            // dgvBelumTerjual
            // 
            this.dgvBelumTerjual.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvBelumTerjual.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBelumTerjual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBelumTerjual.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvBelumTerjual.Location = new System.Drawing.Point(513, 182);
            this.dgvBelumTerjual.Name = "dgvBelumTerjual";
            this.dgvBelumTerjual.Size = new System.Drawing.Size(672, 194);
            this.dgvBelumTerjual.TabIndex = 3;
            this.dgvBelumTerjual.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBelumTerjual_CellContentClick);
            // 
            // dgvterjual
            // 
            this.dgvterjual.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvterjual.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvterjual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvterjual.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvterjual.Location = new System.Drawing.Point(513, 487);
            this.dgvterjual.Name = "dgvterjual";
            this.dgvterjual.Size = new System.Drawing.Size(672, 194);
            this.dgvterjual.TabIndex = 4;
            this.dgvterjual.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvterjual_CellContentClick);
            // 
            // dgvPendapatanPenjualan
            // 
            this.dgvPendapatanPenjualan.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvPendapatanPenjualan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPendapatanPenjualan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendapatanPenjualan.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvPendapatanPenjualan.Location = new System.Drawing.Point(513, 783);
            this.dgvPendapatanPenjualan.Name = "dgvPendapatanPenjualan";
            this.dgvPendapatanPenjualan.Size = new System.Drawing.Size(672, 194);
            this.dgvPendapatanPenjualan.TabIndex = 5;
            this.dgvPendapatanPenjualan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPendapatanPenjualan_CellContentClick);
            // 
            // tbLahan
            // 
            this.tbLahan.BackColor = System.Drawing.Color.Gainsboro;
            this.tbLahan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbLahan.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLahan.Location = new System.Drawing.Point(1281, 452);
            this.tbLahan.Name = "tbLahan";
            this.tbLahan.Size = new System.Drawing.Size(241, 33);
            this.tbLahan.TabIndex = 10;
            this.tbLahan.TextChanged += new System.EventHandler(this.tbLahan_TextChanged);
            // 
            // tbTanggalPenjualan
            // 
            this.tbTanggalPenjualan.BackColor = System.Drawing.Color.Gainsboro;
            this.tbTanggalPenjualan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTanggalPenjualan.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTanggalPenjualan.Location = new System.Drawing.Point(1600, 452);
            this.tbTanggalPenjualan.Name = "tbTanggalPenjualan";
            this.tbTanggalPenjualan.Size = new System.Drawing.Size(245, 33);
            this.tbTanggalPenjualan.TabIndex = 11;
            this.tbTanggalPenjualan.TextChanged += new System.EventHandler(this.tbTanggalPenjualan_TextChanged);
            // 
            // tbJumlah
            // 
            this.tbJumlah.BackColor = System.Drawing.Color.Gainsboro;
            this.tbJumlah.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbJumlah.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbJumlah.Location = new System.Drawing.Point(1281, 586);
            this.tbJumlah.Name = "tbJumlah";
            this.tbJumlah.Size = new System.Drawing.Size(245, 33);
            this.tbJumlah.TabIndex = 12;
            this.tbJumlah.TextChanged += new System.EventHandler(this.tbJumlah_TextChanged);
            // 
            // tbHargaperkg
            // 
            this.tbHargaperkg.BackColor = System.Drawing.Color.Gainsboro;
            this.tbHargaperkg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbHargaperkg.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbHargaperkg.Location = new System.Drawing.Point(1600, 586);
            this.tbHargaperkg.Name = "tbHargaperkg";
            this.tbHargaperkg.Size = new System.Drawing.Size(245, 33);
            this.tbHargaperkg.TabIndex = 13;
            this.tbHargaperkg.TextChanged += new System.EventHandler(this.tbHargaperkg_TextChanged);
            // 
            // btTambahPenjualan
            // 
            this.btTambahPenjualan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(81)))));
            this.btTambahPenjualan.FlatAppearance.BorderSize = 0;
            this.btTambahPenjualan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btTambahPenjualan.Font = new System.Drawing.Font("Tahoma", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTambahPenjualan.ForeColor = System.Drawing.Color.White;
            this.btTambahPenjualan.Location = new System.Drawing.Point(1406, 705);
            this.btTambahPenjualan.Name = "btTambahPenjualan";
            this.btTambahPenjualan.Size = new System.Drawing.Size(314, 48);
            this.btTambahPenjualan.TabIndex = 14;
            this.btTambahPenjualan.Text = "Tambah Penjualan\r\n";
            this.btTambahPenjualan.UseVisualStyleBackColor = false;
            this.btTambahPenjualan.Click += new System.EventHandler(this.btTambahPenjualan_Click);
            // 
            // FormPenjualan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.btTambahPenjualan);
            this.Controls.Add(this.tbHargaperkg);
            this.Controls.Add(this.tbJumlah);
            this.Controls.Add(this.tbTanggalPenjualan);
            this.Controls.Add(this.tbLahan);
            this.Controls.Add(this.dgvPendapatanPenjualan);
            this.Controls.Add(this.dgvterjual);
            this.Controls.Add(this.dgvBelumTerjual);
            this.Controls.Add(this.comboBoxPeriode);
            this.Controls.Add(this.sideBar1);
            this.Name = "FormPenjualan";
            this.Text = "FormPenjualan";
            this.Load += new System.EventHandler(this.FormPenjualan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBelumTerjual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvterjual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendapatanPenjualan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SideBar sideBar1;
        private System.Windows.Forms.ComboBox comboBoxPeriode;
        private System.Windows.Forms.DataGridView dgvBelumTerjual;
        private System.Windows.Forms.DataGridView dgvterjual;
        private System.Windows.Forms.DataGridView dgvPendapatanPenjualan;
        private System.Windows.Forms.TextBox tbLahan;
        private System.Windows.Forms.TextBox tbTanggalPenjualan;
        private System.Windows.Forms.TextBox tbJumlah;
        private System.Windows.Forms.TextBox tbHargaperkg;
        private System.Windows.Forms.Button btTambahPenjualan;
    }
}