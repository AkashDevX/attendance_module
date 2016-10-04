namespace DB_Initializer
{
    partial class Frm_Initializer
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
            this.components = new System.ComponentModel.Container();
            this.lst_downIds = new System.Windows.Forms.ListView();
            this.com_downId = new System.Windows.Forms.ColumnHeader();
            this.com_downdate = new System.Windows.Forms.ColumnHeader();
            this.com_macid = new System.Windows.Forms.ColumnHeader();
            this.col_totRec = new System.Windows.Forms.ColumnHeader();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.cont_menu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.con_checkDep = new System.Windows.Forms.ToolStripMenuItem();
            this.cont_dele_selct = new System.Windows.Forms.ToolStripMenuItem();
            this.con_tp_copyHeader = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tp_progress = new System.Windows.Forms.ToolStripProgressBar();
            this.lbl_process = new System.Windows.Forms.ToolStripStatusLabel();
            this.tp_lbl_proc = new System.Windows.Forms.ToolStripStatusLabel();
            this.tp_lb_loder = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl_itemCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.btn_refresh = new System.Windows.Forms.Button();
            this.btn_sel_all = new System.Windows.Forms.Button();
            this.btn_del = new System.Windows.Forms.Button();
            this.dtp_from = new System.Windows.Forms.DateTimePicker();
            this.dtp_to = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmb_mac = new System.Windows.Forms.ComboBox();
            this.btn_filter = new System.Windows.Forms.Button();
            this.btn_reset = new System.Windows.Forms.Button();
            this.cont_menu.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lst_downIds
            // 
            this.lst_downIds.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lst_downIds.CheckBoxes = true;
            this.lst_downIds.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.com_downId,
            this.com_downdate,
            this.com_macid,
            this.col_totRec,
            this.columnHeader1});
            this.lst_downIds.ContextMenuStrip = this.cont_menu;
            this.lst_downIds.FullRowSelect = true;
            this.lst_downIds.GridLines = true;
            this.lst_downIds.Location = new System.Drawing.Point(0, 35);
            this.lst_downIds.Name = "lst_downIds";
            this.lst_downIds.Size = new System.Drawing.Size(731, 392);
            this.lst_downIds.TabIndex = 0;
            this.lst_downIds.UseCompatibleStateImageBehavior = false;
            this.lst_downIds.View = System.Windows.Forms.View.Details;
            this.lst_downIds.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.lst_downIds_ItemCheck);
            this.lst_downIds.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lst_downIds_MouseDown);
            // 
            // com_downId
            // 
            this.com_downId.Text = "Doownload ID";
            this.com_downId.Width = 126;
            // 
            // com_downdate
            // 
            this.com_downdate.Text = "Downloaded Date";
            this.com_downdate.Width = 139;
            // 
            // com_macid
            // 
            this.com_macid.Text = "Machine ID";
            this.com_macid.Width = 126;
            // 
            // col_totRec
            // 
            this.col_totRec.Text = "Total Record Count";
            this.col_totRec.Width = 123;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Has Confirm/Processed data";
            this.columnHeader1.Width = 112;
            // 
            // cont_menu
            // 
            this.cont_menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.con_checkDep,
            this.cont_dele_selct,
            this.con_tp_copyHeader});
            this.cont_menu.Name = "cont_menu";
            this.cont_menu.ShowCheckMargin = true;
            this.cont_menu.ShowImageMargin = false;
            this.cont_menu.Size = new System.Drawing.Size(216, 70);
            this.cont_menu.Text = "qqqq";
            // 
            // con_checkDep
            // 
            this.con_checkDep.Name = "con_checkDep";
            this.con_checkDep.Size = new System.Drawing.Size(215, 22);
            this.con_checkDep.Text = "Check Dependancies";
            this.con_checkDep.Click += new System.EventHandler(this.con_checkDep_Click);
            // 
            // cont_dele_selct
            // 
            this.cont_dele_selct.Name = "cont_dele_selct";
            this.cont_dele_selct.Size = new System.Drawing.Size(215, 22);
            this.cont_dele_selct.Text = "Delete Selected";
            this.cont_dele_selct.Click += new System.EventHandler(this.cont_dele_selct_Click);
            // 
            // con_tp_copyHeader
            // 
            this.con_tp_copyHeader.Name = "con_tp_copyHeader";
            this.con_tp_copyHeader.Size = new System.Drawing.Size(215, 22);
            this.con_tp_copyHeader.Text = "Copy Header To Clipboard";
            this.con_tp_copyHeader.Click += new System.EventHandler(this.con_tp_copyHeader_Click);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tp_progress,
            this.lbl_process,
            this.tp_lbl_proc,
            this.tp_lb_loder,
            this.lbl_itemCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 466);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(743, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tp_progress
            // 
            this.tp_progress.Name = "tp_progress";
            this.tp_progress.Size = new System.Drawing.Size(200, 16);
            // 
            // lbl_process
            // 
            this.lbl_process.Name = "lbl_process";
            this.lbl_process.Size = new System.Drawing.Size(0, 17);
            // 
            // tp_lbl_proc
            // 
            this.tp_lbl_proc.Name = "tp_lbl_proc";
            this.tp_lbl_proc.Size = new System.Drawing.Size(0, 17);
            // 
            // tp_lb_loder
            // 
            this.tp_lb_loder.Name = "tp_lb_loder";
            this.tp_lb_loder.Size = new System.Drawing.Size(0, 17);
            // 
            // lbl_itemCount
            // 
            this.lbl_itemCount.Name = "lbl_itemCount";
            this.lbl_itemCount.Size = new System.Drawing.Size(0, 17);
            // 
            // btn_Exit
            // 
            this.btn_Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Exit.Location = new System.Drawing.Point(656, 433);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(75, 23);
            this.btn_Exit.TabIndex = 3;
            this.btn_Exit.Text = "&Exit";
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // btn_refresh
            // 
            this.btn_refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_refresh.Location = new System.Drawing.Point(393, 433);
            this.btn_refresh.Name = "btn_refresh";
            this.btn_refresh.Size = new System.Drawing.Size(75, 23);
            this.btn_refresh.TabIndex = 5;
            this.btn_refresh.Text = "Refresh";
            this.btn_refresh.UseVisualStyleBackColor = true;
            this.btn_refresh.Click += new System.EventHandler(this.btn_refresh_Click);
            // 
            // btn_sel_all
            // 
            this.btn_sel_all.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_sel_all.Location = new System.Drawing.Point(575, 433);
            this.btn_sel_all.Name = "btn_sel_all";
            this.btn_sel_all.Size = new System.Drawing.Size(75, 23);
            this.btn_sel_all.TabIndex = 6;
            this.btn_sel_all.Text = "Select All";
            this.btn_sel_all.UseVisualStyleBackColor = true;
            this.btn_sel_all.Click += new System.EventHandler(this.btn_sel_all_Click);
            // 
            // btn_del
            // 
            this.btn_del.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_del.Location = new System.Drawing.Point(474, 433);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(95, 23);
            this.btn_del.TabIndex = 7;
            this.btn_del.Text = "Delete Selected";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // dtp_from
            // 
            this.dtp_from.CustomFormat = "yyyy MMMM dd";
            this.dtp_from.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_from.Location = new System.Drawing.Point(48, 9);
            this.dtp_from.Name = "dtp_from";
            this.dtp_from.Size = new System.Drawing.Size(130, 20);
            this.dtp_from.TabIndex = 9;
            // 
            // dtp_to
            // 
            this.dtp_to.CustomFormat = "yyyy MMMM dd";
            this.dtp_to.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_to.Location = new System.Drawing.Point(210, 10);
            this.dtp_to.Name = "dtp_to";
            this.dtp_to.Size = new System.Drawing.Size(131, 20);
            this.dtp_to.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "From";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(184, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "To";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(347, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Machine";
            // 
            // cmb_mac
            // 
            this.cmb_mac.FormattingEnabled = true;
            this.cmb_mac.Location = new System.Drawing.Point(401, 9);
            this.cmb_mac.Name = "cmb_mac";
            this.cmb_mac.Size = new System.Drawing.Size(140, 21);
            this.cmb_mac.TabIndex = 15;
            // 
            // btn_filter
            // 
            this.btn_filter.Location = new System.Drawing.Point(547, 9);
            this.btn_filter.Name = "btn_filter";
            this.btn_filter.Size = new System.Drawing.Size(62, 23);
            this.btn_filter.TabIndex = 16;
            this.btn_filter.Text = "Filter";
            this.btn_filter.UseVisualStyleBackColor = true;
            this.btn_filter.Click += new System.EventHandler(this.btn_filter_Click);
            // 
            // btn_reset
            // 
            this.btn_reset.Location = new System.Drawing.Point(611, 9);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(62, 23);
            this.btn_reset.TabIndex = 17;
            this.btn_reset.Text = "Reset";
            this.btn_reset.UseVisualStyleBackColor = true;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // Frm_Initializer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(743, 488);
            this.Controls.Add(this.btn_reset);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_filter);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmb_mac);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtp_from);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.dtp_to);
            this.Controls.Add(this.btn_del);
            this.Controls.Add(this.btn_sel_all);
            this.Controls.Add(this.btn_Exit);
            this.Controls.Add(this.lst_downIds);
            this.Controls.Add(this.btn_refresh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Frm_Initializer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Remove Duplicates";
            this.Load += new System.EventHandler(this.Frm_Initializer_Load);
            this.cont_menu.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lst_downIds;
        private System.Windows.Forms.ColumnHeader com_downId;
        private System.Windows.Forms.ColumnHeader com_downdate;
        private System.Windows.Forms.ColumnHeader com_macid;
        private System.Windows.Forms.ColumnHeader col_totRec;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripProgressBar tp_progress;
        private System.Windows.Forms.ToolStripStatusLabel lbl_process;
        private System.Windows.Forms.ToolStripStatusLabel tp_lbl_proc;
        private System.Windows.Forms.ContextMenuStrip cont_menu;
        private System.Windows.Forms.ToolStripMenuItem con_checkDep;
        private System.Windows.Forms.ToolStripMenuItem cont_dele_selct;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Button btn_refresh;
        private System.Windows.Forms.Button btn_sel_all;
        private System.Windows.Forms.ToolStripStatusLabel tp_lb_loder;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.ToolStripMenuItem con_tp_copyHeader;
        private System.Windows.Forms.ToolStripStatusLabel lbl_itemCount;
        private System.Windows.Forms.DateTimePicker dtp_from;
        private System.Windows.Forms.DateTimePicker dtp_to;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmb_mac;
        private System.Windows.Forms.Button btn_filter;
        private System.Windows.Forms.Button btn_reset;
    }
}

