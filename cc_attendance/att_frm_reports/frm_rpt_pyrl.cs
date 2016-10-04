using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using cc_attendance.att_cls_master;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_frm_master;
using cc_attendance.att_frm_trnxn;
using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using cc_payroll.pyrl_cls_master;

namespace cc_attendance.att_frm_reports
{
    public partial class frm_rpt_pyrl : cc_attendance.att_frm_reports.frm_report_master
    {
        private string mstr_selection = "";
        cls_pyrProcess_state objPyrl = new cls_pyrProcess_state();

        public frm_rpt_pyrl()
        {
            InitializeComponent();
            init();

        }
        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
            load_combos();
            cmb_job_cat.SelectedIndex = -1;           
            //btn_reset.Hide();
        }
        private void load_combos()
        {
            cmb_job_cat.Items.Clear();
            cmb_job_cat.Items.AddRange(Cls_JobCategory.Get_AllActiveCategory());
            cmb_job_cat.DisplayMember = "_Description";
            cmb_job_cat.ValueMember = "_Code";
        }
        protected override bool Valid_selection(out string error_code, out string error_string)
        {
            error_code = "";
            error_string = "";
            return true;
        }
        protected override void btn_vwreport_Click(object sender, EventArgs e)
        { 
            string yymm = dtp_month.Value.Year.ToString() + dtp_month.Value.Month.ToString().PadLeft(2, '0');
            if (null == objPyrl.checkState(yymm) || "1" == objPyrl.checkState(yymm))
            {
                #region ViewReport
                Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                base.btn_vwreport_Click(sender, e);
                if (Report_doc.IsLoaded)
                {
                Report_doc.SetParameterValue("Title", "Payroll for the month of " + yymm);
                
                }
                #endregion
            }
            else
            {
                MessageBox.Show("Allowances has changed.Process\n payroll again.", "process payroll", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }          

        }
        protected override void btn_reset_Click(object sender, EventArgs e)
        {
            base.btn_reset_Click(sender, e);
        }
        protected override string get_sql()
        {
            #region get sql

            mstr_selection = "All Job Categories ";
            string jcat = "%%";
            if (cmb_job_cat.SelectedIndex != -1)
            {
                jcat = ((Cls_JobCategory)cmb_job_cat.SelectedItem)._Code + "%";
                mstr_selection = ((Cls_JobCategory)cmb_job_cat.SelectedItem)._Description;
            }

            string yymm = dtp_month.Value.Year.ToString() + dtp_month.Value.Month.ToString().PadLeft(2, '0');
            string sql = "EXEC sp_payroll '"+jcat+"','"+@yymm+"'";
            Console.WriteLine(sql);
            return sql;

            #endregion          
        }

        private void frm_rpt_pyrl_Load(object sender, EventArgs e)
        {
            set_parameters();
        }
    }
}

