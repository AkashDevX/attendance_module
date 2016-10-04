namespace cc_attendance.att_frm_master
{
    partial class frm_shiftsforjobs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_shiftsforjobs));
            this.txt_jobcat = new System.Windows.Forms.TextBox();
            this.Dg_shifts_in_job = new System.Windows.Forms.DataGridView();
            this.DgComCol_Shift_name = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgtxt_Shift_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_jobcat = new System.Windows.Forms.Label();
            this.selShift = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dg_shifts_in_job)).BeginInit();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(8, 3);
            this.lst_masterlist.Size = new System.Drawing.Size(170, 142);
            // 
            // groupBox1
            // 
            this.groupBox1.Size = new System.Drawing.Size(497, 48);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(516, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.selShift);
            this.panel1.Controls.Add(this.txt_jobcat);
            this.panel1.Controls.Add(this.lbl_jobcat);
            this.panel1.Controls.Add(this.Dg_shifts_in_job);
            this.panel1.Size = new System.Drawing.Size(511, 232);
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            this.panel1.Controls.SetChildIndex(this.Dg_shifts_in_job, 0);
            this.panel1.Controls.SetChildIndex(this.lbl_jobcat, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.txt_jobcat, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.selShift, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(407, 198);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(301, 198);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(195, 198);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(89, 198);
            // 
            // txt_jobcat
            // 
            this.txt_jobcat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_jobcat.Location = new System.Drawing.Point(89, 105);
            this.txt_jobcat.Name = "txt_jobcat";
            this.txt_jobcat.ReadOnly = true;
            this.txt_jobcat.Size = new System.Drawing.Size(100, 20);
            this.txt_jobcat.TabIndex = 19;
            // 
            // Dg_shifts_in_job
            // 
            this.Dg_shifts_in_job.BackgroundColor = System.Drawing.Color.Ivory;
            this.Dg_shifts_in_job.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Dg_shifts_in_job.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Dg_shifts_in_job.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.Dg_shifts_in_job.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dg_shifts_in_job.ColumnHeadersVisible = false;
            this.Dg_shifts_in_job.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DgComCol_Shift_name,
            this.dgtxt_Shift_id});
            this.Dg_shifts_in_job.Location = new System.Drawing.Point(301, 105);
            this.Dg_shifts_in_job.Name = "Dg_shifts_in_job";
            this.Dg_shifts_in_job.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Dg_shifts_in_job.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Dg_shifts_in_job.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.Dg_shifts_in_job.Size = new System.Drawing.Size(190, 79);
            this.Dg_shifts_in_job.TabIndex = 20;
            // 
            // DgComCol_Shift_name
            // 
            this.DgComCol_Shift_name.HeaderText = "Shift_name";
            this.DgComCol_Shift_name.Name = "DgComCol_Shift_name";
            // 
            // dgtxt_Shift_id
            // 
            this.dgtxt_Shift_id.HeaderText = "Shift_id";
            this.dgtxt_Shift_id.Name = "dgtxt_Shift_id";
            this.dgtxt_Shift_id.Visible = false;
            // 
            // lbl_jobcat
            // 
            this.lbl_jobcat.AutoSize = true;
            this.lbl_jobcat.Location = new System.Drawing.Point(10, 108);
            this.lbl_jobcat.Name = "lbl_jobcat";
            this.lbl_jobcat.Size = new System.Drawing.Size(71, 14);
            this.lbl_jobcat.TabIndex = 21;
            this.lbl_jobcat.Text = "Job Catagory";
            // 
            // selShift
            // 
            this.selShift.AutoSize = true;
            this.selShift.Location = new System.Drawing.Point(236, 108);
            this.selShift.Name = "selShift";
            this.selShift.Size = new System.Drawing.Size(62, 14);
            this.selShift.TabIndex = 22;
            this.selShift.Text = "Select Shift";
            this.selShift.Visible = false;
            // 
            // frm_shiftsforjobs
            // 
            this.ClientSize = new System.Drawing.Size(516, 296);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_shiftsforjobs";
            this.Text = "Shift for Jobs";
            this.Load += new System.EventHandler(this.frm_shiftsforjobs_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dg_shifts_in_job)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_jobcat;
        private System.Windows.Forms.DataGridView Dg_shifts_in_job;
        private System.Windows.Forms.Label lbl_jobcat;
        private System.Windows.Forms.DataGridViewComboBoxColumn DgComCol_Shift_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgtxt_Shift_id;
        private System.Windows.Forms.Label selShift;
    }
}
