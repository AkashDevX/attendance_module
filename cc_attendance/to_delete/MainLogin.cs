using SSLib;
using System;
using Settings;
using System.Data;
using SSLib.Classes;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.ComponentModel;
using System.Data.SqlClient;

namespace Sedna_buty_main
{	
	public class MainLogin : System.Windows.Forms.Form
	{	
		private RosethMain rosethMain = null;
		private string[] loginInfo = null;
		private System.Windows.Forms.Button buttonCyberOk;
		private System.Windows.Forms.TextBox textBoxCyberUsr;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox textBoxCyberPwd;
		private System.Windows.Forms.Button buttonCyberCancel;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label4;
		private SSLib.UserControls.FlatComboBox cmb_db;
		private SSLib.UserControls.FlatComboBox cmb_Company;

		private System.ComponentModel.Container components = null;
		
		#region Properties
		public RosethMain Rosethmain
		{
			set
			{
				this.rosethMain = value;
			}
		}
		#endregion

		#region Constructor & Dispose
		public MainLogin()
		{			
			InitializeComponent();

			LoadDB();			

			SSLib.Classes.LogIn.Suite_Connection = new DBConnection(XMLParser.GetSuiteConnectionString(cmb_db.SelectedItem.ToString()));
			SSLib.Classes.LogIn.SRM_Connection = new DBConnection(XMLParser.GetSRMConnectionString (cmb_db.SelectedItem.ToString()));
			SSLib.Classes.LogIn.SFM_Connection = new DBConnection(XMLParser.GetSFMConnectionString (cmb_db.SelectedItem.ToString()));

			LoadCompany();
			SSLib.Classes.LogIn.SRMExists = true;
			SSLib.Classes.LogIn.SFMExists = true;
		}	
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#endregion

		#region Methods
		private void setDatabase()
		{			
			if (LogIn.SRMExists)
			{	
				LogIn.Suite_Connection = new DBConnection(XMLParser.GetSuiteConnectionString(cmb_db.SelectedItem.ToString()));
				LogIn.SRM_Connection = new DBConnection(XMLParser.GetSRMConnectionString(cmb_db.SelectedItem.ToString()));
			}			
			if (SSLib.Classes.LogIn.SFMExists)
			{  				
				new DBConnection(XMLParser.GetSuiteConnectionString(cmb_db.SelectedItem.ToString()));
			}
			else
			{
				new DBConnection(XMLParser.GetSuiteConnectionString(cmb_db.SelectedItem.ToString()));
			}
		}


		public static string ComputeMD5Hash(string str2enc)
		{
			System.Text.UTF8Encoding ue = new System.Text.UTF8Encoding();
			byte[] bytes = ue.GetBytes(str2enc);
			System.Security.Cryptography.MD5CryptoServiceProvider md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
			byte[] hashBytes = md5.ComputeHash(bytes);
			string hashString = "";  
			for(int i=0;i<hashBytes.Length;i++)
			{
				hashString += Convert.ToString(hashBytes[i],16).PadLeft(2,'0');
			}			
			return hashString.PadLeft(32,'0');
		}

		private void LoadDB()
		{
			string[] arrdb = new string[1];
			arrdb[0] = "Live";
			cmb_db.Items.AddRange(arrdb);
			cmb_db.SelectedIndex = 0;
		}
		private void LoadCompany()
		{
			Cls_company[] company = Cls_company.GetAllCompany();
			cmb_Company.Items.AddRange(company);
			cmb_Company.SelectedIndex = 0;
		}
		#endregion

		#region Form Events
		private void buttonCyberOk_Click(object sender, System.EventArgs e)
		{
			setDatabase();
			this.loginInfo = new String[]{this.textBoxCyberUsr.Text, this.textBoxCyberPwd.Text};
			LogIn.CompanyID = ((Cls_company)cmb_Company.SelectedItem).CompanyID;
			try
			{
				if (this.CheckforFirstLogin())
				{
					DataRow row = SSLib.Classes.LogIn.Suite_Connection.GetSingleRow("SELECT * FROM SS_Users WHERE User_Name='" + loginInfo[0] + "' AND User_Password='" + ComputeMD5Hash(loginInfo[1]) + "'");
					if(row != null)
					{
						SSLib.Classes.LogIn.UserLevel = row["User_Level"].ToString();
						SSLib.Classes.LogIn.DefaultLanguage = (row["User_Language"].ToString()) == "english" ? true : false;
						SSLib.Classes.LogIn.mssuser_thisUser = new SSLib.SSUser(row["User_Name"].ToString(), SSLib.Classes.LogIn.UserLevel,"",row["User_Code"].ToString());
						//SSLib.LogIn.mssuser_thisUser.Language = row["User_Language"].ToString();
						this.Hide();
						
						rosethMain.ShowDialog();	
					}
				}
				else
				{
					this.textBoxCyberUsr.Text = "";
					this.textBoxCyberPwd.Text = "";
					this.textBoxCyberUsr.Select();
					MessageBox.Show(this, "Wrong Username or bad Password, Please try again!");
				}
			}
			catch(SqlException ex)
			{
				MessageBox.Show("Error "+ex.Message+ex.TargetSite);
				Application.Exit();
			}
		}
		private bool CheckforFirstLogin()
		{
			DataRow row = SSLib.Classes.LogIn.Suite_Connection.GetSingleRow("SELECT * FROM SS_Users WHERE User_Name='" + loginInfo[0] +  "'");
			if(row == null)
			{
				MessageBox.Show(this, "Could not authenticate user.\nSystem Quitting!");
				Application.Exit();
				return false;
			}
			else
			{
				return true;
			}
		}


