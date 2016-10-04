using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace cc_attendance.att_frm_master
{
    public partial class example1 : Form
    {
        public example1()
        {
            InitializeComponent();
            getDataConnectAddress();
        }

        public void getDataConnectAddress() {
            string value1 = "123";
            value1=textBox1.Text.Trim();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}