namespace cc_attendance.att_frm_reports
{
    partial class frm_rpt_attreg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_rpt_attreg));
            this.txt_empname = new System.Windows.Forms.TextBox();
            this.txt_empid = new System.Windows.Forms.TextBox();
            this.dtp_from = new System.Windows.Forms.DateTimePicker();
            this.dtp_to = new System.Windows.Forms.DateTimePicker();
            this.cmb_dept = new System.Windows.Forms.ComboBox();
            this.lbl_dept = new System.Windows.Forms.Label();
            this.lbl_empid = new System.Windows.Forms.Label();
            this.lbl_empname = new System.Windows.Forms.Label();
            this.lbl_dtfrom = new System.Windows.Forms.Label();
            this.lbl_to = new System.Windows.Forms.Label();
            this.rd_all = new System.Windows.Forms.RadioButton();
            this.rd_nc = new System.Windows.Forms.RadioButton();
            this.rd_conf = new System.Windows.Forms.RadioButton();
            this.rd_pro = new System.Windows.Forms.RadioButton();
            this.rd_na = new System.Windows.Forms.RadioButton();
            this.lbl_status = new System.Windows.Forms.Label();
            this.btn_Conf_pyrl = new System.Windows.Forms.Button();
            this.lbl_jbcat = new System.Windows.Forms.Label();
            this.cmb_jobcat = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(197, 298);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(297, 298);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(386, 298);
            // 
            // txt_empname
            // 
            this.txt_empname.Location = new System.Drawing.Point(189, 131);
            this.txt_empname.Name = "txt_empname";
            this.txt_empname.Size = new System.Drawing.Size(273, 20);
            this.txt_empname.TabIndex = 3;
            // 
            // txt_empid
            // 
            this.txt_empid.Location = new System.Drawing.Point(189, 105);
            this.txt_empid.Name = "txt_empid";
            this.txt_empid.Size = new System.Drawing.Size(273, 20);
            this.txt_empid.TabIndex = 4;
            // 
            // dtp_from
            // 
            this.dtp_from.Location = new System.Drawing.Point(189, 157);
            this.dtp_from.Name = "dtp_from";
            this.dtp_from.Size = new System.Drawing.Size(273, 20);
            this.dtp_from.TabIndex = 5;
            // 
            // dtp_to
            // 
            this.dtp_to.Location = new System.Drawing.Point(189, 193);
            this.dtp_to.Name = "dtp_to";
            this.dtp_to.Size = new System.Drawing.Size(273, 20);
            this.dtp_to.TabIndex = 6;
            // 
            // cmb_dept
            // 
            this.cmb_dept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_dept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_dept.FormattingEnabled = true;
            this.cmb_dept.Location = new System.Drawing.Point(189, 78);
            this.cmb_dept.Name = "cmb_dept";
            this.cmb_dept.Size = new System.Drawing.Size(273, 21);
            this.cmb_dept.TabIndex = 7;
            // 
            // lbl_dept
            // 
            this.lbl_dept.AutoSize = true;
            this.lbl_dept.Location = new System.Drawing.Point(121, 81);
            this.lbl_dept.Name = "lbl_dept";
            this.lbl_dept.Size = new System.Drawing.Size(62, 13);
            this.lbl_dept.TabIndex = 8;
            this.lbl_dept.Text = "Department";
            // 
            // lbl_empid
            // 
            this.lbl_empid.AutoSize = true;
            this.lbl_empid.Location = new System.Drawing.Point(117, 108);
            this.lbl_empid.Name = "lbl_empid";
            this.lbl_empid.Size = new System.Drawing.Size(67, 13);
            this.lbl_empid.TabIndex = 9;
            this.lbl_empid.Text = "Employee ID";
            this.lbl_empid.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_empname
            // 
            this.lbl_empname.AutoSize = true;
            this.lbl_empname.Location = new System.Drawing.Point(100, 134);
            this.lbl_empname.Name = "lbl_empname";
            this.lbl_empname.Size = new System.Drawing.Size(84, 13);
            this.lbl_empname.TabIndex = 10;
            this.lbl_empname.Text = "Employee Name";
            this.lbl_empname.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_dtfrom
            // 
            this.lbl_dtfrom.AutoSize = true;
            this.lbl_dtfrom.Location = new System.Drawing.Point(153, 161);
            this.lbl_dtfrom.Name = "lbl_dtfrom";
            this.lbl_dtfrom.Size = new System.Drawing.Size(30, 13);
            this.lbl_dtfrom.TabIndex = 11;
            this.lbl_dtfrom.Text = "From";
            this.lbl_dtfrom.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_to
            // 
            this.lbl_to.AutoSize = true;
            this.lbl_to.Location = new System.Drawing.Point(153, 197);
            this.lbl_to.Name = "lbl_to";
            this.lbl_to.Size = new System.Drawing.Size(20, 13);
            this.lbl_to.TabIndex = 12;
            this.lbl_to.Text = "To";
            this.lbl_to.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // rd_all
            // 
            this.rd_all.AutoSize = true;
            this.rd_all.Checked = true;
            this.rd_all.Location = new System.Drawing.Point(188, 228);
            this.rd_all.Name = "rd_all";
            this.rd_all.Size = new System.Drawing.Size(36, 17);
            this.rd_all.TabIndex = 13;
            this.rd_all.TabStop = true;
            this.rd_all.Text = "All";
            this.rd_all.UseVisualStyleBackColor = true;
            this.rd_all.CheckedChanged += new System.EventHandler(this.rd_all_CheckedChanged);
            // 
            // rd_nc
            // 
            this.rd_nc.AutoSize = true;
            this.rd_nc.Location = new System.Drawing.Point(387, 228);
            this.rd_nc.Name = "rd_nc";
            this.rd_nc.Size = new System.Drawing.Size(68, 17);
            this.rd_nc.TabIndex = 14;
            this.rd_nc.TabStop = true;
            this.rd_nc.Text = "Analysed";
            this.rd_nc.UseVisualStyleBackColor = true;
            this.rd_nc.CheckedChanged += new System.EventHandler(this.rd_nc_CheckedChanged);
            // 
            // rd_conf
            // 
            this.rd_conf.AutoSize = true;
            this.rd_conf.Location = new System.Drawing.Point(189, 251);
            this.rd_conf.Name = "rd_conf";
            this.rd_conf.Size = new System.Drawing.Size(72, 17);
            this.rd_conf.TabIndex = 15;
            this.rd_conf.TabStop = true;
            this.rd_conf.Text = "Confirmed";
            this.rd_conf.UseVisualStyleBackColor = true;
            this.rd_conf.CheckedChanged += new System.EventHandler(this.rd_conf_CheckedChanged);
            // 
            // rd_pro
            // 
            this.rd_pro.AutoSize = true;
            this.rd_pro.Location = new System.Drawing.Point(387, 251);
            this.rd_pro.Name = "rd_pro";
            this.rd_pro.Size = new System.Drawing.Size(75, 17);
            this.rd_pro.TabIndex = 16;
            this.rd_pro.TabStop = true;
            this.rd_pro.Text = "Processed";
            this.rd_pro.UseVisualStyleBackColor = true;
            this.rd_pro.CheckedChanged += new System.EventHandler(this.rd_pro_CheckedChanged);
            // 
            // rd_na
            // 
            this.rd_na.AutoSize = true;
            this.rd_na.Location = new System.Drawing.Point(262, 228);
            this.rd_na.Name = "rd_na";
            this.rd_na.Size = new System.Drawing.Size(87, 17);
            this.rd_na.TabIndex = 17;
            this.rd_na.Text = "Not analysed";
            this.rd_na.UseVisualStyleBackColor = true;
            this.rd_na.CheckedChanged += new System.EventHandler(this.rd_na_CheckedChanged);
            // 
            // lbl_status
            // 
            this.lbl_status.AutoSize = true;
            this.lbl_status.Location = new System.Drawing.Point(145, 228);
            this.lbl_status.Name = "lbl_status";
            this.lbl_status.Size = new System.Drawing.Size(37, 13);
            this.lbl_status.TabIndex = 18;
            this.lbl_status.Text = "Status";
            this.lbl_status.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btn_Conf_pyrl
            // 
            this.btn_Conf_pyrl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Conf_pyrl.Location = new System.Drawing.Point(89, 298);
            this.btn_Conf_pyrl.Name = "btn_Conf_pyrl";
            this.btn_Conf_pyrl.Size = new System.Drawing.Size(93, 25);
            this.btn_Conf_pyrl.TabIndex = 19;
            this.btn_Conf_pyrl.Text = "&Confirm Payroll";
            this.btn_Conf_pyrl.UseVisualStyleBackColor = true;
            this.btn_Conf_pyrl.Click += new System.EventHandler(this.btn_Conf_pyrl_Click);
            // 
            // lbl_jbcat
            // 
            this.lbl_jbcat.AutoSize = true;
            this.lbl_jbcat.Location = new System.Drawing.Point(112, 54);
            this.lbl_jbcat.Name = "lbl_jbcat";
            this.lbl_jbcat.Size = new System.Drawing.Size(69, 13);
            this.lbl_jbcat.TabIndex = 35;
            this.lbl_jbcat.Text = "Job Category";
            // 
            // cmb_jobcat
            // 
            this.cmb_jobcat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_jobcat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_jobcat.FormattingEnabled = true;
            this.cmb_jobcat.Location = new System.Drawing.Point(189, 51);
            this.cmb_jobcat.Name = "cmb_jobcat";
            this.cmb_jobcat.Size = new System.Drawing.Size(273, 21);
            this.cmb_jobcat.TabIndex = 34;
            // 
            // frm_rpt_attreg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(591, 338);
            this.Controls.Add(this.lbl_jbcat);
            this.Controls.Add(this.cmb_jobcat);
            this.Controls.Add(this.btn_Conf_pyrl);
            this.Controls.Add(this.lbl_status);
            this.Controls.Add(this.rd_na);
            this.Controls.Add(this.rd_pro);
            this.Controls.Add(this.rd_conf);
            this.Controls.Add(this.rd_nc);
            this.Controls.Add(this.rd_all);
            this.Controls.Add(this.lbl_to);
            this.Controls.Add(this.lbl_dtfrom);
            this.Controls.Add(this.lbl_empname);
            this.Controls.Add(this.lbl_empid);
            this.Controls.Add(this.lbl_dept);
            this.Controls.Add(this.cmb_dept);
            this.Controls.Add(this.dtp_to);
            this.Controls.Add(this.dtp_from);
            this.Controls.Add(this.txt_empid);
            this.Controls.Add(this.txt_empname);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_rpt_attreg";
            this.Load += new System.EventHandler(this.frm_rpt_attreg_Load);
            this.Controls.SetChildIndex(this.txt_empname, 0);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.Controls.SetChildIndex(this.txt_empid, 0);
            this.Controls.SetChildIndex(this.dtp_from, 0);
            this.Controls.SetChildIndex(this.dtp_to, 0);
            this.Controls.SetChildIndex(this.cmb_dept, 0);
            this.Controls.SetChildIndex(this.lbl_dept, 0);
            this.Controls.SetChildIndex(this.lbl_empid, 0);
            this.Controls.SetChildIndex(this.lbl_empname, 0);
            this.Controls.SetChildIndex(this.lbl_dtfrom, 0);
            this.Controls.SetChildIndex(this.lbl_to, 0);
            this.Controls.SetChildIndex(this.rd_all, 0);
            this.Controls.SetChildIndex(this.rd_nc, 0);
            this.Controls.SetChildIndex(this.rd_conf, 0);
            this.Controls.SetChildIndex(this.rd_pro, 0);
            this.Controls.SetChildIndex(this.rd_na, 0);
            this.Controls.SetChildIndex(this.lbl_status, 0);
            this.Controls.SetChildIndex(this.btn_Conf_pyrl, 0);
            this.Controls.SetChildIndex(this.cmb_jobcat, 0);
            this.Controls.SetChildIndex(this.lbl_jbcat, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_empname;
        private System.Windows.Forms.TextBox txt_empid;
        private System.Windows.Forms.DateTimePicker dtp_from;
        private System.Windows.Forms.DateTimePicker dtp_to;
        private System.Windows.Forms.ComboBox cmb_dept;
        private System.Windows.Forms.Label lbl_dept;
        private System.Windows.Forms.Label lbl_empid;
        private System.Windows.Forms.Label lbl_empname;
        private System.Windows.Forms.Label lbl_dtfrom;
        private System.Windows.Forms.Label lbl_to;
        private System.Windows.Forms.RadioButton rd_all;
        private System.Windows.Forms.RadioButton rd_nc;
        private System.Windows.Forms.RadioButton rd_conf;
        private System.Windows.Forms.RadioButton rd_pro;
        private System.Windows.Forms.RadioButton rd_na;
        private System.Windows.Forms.Label lbl_status;
        private System.Windows.Forms.Button btn_Conf_pyrl;
        private System.Windows.Forms.Label lbl_jbcat;
        private System.Windows.Forms.ComboBox cmb_jobcat;
    }
}
