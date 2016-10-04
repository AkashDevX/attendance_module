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
    public partial class Frm_DepList : frm_report_master
    {
        private bool sal_conf = false;        
        public bool Show_salary { get { return sal_conf; } set { sal_conf = value; } }
        string _status = "";
        string _statusDesc = "all";
        string _company_code = "";
        string _company_name = "";

        public Frm_DepList()
        {
            InitializeComponent();
            init();
        }

        private void Frm_DepList_Load(object sender, EventArgs e)
        {
            set_parameters();
        }        
            
        protected override void init()
        {
            base.init();  
            
            combx_compny.SelectedIndex = -1;      
            this.MaximizeBox = false;
            load_combos();            
        }
        
        #region load combos
       
        private void load_combos()
        {
            load_companies();           
        }

        private void load_companies()
        {
            combx_compny.Items.Clear();            
            combx_compny.Items.AddRange(Cls_Company.getAllCompany());
            combx_compny.DisplayMember = "_Description";
            combx_compny.ValueMember = "_Code";
        }    
      
        #endregion load combos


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
            lbl_progress.Text = "   Loading....   please wait.";
            lbl_progress.Refresh();
            btn_vwreport.Enabled = false;
            if (combx_compny.SelectedIndex == -1)
            {
                _company_code = "";
                _company_name = "All Companies";
            }
                Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                base.btn_vwreport_Click(sender, e);
                if (Report_doc.IsLoaded)
                {
                    Report_doc.SetParameterValue("Title", _company_name);
                    Report_doc.SetParameterValue("paras", "List of Departments    ( status: "+_statusDesc+" )");
                }

                lbl_progress.Text = "Select the Department status.";
                btn_vwreport.Enabled = true;
            
        }
        
        protected override string get_sql()
        {
            //mstr_selection = "";            
            
            if (combx_compny.SelectedIndex != -1) 
            { 
                Cls_Company Company = (Cls_Company)combx_compny.SelectedItem;
                _company_code = Company._Code;
                _company_name = Company._Description; 
            }            
            
            
            string sql = "EXEC sp_getDeptRprtList'" + _company_code + "', '"+_status+"'";
            Console.WriteLine(sql);
            return sql;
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