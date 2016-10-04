namespace cc_attendance.att_frm_master
{
    partial class frmRoster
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmdView = new System.Windows.Forms.Button();
            this.cmbWorkRule1 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtp2 = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.gridEmp1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp1 = new System.Windows.Forms.DateTimePicker();
            this.grpEmp = new System.Windows.Forms.GroupBox();
            this.gridEmp2 = new System.Windows.Forms.DataGridView();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.cmdRemove = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.cmbWorkRule2 = new System.Windows.Forms.ComboBox();
            this.cmbEmployeid = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRow = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp1)).BeginInit();
            this.grpEmp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp2)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(8, -282);
            this.lst_masterlist.Size = new System.Drawing.Size(168, 282);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Size = new System.Drawing.Size(786, 52);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(734, 20);
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            // 
            // txtSrchCode
            // 
            this.txtSrchCode.Location = new System.Drawing.Point(64, 22);
            this.txtSrchCode.Size = new System.Drawing.Size(174, 20);
            // 
            // txtSrchDesc
            // 
            this.txtSrchDesc.Location = new System.Drawing.Point(365, 22);
            this.txtSrchDesc.Size = new System.Drawing.Size(345, 20);
            // 
            // lblSrchDesc
            // 
            this.lblSrchDesc.Location = new System.Drawing.Point(279, 24);
            this.lblSrchDesc.Size = new System.Drawing.Size(80, 17);
            // 
            // lblSrchCode
            // 
            this.lblSrchCode.Location = new System.Drawing.Point(10, 24);
            this.lblSrchCode.Size = new System.Drawing.Size(48, 17);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(799, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.grpEmp);
            this.panel1.Controls.Add(this.grpAdd);
            this.panel1.Size = new System.Drawing.Size(794, 495);
            this.panel1.Controls.SetChildIndex(this.grpAdd, 0);
            this.panel1.Controls.SetChildIndex(this.grpEmp, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox2, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(690, 459);
            this.btnExit.Size = new System.Drawing.Size(96, 26);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(584, 459);
            this.btnCancel.Size = new System.Drawing.Size(96, 26);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(478, 459);
            this.btnPrint.Size = new System.Drawing.Size(96, 26);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(372, 459);
            this.btnSave.Size = new System.Drawing.Size(96, 26);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmdView);
            this.groupBox2.Controls.Add(this.cmbWorkRule1);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.dtp2);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.gridEmp1);
            this.groupBox2.Location = new System.Drawing.Point(2, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(787, 274);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            // 
            // cmdView
            // 
            this.cmdView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdView.Location = new System.Drawing.Point(695, 19);
            this.cmdView.Name = "cmdView";
            this.cmdView.Size = new System.Drawing.Size(75, 23);
            this.cmdView.TabIndex = 9;
            this.cmdView.Text = "&View";
            this.cmdView.UseVisualStyleBackColor = true;
            this.cmdView.Click += new System.EventHandler(this.cmdView_Click);
            // 
            // cmbWorkRule1
            // 
            this.cmbWorkRule1.FormattingEnabled = true;
            this.cmbWorkRule1.Location = new System.Drawing.Point(426, 20);
            this.cmbWorkRule1.Name = "cmbWorkRule1";
            this.cmbWorkRule1.Size = new System.Drawing.Size(247, 22);
            this.cmbWorkRule1.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(359, 23);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 14);
            this.label5.TabIndex = 7;
            this.label5.Text = "Work Rule :";
            // 
            // dtp2
            // 
            this.dtp2.Location = new System.Drawing.Point(79, 20);
            this.dtp2.Name = "dtp2";
            this.dtp2.Size = new System.Drawing.Size(217, 20);
            this.dtp2.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 14);
            this.label2.TabIndex = 5;
            this.label2.Text = "Date :";
            // 
            // gridEmp1
            // 
            this.gridEmp1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEmp1.Location = new System.Drawing.Point(5, 49);
            this.gridEmp1.Name = "gridEmp1";
            this.gridEmp1.Size = new System.Drawing.Size(776, 219);
            this.gridEmp1.TabIndex = 4;
            this.gridEmp1.CurrentCellChanged += new System.EventHandler(this.gridEmp1_CurrentCellChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Date :";
            // 
            // dtp1
            // 
            this.dtp1.Location = new System.Drawing.Point(96, 19);
            this.dtp1.Name = "dtp1";
            this.dtp1.Size = new System.Drawing.Size(200, 20);
            this.dtp1.TabIndex = 2;
            // 
            // grpEmp
            // 
            this.grpEmp.Controls.Add(this.gridEmp2);
            this.grpEmp.Location = new System.Drawing.Point(344, 283);
            this.grpEmp.Name = "grpEmp";
            this.grpEmp.Size = new System.Drawing.Size(445, 171);
            this.grpEmp.TabIndex = 20;
            this.grpEmp.TabStop = false;
            this.grpEmp.Text = "Emplyees in other workrules";
            // 
            // gridEmp2
            // 
            this.gridEmp2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEmp2.Location = new System.Drawing.Point(7, 19);
            this.gridEmp2.Name = "gridEmp2";
            this.gridEmp2.Size = new System.Drawing.Size(432, 144);
            this.gridEmp2.TabIndex = 0;
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.txtRow);
            this.grpAdd.Controls.Add(this.cmdRemove);
            this.grpAdd.Controls.Add(this.cmdAdd);
            this.grpAdd.Controls.Add(this.cmbWorkRule2);
            this.grpAdd.Controls.Add(this.dtp1);
            this.grpAdd.Controls.Add(this.cmbEmployeid);
            this.grpAdd.Controls.Add(this.label1);
            this.grpAdd.Controls.Add(this.label4);
            this.grpAdd.Controls.Add(this.label3);
            this.grpAdd.Location = new System.Drawing.Point(3, 283);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(333, 171);
            this.grpAdd.TabIndex = 21;
            this.grpAdd.TabStop = false;
            this.grpAdd.Text = "Add Empolyee";
            // 
            // cmdRemove
            // 
            this.cmdRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdRemove.Location = new System.Drawing.Point(246, 116);
            this.cmdRemove.Name = "cmdRemove";
            this.cmdRemove.Size = new System.Drawing.Size(75, 23);
            this.cmdRemove.TabIndex = 5;
            this.cmdRemove.Text = "&Remove";
            this.cmdRemove.UseVisualStyleBackColor = true;
            // 
            // cmdAdd
            // 
            this.cmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAdd.Location = new System.Drawing.Point(165, 116);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(75, 23);
            this.cmdAdd.TabIndex = 4;
            this.cmdAdd.Text = "&Add";
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // cmbWorkRule2
            // 
            this.cmbWorkRule2.FormattingEnabled = true;
            this.cmbWorkRule2.Location = new System.Drawing.Point(96, 83);
            this.cmbWorkRule2.Name = "cmbWorkRule2";
            this.cmbWorkRule2.Size = new System.Drawing.Size(225, 22);
            this.cmbWorkRule2.TabIndex = 3;
            // 
            // cmbEmployeid
            // 
            this.cmbEmployeid.FormattingEnabled = true;
            this.cmbEmployeid.Location = new System.Drawing.Point(96, 52);
            this.cmbEmployeid.Name = "cmbEmployeid";
            this.cmbEmployeid.Size = new System.Drawing.Size(185, 22);
            this.cmbEmployeid.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 14);
            this.label4.TabIndex = 1;
            this.label4.Text = "Employee ID :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 14);
            this.label3.TabIndex = 0;
            this.label3.Text = "Work Rule :";
            // 
            // txtRow
            // 
            this.txtRow.Location = new System.Drawing.Point(302, 19);
            this.txtRow.Name = "txtRow";
            this.txtRow.Size = new System.Drawing.Size(25, 20);
            this.txtRow.TabIndex = 6;
            this.txtRow.Text = "0";
            this.txtRow.Visible = false;
            // 
            // frmRoster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 559);
            this.Name = "frmRoster";
            this.Text = "Roster - ( Employee OT )";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp1)).EndInit();
            this.grpEmp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEmp2)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker dtp1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpEmp;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.DataGridView gridEmp2;
        private System.Windows.Forms.Button cmdRemove;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.ComboBox cmbWorkRule2;
        private System.Windows.Forms.ComboBox cmbEmployeid;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView gridEmp1;
        private System.Windows.Forms.Button cmdView;
        private System.Windows.Forms.ComboBox cmbWorkRule1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtp2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRow;
    }
}