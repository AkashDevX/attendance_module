using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Printing;
using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using cc_payroll.pyrl_cls_master;

namespace cc_attendance.att_frm_reports
{
    public partial class Frm_payslip : cc_attendance.att_frm_reports.frm_report_master
    {
        private string empId="%%";
        private string empName = "%%";
        private string empDept = "%%";
        //private string empComp = "";
        private string empCat = "%%";
        private string yymm = "";
        private DBTransaction dbTranxn = null;
        cls_pyrProcess_state objpyrl = new cls_pyrProcess_state();
       
        public Frm_payslip()
        {
            InitializeComponent();
            dbTranxn = new DBTransaction(LogIn.HR_Connection);
            init();

        }

        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
            dtp_month.Value = DateTime.Today;
            load_combos();
            dtp_month.CustomFormat = "MMMM yyyy";
        }

        private void load_combos()
        {
            LoadCompanies();
            LoadJobs();
        }

        private void LoadCompanies()
        {
            cmbComp.DataBindings.Clear();
            cmbComp.DataSource = null;
            cmbComp.Items.Clear();
            DataTable dt = new DataTable("company");
            string sql = "select comp_id as 'compId',comp_name as 'compName' from dbo.m00_00comp";
            dt = LogIn.HR_Connection.GetDataTable(sql);
            cmbComp.DataSource = dt;
            cmbComp.DisplayMember = "compName";
            cmbComp.ValueMember = "compId";
            cmbComp.SelectedIndex = -1;
            //LoadEmployees(empDept, empCat, empComp);
        }

        private void LoadDepartments(string compId)
        {
            DataTable dt = new DataTable("Departments");
            string sql = "select dept_id as 'deptId',dept_name as 'deptName' from dbo.m00_01dept where comp_id = '" + compId + "'";
            dt = LogIn.HR_Connection.GetDataTable(sql);
            lblDeptName.DataBindings.Clear();
            lblDeptName.DataBindings.Add("Tag", dt, "deptId");
            cmbDept.DataBindings.Clear();
            cmbDept.DataSource = dt;
            cmbDept.DisplayMember = "deptName";
            cmbDept.ValueMember = "deptId";
            cmbDept.SelectedIndex = -1;
        }

        private void LoadJobs()
        {
            DataTable dt = new DataTable("Jobs");
            string sql = "select cat_id as 'catId',cat_name as 'catName' from dbo.m00_03category";
            dt = LogIn.HR_Connection.GetDataTable(sql);
            cmb_job_cat.DataSource = dt;
            cmb_job_cat.DisplayMember = "catName";
            cmb_job_cat.ValueMember = "catId";
            lblJobCat.DataBindings.Clear();
            lblJobCat.DataBindings.Add("Tag", dt, "catId");
            cmb_job_cat.SelectedIndex = -1;
        }

        private void LoadEmployees(string dept,string cat,string comp)
        {     
            cmb_employee.DataBindings.Clear();
            DataTable dt = new DataTable("Jobs");
            string sql = "select emp.emp_id as 'empId',emp.emp_name as 'empName' from dbo.m01_00employee emp,m00_01dept det where emp.dept_id ='"
                + dept + "' and emp.cat_id = '" + cat + "' AND emp.dept_id=det.dept_id"
                + " AND det.comp_id='" + comp + "'";
            dt = LogIn.HR_Connection.GetDataTable(sql);
            cmb_employee.DataSource = dt;
            cmb_employee.DisplayMember = "empName";
            cmb_employee.ValueMember = "empId";
            lblEmpName.DataBindings.Clear();
            lblEmpName.DataBindings.Add("Tag", dt, "empId");
            cmb_employee.SelectedIndex = -1;
        }

