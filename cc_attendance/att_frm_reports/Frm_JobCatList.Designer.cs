namespace cc_attendance.att_frm_reports
{
    partial class Frm_JobCatList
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
            this.rdoBtn_all = new System.Windows.Forms.RadioButton();
            this.rdoBtn_inactive = new System.Windows.Forms.RadioButton();
            this.rdoBtn_active = new System.Windows.Forms.RadioButton();
            this.lbl_progress = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_vwreport.Location = new System.Drawing.Point(57, 102);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_reset.Location = new System.Drawing.Point(157, 102);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_exit.Location = new System.Drawing.Point(246, 102);
            // 
            // rdoBtn_all
            // 
            this.rdoBtn_all.AutoSize = true;
            this.rdoBtn_all.Checked = true;
            this.rdoBtn_all.Location = new System.Drawing.Point(270, 9);
            this.rdoBtn_all.Name = "rdoBtn_all";
            this.rdoBtn_all.Size = new System.Drawing.Size(36, 17);
            this.rdoBtn_all.TabIndex = 11;
            this.rdoBtn_all.TabStop = true;
            this.rdoBtn_all.Text = "All";
            this.rdoBtn_all.UseVisualStyleBackColor = true;
            this.rdoBtn_all.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // rdoBtn_inactive
            // 
            this.rdoBtn_inactive.AutoSize = true;
            this.rdoBtn_inactive.Location = new System.Drawing.Point(171, 9);
            this.rdoBtn_inactive.Name = "rdoBtn_inactive";
            this.rdoBtn_inactive.Size = new System.Drawing.Size(63, 17);
            this.rdoBtn_inactive.TabIndex = 10;
            this.rdoBtn_inactive.TabStop = true;
            this.rdoBtn_inactive.Text = "Inactive";
            this.rdoBtn_inactive.UseVisualStyleBackColor = true;
            this.rdoBtn_inactive.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // rdoBtn_active
            // 
            this.rdoBtn_active.AutoSize = true;
            this.rdoBtn_active.Location = new System.Drawing.Point(80, 9);
            this.rdoBtn_active.Name = "rdoBtn_active";
            this.rdoBtn_active.Size = new System.Drawing.Size(55, 17);
            this.rdoBtn_active.TabIndex = 9;
            this.rdoBtn_active.TabStop = true;
            this.rdoBtn_active.Text = "Active";
            this.rdoBtn_active.UseVisualStyleBackColor = true;
            this.rdoBtn_active.CheckedChanged += new System.EventHandler(this.radioBtn_active_CheckedChanged);
            // 
            // lbl_progress
            // 
            this.lbl_progress.AutoSize = true;
            this.lbl_progress.Location = new System.Drawing.Point(92, 19);
            this.lbl_progress.Name = "lbl_progress";
            this.lbl_progress.Size = new System.Drawing.Size(186, 13);
            this.lbl_progress.TabIndex = 12;
            this.lbl_progress.Text = "Select the type of the category status.";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.rdoBtn_all);
            this.panel1.Controls.Add(this.rdoBtn_active);
            this.panel1.Controls.Add(this.rdoBtn_inactive);
            this.panel1.Location = new System.Drawing.Point(-6, 49);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(380, 37);
            this.panel1.TabIndex = 13;
            // 
            // Frm_JobCatList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(369, 150);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbl_progress);
            this.Name = "Frm_JobCatList";
            this.Text = "Job Category List";
            this.Load += new System.EventHandler(this.Frm_JobCatList_Load);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.Controls.SetChildIndex(this.lbl_progress, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rdoBtn_all;
        private System.Windows.Forms.RadioButton rdoBtn_inactive;
        private System.Windows.Forms.RadioButton rdoBtn_active;
        private System.Windows.Forms.Label lbl_progress;
        private System.Windows.Forms.Panel panel1;
    }
}
