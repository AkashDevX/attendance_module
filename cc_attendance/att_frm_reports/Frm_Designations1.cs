using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace cc_attendance.att_frm_reports
{
    public partial class Frm_Designations : cc_attendance.att_frm_reports.frm_report_master
    {
        private string _status = "";
        private string _statusDesc = "all";   

        public Frm_Designations()
        {
            InitializeComponent();
            init();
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
            lbl_progress.Text = "          Loading... Please wait.";
            lbl_progress.Refresh();         
            
            btn_exit.Enabled = false;

            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            if (Report_doc.IsLoaded)
            {
                Report_doc.SetParameterValue("Title", "List of Designations");
                Report_doc.SetParameterValue("paras", "status: "+_statusDesc);
            }
            btn_exit.Enabled = true;
            lbl_progress.Text = "Select the type of the designation status.";
        }
        
        protected override string get_sql()
        {

            string sql = "EXEC sp_getDesignationsList '" + _status + "'";
            Console.WriteLine(sql);
            return sql;
        }

        

        private void Frm_Designations_Load(object sender, EventArgs e)
        {
            set_parameters();   
        }

        private void radioBtn_active_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtn_active.Checked)
            {
                radioBtn_inactive.Checked = false;
                radioBtn_all.Checked = false;
                _status = "1";
                _statusDesc = "Active";
            }
            else if (radioBtn_inactive.Checked)
            {
                radioBtn_active.Checked = false;
                radioBtn_all.Checked = false;
                _status = "0";
                _statusDesc = "Inactive";
            }
            else if (radioBtn_all.Checked)
            {
                radioBtn_active.Checked = false;
                radioBtn_inactive.Checked = false;
                _status = "";
                _statusDesc = "All";
            }
        }
    }
}

