namespace UTANI.Views.Buruh_Tani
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPeriodeTanam));
            this.sideBar1 = new UTANI.Views.SideBar();
            this.dgvPeriodeTanam = new System.Windows.Forms.DataGridView();
            this.cbPeriode = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodeTanam)).BeginInit();
            this.SuspendLayout();
            // 
            // sideBar1
            // 
            this.sideBar1.BackColor = System.Drawing.Color.Transparent;
            this.sideBar1.Location = new System.Drawing.Point(1, 289);
            this.sideBar1.Name = "sideBar1";
            this.sideBar1.Size = new System.Drawing.Size(457, 756);
            this.sideBar1.TabIndex = 0;
            this.sideBar1.Load += new System.EventHandler(this.sideBar1_Load);
            // 
            // dgvPeriodeTanam
            // 
            this.dgvPeriodeTanam.AllowUserToOrderColumns = true;
            this.dgvPeriodeTanam.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.dgvPeriodeTanam.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPeriodeTanam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPeriodeTanam.Location = new System.Drawing.Point(572, 229);
            this.dgvPeriodeTanam.Name = "dgvPeriodeTanam";
            this.dgvPeriodeTanam.Size = new System.Drawing.Size(706, 511);
            this.dgvPeriodeTanam.TabIndex = 2;
            this.dgvPeriodeTanam.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPeriodeTanam_CellContentClick);
            // 
            // cbPeriode
            // 
            this.cbPeriode.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPeriode.FormattingEnabled = true;
            this.cbPeriode.Location = new System.Drawing.Point(1436, 123);
            this.cbPeriode.Name = "cbPeriode";
            this.cbPeriode.Size = new System.Drawing.Size(413, 41);
            this.cbPeriode.TabIndex = 3;
            this.cbPeriode.SelectedIndexChanged += new System.EventHandler(this.cbPeriode_SelectedIndexChanged);
            // 
            // FormPeriodeTanam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.cbPeriode);
            this.Controls.Add(this.dgvPeriodeTanam);
            this.Controls.Add(this.sideBar1);
            this.Name = "FormPeriodeTanam";
            this.Text = "FormPeriodeTanam";
            this.Load += new System.EventHandler(this.FormPeriodeTanam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodeTanam)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private SideBar sideBar1;
        private System.Windows.Forms.DataGridView dgvPeriodeTanam;
        private System.Windows.Forms.ComboBox cbPeriode;
    }
}