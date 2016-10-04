namespace cc_attendance.att_frm_master
{
    partial class FrmRosterViewer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRosterViewer));
            this.lstRosterView = new System.Windows.Forms.ListView();
            this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader9 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader10 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader11 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_refsh = new System.Windows.Forms.Button();
            this.btn_process = new System.Windows.Forms.Button();
            this.btn_slctAll = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstRosterView
            // 
            this.lstRosterView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader1,
            this.columnHeader3});
            this.lstRosterView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstRosterView.FullRowSelect = true;
            this.lstRosterView.GridLines = true;
            this.lstRosterView.Location = new System.Drawing.Point(0, 0);
            this.lstRosterView.Name = "lstRosterView";
            this.lstRosterView.Size = new System.Drawing.Size(1113, 521);
            this.lstRosterView.TabIndex = 1;
            this.lstRosterView.UseCompatibleStateImageBehavior = false;
            this.lstRosterView.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Employee ID";
            this.columnHeader8.Width = 94;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Epf No";
            this.columnHeader9.Width = 87;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Employee Name";
            this.columnHeader10.Width = 295;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Applied Work Rule";
            this.columnHeader11.Width = 145;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Start Time";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "End Time";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Window;
            this.groupBox1.Controls.Add(this.btn_refsh);
            this.groupBox1.Controls.Add(this.btn_process);
            this.groupBox1.Controls.Add(this.btn_slctAll);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Location = new System.Drawing.Point(781, 386);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(297, 104);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // btn_refsh
            // 
            this.btn_refsh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_refsh.Location = new System.Drawing.Point(17, 55);
            this.btn_refsh.Name = "btn_refsh";
            this.btn_refsh.Size = new System.Drawing.Size(261, 24);
            this.btn_refsh.TabIndex = 6;
            this.btn_refsh.Text = "Refresh";
            this.btn_refsh.UseVisualStyleBackColor = true;
            this.btn_refsh.Click += new System.EventHandler(this.btn_refsh_Click);
            // 
            // btn_process
            // 
            this.btn_process.Image = ((System.Drawing.Image)(resources.GetObject("btn_process.Image")));
            this.btn_process.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_process.Location = new System.Drawing.Point(106, 22);
            this.btn_process.Name = "btn_process";
            this.btn_process.Size = new System.Drawing.Size(83, 27);
            this.btn_process.TabIndex = 5;
            this.btn_process.Text = "Process";
            this.btn_process.UseVisualStyleBackColor = true;
            this.btn_process.Click += new System.EventHandler(this.btn_process_Click);
            // 
            // btn_slctAll
            // 
            this.btn_slctAll.Image = ((System.Drawing.Image)(resources.GetObject("btn_slctAll.Image")));
            this.btn_slctAll.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_slctAll.Location = new System.Drawing.Point(17, 22);
            this.btn_slctAll.Name = "btn_slctAll";
            this.btn_slctAll.Size = new System.Drawing.Size(83, 27);
            this.btn_slctAll.TabIndex = 2;
            this.btn_slctAll.Text = "Select All";
            this.btn_slctAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_slctAll.UseVisualStyleBackColor = true;
            this.btn_slctAll.Click += new System.EventHandler(this.btn_slctAll_Click);
            // 
            // button2
            // 
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(195, 22);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(83, 27);
            this.button2.TabIndex = 3;
            this.button2.Text = "Delete";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FrmRosterViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 521);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lstRosterView);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FrmRosterViewer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Roster Viewer";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        public System.Windows.Forms.ListView lstRosterView;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Button btn_slctAll;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_process;
        private System.Windows.Forms.Button btn_refsh;
    }
}