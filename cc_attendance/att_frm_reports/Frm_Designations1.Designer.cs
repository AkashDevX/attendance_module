namespace cc_attendance.att_frm_reports
{
    partial class Frm_Designations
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.radioBtn_all = new System.Windows.Forms.RadioButton();
            this.radioBtn_inactive = new System.Windows.Forms.RadioButton();
            this.radioBtn_active = new System.Windows.Forms.RadioButton();
            this.lbl_progress = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(48, 105);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(145, 105);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(232, 106);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.radioBtn_all);
            this.panel1.Controls.Add(this.radioBtn_inactive);
            this.panel1.Controls.Add(this.radioBtn_active);
            this.panel1.Location = new System.Drawing.Point(31, 38);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(292, 53);
            this.panel1.TabIndex = 9;
            // 
            // radioBtn_all
            // 
            this.radioBtn_all.AutoSize = true;
            this.radioBtn_all.Checked = true;
            this.radioBtn_all.Location = new System.Drawing.Point(207, 18);
            this.radioBtn_all.Name = "radioBtn_all";
            this.radioBtn_all.Size = new System.Drawing.Size(36, 17);
            this.radioBtn_all.TabIndex = 15;
            this.radioBtn_all.TabStop = true;
            this.radioBtn_all.Text = "All";
            this.radioBtn_all.UseVisualStyleBackColor = true;
            this.radioBtn_all.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // radioBtn_inactive
            // 
            this.radioBtn_inactive.AutoSize = true;
            this.radioBtn_inactive.Location = new System.Drawing.Point(123, 18);
            this.radioBtn_inactive.Name = "radioBtn_inactive";
            this.radioBtn_inactive.Size = new System.Drawing.Size(63, 17);
            this.radioBtn_inactive.TabIndex = 14;
            this.radioBtn_inactive.Text = "Inactive";
            this.radioBtn_inactive.UseVisualStyleBackColor = true;
            this.radioBtn_inactive.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // radioBtn_active
            // 
            this.radioBtn_active.AutoSize = true;
            this.radioBtn_active.Location = new System.Drawing.Point(43, 18);
            this.radioBtn_active.Name = "radioBtn_active";
            this.radioBtn_active.Size = new System.Drawing.Size(55, 17);
            this.radioBtn_active.TabIndex = 13;
            this.radioBtn_active.Text = "Active";
            this.radioBtn_active.UseVisualStyleBackColor = true;
            this.radioBtn_active.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // lbl_progress
            // 
            this.lbl_progress.AutoSize = true;
            this.lbl_progress.Location = new System.Drawing.Point(77, 13);
            this.lbl_progress.Name = "lbl_progress";
            this.lbl_progress.Size = new System.Drawing.Size(199, 13);
            this.lbl_progress.TabIndex = 10;
            this.lbl_progress.Text = "Select the type of the designation status.";
            // 
            // Frm_Designations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(354, 144);
            this.Controls.Add(this.lbl_progress);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Frm_Designations";
            this.Load += new System.EventHandler(this.Frm_Designations_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.lbl_progress, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton radioBtn_all;
        private System.Windows.Forms.RadioButton radioBtn_inactive;
        private System.Windows.Forms.RadioButton radioBtn_active;
        private System.Windows.Forms.Label lbl_progress;
    }
}
