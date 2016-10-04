using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace cc_attendance_test
{
    public partial class LoginBg : Form
    {
        public LoginBg()
        {
            InitializeComponent();
        }

        private void LoginBg_Load(object sender, EventArgs e)
        {
            frm_login login = new frm_login();
            login.ShowDialog();
            if (login.GetAuthent_Status())
            {
                frmMain main = new frmMain();
                main.Show();
                this.Hide();
            }
            else
            {
                this.Dispose();
            }
        }
    }
}