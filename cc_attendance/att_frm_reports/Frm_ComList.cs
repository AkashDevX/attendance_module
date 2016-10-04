using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;

namespace cc_attendance.att_frm_reports
{
    public partial class Frm_ComList : frm_report_master
    {
        public Frm_ComList()
        {
            InitializeComponent();
            init();
        }

        
        private bool sal_conf = false;
        private string mstr_selection = "";
        public bool Show_salary { get { return sal_conf; } set { sal_conf = value; } }       
      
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
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            if (Report_doc.IsLoaded)
            {
                Report_doc.SetParameterValue("Title", "List of Companies");
            }            
        }
        
        protected override string get_sql()
        {
            mstr_selection = "";
            string comp = "%%";

            if (combx_compny.SelectedIndex != -1)
            {
                comp = ((Cls_Company)combx_compny.SelectedItem)._Code + "";
                mstr_selection += "\nCompany =" + comp;
            }

            string sql = "EXEC sp_getCompanyList";
            Console.WriteLine(sql);
            return sql;
        }    

        private void Frm_ComList_Load(object sender, EventArgs e)
        {
            set_parameters();
            this.btn_vwreport_Click(btn_vwreport, null);            
        }

    }
        
    
}