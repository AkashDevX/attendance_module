using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using cc_attendance.att_utility;

namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_latest_ab_report : Form
    {
        private string rpt_name ;
        private string proc_name;
        private string xsd_name ;
        private ReportDocument Report_doc = new ReportDocument();

        public string Report_name { get { return rpt_name; } set { rpt_name = value; } }
        public string XSD_Name { get { return xsd_name; } set { xsd_name = value; } }
        public string Procedure_name { get { return proc_name; } set { proc_name = value; } }
       
        public frm_latest_ab_report()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            
        }
        public void set_parameters()
        {
            Report_name = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("reports_att") + Report_name;
            XSD_Name = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("ds_att") + XSD_Name;
            return;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            string error_code = ""; string error_string = "";
            if (Valid_selection(out error_code, out error_string))
            {
                DataSet ds = LogIn.HR_Connection.GetDataSet(get_sql());
                create_xml(ds);
                try 
                { 
                    Report_doc.Load(Report_name); 
                    Report_doc.SetDataSource(ds);
                    DirLocation.ViewREPORT(Report_doc, "Analized Data Report");
                }
                catch (Exception exc) { MessageBox.Show(exc.Message, "Report Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                button1.Enabled = true;
            }
            else
            {
                cls_Error.ErrorMrssageBox(error_code,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error, LogIn.HR_Connection,error_string); 
            }
        }
        private void create_xml(DataSet ds)
        {
            System.IO.FileInfo xsd_file = new System.IO.FileInfo(XSD_Name);
            if (!xsd_file.Exists) { ds.WriteXmlSchema(XSD_Name); }
            return;
        }
        protected virtual bool Valid_selection(out string error_code, out string error_string)
        {
            error_code = "";
            error_string = "";
            return true;
        }
        protected virtual string get_sql()
        {
            string sql = "SELECT dbo.t00_01attendance_transit.emp_id, dbo.t00_01attendance_transit.clock_in_date, dbo.t00_01attendance_transit.clock_in_time," +
                          "dbo.t00_01attendance_transit.clock_out_date, dbo.t00_01attendance_transit.clock_out_time, dbo.t00_01attendance_transit.abnormality," +
                          "dbo.t00_01attendance_transit.work_rule, dbo.t00_01attendance_transit.dept_id, dbo.m01_00employee.emp_name" +
                          " FROM dbo.t00_01attendance_transit INNER JOIN dbo.m01_00employee ON dbo.t00_01attendance_transit.emp_id = dbo.m01_00employee.emp_id";
            return sql;
        }
    }
}