namespace cc_attendance.att_frm_master
{
    partial class Frm_Recipient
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
            this.txt_rcpnt_id = new System.Windows.Forms.TextBox();
            this.txt_repnt_name = new System.Windows.Forms.TextBox();
            this.txt_rcpnt_tp = new System.Windows.Forms.TextBox();
            this.txt_rcpnt__mail = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(0, 3);
            this.lst_masterlist.Size = new System.Drawing.Size(242, 226);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(520, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txt_rcpnt_id);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Size = new System.Drawing.Size(515, 280);
            this.panel1.Controls.SetChildIndex(this.groupBox2, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.label1, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.txt_rcpnt_id, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(411, 247);
            this.btnExit.Size = new System.Drawing.Size(96, 23);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(305, 247);
            this.btnCancel.Size = new System.Drawing.Size(96, 23);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(199, 247);
            this.btnPrint.Size = new System.Drawing.Size(96, 23);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(93, 247);
            this.btnSave.Size = new System.Drawing.Size(96, 23);
            // 
            // txt_rcpnt_id
            // 
            this.txt_rcpnt_id.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txt_rcpnt_id.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txt_rcpnt_id.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_rcpnt_id.Location = new System.Drawing.Point(187, 99);
            this.txt_rcpnt_id.Name = "txt_rcpnt_id";
            this.txt_rcpnt_id.Size = new System.Drawing.Size(130, 20);
            this.txt_rcpnt_id.TabIndex = 19;
            this.txt_rcpnt_id.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_rcpnt_id_KeyDown);
            // 
            // txt_repnt_name
            // 
            this.txt_repnt_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_repnt_name.Location = new System.Drawing.Point(179, 47);
            this.txt_repnt_name.Name = "txt_repnt_name";
            this.txt_repnt_name.Size = new System.Drawing.Size(225, 20);
            this.txt_repnt_name.TabIndex = 20;
            // 
            // txt_rcpnt_tp
            // 
            this.txt_rcpnt_tp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_rcpnt_tp.Location = new System.Drawing.Point(179, 73);
            this.txt_rcpnt_tp.MaxLength = 15;
            this.txt_rcpnt_tp.Name = "txt_rcpnt_tp";
            this.txt_rcpnt_tp.Size = new System.Drawing.Size(130, 20);
            this.txt_rcpnt_tp.TabIndex = 21;
            this.txt_rcpnt_tp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_rcpnt_tp_KeyPress);
            // 
            // txt_rcpnt__mail
            // 
            this.txt_rcpnt__mail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_rcpnt__mail.Location = new System.Drawing.Point(179, 102);
            this.txt_rcpnt__mail.Name = "txt_rcpnt__mail";
            this.txt_rcpnt__mail.Size = new System.Drawing.Size(225, 20);
            this.txt_rcpnt__mail.TabIndex = 22;
            this.txt_rcpnt__mail.TextChanged += new System.EventHandler(this.txt_rcpnt__mail_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(58, 105);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 14);
            this.label1.TabIndex = 23;
            this.label1.Text = "Recipient Id";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 14);
            this.label2.TabIndex = 24;
            this.label2.Text = "Recipient Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(50, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 14);
            this.label3.TabIndex = 25;
            this.label3.Text = "Telephone";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(50, 102);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 14);
            this.label4.TabIndex = 26;
            this.label4.Text = "E-Mail";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txt_rcpnt_tp);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txt_rcpnt__mail);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_repnt_name);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(8, 78);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(496, 146);
            this.groupBox2.TabIndex = 27;
            this.groupBox2.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(163, 102);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(10, 14);
            this.label8.TabIndex = 30;
            this.label8.Text = ":";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(163, 76);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(10, 14);
            this.label7.TabIndex = 29;
            this.label7.Text = ":";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(163, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(10, 14);
            this.label6.TabIndex = 28;
            this.label6.Text = ":";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(163, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(10, 14);
            this.label5.TabIndex = 27;
            this.label5.Text = ":";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Frm_Recipient
            // 
            this.ClientSize = new System.Drawing.Size(520, 344);
            this.Name = "Frm_Recipient";
            this.Text = "Add a recipient";
            this.Load += new System.EventHandler(this.Frm_Recipient_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_rcpnt__mail;
        private System.Windows.Forms.TextBox txt_rcpnt_tp;
        private System.Windows.Forms.TextBox txt_repnt_name;
        private System.Windows.Forms.TextBox txt_rcpnt_id;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
