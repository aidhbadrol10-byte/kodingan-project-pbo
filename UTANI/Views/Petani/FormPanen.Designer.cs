namespace UTANI.Views.Petani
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
            // cbPeriode
            // 
            this.cbPeriode.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPeriode.FormattingEnabled = true;
            this.cbPeriode.Location = new System.Drawing.Point(1394, 118);
            this.cbPeriode.Name = "cbPeriode";
            this.cbPeriode.Size = new System.Drawing.Size(384, 41);
            this.cbPeriode.TabIndex = 1;
            this.cbPeriode.SelectedIndexChanged += new System.EventHandler(this.cbPeriode_SelectedIndexChanged);
            // 
            // dgvTotalPanen
            // 
            this.dgvTotalPanen.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvTotalPanen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTotalPanen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTotalPanen.Location = new System.Drawing.Point(600, 387);
            this.dgvTotalPanen.Name = "dgvTotalPanen";
            this.dgvTotalPanen.Size = new System.Drawing.Size(1191, 551);
            this.dgvTotalPanen.TabIndex = 2;
            this.dgvTotalPanen.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTotalPanen_CellContentClick);
            // 
            // FormPanen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.dgvTotalPanen);
            this.Controls.Add(this.cbPeriode);
            this.Controls.Add(this.sideBar1);
            this.Name = "FormPanen";
            this.Text = "FormPanen";
            this.Load += new System.EventHandler(this.FormPanen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalPanen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private SideBar sideBar1;
        private System.Windows.Forms.ComboBox cbPeriode;
        private System.Windows.Forms.DataGridView dgvTotalPanen;
    }
}