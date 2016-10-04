using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using CrystalDecisions.CrystalReports.Engine;
using SSLib.Utilities;
using SSLib.Classes;
using cc_attendance.att_cls_master;
using System.Drawing.Printing;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_etf : Form
    {
        public Frm_etf()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }

        #region Private Variables
        private DBTransaction mstr_trnxn;
        private DataSet ds = new DataSet();
        private ReportDocument rpt;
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

        private void ViewReport()
        {
            rpt = new ReportDocument();
            rpt.Load("rpt_etf.rpt");
            rpt.SetDataSource(ds);
            string STR = ((DateTime)dtp_month.Value).ToLongDateString();
            string rptyear = STR.Substring(STR.LastIndexOf(' '));
            STR = STR.Remove(STR.LastIndexOf(','));
            STR = STR.Substring(STR.IndexOf(' '), STR.LastIndexOf(' ') - STR.IndexOf(' '));
            ((TextObject)rpt.ReportDefinition.ReportObjects["month"]).Text = "Month : " + dtp_month.Value.Year.ToString() + STR;
            rpt.PrintOptions.PrinterName = cmb_printer.SelectedItem.ToString();
            rpt.PrintToPrinter(0, true, 0, 100);
            rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, "ETF.pdf");
            DirLocation.ViewREPORT(rpt, "ETF Schedule");
        }

        #endregion

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_gen_Click(object sender, EventArgs e)
        {
            btn_exit.Enabled = false;
            if (cmb_printer.SelectedIndex != -1)
            {
                string sql = "SELECT det.emp_id,emp.epf_no,emp.emp_name,det.basic_salary,emp.paye,"
                        + "round((basic_salary/22*8) * isnull(nopay_hrs_mon,0),2) AS No_pay,"
                        + " 0 AS Loan,0 AS AdvPymts,0 AS OT,0 AS Oth_Allowance "
                        + "FROM t03_02monthly_attendance_details AS det JOIN m01_00employee AS emp"
                        + " ON det.emp_id=emp.emp_id  ";
                ds = LogIn.HR_Connection.GetDataSet(sql);
                ds.WriteXmlSchema("etf.xsd");
                ViewReport();
                btn_exit.Enabled = true;
            }
            else
           { MessageBox.Show("Please select a printer"); }
        }
        private void Frm_etf_Load(object sender, EventArgs e)
        {
            LoadPrinter();
        }       
    }
}