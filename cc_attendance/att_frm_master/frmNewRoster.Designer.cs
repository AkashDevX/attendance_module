namespace cc_attendance.att_frm_master
{
    partial class frmNewRoster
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewRoster));
            this.gridEmp1 = new System.Windows.Forms.DataGridView();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRow = new System.Windows.Forms.TextBox();
            this.cmbDep = new System.Windows.Forms.ComboBox();
            this.cmdRemove = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.cmbWorkRule2 = new System.Windows.Forms.ComboBox();
            this.dtp1 = new System.Windows.Forms.DateTimePicker();
            this.cmbEmployeid = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.grpEmp = new System.Windows.Forms.GroupBox();
            this.gridEmp2 = new System.Windows.Forms.DataGridView();
            this.btn_import = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp1)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.grpEmp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp2)).BeginInit();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(3, 5);
            this.lst_masterlist.Size = new System.Drawing.Size(336, 184);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Size = new System.Drawing.Size(783, 52);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(686, 16);
            this.btnSearch.Size = new System.Drawing.Size(64, 26);
            // 
            // txtSrchCode
            // 
            this.txtSrchCode.Location = new System.Drawing.Point(87, 20);
            this.txtSrchCode.Size = new System.Drawing.Size(168, 20);
            // 
            // txtSrchDesc
            // 
            this.txtSrchDesc.Location = new System.Drawing.Point(402, 20);
            this.txtSrchDesc.Size = new System.Drawing.Size(269, 20);
            // 
            // lblSrchDesc
            // 
            this.lblSrchDesc.Location = new System.Drawing.Point(322, 20);
            this.lblSrchDesc.Size = new System.Drawing.Size(80, 17);
            // 
            // lblSrchCode
            // 
            this.lblSrchCode.Location = new System.Drawing.Point(31, 20);
            this.lblSrchCode.Size = new System.Drawing.Size(48, 17);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(797, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.grpEmp);
            this.panel1.Controls.Add(this.gridEmp1);
            this.panel1.Controls.Add(this.grpAdd);
            this.panel1.Size = new System.Drawing.Size(790, 491);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.grpAdd, 0);
            this.panel1.Controls.SetChildIndex(this.gridEmp1, 0);
            this.panel1.Controls.SetChildIndex(this.grpEmp, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(707, 455);
            this.btnExit.Size = new System.Drawing.Size(75, 26);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(617, 455);
            this.btnCancel.Size = new System.Drawing.Size(80, 26);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(532, 455);
            this.btnPrint.Size = new System.Drawing.Size(75, 26);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(442, 455);
            this.btnSave.Size = new System.Drawing.Size(80, 26);
            // 
            // gridEmp1
            // 
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            this.gridEmp1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.gridEmp1.BackgroundColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PaleGoldenrod;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEmp1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridEmp1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEmp1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gridEmp1.GridColor = System.Drawing.SystemColors.ControlDarkDark;
            this.gridEmp1.Location = new System.Drawing.Point(8, 61);
            this.gridEmp1.Name = "gridEmp1";
            this.gridEmp1.Size = new System.Drawing.Size(778, 211);
            this.gridEmp1.TabIndex = 19;
            this.gridEmp1.Click += new System.EventHandler(this.gridEmp1_Click);
            this.gridEmp1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridEmp1_CellContentClick);
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.btn_import);
            this.grpAdd.Controls.Add(this.label2);
            this.grpAdd.Controls.Add(this.txtRow);
            this.grpAdd.Controls.Add(this.cmbDep);
            this.grpAdd.Controls.Add(this.cmdRemove);
            this.grpAdd.Controls.Add(this.cmdAdd);
            this.grpAdd.Controls.Add(this.cmbWorkRule2);
            this.grpAdd.Controls.Add(this.dtp1);
            this.grpAdd.Controls.Add(this.cmbEmployeid);
            this.grpAdd.Controls.Add(this.label1);
            this.grpAdd.Controls.Add(this.label4);
            this.grpAdd.Controls.Add(this.label3);
            this.grpAdd.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAdd.Location = new System.Drawing.Point(447, 278);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(338, 174);
            this.grpAdd.TabIndex = 22;
            this.grpAdd.TabStop = false;
            this.grpAdd.Text = "Add Empolyee";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 14);
            this.label2.TabIndex = 26;
            this.label2.Text = "Department :";
            // 
            // txtRow
            // 
            this.txtRow.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRow.Location = new System.Drawing.Point(80, 21);
            this.txtRow.Name = "txtRow";
            this.txtRow.Size = new System.Drawing.Size(25, 20);
            this.txtRow.TabIndex = 6;
            this.txtRow.Text = "-1";
            this.txtRow.Visible = false;
            // 
            // cmbDep
            // 
            this.cmbDep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDep.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDep.FormattingEnabled = true;
            this.cmbDep.Location = new System.Drawing.Point(141, 108);
            this.cmbDep.Name = "cmbDep";
            this.cmbDep.Size = new System.Drawing.Size(191, 22);
            this.cmbDep.TabIndex = 25;
            // 
            // cmdRemove
            // 
            this.cmdRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdRemove.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdRemove.Location = new System.Drawing.Point(255, 140);
            this.cmdRemove.Name = "cmdRemove";
            this.cmdRemove.Size = new System.Drawing.Size(75, 23);
            this.cmdRemove.TabIndex = 5;
            this.cmdRemove.Text = "&Remove";
            this.cmdRemove.UseVisualStyleBackColor = true;
            this.cmdRemove.Click += new System.EventHandler(this.cmdRemove_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAdd.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAdd.Location = new System.Drawing.Point(174, 140);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(75, 23);
            this.cmdAdd.TabIndex = 4;
            this.cmdAdd.Text = "&Add";
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // cmbWorkRule2
            // 
            this.cmbWorkRule2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWorkRule2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbWorkRule2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbWorkRule2.FormattingEnabled = true;
            this.cmbWorkRule2.Location = new System.Drawing.Point(105, 78);
            this.cmbWorkRule2.Name = "cmbWorkRule2";
            this.cmbWorkRule2.Size = new System.Drawing.Size(227, 22);
            this.cmbWorkRule2.TabIndex = 3;
            // 
            // dtp1
            // 
            this.dtp1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp1.Location = new System.Drawing.Point(105, 21);
            this.dtp1.Name = "dtp1";
            this.dtp1.Size = new System.Drawing.Size(227, 20);
            this.dtp1.TabIndex = 2;
            // 
            // cmbEmployeid
            // 
            this.cmbEmployeid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployeid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEmployeid.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEmployeid.FormattingEnabled = true;
            this.cmbEmployeid.Location = new System.Drawing.Point(105, 48);
            this.cmbEmployeid.Name = "cmbEmployeid";
            this.cmbEmployeid.Size = new System.Drawing.Size(227, 22);
            this.cmbEmployeid.TabIndex = 2;
            this.cmbEmployeid.SelectedIndexChanged += new System.EventHandler(this.cmbEmployeid_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(10, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Date :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 14);
            this.label4.TabIndex = 1;
            this.label4.Text = "Employee Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 14);
            this.label3.TabIndex = 0;
            this.label3.Text = "OT / Work Rule :";
            // 
            // grpEmp
            // 
            this.grpEmp.Controls.Add(this.gridEmp2);
            this.grpEmp.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpEmp.Location = new System.Drawing.Point(10, 278);
            this.grpEmp.Name = "grpEmp";
            this.grpEmp.Size = new System.Drawing.Size(428, 212);
            this.grpEmp.TabIndex = 23;
            this.grpEmp.TabStop = false;
            this.grpEmp.Text = "Rest of Active Employee";
            // 
            // gridEmp2
            // 
            this.gridEmp2.BackgroundColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.PaleGoldenrod;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEmp2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridEmp2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEmp2.Location = new System.Drawing.Point(6, 18);
            this.gridEmp2.Name = "gridEmp2";
            this.gridEmp2.Size = new System.Drawing.Size(416, 185);
            this.gridEmp2.TabIndex = 0;
            // 
            // btn_import
            // 
            this.btn_import.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_import.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_import.Location = new System.Drawing.Point(93, 140);
            this.btn_import.Name = "btn_import";
            this.btn_import.Size = new System.Drawing.Size(75, 23);
            this.btn_import.TabIndex = 27;
            this.btn_import.Text = "&Import XL";
            this.btn_import.UseVisualStyleBackColor = true;
            this.btn_import.Click += new System.EventHandler(this.btn_import_Click);
            // 
            // frmNewRoster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(797, 557);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmNewRoster";
            this.Text = "OT Schedule";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp1)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.grpEmp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridEmp1;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.TextBox txtRow;
        private System.Windows.Forms.Button cmdRemove;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.ComboBox cmbWorkRule2;
        private System.Windows.Forms.DateTimePicker dtp1;
        private System.Windows.Forms.ComboBox cmbEmployeid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpEmp;
        private System.Windows.Forms.DataGridView gridEmp2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDep;
        private System.Windows.Forms.Button btn_import;
    }
}