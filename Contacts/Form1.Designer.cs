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
            this.tb1 = new System.Windows.Forms.ToolStripButton();
            this.bt2 = new System.Windows.Forms.ToolStripButton();
            this.gbx1 = new System.Windows.Forms.GroupBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbx2 = new System.Windows.Forms.GroupBox();
            this.btnHazf = new System.Windows.Forms.Button();
            this.btnVirayesh = new System.Windows.Forms.Button();
            this.dgv1 = new System.Windows.Forms.DataGridView();
            this.My_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Family = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            this.gbx1.SuspendLayout();
            this.gbx2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tb1,
            this.bt2});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(706, 27);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tb1
            // 
            this.tb1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tb1.Image = ((System.Drawing.Image)(resources.GetObject("tb1.Image")));
            this.tb1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tb1.Name = "tb1";
            this.tb1.Size = new System.Drawing.Size(136, 24);
            this.tb1.Text = "افزودن شخص جدید";
            this.tb1.Click += new System.EventHandler(this.tb1_Click);
            // 
            // bt2
            // 
            this.bt2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.bt2.Image = ((System.Drawing.Image)(resources.GetObject("bt2.Image")));
            this.bt2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bt2.Name = "bt2";
            this.bt2.Size = new System.Drawing.Size(62, 24);
            this.bt2.Text = "Refresh";
            this.bt2.Click += new System.EventHandler(this.bt2_Click);
            // 
            // gbx1
            // 
            this.gbx1.Controls.Add(this.txtSearch);
            this.gbx1.Controls.Add(this.label1);
            this.gbx1.Location = new System.Drawing.Point(0, 30);
            this.gbx1.Name = "gbx1";
            this.gbx1.Size = new System.Drawing.Size(705, 82);
            this.gbx1.TabIndex = 1;
            this.gbx1.TabStop = false;
            this.gbx1.Text = "جستجو";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(330, 33);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(284, 29);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(620, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "جستجو:";
            // 
            // gbx2
            // 
            this.gbx2.Controls.Add(this.btnHazf);
            this.gbx2.Controls.Add(this.btnVirayesh);
            this.gbx2.Controls.Add(this.dgv1);
            this.gbx2.Location = new System.Drawing.Point(0, 118);
            this.gbx2.Name = "gbx2";
            this.gbx2.Size = new System.Drawing.Size(705, 355);
            this.gbx2.TabIndex = 2;
            this.gbx2.TabStop = false;
            this.gbx2.Text = "مخاطبین";
            // 
            // btnHazf
            // 
            this.btnHazf.Location = new System.Drawing.Point(252, 309);
            this.btnHazf.Name = "btnHazf";
            this.btnHazf.Size = new System.Drawing.Size(89, 36);
            this.btnHazf.TabIndex = 2;
            this.btnHazf.Text = "حذف";
            this.btnHazf.UseVisualStyleBackColor = true;
            this.btnHazf.Click += new System.EventHandler(this.btnHazf_Click);
            // 
            // btnVirayesh
            // 
            this.btnVirayesh.Location = new System.Drawing.Point(347, 309);
            this.btnVirayesh.Name = "btnVirayesh";
            this.btnVirayesh.Size = new System.Drawing.Size(89, 36);
            this.btnVirayesh.TabIndex = 1;
            this.btnVirayesh.Text = "ویرایش";
            this.btnVirayesh.UseVisualStyleBackColor = true;
            this.btnVirayesh.Click += new System.EventHandler(this.btnVirayesh_Click);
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
            this.Email,
            this.Id});
            this.dgv1.Location = new System.Drawing.Point(3, 21);
            this.dgv1.Name = "dgv1";
            this.dgv1.ReadOnly = true;
            this.dgv1.RowHeadersWidth = 51;
            this.dgv1.Size = new System.Drawing.Size(699, 279);
            this.dgv1.TabIndex = 0;
            // 
            // My_Name
            // 
            this.My_Name.DataPropertyName = "Name";
            this.My_Name.HeaderText = "نام";
            this.My_Name.MinimumWidth = 6;
            this.My_Name.Name = "My_Name";
            this.My_Name.ReadOnly = true;
            // 
            // Family
            // 
            this.Family.DataPropertyName = "Family";
            this.Family.HeaderText = "نام خانوادگی";
            this.Family.MinimumWidth = 6;
            this.Family.Name = "Family";
            this.Family.ReadOnly = true;
            // 
            // Phone
            // 
            this.Phone.DataPropertyName = "Phone";
            this.Phone.HeaderText = "شماره تماس";
            this.Phone.MinimumWidth = 6;
            this.Phone.Name = "Phone";
            this.Phone.ReadOnly = true;
            // 
            // Email
            // 
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "ایمیل";
            this.Email.MinimumWidth = 6;
            this.Email.Name = "Email";
            this.Email.ReadOnly = true;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "ID";
            this.Id.MinimumWidth = 6;
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(706, 476);
            this.Controls.Add(this.gbx2);
            this.Controls.Add(this.gbx1);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("Corbel", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "دفترچه تلفن";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.gbx1.ResumeLayout(false);
            this.gbx1.PerformLayout();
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
        private System.Windows.Forms.ToolStripButton tb1;
        private System.Windows.Forms.ToolStripButton bt2;
        private System.Windows.Forms.Button btnHazf;
        private System.Windows.Forms.Button btnVirayesh;
        private System.Windows.Forms.DataGridViewTextBoxColumn My_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Family;
        private System.Windows.Forms.DataGridViewTextBoxColumn Phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
    }
}

