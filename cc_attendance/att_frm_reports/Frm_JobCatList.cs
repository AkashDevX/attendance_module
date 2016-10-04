using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace cc_attendance.att_frm_reports
{
    public partial class Frm_JobCatList : frm_report_master
    {

        private bool sal_conf = false;        
        public bool Show_salary { get { return sal_conf; } set { sal_conf = value; } }
        private string _status = "";
        private string _statusDesc = "all";
        public Frm_JobCatList()
        {
            InitializeComponent();
            init();
        }

        private void Frm_JobCatList_Load(object sender, EventArgs e)
        {
            set_parameters();
        }

        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
        }

        protected override bool Valid_selection(out string error_code, out string error_string)
        {
            error_code = "";
            error_string = "";
            return true;
        }

        protected override void btn_exit_Click(object sender, EventArgs e)
        {
            base.btn_exit_Click(sender, e);
        }

        protected override void btn_reset_Click(object sender, EventArgs e)
        {
            base.btn_reset_Click(sender, e);
        }

        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            lbl_progress.Text = "           Loading... please wait.";
            lbl_progress.Refresh();
            btn_vwreport.Enabled = false;

            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            if (Report_doc.IsLoaded)
            {
                Report_doc.SetParameterValue("Title", "List of Job categories");
                Report_doc.SetParameterValue("paras", "status: " + _statusDesc);
            }
            lbl_progress.Text = "Select the type of the category status.";
            btn_vwreport.Enabled = true;
        }

        protected override string get_sql()
        {           

            string sql = "EXEC sp_getJobCategoryList '" + _status + "'";
            Console.WriteLine(sql);
            return sql;
        }
        private void radioBtn_active_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoBtn_active.Checked)
            {
                rdoBtn_inactive.Checked = false;
                rdoBtn_all.Checked = false;
                _status = "1";
                _statusDesc = "Active";
            }
            else if (rdoBtn_inactive.Checked)
            {
                rdoBtn_active.Checked = false;
                rdoBtn_all.Checked = false;
                _status = "0";
                _statusDesc = "Inactive";
            }
            else if (rdoBtn_all.Checked)
            {
                rdoBtn_active.Checked = false;
                rdoBtn_inactive.Checked = false;
                _status = "";
                _statusDesc = "All";
            }
        }
        
    }
}

