using SSLib;
namespace cc_attendance.att_frm_reports
{
    partial class att_rpt_emplist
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
        /// 

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbl_salfrom;
        private SSLib.TextBoxCyber txt_sal_from;
        private System.Windows.Forms.Label lbl_salto;
        private SSLib.TextBoxCyber txt_sal_to;
        private SSLib.TextBoxCyber txt_name;
        private System.Windows.Forms.RadioButton rdo_active;
        private System.Windows.Forms.RadioButton rdo_inactive;
        private System.Windows.Forms.RadioButton rdo_all;
        private SSLib.UserControls.ExtendedComboBox cmb_comp;
        private SSLib.UserControls.ExtendedComboBox cmb_dep;
        private SSLib.UserControls.ExtendedComboBox cmb_des;
        private SSLib.UserControls.ExtendedComboBox cmb_job;
        private SSLib.TextBoxCyber txt_empid;
        private SSLib.TextBoxCyber txt_nic;
        private SSLib.TextBoxCyber txt_epf;
        private SSLib.UserControls.FlatDateTimePicker dtp_recto;
        private SSLib.UserControls.FlatDateTimePicker dtp_recfrom;

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbl_salfrom = new System.Windows.Forms.Label();
            this.dtp_recto = new SSLib.UserControls.FlatDateTimePicker();
            this.dtp_recfrom = new SSLib.UserControls.FlatDateTimePicker();
            this.txt_sal_from = new SSLib.TextBoxCyber();
            this.lbl_salto = new System.Windows.Forms.Label();
            this.txt_sal_to = new SSLib.TextBoxCyber();
            this.txt_name = new SSLib.TextBoxCyber();
            this.rdo_active = new System.Windows.Forms.RadioButton();
            this.rdo_inactive = new System.Windows.Forms.RadioButton();
            this.rdo_all = new System.Windows.Forms.RadioButton();
            this.cmb_comp = new SSLib.UserControls.ExtendedComboBox();
            this.cmb_dep = new SSLib.UserControls.ExtendedComboBox();
            this.cmb_des = new SSLib.UserControls.ExtendedComboBox();
            this.cmb_job = new SSLib.UserControls.ExtendedComboBox();
            this.txt_empid = new SSLib.TextBoxCyber();
            this.txt_nic = new SSLib.TextBoxCyber();
            this.txt_epf = new SSLib.TextBoxCyber();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(300, 338);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(400, 338);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(489, 338);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Employee ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(352, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "NIC No";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(352, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "EPF NO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 147);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Department";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(34, 121);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Company";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(34, 174);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Designation";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(34, 200);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Job Category";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(34, 248);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 13);
            this.label9.TabIndex = 8;
            this.label9.Text = "Recruted From:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(332, 248);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(23, 13);
            this.label10.TabIndex = 9;
            this.label10.Text = "To:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(34, 305);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(70, 13);
            this.label11.TabIndex = 10;
            this.label11.Text = "Active Status";
            // 
            // lbl_salfrom
            // 
            this.lbl_salfrom.AutoSize = true;
            this.lbl_salfrom.Location = new System.Drawing.Point(34, 277);
            this.lbl_salfrom.Name = "lbl_salfrom";
            this.lbl_salfrom.Size = new System.Drawing.Size(71, 13);
            this.lbl_salfrom.TabIndex = 11;
            this.lbl_salfrom.Text = "Salary Range";
            // 
            // dtp_recto
            // 
            this.dtp_recto.BackColor = System.Drawing.Color.White;
            this.dtp_recto.BorderColor = System.Drawing.Color.Black;
            this.dtp_recto.CalendarTitleBackColor = System.Drawing.SystemColors.Window;
            this.dtp_recto.Location = new System.Drawing.Point(361, 248);
            this.dtp_recto.Name = "dtp_recto";
            this.dtp_recto.Size = new System.Drawing.Size(196, 20);
            this.dtp_recto.TabIndex = 10;
            // 
            // dtp_recfrom
            // 
            this.dtp_recfrom.BackColor = System.Drawing.Color.White;
            this.dtp_recfrom.BorderColor = System.Drawing.Color.Black;
            this.dtp_recfrom.Location = new System.Drawing.Point(127, 248);
            this.dtp_recfrom.Name = "dtp_recfrom";
            this.dtp_recfrom.Size = new System.Drawing.Size(191, 20);
            this.dtp_recfrom.TabIndex = 9;
            // 
            // txt_sal_from
            // 
            this.txt_sal_from.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_sal_from.Location = new System.Drawing.Point(127, 274);
            this.txt_sal_from.Name = "txt_sal_from";
            this.txt_sal_from.Size = new System.Drawing.Size(191, 20);
            this.txt_sal_from.TabIndex = 11;
            this.txt_sal_from.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_sal_from_KeyPress);
            // 
            // lbl_salto
            // 
            this.lbl_salto.AutoSize = true;
            this.lbl_salto.Location = new System.Drawing.Point(332, 277);
            this.lbl_salto.Name = "lbl_salto";
            this.lbl_salto.Size = new System.Drawing.Size(23, 13);
            this.lbl_salto.TabIndex = 15;
            this.lbl_salto.Text = "To:";
            // 
            // txt_sal_to
            // 
            this.txt_sal_to.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_sal_to.Location = new System.Drawing.Point(361, 274);
            this.txt_sal_to.Name = "txt_sal_to";
            this.txt_sal_to.Size = new System.Drawing.Size(196, 20);
            this.txt_sal_to.TabIndex = 12;
            this.txt_sal_to.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_sal_to_KeyPress);
            // 
            // txt_name
            // 
            this.txt_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_name.Location = new System.Drawing.Point(127, 91);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(430, 20);
            this.txt_name.TabIndex = 4;
            // 
            // rdo_active
            // 
            this.rdo_active.AutoSize = true;
            this.rdo_active.Location = new System.Drawing.Point(127, 305);
            this.rdo_active.Name = "rdo_active";
            this.rdo_active.Size = new System.Drawing.Size(55, 17);
            this.rdo_active.TabIndex = 13;
            this.rdo_active.TabStop = true;
            this.rdo_active.Text = "Active";
            this.rdo_active.UseVisualStyleBackColor = true;
            this.rdo_active.CheckedChanged += new System.EventHandler(this.rdo_active_CheckedChanged);
            // 
            // rdo_inactive
            // 
            this.rdo_inactive.AutoSize = true;
            this.rdo_inactive.Location = new System.Drawing.Point(225, 305);
            this.rdo_inactive.Name = "rdo_inactive";
            this.rdo_inactive.Size = new System.Drawing.Size(63, 17);
            this.rdo_inactive.TabIndex = 14;
            this.rdo_inactive.TabStop = true;
            this.rdo_inactive.Text = "Inactive";
            this.rdo_inactive.UseVisualStyleBackColor = true;
            this.rdo_inactive.CheckedChanged += new System.EventHandler(this.rdo_inactive_CheckedChanged);
            // 
            // rdo_all
            // 
            this.rdo_all.AutoSize = true;
            this.rdo_all.Location = new System.Drawing.Point(327, 305);
            this.rdo_all.Name = "rdo_all";
            this.rdo_all.Size = new System.Drawing.Size(36, 17);
            this.rdo_all.TabIndex = 15;
            this.rdo_all.TabStop = true;
            this.rdo_all.Text = "All";
            this.rdo_all.UseVisualStyleBackColor = true;
            this.rdo_all.CheckedChanged += new System.EventHandler(this.rdo_all_CheckedChanged);
            // 
            // cmb_comp
            // 
            this.cmb_comp.BorderColor = System.Drawing.Color.Black;
            this.cmb_comp.ExtendedMatching = true;
            this.cmb_comp.FlatStyle = true;
            this.cmb_comp.FormattingEnabled = true;
            this.cmb_comp.Location = new System.Drawing.Point(127, 121);
            this.cmb_comp.Name = "cmb_comp";
            this.cmb_comp.Size = new System.Drawing.Size(208, 21);
            this.cmb_comp.TabIndex = 5;
            // 
            // cmb_dep
            // 
            this.cmb_dep.BorderColor = System.Drawing.Color.Black;
            this.cmb_dep.ExtendedMatching = true;
            this.cmb_dep.FlatStyle = true;
            this.cmb_dep.FormattingEnabled = true;
            this.cmb_dep.Location = new System.Drawing.Point(127, 147);
            this.cmb_dep.Name = "cmb_dep";
            this.cmb_dep.Size = new System.Drawing.Size(208, 21);
            this.cmb_dep.TabIndex = 6;
            // 
            // cmb_des
            // 
            this.cmb_des.BorderColor = System.Drawing.Color.Black;
            this.cmb_des.ExtendedMatching = true;
            this.cmb_des.FlatStyle = true;
            this.cmb_des.FormattingEnabled = true;
            this.cmb_des.Location = new System.Drawing.Point(127, 174);
            this.cmb_des.Name = "cmb_des";
            this.cmb_des.Size = new System.Drawing.Size(208, 21);
            this.cmb_des.TabIndex = 7;
            // 
            // cmb_job
            // 
            this.cmb_job.BorderColor = System.Drawing.Color.Black;
            this.cmb_job.ExtendedMatching = true;
            this.cmb_job.FlatStyle = true;
            this.cmb_job.FormattingEnabled = true;
            this.cmb_job.Location = new System.Drawing.Point(127, 200);
            this.cmb_job.Name = "cmb_job";
            this.cmb_job.Size = new System.Drawing.Size(208, 21);
            this.cmb_job.TabIndex = 8;
            // 
            // txt_empid
            // 
            this.txt_empid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_empid.Location = new System.Drawing.Point(127, 38);
            this.txt_empid.Name = "txt_empid";
            this.txt_empid.Size = new System.Drawing.Size(191, 20);
            this.txt_empid.TabIndex = 1;
            // 
            // txt_nic
            // 
            this.txt_nic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_nic.Location = new System.Drawing.Point(400, 38);
            this.txt_nic.Name = "txt_nic";
            this.txt_nic.Size = new System.Drawing.Size(157, 20);
            this.txt_nic.TabIndex = 2;
            // 
            // txt_epf
            // 
            this.txt_epf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_epf.Location = new System.Drawing.Point(400, 61);
            this.txt_epf.Name = "txt_epf";
            this.txt_epf.Size = new System.Drawing.Size(157, 20);
            this.txt_epf.TabIndex = 3;
            // 
            // att_rpt_emplist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(585, 373);
            this.Controls.Add(this.txt_epf);
            this.Controls.Add(this.txt_nic);
            this.Controls.Add(this.txt_empid);
            this.Controls.Add(this.cmb_job);
            this.Controls.Add(this.cmb_des);
            this.Controls.Add(this.cmb_dep);
            this.Controls.Add(this.cmb_comp);
            this.Controls.Add(this.rdo_all);
            this.Controls.Add(this.rdo_inactive);
            this.Controls.Add(this.rdo_active);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.txt_sal_to);
            this.Controls.Add(this.txt_sal_from);
            this.Controls.Add(this.dtp_recfrom);
            this.Controls.Add(this.lbl_salto);
            this.Controls.Add(this.dtp_recto);
            this.Controls.Add(this.lbl_salfrom);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Name = "att_rpt_emplist";
            this.Text = "Employee List";
           this.Load += new System.EventHandler(this.att_rpt_emplist_Load);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.label10, 0);
            this.Controls.SetChildIndex(this.label8, 0);
            this.Controls.SetChildIndex(this.label9, 0);
            this.Controls.SetChildIndex(this.label11, 0);
            this.Controls.SetChildIndex(this.lbl_salfrom, 0);
            this.Controls.SetChildIndex(this.dtp_recto, 0);
            this.Controls.SetChildIndex(this.lbl_salto, 0);
            this.Controls.SetChildIndex(this.dtp_recfrom, 0);
            this.Controls.SetChildIndex(this.txt_sal_from, 0);
            this.Controls.SetChildIndex(this.txt_sal_to, 0);
            this.Controls.SetChildIndex(this.txt_name, 0);
            this.Controls.SetChildIndex(this.rdo_active, 0);
            this.Controls.SetChildIndex(this.rdo_inactive, 0);
            this.Controls.SetChildIndex(this.rdo_all, 0);
            this.Controls.SetChildIndex(this.cmb_comp, 0);
            this.Controls.SetChildIndex(this.cmb_dep, 0);
            this.Controls.SetChildIndex(this.cmb_des, 0);
            this.Controls.SetChildIndex(this.cmb_job, 0);
            this.Controls.SetChildIndex(this.txt_empid, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.txt_nic, 0);
            this.Controls.SetChildIndex(this.txt_epf, 0);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

       //private SSLib.UserControls.ExtendedComboBox cmb_customer;
        
    }
}