using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using cc_payroll.pyrl_cls_master;

namespace cc_payroll.pyrl_frm_reports
{
    public partial class frm_emp_epf : cc_attendance.att_frm_reports.frm_report_master
    {
        private string company = "";
        private string companyId = "";
        private string duration;
        public string ReportTitle="";
        Cls_Company[] companies;
        private DBConnection dbcon;
        public string spEPFTotalName="";
        public string spETFTotalName = "";
        cls_pyrProcess_state objprl = new cls_pyrProcess_state();
       

        public frm_emp_epf()
        {
            InitializeComponent();
            dtpDuration.CustomFormat = "MMMM yyyy ";
            dtpDuration.Value = DateTime.Today;
            companies = Cls_Company.getAllCompany();
            init();
        }

        protected override void init(){
           
            for (int i = 0; i < companies.Length; i++)
            {
                cmbCompanyName.Items.Add(companies[i]._Description);
            }
            btn_reset.Hide();
            this.MaximizeBox = false;

        }

        protected override string get_sql()
        {
            duration = dtpDuration.Value.Year.ToString().Trim() + dtpDuration.Value.Month.ToString().Trim().PadLeft(2, '0');
            string param =" '" + duration + "','"+ companyId + "'";
            string sql = "exec " + Procedure_name + param;          
            Console.WriteLine(sql);
            return sql;
        }

        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            objprl.Periods = dtpDuration.Value.Year.ToString().Trim() + dtpDuration.Value.Month.ToString().Trim().PadLeft(2, '0');

            if (null == objprl.checkState(objprl.Periods) || "1" == objprl.checkState(objprl.Periods))
            {
                #region view EPF/ETF Report
                if (cmbCompanyName.SelectedItem != null)
                {
                    Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();

                    dbcon = LogIn.HR_Connection;
                    if (ReportTitle == "")
                    {
                        DataRow drTotal = dbcon.GetSingleRow("exec " + spEPFTotalName + " '" + duration + "','" + companyId + "'");
                        if (int.Parse(drTotal["NOE"].ToString().Trim()) > 0)
                        {
                            base.btn_vwreport_Click(sender, e);
                            if (Report_doc.IsLoaded)
                            {
                                Report_doc.SetParameterValue("Title", ReportTitle);
                                Report_doc.SetParameterValue("Company", company);
                                Report_doc.SetParameterValue("Month", dtpDuration.Text.Trim());
                                Report_doc.SetParameterValue("Total", drTotal["TOTAL"].ToString().Trim());                       
                            }
                        }
                        else
                        {
                            MessageBox.Show("There are no relevent records to create a EPF shedule");
                        }
                    }
                    else if (ReportTitle == "ETF Shedule")
                    {
                        DataRow drTotal = dbcon.GetSingleRow("exec " + spETFTotalName + " '" + duration + "','" + companyId + "'");
                        if (int.Parse(drTotal["NOE"].ToString().Trim()) > 0)
                        {
                            base.btn_vwreport_Click(sender, e);
                            Report_doc.SetParameterValue("Title", ReportTitle);
                            //Report_doc.SetParameterValue("Company", company);
                            Report_doc.SetParameterValue("Month", dtpDuration.Text.Trim());
                            Report_doc.SetParameterValue("Total", drTotal["TOTAL"].ToString());
                            Report_doc.SetParameterValue("Employees", drTotal["NOE"].ToString());
                        }
                        else
                        {
                            MessageBox.Show("There are no relevent records to create a ETF shedule");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select the company name");
                }
                #endregion       
            }
            else
            {
                MessageBox.Show("Allowances has changed.!. Process\npayroll again.", "Process payroll", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frm_emp_epf_Load(object sender, EventArgs e)
        {
            set_parameters();
        //    duration = dtpDuration.Value.Year.ToString().Trim() + dtpDuration.Value.Month.ToString().Trim().PadLeft(2, '0');
        //    string _sql="SELECT completion FROM s04_payrollProcess WHERE prgcode='"+"PYRLPRC"+"'";
        //    string stateval = LogIn.HR_Connection.GetSingleValue(_sql);
        //    if ("0" == stateval)
        //    {
        //        MessageBox.Show("Please process payroll again",  "Payroll process", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        // add payroll process method
        //    }
        }

        private void cmbCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            company = cmbCompanyName.SelectedItem.ToString();
            companyId = companies[cmbCompanyName.SelectedIndex]._Code.Trim();
        }

        private void dtpDuration_ValueChanged(object sender, EventArgs e)
        {
            duration = dtpDuration.Value.Year.ToString().Trim() + dtpDuration.Value.Month.ToString().Trim().PadLeft(2, '0');
        }

    }
}