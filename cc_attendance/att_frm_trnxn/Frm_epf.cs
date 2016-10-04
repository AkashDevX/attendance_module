using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using CrystalDecisions.CrystalReports.Engine;
using cc_attendance.att_cls_master;
using SSLib.Utilities;
using SSLib.Classes;
using System.Drawing.Printing;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_epf : Form
    {
        public Frm_epf()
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
            rpt.Load("rpt_epf.rpt");
            rpt.SetDataSource(ds);
            string STR=((DateTime)dtp_month.Value).ToLongDateString();
            string rptyear=STR.Substring(STR.LastIndexOf(' '));
            STR=STR.Remove(STR.LastIndexOf(','));
            STR = STR.Substring(STR.IndexOf(' '), STR.LastIndexOf(' ') - STR.IndexOf(' '));
            ((TextObject)rpt.ReportDefinition.ReportObjects["month"]).Text = "Month : "+dtp_month.Value.Year.ToString() +STR;
            rpt.PrintOptions.PrinterName = cmb_printer.SelectedItem.ToString();
            rpt.PrintToPrinter(0, true, 0, 100);
            rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, "EPF.pdf");
        }

        #endregion

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void btn_gen_Click(object sender, EventArgs e)
        {
            btn_exit.Enabled = false;
            if ( cmb_printer.SelectedIndex != -1)
            {                
                string yymm = DateTime.Parse(dtp_month.Text).Year.ToString() + DateTime.Parse(dtp_month.Text).Month.ToString();
                string sql = "SELECT " +
                "m01_00employee.emp_id," +
                "m01_00employee.epf_no," +
                "m01_00employee.emp_name," +
                "m01_00employee.paye," +
                "m01_00employee.current_salary," +
                "t03_02monthly_attendance_details.yymm," +
                "round((m01_00employee.current_salary/(22*8)) * isnull(t03_02monthly_attendance_details.nopay_hrs_mon,0),2) AS No_pay," +
                "0 AS Loan,0 AS AdvPymts,0 AS OT,0 AS Oth_Allowance " +
                "FROM " +
                "dbo.m01_00employee " +
                "INNER JOIN " +
                "dbo.t03_02monthly_attendance_details " +
                "ON " +
                "m01_00employee.emp_id = t03_02monthly_attendance_details.emp_id ";
                ds = LogIn.HR_Connection.GetDataSet(sql);
                ds.WriteXmlSchema("epf.xsd");
                ViewReport();
                btn_exit.Enabled = true;
            }
            else
            { MessageBox.Show("Please select a  printer"); }
        }
     
        private void Frm_epf_Load(object sender, EventArgs e)
        {
            LoadPrinter();
        }

    }
}