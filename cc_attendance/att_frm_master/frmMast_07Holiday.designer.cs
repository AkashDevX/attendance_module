namespace cc_attendance.att_frm_master
{
    partial class frmMast_07Holiday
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
            this.dgv_holidays = new System.Windows.Forms.DataGridView();
            this.dtpMonth = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblDiscription = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.lblMonth = new System.Windows.Forms.Label();
            this.cmbDiscription = new System.Windows.Forms.ComboBox();
            this.lblHolidayCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_holidays)).BeginInit();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(10, 13);
            this.lst_masterlist.Size = new System.Drawing.Size(168, 212);
            // 
            // groupBox1
            // 
            this.groupBox1.Size = new System.Drawing.Size(470, 48);
            this.groupBox1.Visible = false;
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(539, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgv_holidays);
            this.panel1.Controls.Add(this.cmbDiscription);
            this.panel1.Controls.Add(this.cmbCategory);
            this.panel1.Controls.Add(this.dtpMonth);
            this.panel1.Controls.Add(this.lblMonth);
            this.panel1.Controls.Add(this.txtDuration);
            this.panel1.Controls.Add(this.lblDuration);
            this.panel1.Controls.Add(this.lblDate);
            this.panel1.Controls.Add(this.lblDiscription);
            this.panel1.Controls.Add(this.lblHolidayCategory);
            this.panel1.Size = new System.Drawing.Size(542, 391);
            this.panel1.Controls.SetChildIndex(this.lblHolidayCategory, 0);
            this.panel1.Controls.SetChildIndex(this.lblDiscription, 0);
            this.panel1.Controls.SetChildIndex(this.lblDate, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.lblDuration, 0);
            this.panel1.Controls.SetChildIndex(this.txtDuration, 0);
            this.panel1.Controls.SetChildIndex(this.lblMonth, 0);
            this.panel1.Controls.SetChildIndex(this.dtpMonth, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.cmbCategory, 0);
            this.panel1.Controls.SetChildIndex(this.cmbDiscription, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.dgv_holidays, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(438, 357);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(332, 357);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(226, 357);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(120, 357);
            // 
            // dgv_holidays
            // 
            this.dgv_holidays.BackgroundColor = System.Drawing.Color.Ivory;
            this.dgv_holidays.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_holidays.Location = new System.Drawing.Point(16, 27);
            this.dgv_holidays.Name = "dgv_holidays";
            this.dgv_holidays.Size = new System.Drawing.Size(499, 205);
            this.dgv_holidays.TabIndex = 19;
            // 
            // dtpMonth
            // 
            this.dtpMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMonth.Location = new System.Drawing.Point(95, 247);
            this.dtpMonth.Name = "dtpMonth";
            this.dtpMonth.Size = new System.Drawing.Size(150, 20);
            this.dtpMonth.TabIndex = 20;
            this.dtpMonth.Value = new System.DateTime(2010, 3, 16, 0, 0, 0, 0);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(15, 250);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(79, 14);
            this.lblDate.TabIndex = 22;
            this.lblDate.Text = "Select the date";
            // 
            // lblDiscription
            // 
            this.lblDiscription.AutoSize = true;
            this.lblDiscription.Location = new System.Drawing.Point(15, 287);
            this.lblDiscription.Name = "lblDiscription";
            this.lblDiscription.Size = new System.Drawing.Size(57, 14);
            this.lblDiscription.TabIndex = 27;
            this.lblDiscription.Text = "Discription";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(259, 250);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(47, 14);
            this.lblDuration.TabIndex = 28;
            this.lblDuration.Text = "Duration";
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(315, 247);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(45, 20);
            this.txtDuration.TabIndex = 29;
            this.txtDuration.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDuration_KeyPress);
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Location = new System.Drawing.Point(10, 10);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(0, 14);
            this.lblMonth.TabIndex = 31;
            // 
            // cmbDiscription
            // 
            this.cmbDiscription.Enabled = false;
            this.cmbDiscription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDiscription.FormattingEnabled = true;
            this.cmbDiscription.Location = new System.Drawing.Point(95, 284);
            this.cmbDiscription.Name = "cmbDiscription";
            this.cmbDiscription.Size = new System.Drawing.Size(320, 22);
            this.cmbDiscription.TabIndex = 32;
            // 
            // lblHolidayCategory
            // 
            this.lblHolidayCategory.AutoSize = true;
            this.lblHolidayCategory.Location = new System.Drawing.Point(15, 317);
            this.lblHolidayCategory.Name = "lblHolidayCategory";
            this.lblHolidayCategory.Size = new System.Drawing.Size(51, 14);
            this.lblHolidayCategory.TabIndex = 27;
            this.lblHolidayCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            this.cmbCategory.Enabled = false;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(95, 314);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(320, 22);
            this.cmbCategory.TabIndex = 32;
            // 
            // frmMast_07Holiday
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(539, 450);
            this.Name = "frmMast_07Holiday";
            this.Text = "Holiday Calander";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_holidays)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_holidays;
        private System.Windows.Forms.DateTimePicker dtpMonth;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblDiscription;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.ComboBox cmbDiscription;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblHolidayCategory;


    }
}