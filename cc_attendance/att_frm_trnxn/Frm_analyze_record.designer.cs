namespace cc_attendance.att_frm_trnxn
{
    partial class Frm_analyze_record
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
            this.btn_exit = new System.Windows.Forms.Button();
            this.btn_analize = new System.Windows.Forms.Button();
            this.prg_bar = new System.Windows.Forms.ProgressBar();
            this.lbl_des = new System.Windows.Forms.Label();
            this.lbl_progress = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_exit
            // 
            this.btn_exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_exit.Location = new System.Drawing.Point(300, 133);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(75, 23);
            this.btn_exit.TabIndex = 0;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // btn_analize
            // 
            this.btn_analize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_analize.Location = new System.Drawing.Point(219, 133);
            this.btn_analize.Name = "btn_analize";
            this.btn_analize.Size = new System.Drawing.Size(75, 23);
            this.btn_analize.TabIndex = 0;
            this.btn_analize.Text = "Analyze";
            this.btn_analize.UseVisualStyleBackColor = true;
            this.btn_analize.Click += new System.EventHandler(this.btn_analize_Click);
            // 
            // prg_bar
            // 
            this.prg_bar.Location = new System.Drawing.Point(53, 100);
            this.prg_bar.Name = "prg_bar";
            this.prg_bar.Size = new System.Drawing.Size(322, 13);
            this.prg_bar.Step = 1;
            this.prg_bar.TabIndex = 1;
            // 
            // lbl_des
            // 
            this.lbl_des.AutoSize = true;
            this.lbl_des.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_des.Location = new System.Drawing.Point(50, 32);
            this.lbl_des.Name = "lbl_des";
            this.lbl_des.Size = new System.Drawing.Size(72, 14);
            this.lbl_des.TabIndex = 2;
            this.lbl_des.Text = "from the prog";
            // 
            // lbl_progress
            // 
            this.lbl_progress.AutoSize = true;
            this.lbl_progress.Location = new System.Drawing.Point(50, 84);
            this.lbl_progress.Name = "lbl_progress";
            this.lbl_progress.Size = new System.Drawing.Size(35, 13);
            this.lbl_progress.TabIndex = 3;
            this.lbl_progress.Text = "label1";
            // 
            // Frm_analyze_record
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(428, 159);
            this.ControlBox = false;
            this.Controls.Add(this.lbl_progress);
            this.Controls.Add(this.lbl_des);
            this.Controls.Add(this.prg_bar);
            this.Controls.Add(this.btn_analize);
            this.Controls.Add(this.btn_exit);
            this.Name = "Frm_analyze_record";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Extract Abnormalities";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_exit;
        private System.Windows.Forms.Button btn_analize;
        private System.Windows.Forms.ProgressBar prg_bar;
        private System.Windows.Forms.Label lbl_des;
        private System.Windows.Forms.Label lbl_progress;
    }
}