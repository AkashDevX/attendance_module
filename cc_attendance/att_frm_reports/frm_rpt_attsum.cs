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
    public partial class frm_rpt_attsum : cc_attendance.att_frm_reports.frm_report_master
    {
        private string mstr_selection = "";
        private string title_ext = "";
        private DBTransaction mstr_trnxn;
        public frm_rpt_attsum()
        {
            InitializeComponent();
            init();
        }
        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
            dtp_from.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtp_to.Value = DateTime.Today;
            load_combos();
            cmb_dept.SelectedIndex = -1;
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
        }
        private void load_combos()
        {
            load_depts();
            load_jobcategories();
        }
        private void load_depts()
        {
            cmb_dept.Items.Clear();
            cmb_dept.Items.AddRange(Cls_Department.AllGetDepartments());
            cmb_dept.DisplayMember = "_Description";
            cmb_dept.ValueMember = "_Code";
            cmb_dept.SelectedIndex = -1;
        }
        private void load_jobcategories()
        {
            
        }

        private void frm_rpt_attsum_Load(object sender, EventArgs e)
        {
            set_parameters();
        }
        protected override string get_sql()
        {
            mstr_selection = "";
            string empid = "%%"; string empname = "%%"; string deptid = "%%"; string jbcat = "%%";
            if (txt_empid.Text != "") { empid = "%" + txt_empid.Text + "%"; mstr_selection += "\nID = " + empid; }
            if (txt_empname.Text != "") { empname = "%" + txt_empname.Text + "%"; mstr_selection += "\nName = " + empname; }
            if (cmb_dept.SelectedIndex != -1) { deptid = ((Cls_Department)cmb_dept.SelectedItem)._Code + "%"; mstr_selection += "\nDepartment = " + deptid; }
            //if (cmb_jobcat.SelectedIndex != -1)
            //{
            //    jbcat = ((Cls_JobCategory)cmb_jobcat.SelectedItem)._Code + "%"; mstr_selection += "\nJob Category = " + jbcat;
            //}
            title_ext = "\nfor the period " + dtp_from.Value.ToShortDateString() + " - " + dtp_to.Value.ToShortDateString();
            string sql = ""; string parameters = "";
            parameters = "'" + empid + "',"
                   + "'" + dtp_from.Value + "','" + dtp_to.Value + "','"
                   + empname + "','" + deptid + "'";
            sql = "EXEC " + Procedure_name + parameters;
            Console.WriteLine(sql);
            return sql;
        }
        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            if (Report_doc.IsLoaded)
            {
                Report_doc.SetParameterValue("Title", "Attendance Summary");
                Report_doc.SetParameterValue("Period", " For the period " + dtp_from.Value.ToShortDateString() + " - " + dtp_to.Value.ToShortDateString());
                Report_doc.SetParameterValue("paras", mstr_selection);
            }

        }
    }
}

