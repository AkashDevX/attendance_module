namespace cc_attendance.att_frm_reports
{
    partial class frm_rpt_Multi_Clock_Row_Data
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_rpt_Multi_Clock_Row_Data));
            this.lblFrm = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.cmb_dept = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_empname = new System.Windows.Forms.TextBox();
            this.txt_empid = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.rdo_all = new System.Windows.Forms.RadioButton();
            this.rdo_sum = new System.Windows.Forms.RadioButton();
            this.rdo_conf = new System.Windows.Forms.RadioButton();
            this.rdo_unconf = new System.Windows.Forms.RadioButton();
            this.cmb_cat = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(153, 290);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(253, 290);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(342, 290);
            // 
            // lblFrm
            // 
            this.lblFrm.AutoSize = true;
            this.lblFrm.Location = new System.Drawing.Point(132, 170);
            this.lblFrm.Name = "lblFrm";
            this.lblFrm.Size = new System.Drawing.Size(30, 13);
            this.lblFrm.TabIndex = 7;
            this.lblFrm.Text = "Form";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(142, 198);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(20, 13);
            this.lblTo.TabIndex = 8;
            this.lblTo.Text = "To";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "dd MMMM yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(168, 168);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(251, 20);
            this.dtpFrom.TabIndex = 4;
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd MMMM yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(168, 194);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(251, 20);
            this.dtpTo.TabIndex = 5;
            // 
            // cmb_dept
            // 
            this.cmb_dept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_dept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_dept.FormattingEnabled = true;
            this.cmb_dept.Location = new System.Drawing.Point(167, 89);
            this.cmb_dept.Name = "cmb_dept";
            this.cmb_dept.Size = new System.Drawing.Size(251, 21);
            this.cmb_dept.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(92, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Department :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(78, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "Employee Name";
            // 
            // txt_empname
            // 
            this.txt_empname.Location = new System.Drawing.Point(168, 142);
            this.txt_empname.Name = "txt_empname";
            this.txt_empname.Size = new System.Drawing.Size(250, 20);
            this.txt_empname.TabIndex = 13;
            // 
            // txt_empid
            // 
            this.txt_empid.Location = new System.Drawing.Point(168, 116);
            this.txt_empid.Name = "txt_empid";
            this.txt_empid.Size = new System.Drawing.Size(250, 20);
            this.txt_empid.TabIndex = 15;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(88, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Employee ID :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(123, 238);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 16;
            this.label4.Text = "Status";
            // 
            // rdo_all
            // 
            this.rdo_all.AutoSize = true;
            this.rdo_all.Location = new System.Drawing.Point(299, 236);
            this.rdo_all.Name = "rdo_all";
            this.rdo_all.Size = new System.Drawing.Size(36, 17);
            this.rdo_all.TabIndex = 17;
            this.rdo_all.Text = "All";
            this.rdo_all.UseVisualStyleBackColor = true;
            this.rdo_all.CheckedChanged += new System.EventHandler(this.rdo_all_CheckedChanged);
            // 
            // rdo_sum
            // 
            this.rdo_sum.AutoSize = true;
            this.rdo_sum.Location = new System.Drawing.Point(175, 259);
            this.rdo_sum.Name = "rdo_sum";
            this.rdo_sum.Size = new System.Drawing.Size(82, 17);
            this.rdo_sum.TabIndex = 18;
            this.rdo_sum.Text = "Summarised";
            this.rdo_sum.UseVisualStyleBackColor = true;
            this.rdo_sum.CheckedChanged += new System.EventHandler(this.rdo_sum_CheckedChanged);
            // 
            // rdo_conf
            // 
            this.rdo_conf.AutoSize = true;
            this.rdo_conf.Location = new System.Drawing.Point(299, 259);
            this.rdo_conf.Name = "rdo_conf";
            this.rdo_conf.Size = new System.Drawing.Size(72, 17);
            this.rdo_conf.TabIndex = 19;
            this.rdo_conf.Text = "Confirmed";
            this.rdo_conf.UseVisualStyleBackColor = true;
            this.rdo_conf.CheckedChanged += new System.EventHandler(this.rdo_conf_CheckedChanged);
            // 
            // rdo_unconf
            // 
            this.rdo_unconf.AutoSize = true;
            this.rdo_unconf.Location = new System.Drawing.Point(175, 236);
            this.rdo_unconf.Name = "rdo_unconf";
            this.rdo_unconf.Size = new System.Drawing.Size(88, 17);
            this.rdo_unconf.TabIndex = 20;
            this.rdo_unconf.Text = "Un confirmed";
            this.rdo_unconf.UseVisualStyleBackColor = true;
            this.rdo_unconf.CheckedChanged += new System.EventHandler(this.rdo_unconf_CheckedChanged);
            // 
            // cmb_cat
            // 
            this.cmb_cat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_cat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_cat.FormattingEnabled = true;
            this.cmb_cat.Location = new System.Drawing.Point(168, 53);
            this.cmb_cat.Name = "cmb_cat";
            this.cmb_cat.Size = new System.Drawing.Size(251, 21);
            this.cmb_cat.TabIndex = 21;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(85, 56);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 13);
            this.label5.TabIndex = 22;
            this.label5.Text = "Job Category :";
            // 
            // frm_rpt_Multi_Clock_Row_Data
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(453, 327);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmb_cat);
            this.Controls.Add(this.rdo_unconf);
            this.Controls.Add(this.rdo_conf);
            this.Controls.Add(this.rdo_sum);
            this.Controls.Add(this.rdo_all);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_empid);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_empname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrm);
            this.Controls.Add(this.cmb_dept);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_rpt_Multi_Clock_Row_Data";
            this.Text = "Attendance Data - Multiple Clockin";
            this.Load += new System.EventHandler(this.frm_rpt_Multi_Clock_Row_Data_Load);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.lblTo, 0);
            this.Controls.SetChildIndex(this.cmb_dept, 0);
            this.Controls.SetChildIndex(this.lblFrm, 0);
            this.Controls.SetChildIndex(this.dtpFrom, 0);
            this.Controls.SetChildIndex(this.dtpTo, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.txt_empname, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.txt_empid, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.rdo_all, 0);
            this.Controls.SetChildIndex(this.rdo_sum, 0);
            this.Controls.SetChildIndex(this.rdo_conf, 0);
            this.Controls.SetChildIndex(this.rdo_unconf, 0);
            this.Controls.SetChildIndex(this.cmb_cat, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFrm;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.ComboBox cmb_dept;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_empname;
        private System.Windows.Forms.TextBox txt_empid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rdo_all;
        private System.Windows.Forms.RadioButton rdo_sum;
        private System.Windows.Forms.RadioButton rdo_conf;
        private System.Windows.Forms.RadioButton rdo_unconf;
        private System.Windows.Forms.ComboBox cmb_cat;
        private System.Windows.Forms.Label label5;

    }
}