
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using cc_attendance.att_cls_master;
using cc_attendance.att_utility;

using cc_attendance.att_cls_trnxn;
using cc_attendance.att_frm_master;
using cc_attendance.att_frm_trnxn;

using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using cc_payroll.pyrl_cls_master;

namespace cc_attendance.att_frm_reports
{
    public partial class att_rpt_emplist : frm_report_master
    {
        private bool sal_conf = false;
        private string mstr_selection = "";
        public bool Show_salary { get { return sal_conf; } set { sal_conf = value; } }
       
        public att_rpt_emplist()
        {
            InitializeComponent();
            load_combos();
   //         init();
        }
        protected override void init()
        {
       //    base.init();
            if (sal_conf)
            {
                txt_sal_from.Visible = false; txt_sal_to.Visible = false;
                lbl_salfrom.Visible = false; lbl_salto.Visible = false;
            }
            dtp_recfrom.Value = new create_date(1, 1, 1900).newdate;
            dtp_recto.Value = DateTime.Today;
            txt_empid.Text = "";
            txt_name.Text = "";
            txt_nic.Text = "";
            txt_epf.Text = "";
            txt_sal_from.Text = "0";
            txt_sal_to.Text = "9999999";
            rdo_all.Checked = true;
        }
        #region load combos

        private void load_combos()
        {
            load_companies();
            load_depts();
            load_designations();
            load_jobcategories();
        }
        private void load_companies()
        {
            cmb_comp.Items.Clear();
            cmb_comp.Items.AddRange(Cls_Company.getAllCompany());
            cmb_comp.DisplayMember = "_Description";
            cmb_comp.ValueMember = "_Code";
            cmb_comp.SelectedIndex = -1;           
        }
        private void load_depts()
        {
            cmb_dep.Items.Clear();
            cmb_dep.Items.AddRange(Cls_Department.AllGetDepartments());
            cmb_dep.DisplayMember = "_Description";
            cmb_dep.ValueMember = "_Code";
            cmb_dep.SelectedIndex = -1;           
        }
        private void load_designations()
        {
            cmb_des.Items.Clear();
            cmb_des.Items.AddRange(Cls_Designation.GetAllDesignations());
            cmb_des.DisplayMember = "_Description";
            cmb_des.ValueMember = "_Code";
            cmb_des.SelectedIndex = -1;          
        }
        private void load_jobcategories()
        {
            cmb_job.Items.Clear();
            cmb_job.Items.AddRange(Cls_JobCategory.Get_All_Category());
            cmb_job.DisplayMember = "_Description";
            cmb_job.ValueMember = "_Code";
            cmb_job.SelectedIndex = -1;
        }

        #endregion load combos


        private void txt_sal_from_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txt_sal_to_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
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
            Report_doc.SetParameterValue("Title", "List of Employees");
            Report_doc.SetParameterValue("paras", mstr_selection);
        }
        protected override string get_sql()
        {
            mstr_selection = "";
            string empid = "%%"; string empname = "%%"; string emp_nic = "%%"; string emp_epf = "%%";
            string comp = "%%"; string dep = "%%"; string des = "%%"; string jobcat = "%%"; DateTime hr_dt_from;
            DateTime hr_dt_to; decimal sal_from = 0; decimal sal_to = 9999999; string status = "%%";

            if (txt_empid.Text.Trim() != "") { empid = txt_empid.Text.Trim() + "%"; mstr_selection += "\nID =" + empid; }
            if (txt_name.Text.Trim() != "") { empname = txt_name.Text.Trim() + "%"; mstr_selection += "\nName =" + empname; }
            if (txt_nic.Text.Trim() != "") { emp_nic = txt_nic.Text.Trim() + "%"; mstr_selection += "\nNIC =" + emp_nic; }
            if (txt_epf.Text.Trim() != "") { emp_epf = txt_epf.Text.Trim() + "%"; mstr_selection += "\nEPF =" + emp_epf; }
            if (cmb_comp.SelectedIndex != -1) { comp = ((Cls_Company)cmb_comp.SelectedItem)._Code + "%"; mstr_selection += "\nCompany =" + comp; }
            if (cmb_dep.SelectedIndex != -1) { dep = ((Cls_Department)cmb_dep.SelectedItem)._Code + "%"; mstr_selection += "\nDept =" + dep; }
            if (cmb_des.SelectedIndex != -1) { des = ((Cls_Designation)cmb_des.SelectedItem)._Code + "%"; mstr_selection += "\nDesignation =" + des; }
            if (cmb_job.SelectedIndex != -1) { jobcat = ((Cls_JobCategory)cmb_job.SelectedItem)._Code + "%"; mstr_selection += "\nJob Category =" + jobcat; }
            hr_dt_from = dtp_recfrom.Value;
            hr_dt_to = dtp_recto.Value;
            mstr_selection += "\nRecruited from " + hr_dt_from.ToShortDateString() + " to " + hr_dt_to.ToShortDateString();

            sal_from = decimal.Parse("0" + txt_sal_from.Text.ToString());
            if (txt_sal_to.Text.ToString() != "") { sal_to = decimal.Parse("0" + txt_sal_to.Text.ToString()); }
            mstr_selection += "\nSalary range from " + sal_from.ToString() + " to " + sal_to.ToString();

            if (rdo_active.Checked) { status = "1"; }
            if (rdo_inactive.Checked) { status = "0"; }
            mstr_selection += "\nStatus " + status;

            string sql = "EXEC sp_employee_list'" + empid + "',"
                        + "'" + empname + "','" + emp_nic + "','"
                        + emp_epf + "','" + comp + "','"
                        + dep + "','" + des + "','"
                        + jobcat + "','" + hr_dt_from + "','"
                        + hr_dt_to + "','" + sal_from + "','"
                        + sal_to + "','" + status + "'";
            Console.WriteLine(sql);
            return sql;
        }

        private void rdo_active_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_active.Checked)
            {
                rdo_inactive.Checked = false;
                rdo_all.Checked = false;
            }
        }

        private void rdo_inactive_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_inactive.Checked)
            {
                rdo_active.Checked = false;
                rdo_all.Checked = false;
            }
        }
        private void rdo_all_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_all.Checked)
            {
                rdo_active.Checked = false;
                rdo_inactive.Checked = false;
            }
        }

        private void att_rpt_emplist_Load(object sender, EventArgs e)
        {
            set_parameters();
        }
    }
}

