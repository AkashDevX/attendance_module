namespace cc_attendance.att_frm_trnxn
{
    partial class frm_confm_att_bysel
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgv_down = new System.Windows.Forms.DataGridView();
            this.lbl_jbcat = new System.Windows.Forms.Label();
            this.cmb_srchfr = new System.Windows.Forms.ComboBox();
            this.lbl_to = new System.Windows.Forms.Label();
            this.lbl_dtfrom = new System.Windows.Forms.Label();
            this.dtp_to = new System.Windows.Forms.DateTimePicker();
            this.dtp_from = new System.Windows.Forms.DateTimePicker();
            this.btn_confirm = new System.Windows.Forms.Button();
            this.btn_exit = new System.Windows.Forms.Button();
            this.btn_selall = new System.Windows.Forms.Button();
            this.btn_reset = new System.Windows.Forms.Button();
            this.btn_search = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_down)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_down
            // 
            this.dgv_down.AllowUserToAddRows = false;
            this.dgv_down.AllowUserToDeleteRows = false;
            this.dgv_down.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_down.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgv_down.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_down.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_down.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_down.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_down.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_down.Location = new System.Drawing.Point(32, 119);
            this.dgv_down.Name = "dgv_down";
            this.dgv_down.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_down.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_down.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_down.Size = new System.Drawing.Size(684, 366);
            this.dgv_down.TabIndex = 1;
            // 
            // lbl_jbcat
            // 
            this.lbl_jbcat.AutoSize = true;
            this.lbl_jbcat.Location = new System.Drawing.Point(379, 35);
            this.lbl_jbcat.Name = "lbl_jbcat";
            this.lbl_jbcat.Size = new System.Drawing.Size(56, 13);
            this.lbl_jbcat.TabIndex = 45;
            this.lbl_jbcat.Text = "Search for";
            // 
            // cmb_srchfr
            // 
            this.cmb_srchfr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_srchfr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_srchfr.FormattingEnabled = true;
            this.cmb_srchfr.Location = new System.Drawing.Point(456, 32);
            this.cmb_srchfr.Name = "cmb_srchfr";
            this.cmb_srchfr.Size = new System.Drawing.Size(260, 21);
            this.cmb_srchfr.TabIndex = 44;
            this.cmb_srchfr.SelectedIndexChanged += new System.EventHandler(this.cmb_srchfr_SelectedIndexChanged);
            // 
            // lbl_to
            // 
            this.lbl_to.AutoSize = true;
            this.lbl_to.Location = new System.Drawing.Point(48, 65);
            this.lbl_to.Name = "lbl_to";
            this.lbl_to.Size = new System.Drawing.Size(20, 13);
            this.lbl_to.TabIndex = 43;
            this.lbl_to.Text = "To";
            this.lbl_to.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_dtfrom
            // 
            this.lbl_dtfrom.AutoSize = true;
            this.lbl_dtfrom.Location = new System.Drawing.Point(48, 37);
            this.lbl_dtfrom.Name = "lbl_dtfrom";
            this.lbl_dtfrom.Size = new System.Drawing.Size(30, 13);
            this.lbl_dtfrom.TabIndex = 42;
            this.lbl_dtfrom.Text = "From";
            this.lbl_dtfrom.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dtp_to
            // 
            this.dtp_to.Location = new System.Drawing.Point(84, 61);
            this.dtp_to.Name = "dtp_to";
            this.dtp_to.Size = new System.Drawing.Size(273, 20);
            this.dtp_to.TabIndex = 38;
            // 
            // dtp_from
            // 
            this.dtp_from.Location = new System.Drawing.Point(84, 33);
            this.dtp_from.Name = "dtp_from";
            this.dtp_from.Size = new System.Drawing.Size(273, 20);
            this.dtp_from.TabIndex = 37;
            // 
            // btn_confirm
            // 
            this.btn_confirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_confirm.Location = new System.Drawing.Point(425, 499);
            this.btn_confirm.Name = "btn_confirm";
            this.btn_confirm.Size = new System.Drawing.Size(93, 25);
            this.btn_confirm.TabIndex = 47;
            this.btn_confirm.Text = "&Confirm";
            this.btn_confirm.UseVisualStyleBackColor = true;
            this.btn_confirm.Click += new System.EventHandler(this.btn_confirm_Click);
            // 
            // btn_exit
            // 
            this.btn_exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_exit.Location = new System.Drawing.Point(623, 499);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(93, 25);
            this.btn_exit.TabIndex = 47;
            this.btn_exit.Text = "E&xit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // btn_selall
            // 
            this.btn_selall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_selall.Location = new System.Drawing.Point(324, 499);
            this.btn_selall.Name = "btn_selall";
            this.btn_selall.Size = new System.Drawing.Size(93, 25);
            this.btn_selall.TabIndex = 47;
            this.btn_selall.Text = "&Select All";
            this.btn_selall.UseVisualStyleBackColor = true;
            this.btn_selall.Click += new System.EventHandler(this.btn_selall_Click);
            // 
            // btn_reset
            // 
            this.btn_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_reset.Location = new System.Drawing.Point(524, 499);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(93, 25);
            this.btn_reset.TabIndex = 47;
            this.btn_reset.Text = "&Re-set";
            this.btn_reset.UseVisualStyleBackColor = true;
            // 
            // btn_search
            // 
            this.btn_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_search.Location = new System.Drawing.Point(623, 65);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(93, 25);
            this.btn_search.TabIndex = 47;
            this.btn_search.Text = "Sea&rch";
            this.btn_search.UseVisualStyleBackColor = true;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // frm_confm_att_bysel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(749, 538);
            this.Controls.Add(this.btn_search);
            this.Controls.Add(this.btn_selall);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.btn_reset);
            this.Controls.Add(this.btn_confirm);
            this.Controls.Add(this.lbl_jbcat);
            this.Controls.Add(this.cmb_srchfr);
            this.Controls.Add(this.lbl_to);
            this.Controls.Add(this.lbl_dtfrom);
            this.Controls.Add(this.dtp_to);
            this.Controls.Add(this.dtp_from);
            this.Controls.Add(this.dgv_down);
            this.Name = "frm_confm_att_bysel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Confirm Attendance Records";
            this.Load += new System.EventHandler(this.frm_confm_att_bysel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_down)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_down;
        private System.Windows.Forms.Label lbl_jbcat;
        private System.Windows.Forms.ComboBox cmb_srchfr;
        private System.Windows.Forms.Label lbl_to;
        private System.Windows.Forms.Label lbl_dtfrom;
        private System.Windows.Forms.DateTimePicker dtp_to;
        private System.Windows.Forms.DateTimePicker dtp_from;
        private System.Windows.Forms.Button btn_confirm;
        private System.Windows.Forms.Button btn_exit;
        private System.Windows.Forms.Button btn_selall;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.Button btn_search;
    }
}