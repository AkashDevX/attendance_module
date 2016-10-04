namespace cc_attendance.att_frm_trnxn
{
    partial class Frm_actvt_recipient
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
            this.cmb_actvty = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lst_rcpnt = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(3, 3);
            this.lst_masterlist.Size = new System.Drawing.Size(276, 156);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(521, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lst_rcpnt);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cmb_actvty);
            this.panel1.Size = new System.Drawing.Size(516, 394);
            this.panel1.Controls.SetChildIndex(this.cmb_actvty, 0);
            this.panel1.Controls.SetChildIndex(this.label1, 0);
            this.panel1.Controls.SetChildIndex(this.label2, 0);
            this.panel1.Controls.SetChildIndex(this.lst_rcpnt, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(412, 360);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(306, 360);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(200, 360);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(94, 360);
            // 
            // cmb_actvty
            // 
            this.cmb_actvty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_actvty.FormattingEnabled = true;
            this.cmb_actvty.Location = new System.Drawing.Point(75, 84);
            this.cmb_actvty.Name = "cmb_actvty";
            this.cmb_actvty.Size = new System.Drawing.Size(237, 22);
            this.cmb_actvty.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 14);
            this.label1.TabIndex = 20;
            this.label1.Text = "Activity";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(59, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(10, 14);
            this.label2.TabIndex = 21;
            this.label2.Text = ":";
            // 
            // lst_rcpnt
            // 
            this.lst_rcpnt.CheckBoxes = true;
            this.lst_rcpnt.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.lst_rcpnt.GridLines = true;
            this.lst_rcpnt.Location = new System.Drawing.Point(10, 122);
            this.lst_rcpnt.Name = "lst_rcpnt";
            this.lst_rcpnt.Size = new System.Drawing.Size(494, 223);
            this.lst_rcpnt.TabIndex = 22;
            this.lst_rcpnt.UseCompatibleStateImageBehavior = false;
            this.lst_rcpnt.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Recipient ID";
            this.columnHeader1.Width = 72;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Recipient Name";
            this.columnHeader2.Width = 145;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Phone Number";
            this.columnHeader3.Width = 87;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Email";
            this.columnHeader4.Width = 185;
            // 
            // Frm_actvt_recipient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(521, 458);
            this.MaximizeBox = false;
            this.Name = "Frm_actvt_recipient";
            this.Text = "Activity Recipient";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lst_rcpnt;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ComboBox cmb_actvty;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}