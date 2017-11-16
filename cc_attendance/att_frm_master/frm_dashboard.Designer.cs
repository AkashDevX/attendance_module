namespace cc_attendance.att_frm_master
{
    partial class frm_dashboard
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
            this.btnClose = new System.Windows.Forms.Button();
            this.dgvConExp = new System.Windows.Forms.DataGridView();
            this.lblConExpPeriod = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDob = new System.Windows.Forms.DataGridView();
            this.dgvRet = new System.Windows.Forms.DataGridView();
            this.lblRetPeriod = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDobPeriod = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConExp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDob)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRet)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(755, 550);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 22;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgvConExp
            // 
            this.dgvConExp.AllowUserToAddRows = false;
            this.dgvConExp.AllowUserToDeleteRows = false;
            this.dgvConExp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvConExp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConExp.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvConExp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvConExp.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvConExp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConExp.Location = new System.Drawing.Point(15, 394);
            this.dgvConExp.MultiSelect = false;
            this.dgvConExp.Name = "dgvConExp";
            this.dgvConExp.ReadOnly = true;
            this.dgvConExp.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConExp.Size = new System.Drawing.Size(815, 150);
            this.dgvConExp.TabIndex = 18;
            // 
            // lblConExpPeriod
            // 
            this.lblConExpPeriod.AutoSize = true;
            this.lblConExpPeriod.BackColor = System.Drawing.Color.Transparent;
            this.lblConExpPeriod.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConExpPeriod.Location = new System.Drawing.Point(153, 375);
            this.lblConExpPeriod.Name = "lblConExpPeriod";
            this.lblConExpPeriod.Size = new System.Drawing.Size(46, 16);
            this.lblConExpPeriod.TabIndex = 21;
            this.lblConExpPeriod.Text = "label4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 375);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "Contract Expiration";
            // 
            // dgvDob
            // 
            this.dgvDob.AllowUserToAddRows = false;
            this.dgvDob.AllowUserToDeleteRows = false;
            this.dgvDob.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDob.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDob.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvDob.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDob.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvDob.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDob.Location = new System.Drawing.Point(15, 28);
            this.dgvDob.MultiSelect = false;
            this.dgvDob.Name = "dgvDob";
            this.dgvDob.ReadOnly = true;
            this.dgvDob.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDob.Size = new System.Drawing.Size(815, 150);
            this.dgvDob.TabIndex = 16;
            // 
            // dgvRet
            // 
            this.dgvRet.AllowUserToAddRows = false;
            this.dgvRet.AllowUserToDeleteRows = false;
            this.dgvRet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRet.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvRet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRet.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvRet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRet.Location = new System.Drawing.Point(15, 211);
            this.dgvRet.MultiSelect = false;
            this.dgvRet.Name = "dgvRet";
            this.dgvRet.ReadOnly = true;
            this.dgvRet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRet.Size = new System.Drawing.Size(815, 150);
            this.dgvRet.TabIndex = 17;
            // 
            // lblRetPeriod
            // 
            this.lblRetPeriod.AutoSize = true;
            this.lblRetPeriod.BackColor = System.Drawing.Color.Transparent;
            this.lblRetPeriod.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRetPeriod.Location = new System.Drawing.Point(97, 192);
            this.lblRetPeriod.Name = "lblRetPeriod";
            this.lblRetPeriod.Size = new System.Drawing.Size(46, 16);
            this.lblRetPeriod.TabIndex = 20;
            this.lblRetPeriod.Text = "label4";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 192);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "Retirement";
            // 
            // lblDobPeriod
            // 
            this.lblDobPeriod.AutoSize = true;
            this.lblDobPeriod.BackColor = System.Drawing.Color.Transparent;
            this.lblDobPeriod.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDobPeriod.Location = new System.Drawing.Point(127, 9);
            this.lblDobPeriod.Name = "lblDobPeriod";
            this.lblDobPeriod.Size = new System.Drawing.Size(46, 16);
            this.lblDobPeriod.TabIndex = 19;
            this.lblDobPeriod.Text = "label4";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "Birthday Listing";
            // 
            // frm_dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(842, 585);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblConExpPeriod);
            this.Controls.Add(this.lblRetPeriod);
            this.Controls.Add(this.lblDobPeriod);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvConExp);
            this.Controls.Add(this.dgvRet);
            this.Controls.Add(this.dgvDob);
            this.Name = "frm_dashboard";
            this.Text = "frm_dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvConExp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDob)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgvConExp;
        private System.Windows.Forms.Label lblConExpPeriod;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvDob;
        private System.Windows.Forms.DataGridView dgvRet;
        private System.Windows.Forms.Label lblRetPeriod;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDobPeriod;
        private System.Windows.Forms.Label label1;

    }
}