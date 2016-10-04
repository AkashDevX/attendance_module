namespace cc_attendance.att_frm_reports
{
    partial class Frm_DepList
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
            this.label1 = new System.Windows.Forms.Label();
            this.combx_compny = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.radioBtn_all = new System.Windows.Forms.RadioButton();
            this.radioBtn_inactive = new System.Windows.Forms.RadioButton();
            this.radioBtn_active = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_progress = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(18, 13);
            this.btn_vwreport.UseVisualStyleBackColor = false;
            // 
            // btn_reset
            // 
            this.btn_reset.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(112, 13);
            this.btn_reset.UseVisualStyleBackColor = false;
            // 
            // btn_exit
            // 
            this.btn_exit.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(194, 13);
            this.btn_exit.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Company Name   :";
            // 
            // combx_compny
            // 
            this.combx_compny.FormattingEnabled = true;
            this.combx_compny.Location = new System.Drawing.Point(144, 16);
            this.combx_compny.Name = "combx_compny";
            this.combx_compny.Size = new System.Drawing.Size(187, 21);
            this.combx_compny.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.combx_compny);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-5, 68);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(381, 54);
            this.panel1.TabIndex = 11;
            // 
            // radioBtn_all
            // 
            this.radioBtn_all.AutoSize = true;
            this.radioBtn_all.Checked = true;
            this.radioBtn_all.Location = new System.Drawing.Point(207, 1);
            this.radioBtn_all.Name = "radioBtn_all";
            this.radioBtn_all.Size = new System.Drawing.Size(36, 17);
            this.radioBtn_all.TabIndex = 12;
            this.radioBtn_all.TabStop = true;
            this.radioBtn_all.Text = "All";
            this.radioBtn_all.UseVisualStyleBackColor = true;
            this.radioBtn_all.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // radioBtn_inactive
            // 
            this.radioBtn_inactive.AutoSize = true;
            this.radioBtn_inactive.Location = new System.Drawing.Point(123, 1);
            this.radioBtn_inactive.Name = "radioBtn_inactive";
            this.radioBtn_inactive.Size = new System.Drawing.Size(63, 17);
            this.radioBtn_inactive.TabIndex = 11;
            this.radioBtn_inactive.Text = "Inactive";
            this.radioBtn_inactive.UseVisualStyleBackColor = true;
            this.radioBtn_inactive.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // radioBtn_active
            // 
            this.radioBtn_active.AutoSize = true;
            this.radioBtn_active.Location = new System.Drawing.Point(43, 1);
            this.radioBtn_active.Name = "radioBtn_active";
            this.radioBtn_active.Size = new System.Drawing.Size(55, 17);
            this.radioBtn_active.TabIndex = 10;
            this.radioBtn_active.Text = "Active";
            this.radioBtn_active.UseVisualStyleBackColor = true;
            this.radioBtn_active.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gainsboro;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lbl_progress);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Location = new System.Drawing.Point(44, -6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(287, 76);
            this.panel2.TabIndex = 12;
            // 
            // lbl_progress
            // 
            this.lbl_progress.AutoSize = true;
            this.lbl_progress.ForeColor = System.Drawing.Color.Black;
            this.lbl_progress.Location = new System.Drawing.Point(70, 17);
            this.lbl_progress.Name = "lbl_progress";
            this.lbl_progress.Size = new System.Drawing.Size(145, 13);
            this.lbl_progress.TabIndex = 13;
            this.lbl_progress.Text = "Select the department status.";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.Controls.Add(this.radioBtn_all);
            this.panel4.Controls.Add(this.radioBtn_active);
            this.panel4.Controls.Add(this.radioBtn_inactive);
            this.panel4.Location = new System.Drawing.Point(-2, 38);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(288, 20);
            this.panel4.TabIndex = 14;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btn_vwreport);
            this.panel3.Controls.Add(this.btn_exit);
            this.panel3.Controls.Add(this.btn_reset);
            this.panel3.Location = new System.Drawing.Point(44, 121);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(287, 49);
            this.panel3.TabIndex = 13;
            // 
            // Frm_DepList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuBar;
            this.ClientSize = new System.Drawing.Size(370, 189);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Name = "Frm_DepList";
            this.Text = "Department List";
            this.Load += new System.EventHandler(this.Frm_DepList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox combx_compny;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton radioBtn_all;
        private System.Windows.Forms.RadioButton radioBtn_inactive;
        private System.Windows.Forms.RadioButton radioBtn_active;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbl_progress;
        private System.Windows.Forms.Panel panel4;
    }
}