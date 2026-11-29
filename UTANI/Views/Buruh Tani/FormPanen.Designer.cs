namespace UTANI.Views.Buruh_Tani
{
    partial class FormPanen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPanen));
            this.sideBar1 = new UTANI.Views.SideBar();
            this.btUbah = new System.Windows.Forms.Button();
            this.btHapus = new System.Windows.Forms.Button();
            this.btTambahPanen = new System.Windows.Forms.Button();
            this.tbJumlah = new System.Windows.Forms.TextBox();
            this.tbTanggalPanen = new System.Windows.Forms.TextBox();
            this.cbLahan = new System.Windows.Forms.ComboBox();
            this.cbPeriode = new System.Windows.Forms.ComboBox();
            this.dgvTotalPanen = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalPanen)).BeginInit();
            this.SuspendLayout();
            // 
            // sideBar1
            // 
            this.sideBar1.BackColor = System.Drawing.Color.Transparent;
            this.sideBar1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.sideBar1.Location = new System.Drawing.Point(0, 295);
            this.sideBar1.Name = "sideBar1";
            this.sideBar1.Size = new System.Drawing.Size(457, 756);
            this.sideBar1.TabIndex = 0;
            this.sideBar1.Load += new System.EventHandler(this.sideBar1_Load);
            // 
            // btUbah
            // 
            this.btUbah.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.btUbah.FlatAppearance.BorderSize = 0;
            this.btUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btUbah.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold);
            this.btUbah.ForeColor = System.Drawing.Color.White;
            this.btUbah.Location = new System.Drawing.Point(564, 944);
            this.btUbah.Name = "btUbah";
            this.btUbah.Size = new System.Drawing.Size(151, 59);
            this.btUbah.TabIndex = 1;
            this.btUbah.Text = "Ubah";
            this.btUbah.UseVisualStyleBackColor = false;
            this.btUbah.Click += new System.EventHandler(this.btUbah_Click);
            // 
            // btHapus
            // 
            this.btHapus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(34)))), ((int)(((byte)(31)))));
            this.btHapus.FlatAppearance.BorderSize = 0;
            this.btHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btHapus.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold);
            this.btHapus.ForeColor = System.Drawing.Color.White;
            this.btHapus.Location = new System.Drawing.Point(994, 944);
            this.btHapus.Name = "btHapus";
            this.btHapus.Size = new System.Drawing.Size(146, 59);
            this.btHapus.TabIndex = 2;
            this.btHapus.Text = "Hapus";
            this.btHapus.UseVisualStyleBackColor = false;
            this.btHapus.Click += new System.EventHandler(this.btHapus_Click);
            // 
            // btTambahPanen
            // 
            this.btTambahPanen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(81)))));
            this.btTambahPanen.FlatAppearance.BorderSize = 0;
            this.btTambahPanen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btTambahPanen.Font = new System.Drawing.Font("Tahoma", 24.15F, System.Drawing.FontStyle.Bold);
            this.btTambahPanen.ForeColor = System.Drawing.Color.White;
            this.btTambahPanen.Location = new System.Drawing.Point(1397, 686);
            this.btTambahPanen.Name = "btTambahPanen";
            this.btTambahPanen.Size = new System.Drawing.Size(275, 66);
            this.btTambahPanen.TabIndex = 3;
            this.btTambahPanen.Text = "Tambah Panen";
            this.btTambahPanen.UseVisualStyleBackColor = false;
            this.btTambahPanen.Click += new System.EventHandler(this.btTambahPanen_Click);
            // 
            // tbJumlah
            // 
            this.tbJumlah.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbJumlah.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbJumlah.Font = new System.Drawing.Font("Tahoma", 23.25F);
            this.tbJumlah.Location = new System.Drawing.Point(1254, 600);
            this.tbJumlah.Name = "tbJumlah";
            this.tbJumlah.Size = new System.Drawing.Size(545, 38);
            this.tbJumlah.TabIndex = 4;
            this.tbJumlah.TextChanged += new System.EventHandler(this.tbJumlah_TextChanged);
            // 
            // tbTanggalPanen
            // 
            this.tbTanggalPanen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbTanggalPanen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTanggalPanen.Font = new System.Drawing.Font("Tahoma", 23.75F);
            this.tbTanggalPanen.Location = new System.Drawing.Point(1564, 466);
            this.tbTanggalPanen.Name = "tbTanggalPanen";
            this.tbTanggalPanen.Size = new System.Drawing.Size(235, 39);
            this.tbTanggalPanen.TabIndex = 5;
            this.tbTanggalPanen.TextChanged += new System.EventHandler(this.tbTanggalPanen_TextChanged);
            // 
            // cbLahan
            // 
            this.cbLahan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.cbLahan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbLahan.Font = new System.Drawing.Font("Tahoma", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLahan.FormattingEnabled = true;
            this.cbLahan.Location = new System.Drawing.Point(1251, 465);
            this.cbLahan.Name = "cbLahan";
            this.cbLahan.Size = new System.Drawing.Size(234, 43);
            this.cbLahan.TabIndex = 6;
            this.cbLahan.SelectedIndexChanged += new System.EventHandler(this.cbLahan_SelectedIndexChanged);
            // 
            // cbPeriode
            // 
            this.cbPeriode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.cbPeriode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPeriode.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPeriode.FormattingEnabled = true;
            this.cbPeriode.Location = new System.Drawing.Point(1399, 122);
            this.cbPeriode.Name = "cbPeriode";
            this.cbPeriode.Size = new System.Drawing.Size(392, 50);
            this.cbPeriode.TabIndex = 7;
            this.cbPeriode.SelectedIndexChanged += new System.EventHandler(this.cbPeriode_SelectedIndexChanged);
            // 
            // dgvTotalPanen
            // 
            this.dgvTotalPanen.AllowUserToOrderColumns = true;
            this.dgvTotalPanen.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvTotalPanen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTotalPanen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTotalPanen.Location = new System.Drawing.Point(584, 397);
            this.dgvTotalPanen.Name = "dgvTotalPanen";
            this.dgvTotalPanen.Size = new System.Drawing.Size(543, 379);
            this.dgvTotalPanen.TabIndex = 8;
            this.dgvTotalPanen.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTotalPanen_CellContentClick);
            // 
            // FormPanen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.dgvTotalPanen);
            this.Controls.Add(this.cbPeriode);
            this.Controls.Add(this.cbLahan);
            this.Controls.Add(this.tbTanggalPanen);
            this.Controls.Add(this.tbJumlah);
            this.Controls.Add(this.btTambahPanen);
            this.Controls.Add(this.btHapus);
            this.Controls.Add(this.btUbah);
            this.Controls.Add(this.sideBar1);
            this.Name = "FormPanen";
            this.Text = "FormPanen";
            this.Load += new System.EventHandler(this.FormPanen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalPanen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SideBar sideBar1;
        private System.Windows.Forms.Button btUbah;
        private System.Windows.Forms.Button btHapus;
        private System.Windows.Forms.Button btTambahPanen;
        private System.Windows.Forms.TextBox tbJumlah;
        private System.Windows.Forms.TextBox tbTanggalPanen;
        private System.Windows.Forms.ComboBox cbLahan;
        private System.Windows.Forms.ComboBox cbPeriode;
        private System.Windows.Forms.DataGridView dgvTotalPanen;
    }
}