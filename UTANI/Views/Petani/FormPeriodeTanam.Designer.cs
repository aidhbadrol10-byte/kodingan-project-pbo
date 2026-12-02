namespace UTANI.Views.Petani
{
    partial class FormPeriodeTanam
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPeriodeTanam));
            this.sideBar1 = new UTANI.Views.SideBar();
            this.cbPeriode = new System.Windows.Forms.ComboBox();
            this.tbNama = new System.Windows.Forms.TextBox();
            this.tbBM = new System.Windows.Forms.TextBox();
            this.tbTM = new System.Windows.Forms.TextBox();
            this.tbBS = new System.Windows.Forms.TextBox();
            this.tbTS = new System.Windows.Forms.TextBox();
            this.tbKomoditas = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btBiaya = new System.Windows.Forms.Button();
            this.btHapus = new System.Windows.Forms.Button();
            this.btUbah = new System.Windows.Forms.Button();
            this.dgvPeriode = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriode)).BeginInit();
            this.SuspendLayout();
            // 
            // sideBar1
            // 
            this.sideBar1.BackColor = System.Drawing.Color.Transparent;
            this.sideBar1.Location = new System.Drawing.Point(0, 283);
            this.sideBar1.Name = "sideBar1";
            this.sideBar1.Size = new System.Drawing.Size(457, 756);
            this.sideBar1.TabIndex = 0;
            this.sideBar1.Load += new System.EventHandler(this.sideBar1_Load);
            // 
            // cbPeriode
            // 
            this.cbPeriode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.cbPeriode.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPeriode.FormattingEnabled = true;
            this.cbPeriode.Location = new System.Drawing.Point(519, 193);
            this.cbPeriode.Name = "cbPeriode";
            this.cbPeriode.Size = new System.Drawing.Size(592, 41);
            this.cbPeriode.TabIndex = 1;
            this.cbPeriode.SelectedIndexChanged += new System.EventHandler(this.cbPeriode_SelectedIndexChanged);
            // 
            // tbNama
            // 
            this.tbNama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbNama.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbNama.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNama.Location = new System.Drawing.Point(561, 549);
            this.tbNama.Name = "tbNama";
            this.tbNama.Size = new System.Drawing.Size(479, 33);
            this.tbNama.TabIndex = 3;
            this.tbNama.TextChanged += new System.EventHandler(this.tbNama_TextChanged);
            // 
            // tbBM
            // 
            this.tbBM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbBM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbBM.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbBM.Location = new System.Drawing.Point(561, 668);
            this.tbBM.Name = "tbBM";
            this.tbBM.Size = new System.Drawing.Size(203, 33);
            this.tbBM.TabIndex = 8;
            this.tbBM.TextChanged += new System.EventHandler(this.tbBM_TextChanged);
            // 
            // tbTM
            // 
            this.tbTM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbTM.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTM.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTM.Location = new System.Drawing.Point(561, 776);
            this.tbTM.Name = "tbTM";
            this.tbTM.Size = new System.Drawing.Size(203, 33);
            this.tbTM.TabIndex = 9;
            this.tbTM.TextChanged += new System.EventHandler(this.tbTM_TextChanged);
            // 
            // tbBS
            // 
            this.tbBS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbBS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbBS.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbBS.Location = new System.Drawing.Point(851, 668);
            this.tbBS.Name = "tbBS";
            this.tbBS.Size = new System.Drawing.Size(189, 33);
            this.tbBS.TabIndex = 11;
            this.tbBS.TextChanged += new System.EventHandler(this.tbBS_TextChanged);
            // 
            // tbTS
            // 
            this.tbTS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbTS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTS.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTS.Location = new System.Drawing.Point(851, 787);
            this.tbTS.Name = "tbTS";
            this.tbTS.Size = new System.Drawing.Size(203, 33);
            this.tbTS.TabIndex = 12;
            this.tbTS.TextChanged += new System.EventHandler(this.tbTS_TextChanged);
            // 
            // tbKomoditas
            // 
            this.tbKomoditas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.tbKomoditas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbKomoditas.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbKomoditas.Location = new System.Drawing.Point(851, 904);
            this.tbKomoditas.Name = "tbKomoditas";
            this.tbKomoditas.Size = new System.Drawing.Size(203, 33);
            this.tbKomoditas.TabIndex = 13;
            this.tbKomoditas.TextChanged += new System.EventHandler(this.tbKomoditas_TextChanged);
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.comboBox1.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(561, 899);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(203, 41);
            this.comboBox1.TabIndex = 14;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // btBiaya
            // 
            this.btBiaya.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(81)))));
            this.btBiaya.FlatAppearance.BorderSize = 0;
            this.btBiaya.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btBiaya.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btBiaya.ForeColor = System.Drawing.Color.White;
            this.btBiaya.Location = new System.Drawing.Point(903, 966);
            this.btBiaya.Name = "btBiaya";
            this.btBiaya.Size = new System.Drawing.Size(158, 48);
            this.btBiaya.TabIndex = 15;
            this.btBiaya.Text = "Simpan";
            this.btBiaya.UseVisualStyleBackColor = false;
            this.btBiaya.Click += new System.EventHandler(this.btBiaya_Click);
            // 
            // btHapus
            // 
            this.btHapus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(34)))), ((int)(((byte)(31)))));
            this.btHapus.FlatAppearance.BorderSize = 0;
            this.btHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btHapus.Font = new System.Drawing.Font("Tahoma", 22F, System.Drawing.FontStyle.Bold);
            this.btHapus.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btHapus.Location = new System.Drawing.Point(1661, 959);
            this.btHapus.Name = "btHapus";
            this.btHapus.Size = new System.Drawing.Size(120, 53);
            this.btHapus.TabIndex = 16;
            this.btHapus.Text = "Hapus";
            this.btHapus.UseVisualStyleBackColor = false;
            this.btHapus.Click += new System.EventHandler(this.btHapus_Click);
            // 
            // btUbah
            // 
            this.btUbah.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.btUbah.FlatAppearance.BorderSize = 0;
            this.btUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btUbah.Font = new System.Drawing.Font("Tahoma", 22F, System.Drawing.FontStyle.Bold);
            this.btUbah.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btUbah.Location = new System.Drawing.Point(1223, 962);
            this.btUbah.Name = "btUbah";
            this.btUbah.Size = new System.Drawing.Size(144, 53);
            this.btUbah.TabIndex = 17;
            this.btUbah.Text = "Ubah";
            this.btUbah.UseVisualStyleBackColor = false;
            this.btUbah.Click += new System.EventHandler(this.btUbah_Click);
            // 
            // dgvPeriode
            // 
            this.dgvPeriode.AllowUserToOrderColumns = true;
            this.dgvPeriode.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvPeriode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPeriode.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPeriode.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPeriode.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPeriode.Location = new System.Drawing.Point(1183, 264);
            this.dgvPeriode.Name = "dgvPeriode";
            this.dgvPeriode.Size = new System.Drawing.Size(652, 437);
            this.dgvPeriode.TabIndex = 18;
            this.dgvPeriode.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPeriode_CellContentClick);
            // 
            // FormPeriodeTanam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.dgvPeriode);
            this.Controls.Add(this.btUbah);
            this.Controls.Add(this.btHapus);
            this.Controls.Add(this.btBiaya);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.tbKomoditas);
            this.Controls.Add(this.tbTS);
            this.Controls.Add(this.tbBS);
            this.Controls.Add(this.tbTM);
            this.Controls.Add(this.tbBM);
            this.Controls.Add(this.tbNama);
            this.Controls.Add(this.cbPeriode);
            this.Controls.Add(this.sideBar1);
            this.Name = "FormPeriodeTanam";
            this.Text = "FormPeriodeTanam";
            this.Load += new System.EventHandler(this.FormPeriodeTanam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SideBar sideBar1;
        private System.Windows.Forms.ComboBox cbPeriode;
        private System.Windows.Forms.TextBox tbNama;
        private System.Windows.Forms.TextBox tbBM;
        private System.Windows.Forms.TextBox tbTM;
        private System.Windows.Forms.TextBox tbBS;
        private System.Windows.Forms.TextBox tbTS;
        private System.Windows.Forms.TextBox tbKomoditas;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btBiaya;
        private System.Windows.Forms.Button btHapus;
        private System.Windows.Forms.Button btUbah;
        private System.Windows.Forms.DataGridView dgvPeriode;
    }
}