        protected override string get_sql()
        {
           //MessageBox.Show(empId + "','" + empName.Trim() + "','" + empDept.Trim() + "','" + yymm + "','" + empCat.Trim() + "'");
           string sql = "EXEC " + Procedure_name + " '" + empId + "','" + empName + "','" + empDept + "','" + yymm + "','" + empCat + "'";
            //MessageBox.Show(sql);
            Console.WriteLine(sql);
            return sql;
        }

        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {

           yymm = dtp_month.Value.Year.ToString().Trim() + dtp_month.Value.Month.ToString().Trim().PadLeft(2,'0');
           //"1" == objpyrl.checkState(yymm)

           if (null == objpyrl.checkState(yymm) || "1" == objpyrl.checkState(yymm))
            {
               #region payslip generation

               if (cmbComp.SelectedIndex != -1)
               {
                   //empComp = cmbComp.SelectedValue.ToString();
                   if (cmbDept.SelectedIndex != -1)
                   {
                       empDept = cmbDept.SelectedValue.ToString();
                   }
                   else
                   {
                       empDept = "%%";
                   }
                   if (cmb_job_cat.SelectedIndex != -1)
                   {
                       empCat = cmb_job_cat.SelectedValue.ToString();
                   }
                   else
                   {
                       empCat = "%%";
                   }
                   if (cmb_employee.SelectedIndex != -1)
                   {
                       empId = cmb_employee.SelectedValue.ToString().Trim();
                       empName = cmb_employee.Text.Trim();
                   }
                   else
                   {
                       empId = "%%";
                       empName = "%%";
                   }

                   //yymm = dtp_month.Value.Year.ToString().Trim() + dtp_month.Value.Month.ToString().Trim().PadLeft(2,'0');

                   //MessageBox.Show(empId + "','" + empName + "','" + empDept + "','" + yymm + "','" + empCat + "'");
                   DataTable dtCheck = new DataTable();
                   string sql = "select * from t04_01monthly_pyrl WHERE yymm='" + yymm + "' AND confirmed=0";
                   dtCheck = LogIn.HR_Connection.GetDataTable(sql);
                   if (dtCheck.Rows.Count == 0)
                   {
                       Cls_Company mcls_com = Cls_Company.getCompanyById(cmbComp.SelectedValue.ToString().Trim());
                       Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                       //Report_doc.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperEnvelope10;
                       base.btn_vwreport_Click(sender, e);
                       if (Report_doc.IsLoaded) 
                       {
                           Report_doc.SetParameterValue("Title", "Pay Advice");
                           //Report_doc.SetParameterValue("paras", "mstr_selection");
                           //Report_doc.SetParameterValue("Company", ((Cls_Company)cmbComp.SelectedItem)._Description);
                           //Report_doc.SetParameterValue("address", ((Cls_Company)cmbComp.SelectedItem)._Address1 + " " + ((Cls_Company)cmbComp.SelectedItem)._Address2 + " " + ((Cls_Company)cmbComp.SelectedItem)._Address3 + " " + ((Cls_Company)cmbComp.SelectedItem)._Address4);
                           Report_doc.SetParameterValue("paras", dtp_month.Text.ToString());
                           Report_doc.SetParameterValue("Company", mcls_com._Description);
                           Report_doc.SetParameterValue("address", mcls_com._Address1 + " " + mcls_com._Address2 + " " + mcls_com._Address3 + " " + mcls_com._Address4);
                   
                       }
                       }
                   else
                   {
                       MessageBox.Show("Payroll workings for this month are not confirmed.\n" +
                           "Please confirme the payroll workings before generating Pay Slips.",
                           "Pay Slip Generation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   }
               }
               else
               {
                   MessageBox.Show("Please select the Company.", "Pay Slip Generation", MessageBoxButtons.OK, MessageBoxIcon.Information);
               }
               #endregion
           }
           else
           {
               MessageBox.Show("Allowances has changed.!.Process\npayroll again.", "Process payroll", MessageBoxButtons.OK, MessageBoxIcon.Information);
           }

        }

        private void frm_rpt_pyslip_Load(object sender, EventArgs e)
        {
            set_parameters();
        }

        private void cmbComp_SelectedIndexChanged(object sender, EventArgs e)
        {
             //MessageBox.Show(cmbComp.SelectedIndex.ToString()+ (string)lblCompName.Tag);
            if (cmbComp.SelectedIndex != -1)
             {
                 LoadDepartments(cmbComp.SelectedValue.ToString());
             }
             else if (cmbComp.SelectedIndex == -1)
             {
                 cmbDept.DataBindings.Clear();
                 cmbDept.DataSource = null;
                 cmbDept.Items.Clear();
                 cmb_job_cat.DataBindings.Clear();
                 cmb_job_cat.DataSource = null;
                 cmb_job_cat.Items.Clear();
                 LoadJobs();
                 cmb_employee.DataBindings.Clear();
                 cmb_employee.DataSource = null;
                 cmb_employee.Items.Clear();
                
             }
        }

        private void cmbDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDept.SelectedIndex != -1)
            {
                empDept = cmbDept.SelectedValue.ToString();
                LoadJobs();
                //LoadEmployees(empDept, empCat, empComp);
            }
            else if (cmbDept.SelectedIndex == -1)
            {
                cmb_job_cat.DataBindings.Clear();
                cmb_job_cat.DataSource = null;
                cmb_job_cat.Items.Clear();
                LoadJobs();
                cmb_employee.DataBindings.Clear();
                cmb_employee.DataSource = null;
                cmb_employee.Items.Clear();
            }
            //MessageBox.Show(cmbDept.SelectedIndex.ToString());
        }

        private void cmb_job_cat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDept.SelectedIndex != -1 && cmb_job_cat.SelectedIndex != -1 && cmbComp.SelectedIndex != -1)
            {
                empCat = cmb_job_cat.SelectedValue.ToString();
                LoadEmployees(cmbDept.SelectedValue.ToString(), cmb_job_cat.SelectedValue.ToString(),cmbComp.SelectedValue.ToString());
            }
            else if (cmb_job_cat.SelectedIndex == -1)
            {
                cmb_employee.DataBindings.Clear();
                cmb_employee.DataSource = null;
                cmb_employee.Items.Clear();
            }
        }

       
    }
}
