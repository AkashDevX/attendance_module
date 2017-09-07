namespace cc_attendance.att_frm_trnxn
{
    partial class frm_schema_details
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtTableName = new System.Windows.Forms.TextBox();
            this.txtFieldId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFieldName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxDataType = new System.Windows.Forms.ComboBox();
            this.chkUsdInIns = new System.Windows.Forms.CheckBox();
            this.chkRequired = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(3, 3);
            this.lst_masterlist.Size = new System.Drawing.Size(168, 282);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(8, 26);
            this.groupBox1.Size = new System.Drawing.Size(496, 52);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(424, 17);
            this.btnSearch.Size = new System.Drawing.Size(64, 26);
            // 
            // txtSrchCode
            // 
            this.txtSrchCode.Location = new System.Drawing.Point(64, 17);
            // 
            // txtSrchDesc
            // 
            this.txtSrchDesc.Location = new System.Drawing.Point(256, 17);
            // 
            // lblSrchDesc
            // 
            this.lblSrchDesc.Location = new System.Drawing.Point(176, 17);
            this.lblSrchDesc.Size = new System.Drawing.Size(80, 17);
            // 
            // lblSrchCode
            // 
            this.lblSrchCode.Location = new System.Drawing.Point(8, 17);
            this.lblSrchCode.Size = new System.Drawing.Size(48, 17);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(518, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Size = new System.Drawing.Size(521, 380);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox2, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(417, 344);
            this.btnExit.Size = new System.Drawing.Size(96, 26);
            this.btnExit.TabIndex = 9;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(311, 344);
            this.btnCancel.Size = new System.Drawing.Size(96, 26);
            this.btnCancel.TabIndex = 8;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(205, 344);
            this.btnPrint.Size = new System.Drawing.Size(96, 26);
            this.btnPrint.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(99, 344);
            this.btnSave.Size = new System.Drawing.Size(96, 26);
            this.btnSave.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Table Name:";
            // 
            // txtTableName
            // 
            this.txtTableName.Location = new System.Drawing.Point(109, 19);
            this.txtTableName.Name = "txtTableName";
            this.txtTableName.Size = new System.Drawing.Size(186, 20);
            this.txtTableName.TabIndex = 0;
            this.txtTableName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTableName_KeyPress);
            // 
            // txtFieldId
            // 
            this.txtFieldId.Location = new System.Drawing.Point(109, 45);
            this.txtFieldId.Name = "txtFieldId";
            this.txtFieldId.Size = new System.Drawing.Size(100, 20);
            this.txtFieldId.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "Field ID:";
            // 
            // txtFieldName
            // 
            this.txtFieldName.Location = new System.Drawing.Point(109, 71);
            this.txtFieldName.Name = "txtFieldName";
            this.txtFieldName.Size = new System.Drawing.Size(159, 20);
            this.txtFieldName.TabIndex = 2;
            this.txtFieldName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFieldName_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 14);
            this.label3.TabIndex = 2;
            this.label3.Text = "Field Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 14);
            this.label4.TabIndex = 3;
            this.label4.Text = "Data Type:";
            // 
            // cbxDataType
            // 
            this.cbxDataType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxDataType.FormattingEnabled = true;
            this.cbxDataType.Items.AddRange(new object[] {
            "string",
            "DateTime"});
            this.cbxDataType.Location = new System.Drawing.Point(109, 97);
            this.cbxDataType.Name = "cbxDataType";
            this.cbxDataType.Size = new System.Drawing.Size(121, 22);
            this.cbxDataType.TabIndex = 3;
            // 
            // chkUsdInIns
            // 
            this.chkUsdInIns.AutoSize = true;
            this.chkUsdInIns.Location = new System.Drawing.Point(109, 125);
            this.chkUsdInIns.Name = "chkUsdInIns";
            this.chkUsdInIns.Size = new System.Drawing.Size(115, 18);
            this.chkUsdInIns.TabIndex = 4;
            this.chkUsdInIns.Text = "Used in installation";
            this.chkUsdInIns.UseVisualStyleBackColor = true;
            // 
            // chkRequired
            // 
            this.chkRequired.AutoSize = true;
            this.chkRequired.Location = new System.Drawing.Point(109, 149);
            this.chkRequired.Name = "chkRequired";
            this.chkRequired.Size = new System.Drawing.Size(69, 18);
            this.chkRequired.TabIndex = 5;
            this.chkRequired.Text = "Required";
            this.chkRequired.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.txtTableName);
            this.groupBox2.Controls.Add(this.chkRequired);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.cbxDataType);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.chkUsdInIns);
            this.groupBox2.Controls.Add(this.txtFieldName);
            this.groupBox2.Controls.Add(this.txtFieldId);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(10, 86);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(494, 250);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Schema Details";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(413, 176);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "reqFields";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(413, 205);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 7;
            this.button2.Text = "hasData";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // frm_schema_details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(518, 439);
            this.Name = "frm_schema_details";
            this.Text = "Maintain Schema Details";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTableName;
        private System.Windows.Forms.TextBox txtFieldId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFieldName;
        private System.Windows.Forms.CheckBox chkUsdInIns;
        private System.Windows.Forms.ComboBox cbxDataType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkRequired;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}