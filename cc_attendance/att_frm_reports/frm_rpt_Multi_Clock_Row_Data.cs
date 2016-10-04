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


namespace cc_attendance.att_frm_reports
{
    public partial class frm_rpt_Multi_Clock_Row_Data : cc_attendance.att_frm_reports.frm_report_master
    {
        public string ReportTitle = "";
        private string mstr_selection = "";
        private string mstr_status = "";
        private DBTransaction mstr_trnxn = new DBTransaction(LogIn.HR_Connection);

        public frm_rpt_Multi_Clock_Row_Data()
        {
            InitializeComponent();
            init();
        }
        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            txt_empid.Text = "";
            txt_empname.Text = "";
            load_depts();
            load_categories();
            cmb_dept.SelectedIndex = -1;
            mstr_status = "%%";
            rdo_unconf.Checked = true;
        }
        private void load_depts()
        {
            cmb_dept.Items.Clear();
            cmb_dept.Items.AddRange(Cls_Department.AllGetDepartments());
            cmb_dept.DisplayMember = "_Description";
            cmb_dept.ValueMember = "_Code";
            cmb_dept.SelectedIndex = -1;
        }
        private void load_categories()
        {
            cmb_cat.Items.Clear();
            cmb_cat.Items.AddRange(Cls_JobCategory.Get_All_Category());
            cmb_cat.DisplayMember = "_Description";
            cmb_cat.ValueMember = "_Code";
            cmb_cat.SelectedIndex = -1;

        }
        protected override string get_sql()
        {
            mstr_selection = "";

            string empid = "%%"; string empname = "%%"; string deptid = "%%"; ; string catid = "%%";
            if (txt_empid.Text != "") { empid = txt_empid.Text + "%"; mstr_selection += "\nID = " + empid; }

            if (txt_empname.Text != "") { empname = txt_empname.Text + "%"; mstr_selection += "\nName = " + empname; }
            if (cmb_dept.SelectedIndex != -1) { deptid = ((Cls_Department)cmb_dept.SelectedItem)._Code + "%"; mstr_selection += "\nDepartment = " + deptid; }
            if (cmb_cat.SelectedIndex != -1) { catid = ((Cls_JobCategory)cmb_cat.SelectedItem)._Code + "%"; mstr_selection += "\nCategory = " + catid; }
            mstr_selection += "\nPeriod " + dtpFrom.Value.ToShortDateString() + " - " + dtpTo.Value.ToShortDateString();

            string sql = "EXEC "+Procedure_name+ "'"+empid+"','"+empname+"','"
                    +deptid+"','"+dtpFrom.Value.ToShortDateString()+"','"+dtpTo.Value.ToShortDateString()
                    +"','"+mstr_status+"','"+catid+"'";
            Console.WriteLine(sql);
            return sql;
        }
        protected override bool Valid_selection(out string error_code, out string error_string)
        {
            error_code = ""; bool valid = true;
            error_string = "";
            if (dtpTo.Value < dtpFrom.Value) { valid = false; error_code = "INDTE"; error_string = "Invalid Duration"; }
            return valid;
        }
        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            Cls_Company mcls_com = Cls_Company.getCompanyById("DEFCOM");
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            if (Report_doc.IsLoaded)
            {
                Report_doc.SetParameterValue("Title", ReportTitle + " " + mstr_selection);
                Report_doc.SetParameterValue("Company", mcls_com._Description);
                Report_doc.SetParameterValue("address", mcls_com._Address1 + "\n" + mcls_com._Address2 + "\n" + mcls_com._Address3 + "\n" + mcls_com._Address4);
            
            }
            
        }
        
        private void frm_rpt_Multi_Clock_Row_Data_Load(object sender, EventArgs e)
        {
            set_parameters();
        }
        private void rdo_all_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_all.Checked) { mstr_status = "%%"; init_others(sender); }

        }
        private void init_others(object sender)
        {
            rdo_all.Checked = rdo_all == (RadioButton)sender;
            rdo_conf.Checked = rdo_conf == (RadioButton)sender;
            rdo_sum.Checked = rdo_sum == (RadioButton)sender;
            rdo_unconf.Checked = rdo_unconf == (RadioButton)sender;
        }

        private void rdo_unconf_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_unconf.Checked) { mstr_status = "0%"; init_others(sender); }
        }

        private void rdo_sum_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_sum.Checked) { mstr_status = "2%"; init_others(sender); }

        }

        private void rdo_conf_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_conf.Checked) { mstr_status = "1%"; init_others(sender); }
        }
        
    }
}