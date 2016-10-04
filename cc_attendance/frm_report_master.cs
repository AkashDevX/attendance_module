using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using cc_attendance.att_utility;

namespace cc_attendance
{
    public partial class frm_report_master : Form
    {
        private string rpt_name;
        private string proc_name;
        private string xsd_name;
        private string conf_rpt_stg = "reports_att";
        private string conf_ds_stg = "ds_att";
        protected ReportDocument Report_doc = new ReportDocument();

        public string Report_name { get { return rpt_name; } set { rpt_name = value; } }
        public string XSD_Name { get { return xsd_name; } set { xsd_name = value; } }
        public string Procedure_name { get { return proc_name; } set { proc_name = value; } }
        public string ConfSetfor_Report { get { return conf_rpt_stg; } set { conf_rpt_stg = value; } }
        public string ConfSetfor_DS { get { return conf_ds_stg; } set { conf_ds_stg = value; } }
       
        public frm_report_master()
        {
            InitializeComponent();
        }

        protected virtual void btn_vwreport_Click(object sender, EventArgs e)
        {
            btn_vwreport.Enabled = false;
            string error_code = ""; string error_string = "";
            if (Valid_selection(out error_code, out error_string))
            {
                try
                {
                    DataSet ds = LogIn.HR_Connection.GetDataSet(get_sql());
                    if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    {
                        MessageBox.Show("No details available to view", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btn_vwreport.Enabled = true;
                    }
                    else
                    {
                        create_xml(ds);
                        Report_doc.Load(Report_name);
                        Report_doc.SetDataSource(ds);
                        DirLocation.ViewREPORT(Report_doc, this.Text);
                    }
                }
                catch (Exception exd)
                { MessageBox.Show(exd.Message, "Report Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                btn_vwreport.Enabled = true;
            }
            else
            {
                cls_Error.ErrorMrssageBox(error_code, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, error_string);
                btn_vwreport.Enabled = true;
            }
        }
        protected virtual string get_sql()
        {
            string sql = "EXEC "+Procedure_name;
            return sql;
        }
        protected virtual void init()
        {
            
        }
        protected void create_xml(DataSet ds)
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
        protected virtual void set_parameters()
        {
            Report_name = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting(ConfSetfor_Report) + Report_name;
            XSD_Name = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting(ConfSetfor_DS) + XSD_Name;
            return;
        }

        protected virtual void btn_reset_Click(object sender, EventArgs e)
        {
            init();
            btn_vwreport.Enabled = true;
        }

        protected virtual void btn_exit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
   
    }
}