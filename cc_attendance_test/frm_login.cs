using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
////using sec_utilities;                                 //prasad

//namespace Payroll_suite                                // prasad
namespace cc_attendance_test
{
    public partial class frm_login : Form
    {
        ////cls_version mc_ver = new cls_version();      //prasad
        ////mdf_pw mdf = new mdf_pw();                    //prasad

        private bool Authenticated = false;
       
        public frm_login()
        {
            InitializeComponent();
            ////this.Text = "Login - Payroll system ver " + mc_ver.version_no();                                    //prasad
            set_initials();
            btn_ok.Select();
        }
        //[STAThread]
        //static void Main()
        //{
        //    Application.Run(new frm_login());
        //}
        //public static void exitapp()
        //{
        //    Application.Exit();
        //}
        private void set_initials()
        {
            System.Configuration.AppSettingsReader setreader = new System.Configuration.AppSettingsReader();
            string constring = (string)setreader.GetValue("HRcnxn", typeof(string));

            SSLib.Classes.LogIn.HR_Connection = new DBConnection(constring);
            SSLib.Classes.LogIn.Suite_Connection = new DBConnection(constring);

        }
        private bool valid_login()
        {
            bool valid = true; int i = 1;
            while (valid && i < 3)
            {
                valid = vald_each(i);
                i++;
            }
            return valid;
        }
        private bool vald_each(int i)
        {
            bool valid = false;
            //switch (i)                         /// prasad- commented all
            //{
            //    case 1:
            //        valid = txt_pw.Text.ToString().Length > 0 && txt_userid.Text.ToString().Length > 0;
            //        break;
            //    case 2:
            //        string sql = "SELECT * FROM SS_Users WHERE User_Name ='" + txt_userid.Text + "'" +
            //                     " AND User_Password ='" + mdf.ComputeMD5Hash(txt_pw.Text) + "'"; // pwdjina
            //        Console.WriteLine(sql);
            //        try
            //        {
            //            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            //            valid = dt.Rows.Count > 0;
            //            if (valid)
            //            {
            //                LogIn.mssuser_thisUser = new SSUser(dt.Rows[0]["User_Name"].ToString(),
            //                    dt.Rows[0]["User_Level"].ToString(),
            //                    "db name",
            //                    dt.Rows[0]["User_Code"].ToString());
            //            }
            //        }
            //        catch (Exception e)
            //        {
            //            valid = false;
            //            MessageBox.Show(e.Message);
            //        }
            //        break;
            //}
            return valid;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_exit_Click_1(object sender, EventArgs e)
        {           
            this.Close();
        }

        private void btn_ok_Click_1(object sender, EventArgs e)
        {
            // //Console.WriteLine(mdf.ComputeMD5Hash(txt_pw.Text));  //prasad

            ////if (valid_login())              //prasad
            // //{                              //prasad
                
                    Authenticated = true;
                    this.Close();

            //// }                      //prasad
            //// else                    //prasad
           //// {
                    //// MessageBox.Show("Invalid login attempt", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);   //prasad
            ////}            
        }

        internal bool GetAuthent_Status()
        {            
            return Authenticated;
        }

        private void txt_pw_KeyPress(object sender, KeyPressEventArgs e)
        {            
            if((e.KeyChar).Equals((char)13))
            {
                btn_ok_Click_1(btn_ok, null);
            }
        }

        private void txt_userid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar).Equals((char)13))
            {
                txt_pw.Focus();                                
            }
        }

        private void frm_login_Load(object sender, EventArgs e)
        {
            txt_userid.Text = "administrator";
            txt_userid.Focus();
        }

    }
}