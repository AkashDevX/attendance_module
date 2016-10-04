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

namespace cc_attendance.att_frm_reports
{
    public partial class frm_abncount : cc_attendance.att_frm_reports.frm_report_master
    {
        private DBTransaction mstr_trnxn;
        private  string mstr_selection = "";
        public frm_abncount()
        {
            InitializeComponent();
            init();
        }
        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
            dtp_from.Value = DateTime.Today;
            dtp_to.Value = DateTime.Today;
            load_combos();
            cmb_dep.SelectedIndex = -1;
            cmb_comp.SelectedIndex = -1;
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
        }
        private void load_combos()
        {
            load_depts();
            LoadCompanies();
        }
        private void load_depts()
        {
            cmb_dep.Items.Clear();
            if (cmb_comp.SelectedIndex == -1)
            { cmb_dep.Items.AddRange(Cls_Department.AllGetDepartments()); }
            else 
            {
                string selcompid = ((Cls_Company)cmb_comp.SelectedItem)._Code;
                cmb_dep.Items.AddRange(Cls_Department.GetDepartmentByCompId(selcompid)); 
            }
            cmb_dep.DisplayMember = "_Description";
            cmb_dep.ValueMember = "_Code";
            cmb_dep.SelectedIndex = -1;
        }
        private void LoadCompanies()
        {
            cmb_comp.Items.Clear();
            cmb_comp.Items.AddRange(Cls_Company.getAllCompany()); 
            cmb_comp.DisplayMember = "_Description";
            cmb_comp.ValueMember = "_Code";
            cmb_comp.SelectedIndex = -1;
        }
        private void cmb_comp_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_depts();
        }
        protected override string get_sql()
        {
            string sql = "EXEC sp_abncount ";
            string selcom = "%%"; string seldep = "%%"; 
            string sel_datefrom = dtp_from.Value.ToShortDateString();
            string sel_dateto= dtp_to.Value.ToShortDateString();

            if (cmb_comp.SelectedIndex != -1) { selcom = ((Cls_Company)cmb_comp.SelectedItem)._Code + "%"; }
            if (cmb_dep.SelectedIndex != -1) { seldep = ((Cls_Department)cmb_dep.SelectedItem)._Code + "%"; }

            sql += "'" + selcom + "','" + seldep + "','" + sel_datefrom + "','" + sel_dateto+"'";
            mstr_selection = "Company = " + selcom + " Department = " + seldep;
            Console.WriteLine( sql);
            return sql;
        }

        private void frm_abncount_Load(object sender, EventArgs e)
        {
            set_parameters();

        }
        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            if (Report_doc.IsLoaded)
            {
                Report_doc.SetParameterValue("Title", "List of Abnormalities");
                Report_doc.SetParameterValue("Period", " For the period " + dtp_from.Value.ToShortDateString() + " - " + dtp_to.Value.ToShortDateString());
                Report_doc.SetParameterValue("paras", mstr_selection);
            }

        }

        
    }
}