		private void buttonCyberCancel_Click(object sender, System.EventArgs e)
		{
			Application.Exit();
		}
		#endregion

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(MainLogin));
			this.buttonCyberOk = new System.Windows.Forms.Button();
			this.textBoxCyberUsr = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.textBoxCyberPwd = new System.Windows.Forms.TextBox();
			this.buttonCyberCancel = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.cmb_db = new SSLib.UserControls.FlatComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.cmb_Company = new SSLib.UserControls.FlatComboBox();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// buttonCyberOk
			// 
			this.buttonCyberOk.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(250)), ((System.Byte)(240)), ((System.Byte)(200)));
			this.buttonCyberOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonCyberOk.Location = new System.Drawing.Point(51, 144);
			this.buttonCyberOk.Name = "buttonCyberOk";
			this.buttonCyberOk.Size = new System.Drawing.Size(72, 24);
			this.buttonCyberOk.TabIndex = 5;
			this.buttonCyberOk.Text = "&OK";
			this.buttonCyberOk.Click += new System.EventHandler(this.buttonCyberOk_Click);
			// 
			// textBoxCyberUsr
			// 
			this.textBoxCyberUsr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBoxCyberUsr.Location = new System.Drawing.Point(112, 16);
			this.textBoxCyberUsr.Name = "textBoxCyberUsr";
			this.textBoxCyberUsr.Size = new System.Drawing.Size(152, 20);
			this.textBoxCyberUsr.TabIndex = 1;
			this.textBoxCyberUsr.Text = "admin";
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(255)), ((System.Byte)(255)), ((System.Byte)(238)));
			this.label1.Location = new System.Drawing.Point(16, 16);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(56, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Username";
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(255)), ((System.Byte)(255)), ((System.Byte)(238)));
			this.label2.Location = new System.Drawing.Point(16, 48);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(56, 16);
			this.label2.TabIndex = 0;
			this.label2.Text = "Password";
			// 
			// textBoxCyberPwd
			// 
			this.textBoxCyberPwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBoxCyberPwd.Location = new System.Drawing.Point(112, 48);
			this.textBoxCyberPwd.Name = "textBoxCyberPwd";
			this.textBoxCyberPwd.PasswordChar = '*';
			this.textBoxCyberPwd.Size = new System.Drawing.Size(152, 20);
			this.textBoxCyberPwd.TabIndex = 2;
			this.textBoxCyberPwd.Text = "admin";
			// 
			// buttonCyberCancel
			// 
			this.buttonCyberCancel.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(250)), ((System.Byte)(240)), ((System.Byte)(200)));
			this.buttonCyberCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonCyberCancel.Location = new System.Drawing.Point(150, 144);
			this.buttonCyberCancel.Name = "buttonCyberCancel";
			this.buttonCyberCancel.Size = new System.Drawing.Size(72, 24);
			this.buttonCyberCancel.TabIndex = 6;
			this.buttonCyberCancel.Text = "&Cancel";
			this.buttonCyberCancel.Click += new System.EventHandler(this.buttonCyberCancel_Click);
			// 
			// label3
			// 
			this.label3.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(255)), ((System.Byte)(255)), ((System.Byte)(238)));
			this.label3.Location = new System.Drawing.Point(16, 80);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(56, 16);
			this.label3.TabIndex = 0;
			this.label3.Text = "Database";
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(255)), ((System.Byte)(255)), ((System.Byte)(238)));
			this.groupBox1.Controls.Add(this.cmb_Company);
			this.groupBox1.Controls.Add(this.cmb_db);
			this.groupBox1.Controls.Add(this.buttonCyberOk);
			this.groupBox1.Controls.Add(this.textBoxCyberUsr);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.textBoxCyberPwd);
			this.groupBox1.Controls.Add(this.buttonCyberCancel);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Location = new System.Drawing.Point(8, 8);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(272, 176);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			// 
			// cmb_db
			// 
			this.cmb_db.Location = new System.Drawing.Point(112, 80);
			this.cmb_db.Name = "cmb_db";
			this.cmb_db.Size = new System.Drawing.Size(152, 21);
			this.cmb_db.TabIndex = 7;
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(255)), ((System.Byte)(255)), ((System.Byte)(238)));
			this.label4.Location = new System.Drawing.Point(16, 112);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(56, 16);
			this.label4.TabIndex = 0;
			this.label4.Text = "Company";
			// 
			// cmb_Company
			// 
			this.cmb_Company.Location = new System.Drawing.Point(112, 112);
			this.cmb_Company.Name = "cmb_Company";
			this.cmb_Company.Size = new System.Drawing.Size(152, 21);
			this.cmb_Company.TabIndex = 8;
			// 
			// MainLogin
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(255)), ((System.Byte)(255)), ((System.Byte)(238)));
			this.ClientSize = new System.Drawing.Size(288, 194);
			this.Controls.Add(this.groupBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainLogin";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Login";
			this.groupBox1.ResumeLayout(false);
			this.ResumeLayout(false);

		}
		#endregion

	}
}
