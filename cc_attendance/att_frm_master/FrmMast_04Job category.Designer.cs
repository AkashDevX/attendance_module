namespace cc_attendance.att_frm_master
{
    partial class FrmMast_04Job_category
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMast_04Job_category));
            this.lbl_desc = new System.Windows.Forms.Label();
            this.txt_desc = new System.Windows.Forms.TextBox();
            this.lbl_active = new System.Windows.Forms.Label();
            this.txt_catname = new System.Windows.Forms.TextBox();
            this.lbl_catname = new System.Windows.Forms.Label();
            this.txt_catid = new System.Windows.Forms.TextBox();
            this.lbl_catid = new System.Windows.Forms.Label();
            this.chk_active = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(7, 4);
            this.lst_masterlist.Size = new System.Drawing.Size(302, 156);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(8, 11);
            this.groupBox1.Size = new System.Drawing.Size(576, 48);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(506, 12);
            // 
            // txtSrchCode
            // 
            this.txtSrchCode.Location = new System.Drawing.Point(110, 15);
            // 
            // txtSrchDesc
            // 
            this.txtSrchDesc.Location = new System.Drawing.Point(340, 15);
            // 
            // lblSrchDesc
            // 
            this.lblSrchDesc.Location = new System.Drawing.Point(228, 17);
            this.lblSrchDesc.Size = new System.Drawing.Size(106, 16);
            this.lblSrchDesc.Text = "Category Name";
            // 
            // lblSrchCode
            // 
            this.lblSrchCode.Location = new System.Drawing.Point(26, 17);
            this.lblSrchCode.Size = new System.Drawing.Size(78, 16);
            this.lblSrchCode.Text = "Category ID";
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(595, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Size = new System.Drawing.Size(590, 277);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox2, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(486, 243);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(380, 243);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(274, 243);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(168, 243);
            // 
            // lbl_desc
            // 
            this.lbl_desc.AutoSize = true;
            this.lbl_desc.Location = new System.Drawing.Point(13, 99);
            this.lbl_desc.Name = "lbl_desc";
            this.lbl_desc.Size = new System.Drawing.Size(61, 14);
            this.lbl_desc.TabIndex = 19;
            this.lbl_desc.Text = "Description";
            this.lbl_desc.Click += new System.EventHandler(this.lbl_desc_Click);
            // 
            // txt_desc
            // 
            this.txt_desc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_desc.Location = new System.Drawing.Point(126, 96);
            this.txt_desc.MaxLength = 30;
            this.txt_desc.Name = "txt_desc";
            this.txt_desc.Size = new System.Drawing.Size(251, 20);
            this.txt_desc.TabIndex = 3;
            // 
            // lbl_active
            // 
            this.lbl_active.AutoSize = true;
            this.lbl_active.Location = new System.Drawing.Point(13, 133);
            this.lbl_active.Name = "lbl_active";
            this.lbl_active.Size = new System.Drawing.Size(38, 14);
            this.lbl_active.TabIndex = 19;
            this.lbl_active.Text = "Active";
            // 
            // txt_catname
            // 
            this.txt_catname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_catname.Location = new System.Drawing.Point(126, 55);
            this.txt_catname.MaxLength = 25;
            this.txt_catname.Name = "txt_catname";
            this.txt_catname.Size = new System.Drawing.Size(251, 20);
            this.txt_catname.TabIndex = 2;
            // 
            // lbl_catname
            // 
            this.lbl_catname.AutoSize = true;
            this.lbl_catname.Location = new System.Drawing.Point(13, 58);
            this.lbl_catname.Name = "lbl_catname";
            this.lbl_catname.Size = new System.Drawing.Size(81, 14);
            this.lbl_catname.TabIndex = 19;
            this.lbl_catname.Text = "Category Name";
            // 
            // txt_catid
            // 
            this.txt_catid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_catid.Location = new System.Drawing.Point(126, 17);
            this.txt_catid.MaxLength = 10;
            this.txt_catid.Name = "txt_catid";
            this.txt_catid.Size = new System.Drawing.Size(100, 20);
            this.txt_catid.TabIndex = 1;
            // 
            // lbl_catid
            // 
            this.lbl_catid.AutoSize = true;
            this.lbl_catid.Location = new System.Drawing.Point(13, 20);
            this.lbl_catid.Name = "lbl_catid";
            this.lbl_catid.Size = new System.Drawing.Size(63, 14);
            this.lbl_catid.TabIndex = 19;
            this.lbl_catid.Text = "Category ID";
            this.lbl_catid.Click += new System.EventHandler(this.lbl_desc_Click);
            // 
            // chk_active
            // 
            this.chk_active.AutoSize = true;
            this.chk_active.Location = new System.Drawing.Point(126, 134);
            this.chk_active.Name = "chk_active";
            this.chk_active.Size = new System.Drawing.Size(15, 14);
            this.chk_active.TabIndex = 4;
            this.chk_active.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbl_catid);
            this.groupBox2.Controls.Add(this.lbl_active);
            this.groupBox2.Controls.Add(this.lbl_desc);
            this.groupBox2.Controls.Add(this.lbl_catname);
            this.groupBox2.Controls.Add(this.chk_active);
            this.groupBox2.Controls.Add(this.txt_desc);
            this.groupBox2.Controls.Add(this.txt_catname);
            this.groupBox2.Controls.Add(this.txt_catid);
            this.groupBox2.Location = new System.Drawing.Point(10, 65);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(574, 172);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            // 
            // FrmMast_04Job_category
            // 
            this.ClientSize = new System.Drawing.Size(595, 341);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMast_04Job_category";
            this.Text = "Job Category";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_desc;
        private System.Windows.Forms.TextBox txt_desc;
        private System.Windows.Forms.Label lbl_active;
        private System.Windows.Forms.TextBox txt_catid;
        private System.Windows.Forms.TextBox txt_catname;
        private System.Windows.Forms.Label lbl_catid;
        private System.Windows.Forms.Label lbl_catname;
        private System.Windows.Forms.CheckBox chk_active;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}
