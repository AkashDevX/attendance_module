namespace cc_attendance.att_frm_reports
{
    partial class frm_rpt_attsum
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
            this.lbl_to = new System.Windows.Forms.Label();
            this.lbl_dtfrom = new System.Windows.Forms.Label();
            this.lbl_empname = new System.Windows.Forms.Label();
            this.lbl_empid = new System.Windows.Forms.Label();
            this.lbl_dept = new System.Windows.Forms.Label();
            this.cmb_dept = new System.Windows.Forms.ComboBox();
            this.dtp_to = new System.Windows.Forms.DateTimePicker();
            this.dtp_from = new System.Windows.Forms.DateTimePicker();
            this.txt_empid = new System.Windows.Forms.TextBox();
            this.txt_empname = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(224, 249);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(324, 249);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(413, 249);
            // 
            // lbl_to
            // 
            this.lbl_to.AutoSize = true;
            this.lbl_to.Location = new System.Drawing.Point(182, 202);
            this.lbl_to.Name = "lbl_to";
            this.lbl_to.Size = new System.Drawing.Size(20, 13);
            this.lbl_to.TabIndex = 31;
            this.lbl_to.Text = "To";
            this.lbl_to.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_dtfrom
            // 
            this.lbl_dtfrom.AutoSize = true;
            this.lbl_dtfrom.Location = new System.Drawing.Point(182, 166);
            this.lbl_dtfrom.Name = "lbl_dtfrom";
            this.lbl_dtfrom.Size = new System.Drawing.Size(30, 13);
            this.lbl_dtfrom.TabIndex = 30;
            this.lbl_dtfrom.Text = "From";
            this.lbl_dtfrom.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_empname
            // 
            this.lbl_empname.AutoSize = true;
            this.lbl_empname.Location = new System.Drawing.Point(129, 139);
            this.lbl_empname.Name = "lbl_empname";
            this.lbl_empname.Size = new System.Drawing.Size(84, 13);
            this.lbl_empname.TabIndex = 29;
            this.lbl_empname.Text = "Employee Name";
            this.lbl_empname.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_empid
            // 
            this.lbl_empid.AutoSize = true;
            this.lbl_empid.Location = new System.Drawing.Point(146, 113);
            this.lbl_empid.Name = "lbl_empid";
            this.lbl_empid.Size = new System.Drawing.Size(67, 13);
            this.lbl_empid.TabIndex = 28;
            this.lbl_empid.Text = "Employee ID";
            this.lbl_empid.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_dept
            // 
            this.lbl_dept.AutoSize = true;
            this.lbl_dept.Location = new System.Drawing.Point(150, 86);
            this.lbl_dept.Name = "lbl_dept";
            this.lbl_dept.Size = new System.Drawing.Size(62, 13);
            this.lbl_dept.TabIndex = 27;
            this.lbl_dept.Text = "Department";
            // 
            // cmb_dept
            // 
            this.cmb_dept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_dept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_dept.FormattingEnabled = true;
            this.cmb_dept.Location = new System.Drawing.Point(218, 83);
            this.cmb_dept.Name = "cmb_dept";
            this.cmb_dept.Size = new System.Drawing.Size(273, 21);
            this.cmb_dept.TabIndex = 26;
            // 
            // dtp_to
            // 
            this.dtp_to.Location = new System.Drawing.Point(218, 198);
            this.dtp_to.Name = "dtp_to";
            this.dtp_to.Size = new System.Drawing.Size(273, 20);
            this.dtp_to.TabIndex = 25;
            // 
            // dtp_from
            // 
            this.dtp_from.Location = new System.Drawing.Point(218, 162);
            this.dtp_from.Name = "dtp_from";
            this.dtp_from.Size = new System.Drawing.Size(273, 20);
            this.dtp_from.TabIndex = 24;
            // 
            // txt_empid
            // 
            this.txt_empid.Location = new System.Drawing.Point(218, 110);
            this.txt_empid.Name = "txt_empid";
            this.txt_empid.Size = new System.Drawing.Size(273, 20);
            this.txt_empid.TabIndex = 23;
            // 
            // txt_empname
            // 
            this.txt_empname.Location = new System.Drawing.Point(218, 136);
            this.txt_empname.Name = "txt_empname";
            this.txt_empname.Size = new System.Drawing.Size(273, 20);
            this.txt_empname.TabIndex = 22;
            // 
            // frm_rpt_attsum
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(621, 307);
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
            this.Name = "frm_rpt_attsum";
            this.Load += new System.EventHandler(this.frm_rpt_attsum_Load);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.Controls.SetChildIndex(this.txt_empname, 0);
            this.Controls.SetChildIndex(this.txt_empid, 0);
            this.Controls.SetChildIndex(this.dtp_from, 0);
            this.Controls.SetChildIndex(this.dtp_to, 0);
            this.Controls.SetChildIndex(this.cmb_dept, 0);
            this.Controls.SetChildIndex(this.lbl_dept, 0);
            this.Controls.SetChildIndex(this.lbl_empid, 0);
            this.Controls.SetChildIndex(this.lbl_empname, 0);
            this.Controls.SetChildIndex(this.lbl_dtfrom, 0);
            this.Controls.SetChildIndex(this.lbl_to, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_to;
        private System.Windows.Forms.Label lbl_dtfrom;
        private System.Windows.Forms.Label lbl_empname;
        private System.Windows.Forms.Label lbl_empid;
        private System.Windows.Forms.Label lbl_dept;
        private System.Windows.Forms.ComboBox cmb_dept;
        private System.Windows.Forms.DateTimePicker dtp_to;
        private System.Windows.Forms.DateTimePicker dtp_from;
        private System.Windows.Forms.TextBox txt_empid;
        private System.Windows.Forms.TextBox txt_empname;
    }
}
