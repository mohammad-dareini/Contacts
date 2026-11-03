namespace Contacts
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.gbx1 = new System.Windows.Forms.GroupBox();
            this.gbx2 = new System.Windows.Forms.GroupBox();
            this.dgv1 = new System.Windows.Forms.DataGridView();
            this.My_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Family = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tb1 = new System.Windows.Forms.ToolStripButton();
            this.bt2 = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.gbx2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tb1,
            this.bt2});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(705, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // gbx1
            // 
            this.gbx1.Location = new System.Drawing.Point(0, 31);
            this.gbx1.Name = "gbx1";
            this.gbx1.Size = new System.Drawing.Size(705, 86);
            this.gbx1.TabIndex = 1;
            this.gbx1.TabStop = false;
            this.gbx1.Text = "جستجو";
            // 
            // gbx2
            // 
            this.gbx2.Controls.Add(this.dgv1);
            this.gbx2.Location = new System.Drawing.Point(0, 123);
            this.gbx2.Name = "gbx2";
            this.gbx2.Size = new System.Drawing.Size(702, 358);
            this.gbx2.TabIndex = 2;
            this.gbx2.TabStop = false;
            this.gbx2.Text = "مخاطبین";
            // 
            // dgv1
            // 
            this.dgv1.AllowUserToAddRows = false;
            this.dgv1.AllowUserToDeleteRows = false;
            this.dgv1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.My_Name,
            this.Family,
            this.Phone,
            this.Email});
            this.dgv1.Location = new System.Drawing.Point(3, 22);
            this.dgv1.Name = "dgv1";
            this.dgv1.ReadOnly = true;
            this.dgv1.Size = new System.Drawing.Size(702, 330);
            this.dgv1.TabIndex = 0;
            // 
            // My_Name
            // 
            this.My_Name.DataPropertyName = "Name";
            this.My_Name.HeaderText = "نام";
            this.My_Name.Name = "My_Name";
            this.My_Name.ReadOnly = true;
            // 
            // Family
            // 
            this.Family.DataPropertyName = "Family";
            this.Family.HeaderText = "نام خانوادگی";
            this.Family.Name = "Family";
            this.Family.ReadOnly = true;
            // 
            // Phone
            // 
            this.Phone.DataPropertyName = "Phone";
            this.Phone.HeaderText = "شماره تماس";
            this.Phone.Name = "Phone";
            this.Phone.ReadOnly = true;
            // 
            // Email
            // 
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "ایمیل";
            this.Email.Name = "Email";
            this.Email.ReadOnly = true;
            // 
            // tb1
            // 
            this.tb1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tb1.Image = ((System.Drawing.Image)(resources.GetObject("tb1.Image")));
            this.tb1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tb1.Name = "tb1";
            this.tb1.Size = new System.Drawing.Size(106, 22);
            this.tb1.Text = "افزودن شخص جدید";
            // 
            // bt2
            // 
            this.bt2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bt2.Image = ((System.Drawing.Image)(resources.GetObject("bt2.Image")));
            this.bt2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bt2.Name = "bt2";
            this.bt2.Size = new System.Drawing.Size(50, 22);
            this.bt2.Text = "Refresh";
            this.bt2.Click += new System.EventHandler(this.bt2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 497);
            this.Controls.Add(this.gbx2);
            this.Controls.Add(this.gbx1);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("Corbel", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "دفترچه تلفن";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.gbx2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.GroupBox gbx1;
        private System.Windows.Forms.GroupBox gbx2;
        private System.Windows.Forms.DataGridView dgv1;
        private System.Windows.Forms.DataGridViewTextBoxColumn My_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Family;
        private System.Windows.Forms.DataGridViewTextBoxColumn Phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.ToolStripButton tb1;
        private System.Windows.Forms.ToolStripButton bt2;
    }
}

