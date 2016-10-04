namespace cc_attendance.att_frm_master
{
    partial class frmMast_03Attendance_Machine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMast_03Attendance_Machine));
            this.lbl_macid = new System.Windows.Forms.Label();
            this.txt_macid = new System.Windows.Forms.TextBox();
            this.lbl_macname = new System.Windows.Forms.Label();
            this.lbl_location = new System.Windows.Forms.Label();
            this.txt_location = new System.Windows.Forms.TextBox();
            this.txt_macname = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLicen = new System.Windows.Forms.TextBox();
            this.txtMachine = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBaudRt = new System.Windows.Forms.TextBox();
            this.grpCom = new System.Windows.Forms.GroupBox();
            this.chkUsingModem = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtComPort = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtWaitTime = new System.Windows.Forms.TextBox();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chkCom = new System.Windows.Forms.CheckBox();
            this.ChkNetwork = new System.Windows.Forms.CheckBox();
            this.grpNetwork = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtTimeOut = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtPortNum = new System.Windows.Forms.TextBox();
            this.chkProtocol = new System.Windows.Forms.CheckBox();
            this.txtTcpIp = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.chkUSB = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.grpCom.SuspendLayout();
            this.grpNetwork.SuspendLayout();
            this.SuspendLayout();
            // 
            // lst_masterlist
            // 
            this.lst_masterlist.Location = new System.Drawing.Point(4, 4);
            this.lst_masterlist.Size = new System.Drawing.Size(168, 184);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(8, 13);
            this.groupBox1.Size = new System.Drawing.Size(506, 48);
            // 
            // toolBar1
            // 
            this.toolBar1.Size = new System.Drawing.Size(523, 42);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ChkNetwork);
            this.panel1.Controls.Add(this.grpNetwork);
            this.panel1.Controls.Add(this.chkUSB);
            this.panel1.Controls.Add(this.chkCom);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.grpCom);
            this.panel1.Size = new System.Drawing.Size(518, 419);
            this.panel1.Controls.SetChildIndex(this.grpCom, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox2, 0);
            this.panel1.Controls.SetChildIndex(this.chkCom, 0);
            this.panel1.Controls.SetChildIndex(this.btnPrint, 0);
            this.panel1.Controls.SetChildIndex(this.btnCancel, 0);
            this.panel1.Controls.SetChildIndex(this.btnExit, 0);
            this.panel1.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel1.Controls.SetChildIndex(this.btnSave, 0);
            this.panel1.Controls.SetChildIndex(this.chkUSB, 0);
            this.panel1.Controls.SetChildIndex(this.grpNetwork, 0);
            this.panel1.Controls.SetChildIndex(this.ChkNetwork, 0);
            this.panel1.Controls.SetChildIndex(this.lst_masterlist, 0);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(414, 385);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(308, 385);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(202, 385);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(96, 385);
            // 
            // lbl_macid
            // 
            this.lbl_macid.AutoSize = true;
            this.lbl_macid.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_macid.ForeColor = System.Drawing.SystemColors.MenuText;
            this.lbl_macid.Location = new System.Drawing.Point(6, 16);
            this.lbl_macid.Name = "lbl_macid";
            this.lbl_macid.Size = new System.Drawing.Size(65, 14);
            this.lbl_macid.TabIndex = 19;
            this.lbl_macid.Text = "Machine ID :";
            // 
            // txt_macid
            // 
            this.txt_macid.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_macid.Location = new System.Drawing.Point(94, 10);
            this.txt_macid.MaxLength = 10;
            this.txt_macid.Name = "txt_macid";
            this.txt_macid.Size = new System.Drawing.Size(100, 20);
            this.txt_macid.TabIndex = 1;
            // 
            // lbl_macname
            // 
            this.lbl_macname.AutoSize = true;
            this.lbl_macname.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_macname.ForeColor = System.Drawing.SystemColors.MenuText;
            this.lbl_macname.Location = new System.Drawing.Point(6, 42);
            this.lbl_macname.Name = "lbl_macname";
            this.lbl_macname.Size = new System.Drawing.Size(83, 14);
            this.lbl_macname.TabIndex = 19;
            this.lbl_macname.Text = "Machine Name :";
            // 
            // lbl_location
            // 
            this.lbl_location.AutoSize = true;
            this.lbl_location.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_location.ForeColor = System.Drawing.SystemColors.MenuText;
            this.lbl_location.Location = new System.Drawing.Point(6, 68);
            this.lbl_location.Name = "lbl_location";
            this.lbl_location.Size = new System.Drawing.Size(54, 14);
            this.lbl_location.TabIndex = 19;
            this.lbl_location.Text = "Location :";
            // 
            // txt_location
            // 
            this.txt_location.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_location.Location = new System.Drawing.Point(94, 62);
            this.txt_location.MaxLength = 50;
            this.txt_location.Name = "txt_location";
            this.txt_location.Size = new System.Drawing.Size(179, 20);
            this.txt_location.TabIndex = 3;
            // 
            // txt_macname
            // 
            this.txt_macname.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_macname.Location = new System.Drawing.Point(94, 36);
            this.txt_macname.MaxLength = 50;
            this.txt_macname.Name = "txt_macname";
            this.txt_macname.Size = new System.Drawing.Size(179, 20);
            this.txt_macname.TabIndex = 2;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtLicen);
            this.groupBox2.Controls.Add(this.txtMachine);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtBaudRt);
            this.groupBox2.Controls.Add(this.lbl_macid);
            this.groupBox2.Controls.Add(this.lbl_location);
            this.groupBox2.Controls.Add(this.txt_location);
            this.groupBox2.Controls.Add(this.txt_macid);
            this.groupBox2.Controls.Add(this.lbl_macname);
            this.groupBox2.Controls.Add(this.txt_macname);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.groupBox2.Location = new System.Drawing.Point(10, 64);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(504, 89);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Basic";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label1.Location = new System.Drawing.Point(292, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 14);
            this.label1.TabIndex = 23;
            this.label1.Text = "Licens No. :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label2.Location = new System.Drawing.Point(292, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 14);
            this.label2.TabIndex = 25;
            this.label2.Text = "Machine Number :";
            // 
            // txtLicen
            // 
            this.txtLicen.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLicen.Location = new System.Drawing.Point(389, 62);
            this.txtLicen.MaxLength = 50;
            this.txtLicen.Name = "txtLicen";
            this.txtLicen.Size = new System.Drawing.Size(100, 20);
            this.txtLicen.TabIndex = 22;
            this.txtLicen.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLicen_KeyPress);
            // 
            // txtMachine
            // 
            this.txtMachine.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMachine.Location = new System.Drawing.Point(389, 10);
            this.txtMachine.MaxLength = 10;
            this.txtMachine.Name = "txtMachine";
            this.txtMachine.Size = new System.Drawing.Size(100, 20);
            this.txtMachine.TabIndex = 20;
            this.txtMachine.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMachine_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label3.Location = new System.Drawing.Point(292, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 14);
            this.label3.TabIndex = 24;
            this.label3.Text = "Baud Rate :";
            // 
            // txtBaudRt
            // 
            this.txtBaudRt.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBaudRt.Location = new System.Drawing.Point(389, 36);
            this.txtBaudRt.MaxLength = 50;
            this.txtBaudRt.Name = "txtBaudRt";
            this.txtBaudRt.Size = new System.Drawing.Size(100, 20);
            this.txtBaudRt.TabIndex = 21;
            this.txtBaudRt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBaudRt_KeyPress);
            // 
            // grpCom
            // 
            this.grpCom.Controls.Add(this.chkUsingModem);
            this.grpCom.Controls.Add(this.label6);
            this.grpCom.Controls.Add(this.txtComPort);
            this.grpCom.Controls.Add(this.label4);
            this.grpCom.Controls.Add(this.txtWaitTime);
            this.grpCom.Controls.Add(this.txtTel);
            this.grpCom.Controls.Add(this.label5);
            this.grpCom.Enabled = false;
            this.grpCom.Location = new System.Drawing.Point(8, 177);
            this.grpCom.Name = "grpCom";
            this.grpCom.Size = new System.Drawing.Size(504, 67);
            this.grpCom.TabIndex = 21;
            this.grpCom.TabStop = false;
            // 
            // chkUsingModem
            // 
            this.chkUsingModem.AutoSize = true;
            this.chkUsingModem.Location = new System.Drawing.Point(11, 40);
            this.chkUsingModem.Name = "chkUsingModem";
            this.chkUsingModem.Size = new System.Drawing.Size(136, 18);
            this.chkUsingModem.TabIndex = 28;
            this.chkUsingModem.Text = "Connect Using Modem.";
            this.chkUsingModem.UseVisualStyleBackColor = true;
            this.chkUsingModem.CheckedChanged += new System.EventHandler(this.chkUsingModem_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(294, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 14);
            this.label6.TabIndex = 32;
            this.label6.Text = "Wait Dial time :";
            // 
            // txtComPort
            // 
            this.txtComPort.Enabled = false;
            this.txtComPort.Location = new System.Drawing.Point(117, 13);
            this.txtComPort.Name = "txtComPort";
            this.txtComPort.Size = new System.Drawing.Size(124, 20);
            this.txtComPort.TabIndex = 26;
            this.txtComPort.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtComPort_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 14);
            this.label4.TabIndex = 25;
            this.label4.Text = "Comport Number :";
            // 
            // txtWaitTime
            // 
            this.txtWaitTime.Enabled = false;
            this.txtWaitTime.Location = new System.Drawing.Point(391, 13);
            this.txtWaitTime.MaxLength = 50;
            this.txtWaitTime.Name = "txtWaitTime";
            this.txtWaitTime.Size = new System.Drawing.Size(100, 20);
            this.txtWaitTime.TabIndex = 31;
            this.txtWaitTime.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWaitTime_KeyPress);
            // 
            // txtTel
            // 
            this.txtTel.Location = new System.Drawing.Point(391, 38);
            this.txtTel.MaxLength = 50;
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(100, 20);
            this.txtTel.TabIndex = 29;
            this.txtTel.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTel_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(294, 41);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 14);
            this.label5.TabIndex = 30;
            this.label5.Text = "Tele. Number :";
            // 
            // chkCom
            // 
            this.chkCom.AutoSize = true;
            this.chkCom.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCom.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.chkCom.Location = new System.Drawing.Point(10, 163);
            this.chkCom.Name = "chkCom";
            this.chkCom.Size = new System.Drawing.Size(165, 18);
            this.chkCom.TabIndex = 0;
            this.chkCom.Text = "Comport Communication";
            this.chkCom.UseVisualStyleBackColor = true;
            this.chkCom.CheckedChanged += new System.EventHandler(this.chkCom_CheckedChanged);
            // 
            // ChkNetwork
            // 
            this.ChkNetwork.AutoSize = true;
            this.ChkNetwork.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkNetwork.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.ChkNetwork.Location = new System.Drawing.Point(10, 253);
            this.ChkNetwork.Name = "ChkNetwork";
            this.ChkNetwork.Size = new System.Drawing.Size(209, 18);
            this.ChkNetwork.TabIndex = 22;
            this.ChkNetwork.Text = "Network (TCP/IP) Communication";
            this.ChkNetwork.UseVisualStyleBackColor = true;
            this.ChkNetwork.CheckedChanged += new System.EventHandler(this.ChkNetwork_CheckedChanged);
            // 
            // grpNetwork
            // 
            this.grpNetwork.Controls.Add(this.label11);
            this.grpNetwork.Controls.Add(this.label10);
            this.grpNetwork.Controls.Add(this.txtTimeOut);
            this.grpNetwork.Controls.Add(this.label7);
            this.grpNetwork.Controls.Add(this.txtPassword);
            this.grpNetwork.Controls.Add(this.label8);
            this.grpNetwork.Controls.Add(this.txtPortNum);
            this.grpNetwork.Controls.Add(this.chkProtocol);
            this.grpNetwork.Controls.Add(this.txtTcpIp);
            this.grpNetwork.Controls.Add(this.label9);
            this.grpNetwork.Enabled = false;
            this.grpNetwork.Location = new System.Drawing.Point(8, 268);
            this.grpNetwork.Name = "grpNetwork";
            this.grpNetwork.Size = new System.Drawing.Size(504, 85);
            this.grpNetwork.TabIndex = 23;
            this.grpNetwork.TabStop = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(433, 42);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(29, 14);
            this.label11.TabIndex = 35;
            this.label11.Text = "(ms)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(255, 42);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 14);
            this.label10.TabIndex = 34;
            this.label10.Text = "Time Out :";
            // 
            // txtTimeOut
            // 
            this.txtTimeOut.Location = new System.Drawing.Point(320, 39);
            this.txtTimeOut.MaxLength = 50;
            this.txtTimeOut.Name = "txtTimeOut";
            this.txtTimeOut.Size = new System.Drawing.Size(109, 20);
            this.txtTimeOut.TabIndex = 33;
            this.txtTimeOut.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeOut_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(255, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 14);
            this.label7.TabIndex = 32;
            this.label7.Text = "Password :";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(320, 13);
            this.txtPassword.MaxLength = 50;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(128, 20);
            this.txtPassword.TabIndex = 31;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 42);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 14);
            this.label8.TabIndex = 30;
            this.label8.Text = "Port Number :";
            // 
            // txtPortNum
            // 
            this.txtPortNum.Location = new System.Drawing.Point(117, 40);
            this.txtPortNum.MaxLength = 50;
            this.txtPortNum.Name = "txtPortNum";
            this.txtPortNum.Size = new System.Drawing.Size(100, 20);
            this.txtPortNum.TabIndex = 29;
            this.txtPortNum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPortNum_KeyPress);
            // 
            // chkProtocol
            // 
            this.chkProtocol.AutoSize = true;
            this.chkProtocol.Location = new System.Drawing.Point(11, 64);
            this.chkProtocol.Name = "chkProtocol";
            this.chkProtocol.Size = new System.Drawing.Size(95, 18);
            this.chkProtocol.TabIndex = 28;
            this.chkProtocol.Text = "Using Protocol";
            this.chkProtocol.UseVisualStyleBackColor = true;
            // 
            // txtTcpIp
            // 
            this.txtTcpIp.Location = new System.Drawing.Point(117, 13);
            this.txtTcpIp.Name = "txtTcpIp";
            this.txtTcpIp.Size = new System.Drawing.Size(74, 20);
            this.txtTcpIp.TabIndex = 26;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 14);
            this.label9.TabIndex = 25;
            this.label9.Text = "TCP / IP Address :";
            // 
            // chkUSB
            // 
            this.chkUSB.AutoSize = true;
            this.chkUSB.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUSB.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.chkUSB.Location = new System.Drawing.Point(8, 359);
            this.chkUSB.Name = "chkUSB";
            this.chkUSB.Size = new System.Drawing.Size(137, 18);
            this.chkUSB.TabIndex = 24;
            this.chkUSB.Text = "USB Communication";
            this.chkUSB.UseVisualStyleBackColor = true;
            // 
            // frmMast_03Attendance_Machine
            // 
            this.ClientSize = new System.Drawing.Size(523, 483);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMast_03Attendance_Machine";
            this.Text = "Attendance Machine";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMode)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpCom.ResumeLayout(false);
            this.grpCom.PerformLayout();
            this.grpNetwork.ResumeLayout(false);
            this.grpNetwork.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_macid;
        private System.Windows.Forms.TextBox txt_macid;
        private System.Windows.Forms.TextBox txt_macname;
        private System.Windows.Forms.TextBox txt_location;
        private System.Windows.Forms.Label lbl_macname;
        private System.Windows.Forms.Label lbl_location;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox grpCom;
        private System.Windows.Forms.CheckBox chkCom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLicen;
        private System.Windows.Forms.TextBox txtMachine;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBaudRt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtWaitTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.CheckBox chkUsingModem;
        private System.Windows.Forms.TextBox txtComPort;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox ChkNetwork;
        private System.Windows.Forms.GroupBox grpNetwork;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtPortNum;
        private System.Windows.Forms.CheckBox chkProtocol;
        private System.Windows.Forms.TextBox txtTcpIp;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox chkUSB;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtTimeOut;
    }
}
