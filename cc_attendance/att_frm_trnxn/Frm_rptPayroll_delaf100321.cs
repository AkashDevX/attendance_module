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

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_rptPayroll : Form
    {
        public Frm_rptPayroll()
        {
            InitializeComponent();
        }

        #region Private Variables
        private DBTransaction mstr_trnxn;
        private DataSet ds= new DataSet();
        #endregion

        #region Properties
            private DBTransaction _Trnxn
            {
                set
                {mstr_trnxn=value;}
                get
                { return mstr_trnxn; }
            }
        #endregion

        #region Methods

        private void LoadCombo()
        {
            cmb_job_cat.Items.Clear();
            cmb_job_cat.Items.AddRange(Cls_JobCategory.Get_AllActiveCategory());
            cmb_job_cat.DisplayMember = "_Description";
            cmb_job_cat.ValueMember = "_Code";
        }

        private void ClearControls()
        {
            cmb_job_cat.SelectedIndex = -1;
            cmb_job_cat.Text = "";
        }

        private void ViewReport()
        {
            string yymm = dtp_month.Value.Year.ToString() + dtp_month.Value.Month.ToString().PadLeft(2, '0');

            ReportDocument rpt = new ReportDocument();
            rpt.Load("rpt_payroll.rpt");
            rpt.SetDataSource(ds);
            string rpt_type = "All Categories";
            if (cmb_job_cat.SelectedIndex != -1)
            {
                rpt_type = ((Cls_JobCategory)cmb_job_cat.SelectedItem)._Description;
            }
            ((TextObject)rpt.ReportDefinition.ReportObjects["month"]).Text ="Date : "+ dtp_month.Text;
            ((TextObject)rpt.ReportDefinition.ReportObjects["category"]).Text = "Job Category : " + rpt_type;
            DirLocation.ViewREPORT(rpt, "Payroll");
            rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, "PayRoll_" + rpt_type + "_" + yymm + ".pdf");
            
        }
        
        private void InitDataset()
        {
            ds.Tables.Clear();
            ds.Tables.Add("payroll");
            ds.Tables["payroll"].Columns.Add("Epf", typeof(int));
        }
        #endregion

        private void Frm_rptPayroll_Load(object sender, EventArgs e)
        {
            LoadCombo();
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_gen_Click(object sender, EventArgs e)
        {
            btn_exit.Enabled = false;
            string jcat = "%%";
            if (cmb_job_cat.SelectedIndex != -1)
            {
                jcat = ((Cls_JobCategory)cmb_job_cat.SelectedItem)._Code + "%";
            }

            string yymm = dtp_month.Value.Year.ToString() + dtp_month.Value.Month.ToString().PadLeft(2, '0');
            string sql = "SELECT det.emp_id,emp.epf_no,emp.emp_name,det.basic_salary,emp.paye,"
                    + " round((det.daily_rate/8) * isnull(nopay_hrs_mon,0),2) AS No_pay,"
                    + " 0 AS Loan,0 AS AdvPymts,round((det.daily_rate/8) * isnull(det.ot_hrs_mon,0),2) AS OT,0 AS Oth_Allowance "
                    + "FROM t03_02monthly_attendance_details AS det INNER JOIN m01_00employee AS emp"
                    + " ON det.emp_id=emp.emp_id  "
                    + "where  yymm='" + yymm + "' AND emp.cat_id LIKE '"+jcat+"' ORDER BY cat_id, emp.emp_name";
            Console.WriteLine(sql);
            ds = LogIn.HR_Connection.GetDataSet(sql);
            ds.WriteXmlSchema("payroll.xsd");
            ViewReport();
            btn_exit.Enabled = true;
            
        }        
    }
}