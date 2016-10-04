using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using cc_attendance.att_cls_master;
using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using System.Drawing.Printing;
using System.Threading;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_payslip_rem : Form
    {
        public Frm_payslip_rem()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }
        #region Private Variables
        private DBTransaction mstr_trnxn;
        private DataSet ds = new DataSet();
        #endregion

        #region Properties
        private DBTransaction _Trnxn
        {
            set
            { mstr_trnxn = value; }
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
        private void LoadPrinter()
        {
            cmb_printer.Items.Clear();
            foreach (string pr in PrinterSettings.InstalledPrinters)
            {
                cmb_printer.Items.Add(pr.ToString());
            }
            cmb_printer.Sorted = true;
            cmb_printer.SelectedIndex = -1;
        }
        private void ClearControls()
        {
            cmb_job_cat.SelectedIndex = -1;
            cmb_job_cat.Text = "";
        }
        private void ViewReport()
        {
            ReportDocument rpt = new ReportDocument();
            rpt.Load("rpt_payslip.rpt");
            rpt.SetDataSource(ds);
            string STR = ((DateTime)dtp_month.Value).ToLongDateString();
            string rptyear = STR.Substring(STR.LastIndexOf(' '));
            STR = STR.Remove(STR.LastIndexOf(','));
            STR = STR.Substring(STR.IndexOf(' '), STR.LastIndexOf(' ') - STR.IndexOf(' '));
            ((TextObject)rpt.ReportDefinition.ReportObjects["month"]).Text = "Month : " +STR+" "+ rptyear;
            STR = ((Cls_JobCategory)cmb_job_cat.SelectedItem)._Description;
            string cat_id = ((Cls_JobCategory)cmb_job_cat.SelectedItem)._Code;
            ((TextObject)rpt.ReportDefinition.ReportObjects["category"]).Text = "Job Category : " + STR;
            rpt.PrintOptions.PrinterName = cmb_printer.SelectedItem.ToString();
            rpt.PrintToPrinter(0, true, 0, 100);
            //DirLocation.ViewREPORT(rpt, "Payroll");
            rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, "Pay_Slips_"+STR+".pdf");            
        }

        #endregion
  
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
            if (cmb_job_cat.SelectedIndex != -1 && cmb_printer.SelectedIndex !=-1)
            {
                string yymm = DateTime.Parse(dtp_month.Text).Year.ToString() + DateTime.Parse(dtp_month.Text).Month.ToString();
                string cat_id=((Cls_JobCategory)cmb_job_cat.SelectedItem)._Code;
                string sql = "SELECT det.emp_id,emp.epf_no,emp.emp_name,det.basic_salary,emp.paye, round((basic_salary/22*8) * isnull(nopay_hrs_mon,0),2) AS No_pay,"+
                            "emp.cat_id,"
                            + " 0 AS Loan,0 AS AdvPymts,0 AS OT,0 AS Oth_Allowance "
                            + "FROM t03_02monthly_attendance_details AS det JOIN m01_00employee AS emp"
                            + " ON det.emp_id=emp.emp_id  WHERE     (emp.cat_id = '"+cat_id+"')";
                    ds = LogIn.HR_Connection.GetDataSet(sql);
                    ds.WriteXmlSchema("payslip.xsd");
                ViewReport();
            }
            else
            { MessageBox.Show("Please select a Job Category and a printer"); }
        }
        private void Frm_payslip_Load(object sender, EventArgs e)
        {
            LoadCombo();
            LoadPrinter();
        }
    }
}