namespace cc_attendance.att_frm_trnxn
{
    partial class frm_summerizeData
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
            this.dgvSumUser = new System.Windows.Forms.DataGridView();
            this.btn_viewRec = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.dtp_endDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtp_startDate = new System.Windows.Forms.DateTimePicker();
            this.cmb_cat = new System.Windows.Forms.ComboBox();
            this.selall = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSumUser)).BeginInit();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(12, 15);
            this.lst_masterlist.Size = new System.Drawing.Size(336, 464);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(604, 0);
            this.groupBox1.Size = new System.Drawing.Size(12, 11);
            this.groupBox1.Visible = false;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(495, 19);
            this.btnSearch.Size = new System.Drawing.Size(75, 30);
            // 
            // txtSrchCode
            // 
            this.txtSrchCode.Location = new System.Drawing.Point(75, 19);
            this.txtSrchCode.Size = new System.Drawing.Size(112, 22);
            // 
            // txtSrchDesc
            // 
            this.txtSrchDesc.Location = new System.Drawing.Point(299, 19);
            this.txtSrchDesc.Size = new System.Drawing.Size(186, 22);
            // 
            // lblSrchDesc
            // 
            this.lblSrchDesc.Location = new System.Drawing.Point(205, 19);
            this.lblSrchDesc.Size = new System.Drawing.Size(93, 19);
            // 
            // lblSrchCode
            // 
            this.lblSrchCode.Location = new System.Drawing.Point(9, 19);
            this.lblSrchCode.Size = new System.Drawing.Size(56, 19);
            // 
            // toolBar1
            // 
            this.toolBar1.AutoSize = false;
            this.toolBar1.ButtonSize = new System.Drawing.Size(0, 35);
            this.toolBar1.Size = new System.Drawing.Size(830, 48);
            this.toolBar1.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.selall);
            this.panel1.Controls.Add(this.dgvSumUser);
            this.panel1.Size = new System.Drawing.Size(825, 554);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.dgvSumUser, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            this.panel1.Controls.SetChildIndex(this.selall, 0);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(705, 514);
            this.btnExit.Size = new System.Drawing.Size(112, 30);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(583, 514);
            this.btnCancel.Size = new System.Drawing.Size(112, 30);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(461, 514);
            this.btnPrint.Size = new System.Drawing.Size(112, 30);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(319, 514);
            this.btnSave.Size = new System.Drawing.Size(132, 30);
            this.btnSave.Text = "&Summarize";
            // 
            // dgvSumUser
            // 
            this.dgvSumUser.AllowUserToAddRows = false;
            this.dgvSumUser.AllowUserToDeleteRows = false;
            this.dgvSumUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSumUser.Location = new System.Drawing.Point(12, 19);
            this.dgvSumUser.Name = "dgvSumUser";
            this.dgvSumUser.Size = new System.Drawing.Size(804, 469);
            this.dgvSumUser.TabIndex = 19;
            // 
            // btn_viewRec
            // 
            this.btn_viewRec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_viewRec.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_viewRec.Location = new System.Drawing.Point(734, 13);
            this.btn_viewRec.Name = "btn_viewRec";
            this.btn_viewRec.Size = new System.Drawing.Size(84, 26);
            this.btn_viewRec.TabIndex = 31;
            this.btn_viewRec.Text = "View";
            this.btn_viewRec.UseVisualStyleBackColor = true;
            this.btn_viewRec.Click += new System.EventHandler(this.btn_viewRec_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(15, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 14);
            this.label8.TabIndex = 35;
            this.label8.Text = "Start Date";
            // 
            // dtp_endDate
            // 
            this.dtp_endDate.CustomFormat = "dd MMMM yyyy";
            this.dtp_endDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_endDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_endDate.Location = new System.Drawing.Point(340, 14);
            this.dtp_endDate.Name = "dtp_endDate";
            this.dtp_endDate.Size = new System.Drawing.Size(170, 20);
            this.dtp_endDate.TabIndex = 33;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(284, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 14);
            this.label2.TabIndex = 34;
            this.label2.Text = "End Date";
            // 
            // dtp_startDate
            // 
            this.dtp_startDate.CustomFormat = "dd MMMM yyyy";
            this.dtp_startDate.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_startDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_startDate.Location = new System.Drawing.Point(97, 13);
            this.dtp_startDate.Name = "dtp_startDate";
            this.dtp_startDate.Size = new System.Drawing.Size(183, 20);
            this.dtp_startDate.TabIndex = 32;
            // 
            // cmb_cat
            // 
            this.cmb_cat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_cat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_cat.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_cat.FormattingEnabled = true;
            this.cmb_cat.Location = new System.Drawing.Point(516, 14);
            this.cmb_cat.Name = "cmb_cat";
            this.cmb_cat.Size = new System.Drawing.Size(212, 22);
            this.cmb_cat.TabIndex = 36;
            // 
            // selall
            // 
            this.selall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.selall.Location = new System.Drawing.Point(12, 507);
            this.selall.Name = "selall";
            this.selall.Size = new System.Drawing.Size(118, 30);
            this.selall.TabIndex = 32;
            this.selall.Text = "Select &All";
            this.selall.UseVisualStyleBackColor = true;
            this.selall.Click += new System.EventHandler(this.selall_Click);
            // 
            // frm_summerizeData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(830, 624);
            this.Controls.Add(this.cmb_cat);
            this.Controls.Add(this.btn_viewRec);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtp_endDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtp_startDate);
            this.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frm_summerizeData";
            this.Text = "Summerize Attendance Data";
            this.Load += new System.EventHandler(this.frm_summerizeData_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.toolBar1, 0);
            this.Controls.SetChildIndex(this.dtp_startDate, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.dtp_endDate, 0);
            this.Controls.SetChildIndex(this.label8, 0);
            this.Controls.SetChildIndex(this.btn_viewRec, 0);
            this.Controls.SetChildIndex(this.cmb_cat, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSumUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSumUser;
        private System.Windows.Forms.Button btn_viewRec;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtp_endDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtp_startDate;
        private System.Windows.Forms.ComboBox cmb_cat;
        private System.Windows.Forms.Button selall;

    }
}