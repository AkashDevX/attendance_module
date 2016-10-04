namespace cc_attendance.att_frm_reports
{
    partial class frm_abncount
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
            this.dtp_to = new System.Windows.Forms.DateTimePicker();
            this.dtp_from = new System.Windows.Forms.DateTimePicker();
            this.cmb_dep = new System.Windows.Forms.ComboBox();
            this.cmb_comp = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_from = new System.Windows.Forms.Label();
            this.lbl_to = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_vwreport
            // 
            this.btn_vwreport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            // 
            // btn_reset
            // 
            this.btn_reset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            // 
            // btn_exit
            // 
            this.btn_exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            // 
            // dtp_to
            // 
            this.dtp_to.Location = new System.Drawing.Point(173, 142);
            this.dtp_to.Name = "dtp_to";
            this.dtp_to.Size = new System.Drawing.Size(212, 20);
            this.dtp_to.TabIndex = 23;
            // 
            // dtp_from
            // 
            this.dtp_from.Location = new System.Drawing.Point(173, 113);
            this.dtp_from.Name = "dtp_from";
            this.dtp_from.Size = new System.Drawing.Size(212, 20);
            this.dtp_from.TabIndex = 22;
            // 
            // cmb_dep
            // 
            this.cmb_dep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_dep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_dep.FormattingEnabled = true;
            this.cmb_dep.Location = new System.Drawing.Point(173, 69);
            this.cmb_dep.Name = "cmb_dep";
            this.cmb_dep.Size = new System.Drawing.Size(212, 21);
            this.cmb_dep.TabIndex = 27;
            // 
            // cmb_comp
            // 
            this.cmb_comp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_comp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_comp.FormattingEnabled = true;
            this.cmb_comp.Location = new System.Drawing.Point(173, 40);
            this.cmb_comp.Name = "cmb_comp";
            this.cmb_comp.Size = new System.Drawing.Size(212, 21);
            this.cmb_comp.TabIndex = 26;
            this.cmb_comp.SelectedIndexChanged += new System.EventHandler(this.cmb_comp_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(80, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 25;
            this.label6.Text = "Company";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(80, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Department";
            // 
            // lbl_from
            // 
            this.lbl_from.AutoSize = true;
            this.lbl_from.Location = new System.Drawing.Point(80, 120);
            this.lbl_from.Name = "lbl_from";
            this.lbl_from.Size = new System.Drawing.Size(30, 13);
            this.lbl_from.TabIndex = 25;
            this.lbl_from.Text = "From";
            // 
            // lbl_to
            // 
            this.lbl_to.AutoSize = true;
            this.lbl_to.Location = new System.Drawing.Point(80, 146);
            this.lbl_to.Name = "lbl_to";
            this.lbl_to.Size = new System.Drawing.Size(20, 13);
            this.lbl_to.TabIndex = 25;
            this.lbl_to.Text = "To";
            // 
            // frm_abncount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(458, 239);
            this.Controls.Add(this.cmb_dep);
            this.Controls.Add(this.cmb_comp);
            this.Controls.Add(this.lbl_to);
            this.Controls.Add(this.lbl_from);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtp_to);
            this.Controls.Add(this.dtp_from);
            this.Name = "frm_abncount";
            this.Load += new System.EventHandler(this.frm_abncount_Load);
            this.Controls.SetChildIndex(this.btn_vwreport, 0);
            this.Controls.SetChildIndex(this.btn_reset, 0);
            this.Controls.SetChildIndex(this.btn_exit, 0);
            this.Controls.SetChildIndex(this.dtp_from, 0);
            this.Controls.SetChildIndex(this.dtp_to, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.lbl_from, 0);
            this.Controls.SetChildIndex(this.lbl_to, 0);
            this.Controls.SetChildIndex(this.cmb_comp, 0);
            this.Controls.SetChildIndex(this.cmb_dep, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtp_to;
        private System.Windows.Forms.DateTimePicker dtp_from;
        private System.Windows.Forms.ComboBox cmb_dep;
        private System.Windows.Forms.ComboBox cmb_comp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_from;
        private System.Windows.Forms.Label lbl_to;
    }
}
