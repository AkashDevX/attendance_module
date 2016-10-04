namespace cc_attendance.att_frm_reports
{
    partial class Frm_payslip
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_payslip));
            this.cmb_employee = new System.Windows.Forms.ComboBox();
            this.lblEmpName = new System.Windows.Forms.Label();
            this.dtp_month = new System.Windows.Forms.DateTimePicker();
            this.cmb_job_cat = new System.Windows.Forms.ComboBox();
            this.lblMonth = new System.Windows.Forms.Label();
            this.lblJobCat = new System.Windows.Forms.Label();
            this.cmbComp = new System.Windows.Forms.ComboBox();
            this.lblCompName = new System.Windows.Forms.Label();
            this.cmbDept = new System.Windows.Forms.ComboBox();
            this.lblDeptName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(132, 214);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(232, 214);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(321, 214);
            // 
            // cmb_employee
            // 
            this.cmb_employee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_employee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_employee.FormattingEnabled = true;
            this.cmb_employee.Location = new System.Drawing.Point(158, 120);
            this.cmb_employee.Name = "cmb_employee";
            this.cmb_employee.Size = new System.Drawing.Size(239, 21);
            this.cmb_employee.TabIndex = 21;
            // 
            // lblEmpName
            // 
            this.lblEmpName.AutoSize = true;
            this.lblEmpName.Location = new System.Drawing.Point(49, 128);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(84, 13);
            this.lblEmpName.TabIndex = 20;
            this.lblEmpName.Text = "Employee Name";
            // 
            // dtp_month
            // 
            this.dtp_month.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_month.Location = new System.Drawing.Point(158, 157);
            this.dtp_month.Name = "dtp_month";
            this.dtp_month.Size = new System.Drawing.Size(239, 20);
            this.dtp_month.TabIndex = 19;
            // 
            // cmb_job_cat
            // 
            this.cmb_job_cat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_job_cat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_job_cat.FormattingEnabled = true;
            this.cmb_job_cat.Location = new System.Drawing.Point(158, 84);
            this.cmb_job_cat.Name = "cmb_job_cat";
            this.cmb_job_cat.Size = new System.Drawing.Size(239, 21);
            this.cmb_job_cat.TabIndex = 18;
            this.cmb_job_cat.SelectedIndexChanged += new System.EventHandler(this.cmb_job_cat_SelectedIndexChanged);
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Location = new System.Drawing.Point(96, 161);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(37, 13);
            this.lblMonth.TabIndex = 17;
            this.lblMonth.Text = "Month";
            // 
            // lblJobCat
            // 
            this.lblJobCat.AutoSize = true;
            this.lblJobCat.Location = new System.Drawing.Point(64, 92);
            this.lblJobCat.Name = "lblJobCat";
            this.lblJobCat.Size = new System.Drawing.Size(69, 13);
            this.lblJobCat.TabIndex = 16;
            this.lblJobCat.Text = "Job Category";
            // 
            // cmbComp
            // 
            this.cmbComp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbComp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbComp.FormattingEnabled = true;
            this.cmbComp.Location = new System.Drawing.Point(158, 12);
            this.cmbComp.Name = "cmbComp";
            this.cmbComp.Size = new System.Drawing.Size(239, 21);
            this.cmbComp.TabIndex = 22;
            this.cmbComp.SelectedIndexChanged += new System.EventHandler(this.cmbComp_SelectedIndexChanged);
            // 
            // lblCompName
            // 
            this.lblCompName.AutoSize = true;
            this.lblCompName.Location = new System.Drawing.Point(55, 20);
            this.lblCompName.Name = "lblCompName";
            this.lblCompName.Size = new System.Drawing.Size(82, 13);
            this.lblCompName.TabIndex = 23;
            this.lblCompName.Text = "Company Name";
            // 
            // cmbDept
            // 
            this.cmbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDept.FormattingEnabled = true;
            this.cmbDept.Location = new System.Drawing.Point(158, 48);
            this.cmbDept.Name = "cmbDept";
            this.cmbDept.Size = new System.Drawing.Size(239, 21);
            this.cmbDept.TabIndex = 25;
            this.cmbDept.SelectedIndexChanged += new System.EventHandler(this.cmbDept_SelectedIndexChanged);
            // 
            // lblDeptName
            // 
            this.lblDeptName.AutoSize = true;
            this.lblDeptName.Location = new System.Drawing.Point(71, 56);
            this.lblDeptName.Name = "lblDeptName";
            this.lblDeptName.Size = new System.Drawing.Size(62, 13);
            this.lblDeptName.TabIndex = 24;
            this.lblDeptName.Text = "Department";
            this.lblDeptName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Frm_payslip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(449, 263);
            this.Controls.Add(this.cmbDept);
            this.Controls.Add(this.lblDeptName);
            this.Controls.Add(this.lblCompName);
            this.Controls.Add(this.cmbComp);
            this.Controls.Add(this.cmb_employee);
            this.Controls.Add(this.lblEmpName);
            this.Controls.Add(this.dtp_month);
            this.Controls.Add(this.cmb_job_cat);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.lblJobCat);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Frm_payslip";
            this.Text = "Pay slips";
            this.Load += new System.EventHandler(this.frm_rpt_pyslip_Load);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.Controls.SetChildIndex(this.lblJobCat, 0);
            this.Controls.SetChildIndex(this.lblMonth, 0);
            this.Controls.SetChildIndex(this.cmb_job_cat, 0);
            this.Controls.SetChildIndex(this.dtp_month, 0);
            this.Controls.SetChildIndex(this.lblEmpName, 0);
            this.Controls.SetChildIndex(this.cmb_employee, 0);
            this.Controls.SetChildIndex(this.cmbComp, 0);
            this.Controls.SetChildIndex(this.lblCompName, 0);
            this.Controls.SetChildIndex(this.lblDeptName, 0);
            this.Controls.SetChildIndex(this.cmbDept, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmb_employee;
        private System.Windows.Forms.Label lblEmpName;
        private System.Windows.Forms.DateTimePicker dtp_month;
        private System.Windows.Forms.ComboBox cmb_job_cat;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.Label lblJobCat;
        private System.Windows.Forms.ComboBox cmbComp;
        private System.Windows.Forms.Label lblCompName;
        private System.Windows.Forms.ComboBox cmbDept;
        private System.Windows.Forms.Label lblDeptName;
    }
}
