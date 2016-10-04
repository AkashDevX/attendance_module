using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace cc_attendance_test
{
    public partial class Progress : Form
    {
        public Progress()
        {
            InitializeComponent();

        }

        private void Progress_Load(object sender, EventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressControl1.Value < 100)
            {
                progressControl1.Value += 1;
            }
            else
            {
                timer1.Enabled = false;
                this.Hide();
                frmMain fm = new frmMain();
                fm.Show();
            }
        }
        
    }
}