namespace cc_attendance.att_frm_trnxn
{
    partial class Fr_record_timecards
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fr_record_timecards));
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_tin = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_tout = new System.Windows.Forms.TextBox();
            this.dtp_in = new System.Windows.Forms.DateTimePicker();
            this.dgw_employee = new System.Windows.Forms.DataGridView();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtnAll = new System.Windows.Forms.RadioButton();
            this.rbtnInactive = new System.Windows.Forms.RadioButton();
            this.rbtActive = new System.Windows.Forms.RadioButton();
            this.txtEmpIds = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbEmp = new System.Windows.Forms.ComboBox();
            this.dtp_searchdate = new System.Windows.Forms.DateTimePicker();
            this.btn_search = new System.Windows.Forms.Button();
            this.dtp_out = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_exit = new System.Windows.Forms.Button();
            this.btn_Cancle = new System.Windows.Forms.Button();
            this.btn_remove = new System.Windows.Forms.Button();
            this.txt_comment = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgw_employee)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(292, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "Clock out Date";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(164, 141);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 19;
            this.label3.Text = "Time IN";
            // 
            // txt_tin
            // 
            this.txt_tin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_tin.Location = new System.Drawing.Point(167, 158);
            this.txt_tin.Name = "txt_tin";
            this.txt_tin.Size = new System.Drawing.Size(100, 20);
            this.txt_tin.TabIndex = 5;
            this.txt_tin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_tin_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(437, 141);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 19;
            this.label4.Text = "Time OUT";
            // 
            // txt_tout
            // 
            this.txt_tout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_tout.Location = new System.Drawing.Point(440, 158);
            this.txt_tout.Name = "txt_tout";
            this.txt_tout.Size = new System.Drawing.Size(100, 20);
            this.txt_tout.TabIndex = 7;
            this.txt_tout.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_tout_KeyPress);
            // 
            // dtp_in
            // 
            this.dtp_in.CustomFormat = "dd MMMM yyyy";
            this.dtp_in.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_in.Location = new System.Drawing.Point(15, 158);
            this.dtp_in.Name = "dtp_in";
            this.dtp_in.Size = new System.Drawing.Size(131, 20);
            this.dtp_in.TabIndex = 4;
            this.dtp_in.ValueChanged += new System.EventHandler(this.dtp_in_ValueChanged);
            // 
            // dgw_employee
            // 
            this.dgw_employee.AllowUserToAddRows = false;
            this.dgw_employee.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgw_employee.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgw_employee.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgw_employee.ColumnHeadersHeight = 25;
            this.dgw_employee.Location = new System.Drawing.Point(8, 212);
            this.dgw_employee.Name = "dgw_employee";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgw_employee.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgw_employee.RowHeadersVisible = false;
            this.dgw_employee.Size = new System.Drawing.Size(704, 365);
            this.dgw_employee.TabIndex = 22;
            // 
            // btn_add
            // 
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Location = new System.Drawing.Point(622, 183);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(90, 23);
            this.btn_add.TabIndex = 8;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_save
            // 
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.Location = new System.Drawing.Point(384, 590);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(75, 23);
            this.btn_save.TabIndex = 9;
            this.btn_save.Text = "&Save";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Employee ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 89);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Records From";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtnAll);
            this.groupBox1.Controls.Add(this.rbtnInactive);
            this.groupBox1.Controls.Add(this.rbtActive);
            this.groupBox1.Controls.Add(this.txtEmpIds);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cmbEmp);
            this.groupBox1.Controls.Add(this.dtp_searchdate);
            this.groupBox1.Controls.Add(this.btn_search);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(690, 126);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "View Existing Records";
            // 
            // rbtnAll
            // 
            this.rbtnAll.AutoSize = true;
            this.rbtnAll.Location = new System.Drawing.Point(546, 28);
            this.rbtnAll.Name = "rbtnAll";
            this.rbtnAll.Size = new System.Drawing.Size(36, 17);
            this.rbtnAll.TabIndex = 40;
            this.rbtnAll.TabStop = true;
            this.rbtnAll.Text = "All";
            this.rbtnAll.UseVisualStyleBackColor = true;
            this.rbtnAll.Click += new System.EventHandler(this.rbtnAll_Click);
            // 
            // rbtnInactive
            // 
            this.rbtnInactive.AutoSize = true;
            this.rbtnInactive.Location = new System.Drawing.Point(546, 66);
            this.rbtnInactive.Name = "rbtnInactive";
            this.rbtnInactive.Size = new System.Drawing.Size(63, 17);
            this.rbtnInactive.TabIndex = 40;
            this.rbtnInactive.TabStop = true;
            this.rbtnInactive.Text = "Inactive";
            this.rbtnInactive.UseVisualStyleBackColor = true;
            this.rbtnInactive.Click += new System.EventHandler(this.rbtnInactive_Click);
            // 
            // rbtActive
            // 
            this.rbtActive.AutoSize = true;
            this.rbtActive.Location = new System.Drawing.Point(546, 47);
            this.rbtActive.Name = "rbtActive";
            this.rbtActive.Size = new System.Drawing.Size(55, 17);
            this.rbtActive.TabIndex = 40;
            this.rbtActive.TabStop = true;
            this.rbtActive.Text = "Active";
            this.rbtActive.UseVisualStyleBackColor = true;
            this.rbtActive.Click += new System.EventHandler(this.rbtActive_Click);
            // 
            // txtEmpIds
            // 
            this.txtEmpIds.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtEmpIds.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtEmpIds.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmpIds.Location = new System.Drawing.Point(92, 32);
            this.txtEmpIds.Name = "txtEmpIds";
            this.txtEmpIds.Size = new System.Drawing.Size(422, 20);
            this.txtEmpIds.TabIndex = 38;
            this.txtEmpIds.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpIds_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 39;
            this.label6.Text = "Employee ID";
            // 
            // cmbEmp
            // 
            this.cmbEmp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbEmp.FormattingEnabled = true;
            this.cmbEmp.Location = new System.Drawing.Point(92, 58);
            this.cmbEmp.Name = "cmbEmp";
            this.cmbEmp.Size = new System.Drawing.Size(422, 21);
            this.cmbEmp.TabIndex = 0;
            this.cmbEmp.SelectedIndexChanged += new System.EventHandler(this.cmbEmp_SelectedIndexChanged);
            // 
            // dtp_searchdate
            // 
            this.dtp_searchdate.CustomFormat = "dd MMMM yyyy";
            this.dtp_searchdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_searchdate.Location = new System.Drawing.Point(92, 85);
            this.dtp_searchdate.Name = "dtp_searchdate";
            this.dtp_searchdate.Size = new System.Drawing.Size(422, 20);
            this.dtp_searchdate.TabIndex = 1;
            this.dtp_searchdate.Value = new System.DateTime(2009, 12, 10, 0, 0, 0, 0);
            this.dtp_searchdate.ValueChanged += new System.EventHandler(this.dtp_searchdate_ValueChanged);
            // 
            // btn_search
            // 
            this.btn_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_search.Location = new System.Drawing.Point(600, 89);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(84, 23);
            this.btn_search.TabIndex = 3;
            this.btn_search.Text = "View Records";
            this.btn_search.UseVisualStyleBackColor = true;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // dtp_out
            // 
            this.dtp_out.CustomFormat = "dd MMMM yyyy";
            this.dtp_out.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_out.Location = new System.Drawing.Point(295, 158);
            this.dtp_out.Name = "dtp_out";
            this.dtp_out.Size = new System.Drawing.Size(129, 20);
            this.dtp_out.TabIndex = 6;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 141);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(71, 13);
            this.label8.TabIndex = 30;
            this.label8.Text = "Clock in Date";
            // 
            // btn_exit
            // 
            this.btn_exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_exit.Location = new System.Drawing.Point(627, 590);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(75, 23);
            this.btn_exit.TabIndex = 13;
            this.btn_exit.Text = "E&xit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // btn_Cancle
            // 
            this.btn_Cancle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancle.Location = new System.Drawing.Point(546, 590);
            this.btn_Cancle.Name = "btn_Cancle";
            this.btn_Cancle.Size = new System.Drawing.Size(75, 23);
            this.btn_Cancle.TabIndex = 11;
            this.btn_Cancle.Text = "&Cancel";
            this.btn_Cancle.UseVisualStyleBackColor = true;
            this.btn_Cancle.Click += new System.EventHandler(this.btn_Cancle_Click);
            // 
            // btn_remove
            // 
            this.btn_remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_remove.Location = new System.Drawing.Point(465, 590);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Size = new System.Drawing.Size(75, 23);
            this.btn_remove.TabIndex = 10;
            this.btn_remove.Text = "&Remove";
            this.btn_remove.UseVisualStyleBackColor = true;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // txt_comment
            // 
            this.txt_comment.Location = new System.Drawing.Point(559, 157);
            this.txt_comment.Name = "txt_comment";
            this.txt_comment.Size = new System.Drawing.Size(153, 20);
            this.txt_comment.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(556, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 32;
            this.label1.Text = "Comment";
            // 
            // Fr_record_timecards
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(724, 621);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_comment);
            this.Controls.Add(this.btn_remove);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.btn_Cancle);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtp_out);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.dgw_employee);
            this.Controls.Add(this.dtp_in);
            this.Controls.Add(this.txt_tin);
            this.Controls.Add(this.txt_tout);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Fr_record_timecards";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Record Time Cards";
            this.Load += new System.EventHandler(this.Fr_record_timecards_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Fr_record_timecards_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgw_employee)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_tin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_tout;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtp_in;
        private System.Windows.Forms.DataGridView dgw_employee;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.DateTimePicker dtp_searchdate;
        private System.Windows.Forms.DateTimePicker dtp_out;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbEmp;
        private System.Windows.Forms.Button btn_exit;
        private System.Windows.Forms.Button btn_Cancle;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.TextBox txt_comment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEmpIds;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rbtActive;
        private System.Windows.Forms.RadioButton rbtnAll;
        private System.Windows.Forms.RadioButton rbtnInactive;
    }
}