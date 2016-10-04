namespace DB_Initializer
{
    partial class Frm_Dependancies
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lst_raw = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader19 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tp_progress = new System.Windows.Forms.ProgressBar();
            this.tb_lb_loder = new System.Windows.Forms.Label();
            this.btn_del = new System.Windows.Forms.Button();
            this.btn_sel_all = new System.Windows.Forms.Button();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.lbl_itemCount = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(11, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(876, 407);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lst_raw);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(868, 381);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Attendance data";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lst_raw
            // 
            this.lst_raw.CheckBoxes = true;
            this.lst_raw.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader19,
            this.columnHeader7});
            this.lst_raw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lst_raw.FullRowSelect = true;
            this.lst_raw.GridLines = true;
            this.lst_raw.Location = new System.Drawing.Point(3, 3);
            this.lst_raw.Name = "lst_raw";
            this.lst_raw.Size = new System.Drawing.Size(862, 375);
            this.lst_raw.TabIndex = 0;
            this.lst_raw.UseCompatibleStateImageBehavior = false;
            this.lst_raw.View = System.Windows.Forms.View.Details;
            this.lst_raw.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.lst_raw_ItemCheck);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Emp No";
            this.columnHeader1.Width = 104;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Clock In Date";
            this.columnHeader2.Width = 103;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Clock In Time";
            this.columnHeader3.Width = 95;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Clock Out date";
            this.columnHeader4.Width = 114;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Clock Out Time";
            this.columnHeader5.Width = 101;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Status";
            this.columnHeader6.Width = 115;
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "Download ID";
            this.columnHeader19.Width = 122;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Sequence No";
            this.columnHeader7.Width = 101;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(493, 422);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "3 = Processed";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(342, 422);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "2 = Confirmed Not Processed";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Green;
            this.label2.Location = new System.Drawing.Point(198, 422);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "1 = Analyzed Not Confirmed";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Green;
            this.label1.Location = new System.Drawing.Point(59, 422);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "0 = Download Not Analyze";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(8, 422);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Status: ";
            // 
            // tp_progress
            // 
            this.tp_progress.Location = new System.Drawing.Point(2, 454);
            this.tp_progress.Name = "tp_progress";
            this.tp_progress.Size = new System.Drawing.Size(236, 15);
            this.tp_progress.TabIndex = 10;
            // 
            // tb_lb_loder
            // 
            this.tb_lb_loder.AutoSize = true;
            this.tb_lb_loder.ForeColor = System.Drawing.Color.Black;
            this.tb_lb_loder.Location = new System.Drawing.Point(244, 454);
            this.tb_lb_loder.Name = "tb_lb_loder";
            this.tb_lb_loder.Size = new System.Drawing.Size(0, 13);
            this.tb_lb_loder.TabIndex = 11;
            // 
            // btn_del
            // 
            this.btn_del.Location = new System.Drawing.Point(630, 425);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(95, 23);
            this.btn_del.TabIndex = 14;
            this.btn_del.Text = "Delete Selected";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // btn_sel_all
            // 
            this.btn_sel_all.Location = new System.Drawing.Point(731, 425);
            this.btn_sel_all.Name = "btn_sel_all";
            this.btn_sel_all.Size = new System.Drawing.Size(75, 23);
            this.btn_sel_all.TabIndex = 13;
            this.btn_sel_all.Text = "Select All";
            this.btn_sel_all.UseVisualStyleBackColor = true;
            this.btn_sel_all.Click += new System.EventHandler(this.btn_sel_all_Click);
            // 
            // btn_Exit
            // 
            this.btn_Exit.Location = new System.Drawing.Point(812, 425);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(75, 23);
            this.btn_Exit.TabIndex = 12;
            this.btn_Exit.Text = "&Exit";
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // lbl_itemCount
            // 
            this.lbl_itemCount.AutoSize = true;
            this.lbl_itemCount.Location = new System.Drawing.Point(377, 454);
            this.lbl_itemCount.Name = "lbl_itemCount";
            this.lbl_itemCount.Size = new System.Drawing.Size(0, 13);
            this.lbl_itemCount.TabIndex = 15;
            // 
            // Frm_Dependancies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(896, 472);
            this.Controls.Add(this.lbl_itemCount);
            this.Controls.Add(this.btn_del);
            this.Controls.Add(this.btn_sel_all);
            this.Controls.Add(this.btn_Exit);
            this.Controls.Add(this.tb_lb_loder);
            this.Controls.Add(this.tp_progress);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Frm_Dependancies";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dependancies";
            this.Load += new System.EventHandler(this.Frm_Dependancies_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_Dependancies_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ListView lst_raw;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ColumnHeader columnHeader19;
        private System.Windows.Forms.ProgressBar tp_progress;
        private System.Windows.Forms.Label tb_lb_loder;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.Button btn_sel_all;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Label lbl_itemCount;

    }
}