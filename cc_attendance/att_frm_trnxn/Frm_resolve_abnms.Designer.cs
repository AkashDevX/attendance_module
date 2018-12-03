namespace cc_attendance.att_frm_trnxn
{
    partial class Frm_resolve_abnms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_resolve_abnms));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_abtype = new System.Windows.Forms.ComboBox();
            this.cmb_empname = new System.Windows.Forms.ComboBox();
            this.dg_abnmgrid = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_clear = new System.Windows.Forms.Button();
            this.dtp_indate = new System.Windows.Forms.DateTimePicker();
            this.dtp_out = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_exit = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_outtime = new System.Windows.Forms.TextBox();
            this.txt_outdate = new System.Windows.Forms.TextBox();
            this.txt_intime = new System.Windows.Forms.TextBox();
            this.txt_indate = new System.Windows.Forms.TextBox();
            this.cmb_wrkrule = new System.Windows.Forms.ComboBox();
            this.txt_emp_name = new System.Windows.Forms.TextBox();
            this.txt_seq = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_Chn_InOut = new System.Windows.Forms.Button();
            this.btn_selall = new System.Windows.Forms.Button();
            this.btn_acpt = new System.Windows.Forms.Button();
            this.btn_ch_in = new System.Windows.Forms.Button();
            this.btn_quikad = new System.Windows.Forms.Button();
            this.btn_repro = new System.Windows.Forms.Button();
            this.btn_ins_in = new System.Windows.Forms.Button();
            this.btn_remove = new System.Windows.Forms.Button();
            this.btn_ins_out = new System.Windows.Forms.Button();
            this.btn_ch_out = new System.Windows.Forms.Button();
            this.btn_ch_rule = new System.Windows.Forms.Button();
            this.cmb_department = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_emp_ids = new System.Windows.Forms.TextBox();
            this.txt_comments = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dg_abnmgrid)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Abnormality Type";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(452, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Name";
            // 
            // cmb_abtype
            // 
            this.cmb_abtype.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_abtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_abtype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_abtype.FormattingEnabled = true;
            this.cmb_abtype.Location = new System.Drawing.Point(143, 41);
            this.cmb_abtype.Name = "cmb_abtype";
            this.cmb_abtype.Size = new System.Drawing.Size(300, 21);
            this.cmb_abtype.TabIndex = 2;
            this.cmb_abtype.SelectedIndexChanged += new System.EventHandler(this.cmb_abtype_SelectedIndexChanged);
            // 
            // cmb_empname
            // 
            this.cmb_empname.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_empname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_empname.Enabled = false;
            this.cmb_empname.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_empname.FormattingEnabled = true;
            this.cmb_empname.Location = new System.Drawing.Point(500, 41);
            this.cmb_empname.Name = "cmb_empname";
            this.cmb_empname.Size = new System.Drawing.Size(392, 21);
            this.cmb_empname.TabIndex = 3;
            this.cmb_empname.SelectedIndexChanged += new System.EventHandler(this.cmb_empname_SelectedIndexChanged);
            // 
            // dg_abnmgrid
            // 
            this.dg_abnmgrid.AllowUserToAddRows = false;
            this.dg_abnmgrid.AllowUserToDeleteRows = false;
            this.dg_abnmgrid.BackgroundColor = System.Drawing.Color.Ivory;
            this.dg_abnmgrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_abnmgrid.Location = new System.Drawing.Point(34, 130);
            this.dg_abnmgrid.Name = "dg_abnmgrid";
            this.dg_abnmgrid.Size = new System.Drawing.Size(865, 394);
            this.dg_abnmgrid.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_comments);
            this.groupBox1.Controls.Add(this.btn_clear);
            this.groupBox1.Controls.Add(this.dtp_indate);
            this.groupBox1.Controls.Add(this.dtp_out);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btn_exit);
            this.groupBox1.Controls.Add(this.btn_cancel);
            this.groupBox1.Controls.Add(this.btn_save);
            this.groupBox1.Controls.Add(this.txt_outtime);
            this.groupBox1.Controls.Add(this.txt_outdate);
            this.groupBox1.Controls.Add(this.txt_intime);
            this.groupBox1.Controls.Add(this.txt_indate);
            this.groupBox1.Controls.Add(this.cmb_wrkrule);
            this.groupBox1.Controls.Add(this.txt_emp_name);
            this.groupBox1.Controls.Add(this.txt_seq);
            this.groupBox1.Location = new System.Drawing.Point(28, 527);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(864, 108);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // btn_clear
            // 
            this.btn_clear.Enabled = false;
            this.btn_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_clear.Location = new System.Drawing.Point(700, 75);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Size = new System.Drawing.Size(75, 23);
            this.btn_clear.TabIndex = 13;
            this.btn_clear.Text = "Clear All";
            this.btn_clear.UseVisualStyleBackColor = true;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // dtp_indate
            // 
            this.dtp_indate.Enabled = false;
            this.dtp_indate.Location = new System.Drawing.Point(33, 47);
            this.dtp_indate.Name = "dtp_indate";
            this.dtp_indate.Size = new System.Drawing.Size(192, 20);
            this.dtp_indate.TabIndex = 12;
            // 
            // dtp_out
            // 
            this.dtp_out.Enabled = false;
            this.dtp_out.Location = new System.Drawing.Point(342, 46);
            this.dtp_out.Name = "dtp_out";
            this.dtp_out.Size = new System.Drawing.Size(228, 20);
            this.dtp_out.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(731, 46);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "[Time]";
            // 
            // btn_exit
            // 
            this.btn_exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_exit.Location = new System.Drawing.Point(781, 75);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(75, 23);
            this.btn_exit.TabIndex = 9;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Enabled = false;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.Location = new System.Drawing.Point(783, 44);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(75, 23);
            this.btn_cancel.TabIndex = 8;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_save
            // 
            this.btn_save.Enabled = false;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.Location = new System.Drawing.Point(619, 75);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(75, 23);
            this.btn_save.TabIndex = 7;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_outtime
            // 
            this.txt_outtime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_outtime.Location = new System.Drawing.Point(590, 46);
            this.txt_outtime.Name = "txt_outtime";
            this.txt_outtime.ReadOnly = true;
            this.txt_outtime.Size = new System.Drawing.Size(138, 20);
            this.txt_outtime.TabIndex = 6;
            this.txt_outtime.Text = "Out Time";
            this.txt_outtime.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_outtime_KeyPress);
            // 
            // txt_outdate
            // 
            this.txt_outdate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_outdate.Location = new System.Drawing.Point(168, 78);
            this.txt_outdate.Name = "txt_outdate";
            this.txt_outdate.ReadOnly = true;
            this.txt_outdate.Size = new System.Drawing.Size(168, 20);
            this.txt_outdate.TabIndex = 5;
            this.txt_outdate.Text = "Out Date";
            // 
            // txt_intime
            // 
            this.txt_intime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_intime.Location = new System.Drawing.Point(236, 47);
            this.txt_intime.Name = "txt_intime";
            this.txt_intime.ReadOnly = true;
            this.txt_intime.Size = new System.Drawing.Size(100, 20);
            this.txt_intime.TabIndex = 4;
            this.txt_intime.Text = "in time";
            this.txt_intime.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_intime_KeyPress);
            // 
            // txt_indate
            // 
            this.txt_indate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_indate.Location = new System.Drawing.Point(33, 78);
            this.txt_indate.Name = "txt_indate";
            this.txt_indate.ReadOnly = true;
            this.txt_indate.Size = new System.Drawing.Size(129, 20);
            this.txt_indate.TabIndex = 3;
            this.txt_indate.Text = "In Date";
            // 
            // cmb_wrkrule
            // 
            this.cmb_wrkrule.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_wrkrule.Enabled = false;
            this.cmb_wrkrule.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmb_wrkrule.FormattingEnabled = true;
            this.cmb_wrkrule.Location = new System.Drawing.Point(590, 21);
            this.cmb_wrkrule.Name = "cmb_wrkrule";
            this.cmb_wrkrule.Size = new System.Drawing.Size(198, 21);
            this.cmb_wrkrule.TabIndex = 2;
            // 
            // txt_emp_name
            // 
            this.txt_emp_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_emp_name.Location = new System.Drawing.Point(168, 21);
            this.txt_emp_name.Name = "txt_emp_name";
            this.txt_emp_name.ReadOnly = true;
            this.txt_emp_name.Size = new System.Drawing.Size(402, 20);
            this.txt_emp_name.TabIndex = 1;
            // 
            // txt_seq
            // 
            this.txt_seq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_seq.Location = new System.Drawing.Point(33, 21);
            this.txt_seq.Name = "txt_seq";
            this.txt_seq.ReadOnly = true;
            this.txt_seq.Size = new System.Drawing.Size(129, 20);
            this.txt_seq.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_Chn_InOut);
            this.groupBox2.Controls.Add(this.btn_selall);
            this.groupBox2.Controls.Add(this.btn_acpt);
            this.groupBox2.Controls.Add(this.btn_ch_in);
            this.groupBox2.Controls.Add(this.btn_quikad);
            this.groupBox2.Controls.Add(this.btn_repro);
            this.groupBox2.Controls.Add(this.btn_ins_in);
            this.groupBox2.Controls.Add(this.btn_remove);
            this.groupBox2.Controls.Add(this.btn_ins_out);
            this.groupBox2.Controls.Add(this.btn_ch_out);
            this.groupBox2.Controls.Add(this.btn_ch_rule);
            this.groupBox2.Location = new System.Drawing.Point(27, 68);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(865, 56);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Action";
            // 
            // btn_Chn_InOut
            // 
            this.btn_Chn_InOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Chn_InOut.Location = new System.Drawing.Point(255, 19);
            this.btn_Chn_InOut.Name = "btn_Chn_InOut";
            this.btn_Chn_InOut.Size = new System.Drawing.Size(103, 23);
            this.btn_Chn_InOut.TabIndex = 11;
            this.btn_Chn_InOut.Text = "Change In\\ Out";
            this.btn_Chn_InOut.UseVisualStyleBackColor = true;
            this.btn_Chn_InOut.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_selall
            // 
            this.btn_selall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_selall.Location = new System.Drawing.Point(558, 19);
            this.btn_selall.Name = "btn_selall";
            this.btn_selall.Size = new System.Drawing.Size(67, 23);
            this.btn_selall.TabIndex = 9;
            this.btn_selall.Text = "Select All";
            this.btn_selall.UseVisualStyleBackColor = true;
            this.btn_selall.Click += new System.EventHandler(this.btn_selall_Click);
            // 
            // btn_acpt
            // 
            this.btn_acpt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_acpt.Location = new System.Drawing.Point(630, 19);
            this.btn_acpt.Name = "btn_acpt";
            this.btn_acpt.Size = new System.Drawing.Size(73, 23);
            this.btn_acpt.TabIndex = 8;
            this.btn_acpt.Text = "Accept";
            this.btn_acpt.UseVisualStyleBackColor = true;
            this.btn_acpt.Click += new System.EventHandler(this.btn_acpt_Click);
            // 
            // btn_ch_in
            // 
            this.btn_ch_in.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ch_in.Location = new System.Drawing.Point(191, 19);
            this.btn_ch_in.Name = "btn_ch_in";
            this.btn_ch_in.Size = new System.Drawing.Size(85, 23);
            this.btn_ch_in.TabIndex = 7;
            this.btn_ch_in.Text = "Change in";
            this.btn_ch_in.UseVisualStyleBackColor = true;
            this.btn_ch_in.Visible = false;
            this.btn_ch_in.Click += new System.EventHandler(this.btn_ch_in_Click);
            // 
            // btn_quikad
            // 
            this.btn_quikad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_quikad.Location = new System.Drawing.Point(446, 19);
            this.btn_quikad.Name = "btn_quikad";
            this.btn_quikad.Size = new System.Drawing.Size(100, 23);
            this.btn_quikad.TabIndex = 6;
            this.btn_quikad.Text = "Quick Add Emp";
            this.btn_quikad.UseVisualStyleBackColor = true;
            this.btn_quikad.Click += new System.EventHandler(this.btn_quikad_Click);
            // 
            // btn_repro
            // 
            this.btn_repro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_repro.Location = new System.Drawing.Point(709, 19);
            this.btn_repro.Name = "btn_repro";
            this.btn_repro.Size = new System.Drawing.Size(73, 23);
            this.btn_repro.TabIndex = 5;
            this.btn_repro.Text = "Reprocess";
            this.btn_repro.UseVisualStyleBackColor = true;
            this.btn_repro.Click += new System.EventHandler(this.btn_repro_Click);
            // 
            // btn_ins_in
            // 
            this.btn_ins_in.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ins_in.Location = new System.Drawing.Point(7, 19);
            this.btn_ins_in.Name = "btn_ins_in";
            this.btn_ins_in.Size = new System.Drawing.Size(85, 23);
            this.btn_ins_in.TabIndex = 4;
            this.btn_ins_in.Text = "Insert Clockin";
            this.btn_ins_in.UseVisualStyleBackColor = true;
            this.btn_ins_in.Click += new System.EventHandler(this.btn_ins_in_Click);
            // 
            // btn_remove
            // 
            this.btn_remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_remove.Location = new System.Drawing.Point(788, 19);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Size = new System.Drawing.Size(70, 23);
            this.btn_remove.TabIndex = 3;
            this.btn_remove.Text = "Remove";
            this.btn_remove.UseVisualStyleBackColor = true;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // btn_ins_out
            // 
            this.btn_ins_out.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ins_out.Location = new System.Drawing.Point(92, 19);
            this.btn_ins_out.Name = "btn_ins_out";
            this.btn_ins_out.Size = new System.Drawing.Size(93, 23);
            this.btn_ins_out.TabIndex = 2;
            this.btn_ins_out.Text = "Insert Clockout";
            this.btn_ins_out.UseVisualStyleBackColor = true;
            this.btn_ins_out.Click += new System.EventHandler(this.btn_ins_out_Click);
            // 
            // btn_ch_out
            // 
            this.btn_ch_out.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ch_out.Location = new System.Drawing.Point(273, 19);
            this.btn_ch_out.Name = "btn_ch_out";
            this.btn_ch_out.Size = new System.Drawing.Size(85, 23);
            this.btn_ch_out.TabIndex = 1;
            this.btn_ch_out.Text = "Change out";
            this.btn_ch_out.UseVisualStyleBackColor = true;
            this.btn_ch_out.Visible = false;
            this.btn_ch_out.Click += new System.EventHandler(this.btn_ch_out_Click);
            // 
            // btn_ch_rule
            // 
            this.btn_ch_rule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ch_rule.Location = new System.Drawing.Point(357, 19);
            this.btn_ch_rule.Name = "btn_ch_rule";
            this.btn_ch_rule.Size = new System.Drawing.Size(89, 23);
            this.btn_ch_rule.TabIndex = 0;
            this.btn_ch_rule.Text = "Change Rule";
            this.btn_ch_rule.UseVisualStyleBackColor = true;
            this.btn_ch_rule.Click += new System.EventHandler(this.btn_ch_rule_Click);
            // 
            // cmb_department
            // 
            this.cmb_department.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_department.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_department.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_department.FormattingEnabled = true;
            this.cmb_department.Location = new System.Drawing.Point(143, 12);
            this.cmb_department.Name = "cmb_department";
            this.cmb_department.Size = new System.Drawing.Size(300, 21);
            this.cmb_department.TabIndex = 8;
            this.cmb_department.SelectedIndexChanged += new System.EventHandler(this.cmb_department_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Department";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(452, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Emp ID";
            // 
            // txt_emp_ids
            // 
            this.txt_emp_ids.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txt_emp_ids.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txt_emp_ids.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_emp_ids.Enabled = false;
            this.txt_emp_ids.Location = new System.Drawing.Point(500, 12);
            this.txt_emp_ids.Name = "txt_emp_ids";
            this.txt_emp_ids.Size = new System.Drawing.Size(132, 20);
            this.txt_emp_ids.TabIndex = 10;
            this.txt_emp_ids.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_emp_ids_KeyDown);
            // 
            // txt_comments
            // 
            this.txt_comments.Location = new System.Drawing.Point(342, 78);
            this.txt_comments.Name = "txt_comments";
            this.txt_comments.Size = new System.Drawing.Size(271, 20);
            this.txt_comments.TabIndex = 14;
            // 
            // Frm_resolve_abnms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(914, 642);
            this.Controls.Add(this.txt_emp_ids);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmb_department);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cmb_empname);
            this.Controls.Add(this.cmb_abtype);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dg_abnmgrid);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Frm_resolve_abnms";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Resolve Abnormals";
            this.Load += new System.EventHandler(this.Frm_resolve_abnms_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dg_abnmgrid)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_abtype;
        private System.Windows.Forms.ComboBox cmb_empname;
        private System.Windows.Forms.DataGridView dg_abnmgrid;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_emp_name;
        private System.Windows.Forms.TextBox txt_seq;
        private System.Windows.Forms.ComboBox cmb_wrkrule;
        private System.Windows.Forms.Button btn_exit;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.TextBox txt_outtime;
        private System.Windows.Forms.TextBox txt_outdate;
        private System.Windows.Forms.TextBox txt_intime;
        private System.Windows.Forms.TextBox txt_indate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.Button btn_ins_out;
        private System.Windows.Forms.Button btn_ch_out;
        private System.Windows.Forms.Button btn_ch_rule;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtp_out;
        private System.Windows.Forms.DateTimePicker dtp_indate;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_ins_in;
        private System.Windows.Forms.Button btn_quikad;
        private System.Windows.Forms.Button btn_repro;
        private System.Windows.Forms.Button btn_ch_in;
        private System.Windows.Forms.Button btn_acpt;
        private System.Windows.Forms.Button btn_selall;
        private System.Windows.Forms.ComboBox cmb_department;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_emp_ids;
        private System.Windows.Forms.Button btn_Chn_InOut;
        private System.Windows.Forms.TextBox txt_comments;
    }
}