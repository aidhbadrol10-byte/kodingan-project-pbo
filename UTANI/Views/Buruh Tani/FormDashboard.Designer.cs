namespace UTANI.Views.Buruh_Tani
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
            this.dgvRingkasanPerLahan = new System.Windows.Forms.DataGridView();
            this.comboBoxPeriode = new System.Windows.Forms.ComboBox();
            this.labelLahanDitanam = new System.Windows.Forms.Label();
            this.labelTotalPanen = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRingkasanPerLahan)).BeginInit();
            this.SuspendLayout();
            // 
            // sideBar1
            // 
            this.sideBar1.BackColor = System.Drawing.Color.Transparent;
            this.sideBar1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.sideBar1.Location = new System.Drawing.Point(0, 284);
            this.sideBar1.Name = "sideBar1";
            this.sideBar1.Size = new System.Drawing.Size(457, 756);
            this.sideBar1.TabIndex = 0;
            this.sideBar1.Load += new System.EventHandler(this.sideBar1_Load);
            // 
            // dgvRingkasanPerLahan
            // 
            this.dgvRingkasanPerLahan.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvRingkasanPerLahan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRingkasanPerLahan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRingkasanPerLahan.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvRingkasanPerLahan.Location = new System.Drawing.Point(570, 636);
            this.dgvRingkasanPerLahan.Name = "dgvRingkasanPerLahan";
            this.dgvRingkasanPerLahan.Size = new System.Drawing.Size(1234, 359);
            this.dgvRingkasanPerLahan.TabIndex = 6;
            this.dgvRingkasanPerLahan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRingkasanPerLahan_CellContentClick);
            // 
            // comboBoxPeriode
            // 
            this.comboBoxPeriode.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxPeriode.FormattingEnabled = true;
            this.comboBoxPeriode.Location = new System.Drawing.Point(1417, 122);
            this.comboBoxPeriode.Name = "comboBoxPeriode";
            this.comboBoxPeriode.Size = new System.Drawing.Size(408, 41);
            this.comboBoxPeriode.TabIndex = 7;
            this.comboBoxPeriode.SelectedIndexChanged += new System.EventHandler(this.comboBoxPeriode_SelectedIndexChanged);
            // 
            // labelLahanDitanam
            // 
            this.labelLahanDitanam.AutoSize = true;
            this.labelLahanDitanam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.labelLahanDitanam.Font = new System.Drawing.Font("Tahoma", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLahanDitanam.Location = new System.Drawing.Point(734, 374);
            this.labelLahanDitanam.Name = "labelLahanDitanam";
            this.labelLahanDitanam.Size = new System.Drawing.Size(0, 77);
            this.labelLahanDitanam.TabIndex = 8;
            this.labelLahanDitanam.Click += new System.EventHandler(this.labelLahanDitanam_Click);
            // 
            // labelTotalPanen
            // 
            this.labelTotalPanen.AutoSize = true;
            this.labelTotalPanen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.labelTotalPanen.Font = new System.Drawing.Font("Tahoma", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalPanen.Location = new System.Drawing.Point(1404, 363);
            this.labelTotalPanen.Name = "labelTotalPanen";
            this.labelTotalPanen.Size = new System.Drawing.Size(0, 77);
            this.labelTotalPanen.TabIndex = 9;
            this.labelTotalPanen.Click += new System.EventHandler(this.labelTotalPanen_Click);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.labelTotalPanen);
            this.Controls.Add(this.labelLahanDitanam);
            this.Controls.Add(this.comboBoxPeriode);
            this.Controls.Add(this.dgvRingkasanPerLahan);
            this.Controls.Add(this.sideBar1);
            this.Name = "FormDashboard";
            this.Text = "FormDashboard";
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRingkasanPerLahan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SideBar sideBar1;
        private System.Windows.Forms.DataGridView dgvRingkasanPerLahan;
        private System.Windows.Forms.ComboBox comboBoxPeriode;
        private System.Windows.Forms.Label labelLahanDitanam;
        private System.Windows.Forms.Label labelTotalPanen;
    }
}