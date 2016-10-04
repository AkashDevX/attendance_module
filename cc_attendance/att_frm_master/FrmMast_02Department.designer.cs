namespace cc_attendance.att_frm_master
{
    partial class FrmMast_02Department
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMast_02Department));
            this.lbldeptid = new System.Windows.Forms.Label();
            this.lbldptname = new System.Windows.Forms.Label();
            this.lblcompid = new System.Windows.Forms.Label();
            this.lblactive = new System.Windows.Forms.Label();
            this.txt_deptid = new System.Windows.Forms.TextBox();
            this.txt_dptname = new System.Windows.Forms.TextBox();
            this.cmb_comp = new System.Windows.Forms.ComboBox();
            this.chk_activate = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(11, 3);
            this.lst_masterlist.Size = new System.Drawing.Size(294, 142);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(7, 3);
            this.groupBox1.Size = new System.Drawing.Size(504, 48);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(528, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Size = new System.Drawing.Size(523, 263);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox2, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(445, 229);
            this.btnExit.Size = new System.Drawing.Size(70, 24);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(348, 229);
            this.btnCancel.Size = new System.Drawing.Size(87, 24);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(251, 229);
            this.btnPrint.Size = new System.Drawing.Size(87, 24);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(154, 229);
            this.btnSave.Size = new System.Drawing.Size(87, 24);
            // 
            // lbldeptid
            // 
            this.lbldeptid.AutoSize = true;
            this.lbldeptid.Location = new System.Drawing.Point(23, 21);
            this.lbldeptid.Name = "lbldeptid";
            this.lbldeptid.Size = new System.Drawing.Size(74, 14);
            this.lbldeptid.TabIndex = 19;
            this.lbldeptid.Text = "Department ID";
            // 
            // lbldptname
            // 
            this.lbldptname.AutoSize = true;
            this.lbldptname.Location = new System.Drawing.Point(23, 61);
            this.lbldptname.Name = "lbldptname";
            this.lbldptname.Size = new System.Drawing.Size(92, 14);
            this.lbldptname.TabIndex = 20;
            this.lbldptname.Text = "Department Name";
            // 
            // lblcompid
            // 
            this.lblcompid.AutoSize = true;
            this.lblcompid.Location = new System.Drawing.Point(23, 101);
            this.lblcompid.Name = "lblcompid";
            this.lblcompid.Size = new System.Drawing.Size(82, 14);
            this.lblcompid.TabIndex = 21;
            this.lblcompid.Text = "Company Name";
            // 
            // lblactive
            // 
            this.lblactive.AutoSize = true;
            this.lblactive.Location = new System.Drawing.Point(23, 132);
            this.lblactive.Name = "lblactive";
            this.lblactive.Size = new System.Drawing.Size(38, 14);
            this.lblactive.TabIndex = 22;
            this.lblactive.Text = "Active";
            // 
            // txt_deptid
            // 
            this.txt_deptid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_deptid.Location = new System.Drawing.Point(138, 21);
            this.txt_deptid.MaxLength = 10;
            this.txt_deptid.Name = "txt_deptid";
            this.txt_deptid.Size = new System.Drawing.Size(236, 20);
            this.txt_deptid.TabIndex = 1;
            // 
            // txt_dptname
            // 
            this.txt_dptname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_dptname.Location = new System.Drawing.Point(138, 60);
            this.txt_dptname.MaxLength = 50;
            this.txt_dptname.Name = "txt_dptname";
            this.txt_dptname.Size = new System.Drawing.Size(236, 20);
            this.txt_dptname.TabIndex = 2;
            // 
            // cmb_comp
            // 
            this.cmb_comp.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_comp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_comp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_comp.FormattingEnabled = true;
            this.cmb_comp.Location = new System.Drawing.Point(138, 98);
            this.cmb_comp.Name = "cmb_comp";
            this.cmb_comp.Size = new System.Drawing.Size(236, 22);
            this.cmb_comp.TabIndex = 3;
            // 
            // chk_activate
            // 
            this.chk_activate.AutoSize = true;
            this.chk_activate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_activate.Location = new System.Drawing.Point(138, 135);
            this.chk_activate.Name = "chk_activate";
            this.chk_activate.Size = new System.Drawing.Size(12, 11);
            this.chk_activate.TabIndex = 4;
            this.chk_activate.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.lbldeptid);
            this.groupBox2.Controls.Add(this.chk_activate);
            this.groupBox2.Controls.Add(this.cmb_comp);
            this.groupBox2.Controls.Add(this.txt_dptname);
            this.groupBox2.Controls.Add(this.txt_deptid);
            this.groupBox2.Controls.Add(this.lbldptname);
            this.groupBox2.Controls.Add(this.lblcompid);
            this.groupBox2.Controls.Add(this.lblactive);
            this.groupBox2.Location = new System.Drawing.Point(7, 53);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(504, 169);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(122, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(10, 14);
            this.label2.TabIndex = 25;
            this.label2.Text = ":";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(122, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(10, 14);
            this.label1.TabIndex = 24;
            this.label1.Text = ":";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(122, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(10, 14);
            this.label6.TabIndex = 23;
            this.label6.Text = ":";
            // 
            // FrmMast_02Department
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 327);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMast_02Department";
            this.Text = "Department";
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

        private System.Windows.Forms.TextBox txt_dptname;
        private System.Windows.Forms.TextBox txt_deptid;
        private System.Windows.Forms.Label lblactive;
        private System.Windows.Forms.Label lblcompid;
        private System.Windows.Forms.Label lbldptname;
        private System.Windows.Forms.Label lbldeptid;
        private System.Windows.Forms.CheckBox chk_activate;
        private System.Windows.Forms.ComboBox cmb_comp;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
    }
}