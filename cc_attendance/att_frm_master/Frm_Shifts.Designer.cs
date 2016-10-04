namespace cc_attendance.att_frm_master
{
    partial class Frm_Shifts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Shifts));
            this.lblshiftid = new System.Windows.Forms.Label();
            this.txt_shiftid = new System.Windows.Forms.TextBox();
            this.lblshiftname = new System.Windows.Forms.Label();
            this.txt_shiftname = new System.Windows.Forms.TextBox();
            this.dg_workrules = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_workrules)).BeginInit();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(10, 45);
            this.lst_masterlist.Size = new System.Drawing.Size(191, 282);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(10, 3);
            this.groupBox1.Size = new System.Drawing.Size(644, 48);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(568, 16);
            // 
            // txtSrchCode
            // 
            this.txtSrchCode.Size = new System.Drawing.Size(168, 20);
            // 
            // txtSrchDesc
            // 
            this.txtSrchDesc.Location = new System.Drawing.Point(369, 16);
            this.txtSrchDesc.Size = new System.Drawing.Size(191, 20);
            // 
            // lblSrchDesc
            // 
            this.lblSrchDesc.Location = new System.Drawing.Point(283, 16);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(667, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dg_workrules);
            this.panel1.Controls.Add(this.txt_shiftid);
            this.panel1.Controls.Add(this.lblshiftid);
            this.panel1.Controls.Add(this.txt_shiftname);
            this.panel1.Controls.Add(this.lblshiftname);
            this.panel1.Size = new System.Drawing.Size(662, 408);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.lblshiftname, 0);
            this.panel1.Controls.SetChildIndex(this.txt_shiftname, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.lblshiftid, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.txt_shiftid, 0);
            this.panel1.Controls.SetChildIndex(this.dg_workrules, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(570, 374);
            this.btnExit.Size = new System.Drawing.Size(84, 24);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(476, 374);
            this.btnCancel.Size = new System.Drawing.Size(84, 24);
            this.btnCancel.TabIndex = 5;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(382, 374);
            this.btnPrint.Size = new System.Drawing.Size(84, 24);
            this.btnPrint.TabIndex = 4;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(288, 374);
            this.btnSave.Size = new System.Drawing.Size(84, 24);
            this.btnSave.TabIndex = 3;
            // 
            // lblshiftid
            // 
            this.lblshiftid.AutoSize = true;
            this.lblshiftid.Location = new System.Drawing.Point(10, 64);
            this.lblshiftid.Name = "lblshiftid";
            this.lblshiftid.Size = new System.Drawing.Size(40, 14);
            this.lblshiftid.TabIndex = 19;
            this.lblshiftid.Text = "Shift Id";
            // 
            // txt_shiftid
            // 
            this.txt_shiftid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_shiftid.Location = new System.Drawing.Point(101, 64);
            this.txt_shiftid.MaxLength = 10;
            this.txt_shiftid.Name = "txt_shiftid";
            this.txt_shiftid.Size = new System.Drawing.Size(100, 20);
            this.txt_shiftid.TabIndex = 1;
            // 
            // lblshiftname
            // 
            this.lblshiftname.AutoSize = true;
            this.lblshiftname.Location = new System.Drawing.Point(293, 66);
            this.lblshiftname.Name = "lblshiftname";
            this.lblshiftname.Size = new System.Drawing.Size(59, 14);
            this.lblshiftname.TabIndex = 21;
            this.lblshiftname.Text = "Shift Name";
            // 
            // txt_shiftname
            // 
            this.txt_shiftname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_shiftname.Location = new System.Drawing.Point(379, 64);
            this.txt_shiftname.MaxLength = 25;
            this.txt_shiftname.Name = "txt_shiftname";
            this.txt_shiftname.Size = new System.Drawing.Size(263, 20);
            this.txt_shiftname.TabIndex = 2;
            // 
            // dg_workrules
            // 
            this.dg_workrules.AllowUserToAddRows = false;
            this.dg_workrules.AllowUserToDeleteRows = false;
            this.dg_workrules.BackgroundColor = System.Drawing.Color.Ivory;
            this.dg_workrules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_workrules.Location = new System.Drawing.Point(10, 105);
            this.dg_workrules.Name = "dg_workrules";
            this.dg_workrules.Size = new System.Drawing.Size(632, 256);
            this.dg_workrules.TabIndex = 23;
            // 
            // Frm_Shifts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(667, 472);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Frm_Shifts";
            this.Text = "Shift";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_workrules)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_shiftid;
        private System.Windows.Forms.Label lblshiftid;
        private System.Windows.Forms.Label lblshiftname;
        private System.Windows.Forms.TextBox txt_shiftname;
        private System.Windows.Forms.DataGridView dg_workrules;
    }
}