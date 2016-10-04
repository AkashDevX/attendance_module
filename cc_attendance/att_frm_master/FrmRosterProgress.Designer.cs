namespace cc_attendance.att_frm_master
{
    partial class FrmRosterProgress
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRosterProgress));
            this.progRost = new System.Windows.Forms.ProgressBar();
            this.grpWait = new System.Windows.Forms.GroupBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.grpWait.SuspendLayout();
            this.SuspendLayout();
            // 
            // progRost
            // 
            this.progRost.Location = new System.Drawing.Point(22, 87);
            this.progRost.Name = "progRost";
            this.progRost.Size = new System.Drawing.Size(297, 17);
            this.progRost.TabIndex = 17;
            // 
            // grpWait
            // 
            this.grpWait.Controls.Add(this.progRost);
            this.grpWait.Controls.Add(this.lblMessage);
            this.grpWait.Location = new System.Drawing.Point(7, 8);
            this.grpWait.Name = "grpWait";
            this.grpWait.Size = new System.Drawing.Size(360, 132);
            this.grpWait.TabIndex = 16;
            this.grpWait.TabStop = false;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(18, 25);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(61, 13);
            this.lblMessage.TabIndex = 16;
            this.lblMessage.Text = "Please wait";
            // 
            // FrmRosterProgress
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(375, 148);
            this.ControlBox = false;
            this.Controls.Add(this.grpWait);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRosterProgress";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Processing";
            this.TopMost = true;
            this.grpWait.ResumeLayout(false);
            this.grpWait.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpWait;
        public System.Windows.Forms.ProgressBar progRost;
        public System.Windows.Forms.Label lblMessage;
    }
}