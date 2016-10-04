namespace cc_attendance.att_frm_master
{
    partial class frmMast_05Designation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMast_05Designation));
            this.txt_descid = new System.Windows.Forms.TextBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.txt_descname = new System.Windows.Forms.TextBox();
            this.lbl_desc = new System.Windows.Forms.Label();
            this.lbl_descactive = new System.Windows.Forms.Label();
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
            this.lst_masterlist.Location = new System.Drawing.Point(8, 0);
            this.lst_masterlist.Size = new System.Drawing.Size(339, 156);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(8, 13);
            this.groupBox1.Size = new System.Drawing.Size(505, 47);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(422, 13);
            // 
            // txtSrchCode
            // 
            this.txtSrchCode.Location = new System.Drawing.Point(64, 17);
            this.txtSrchCode.TabIndex = 4;
            // 
            // txtSrchDesc
            // 
            this.txtSrchDesc.Location = new System.Drawing.Point(256, 17);
            this.txtSrchDesc.TabIndex = 5;
            // 
            // lblSrchDesc
            // 
            this.lblSrchDesc.Location = new System.Drawing.Point(170, 20);
            this.lblSrchDesc.Size = new System.Drawing.Size(80, 17);
            // 
            // lblSrchCode
            // 
            this.lblSrchCode.Location = new System.Drawing.Point(10, 20);
            this.lblSrchCode.Size = new System.Drawing.Size(48, 17);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(522, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Size = new System.Drawing.Size(525, 244);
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
            this.btnExit.Location = new System.Drawing.Point(421, 208);
            this.btnExit.Size = new System.Drawing.Size(96, 26);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(315, 208);
            this.btnCancel.Size = new System.Drawing.Size(96, 26);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(209, 208);
            this.btnPrint.Size = new System.Drawing.Size(96, 26);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(103, 208);
            this.btnSave.Size = new System.Drawing.Size(96, 26);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txt_descid
            // 
            this.txt_descid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_descid.Location = new System.Drawing.Point(142, 13);
            this.txt_descid.MaxLength = 10;
            this.txt_descid.Name = "txt_descid";
            this.txt_descid.Size = new System.Drawing.Size(181, 20);
            this.txt_descid.TabIndex = 1;
            // 
            // lbl_code
            // 
            this.lbl_code.AutoSize = true;
            this.lbl_code.Location = new System.Drawing.Point(6, 16);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(75, 14);
            this.lbl_code.TabIndex = 20;
            this.lbl_code.Text = "Designation ID";
            // 
            // txt_descname
            // 
            this.txt_descname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_descname.Location = new System.Drawing.Point(142, 56);
            this.txt_descname.MaxLength = 50;
            this.txt_descname.Name = "txt_descname";
            this.txt_descname.Size = new System.Drawing.Size(259, 20);
            this.txt_descname.TabIndex = 2;
            // 
            // lbl_desc
            // 
            this.lbl_desc.AutoSize = true;
            this.lbl_desc.Location = new System.Drawing.Point(6, 59);
            this.lbl_desc.Name = "lbl_desc";
            this.lbl_desc.Size = new System.Drawing.Size(120, 14);
            this.lbl_desc.TabIndex = 20;
            this.lbl_desc.Text = "Designation Description";
            // 
            // lbl_descactive
            // 
            this.lbl_descactive.AutoSize = true;
            this.lbl_descactive.Location = new System.Drawing.Point(6, 100);
            this.lbl_descactive.Name = "lbl_descactive";
            this.lbl_descactive.Size = new System.Drawing.Size(38, 14);
            this.lbl_descactive.TabIndex = 20;
            this.lbl_descactive.Text = "Active";
            // 
            // chk_active
            // 
            this.chk_active.AutoSize = true;
            this.chk_active.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_active.Location = new System.Drawing.Point(142, 101);
            this.chk_active.Name = "chk_active";
            this.chk_active.Size = new System.Drawing.Size(12, 11);
            this.chk_active.TabIndex = 3;
            this.chk_active.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbl_code);
            this.groupBox2.Controls.Add(this.lbl_descactive);
            this.groupBox2.Controls.Add(this.lbl_desc);
            this.groupBox2.Controls.Add(this.chk_active);
            this.groupBox2.Controls.Add(this.txt_descname);
            this.groupBox2.Controls.Add(this.txt_descid);
            this.groupBox2.Location = new System.Drawing.Point(8, 64);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(505, 133);
            this.groupBox2.TabIndex = 21;
            this.groupBox2.TabStop = false;
            // 
            // frmMast_05Designation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 303);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMast_05Designation";
            this.Text = "Designation";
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

        private System.Windows.Forms.Label lbl_code;
        private System.Windows.Forms.TextBox txt_descid;
        private System.Windows.Forms.TextBox txt_descname;
        private System.Windows.Forms.Label lbl_desc;
        private System.Windows.Forms.Label lbl_descactive;
        private System.Windows.Forms.CheckBox chk_active;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}