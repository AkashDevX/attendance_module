using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using SSLib;
using SSLib.Classes;
using Settings;
using cc_attendance;
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;
using cc_attendance.att_frm_master;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_frm_trnxn;
using System.Diagnostics;
using System.IO;
using DB_Initializer;
//using ZDC2911;

namespace cc_attendance.att_frm_master
{
    public partial class frm_dashboard : Form
    {
        public frm_dashboard()
        {
            InitializeComponent();
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "Dashboard";
            LoadReportsToDashboard();
        }

        private void LoadReportsToDashboard()
        {
            try
            {
                string dept = "%%";
                string jobCat = "%%";
                string sql = string.Empty;
                DataTable dataTable = null;
                DateTime now = DateTime.Now;
                DateTime from = new DateTime(now.Year, now.Month, 1);
                //DateTime from = DateTime.Parse("1930-01-01");

                DateTime dobTo = from.AddMonths(1).AddDays(-1);
                //DateTime dobTo = DateTime.Parse("2020-12-31");
                string dobProc = "sp_birthday_listing";

                DateTime retTo = from.AddMonths(3).AddDays(-1);
                //DateTime retTo = DateTime.Parse("2020-12-31");
                string retProc = "sp_retirement_date_listing";

                DateTime conExpTo = from.AddMonths(3).AddDays(-1);
                //DateTime conExpTo = DateTime.Parse("2020-12-31");
                string conExpProc = "sp_contract_expiration";

                sql = "EXEC " + dobProc + " '" + dept + "', '" + jobCat + "', '" + from + "', '" + dobTo + "'";
                Console.WriteLine(sql);
                dataTable = LogIn.HR_Connection.GetDataTable(sql);
                lblDobPeriod.Text = "(From " + from.ToString("yyyy-MM-dd") + " To " + dobTo.ToString("yyyy-MM-dd") + ")";
                dgvDob.DataSource = dataTable;
                sql = string.Empty;
                dataTable = null;

                sql = "EXEC " + retProc + " '" + dept + "', '" + jobCat + "', '" + from + "', '" + retTo + "'";
                Console.WriteLine(sql);
                dataTable = LogIn.HR_Connection.GetDataTable(sql);
                lblRetPeriod.Text = "(From " + from.ToString("yyyy-MM-dd") + " To " + retTo.ToString("yyyy-MM-dd") + ")";
                dgvRet.DataSource = dataTable;
                sql = string.Empty;
                dataTable = null;

                sql = "EXEC " + conExpProc + " '" + dept + "', '" + jobCat + "', '" + from + "', '" + conExpTo + "'";
                Console.WriteLine(sql);
                dataTable = LogIn.HR_Connection.GetDataTable(sql);
                lblConExpPeriod.Text = "(From " + from.ToString("yyyy-MM-dd") + " To " + conExpTo.ToString("yyyy-MM-dd") + ")";
                dgvConExp.DataSource = dataTable;
                sql = string.Empty;
                dataTable = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}