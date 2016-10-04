using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using cc_attendance.att_cls_master;
using SSLib.Classes;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using SSLib.Utilities;

namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_rpt_genMonthly_sum : Form
    {
        string sql = "";
        public frm_rpt_genMonthly_sum()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }

        private void btn_generate_Click(object sender, EventArgs e)
        {
            btn_cancel.Enabled = false;
            sql = "select * from T001_monthlu_sum where yymm = '" + dtp_from.Value.Year+""+dtp_from.Value.Month+ "'";
            if (cmb_comp.SelectedIndex != -1)
            { sql += " and comp_name='" + ((Cls_Company)cmb_comp.SelectedItem)._Description + "'"; }
            if (cmb_dept.SelectedIndex != -1)
            { sql += " and dept_name='" + ((Cls_Department)cmb_dept.SelectedItem)._Description+ "'"; }
            if (cmb_emp.SelectedIndex != -1)
            { sql += " and emp_id='" + ((cls_employee)cmb_emp.SelectedItem)._Code + "'"; }
            if(cmb_jobcat.SelectedIndex!=-1)
            { sql += " and cat_desc='" + ((Cls_JobCategory)cmb_jobcat.SelectedItem)._Description+"'"; }
            DataSet ds = LogIn.HR_Connection.GetDataSet(sql);
            ds.WriteXmlSchema("MonthlyRpt.xsd");
            ViewReport(ds);
            btn_cancel.Enabled = true;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            cmb_comp.SelectedIndex = -1;
            cmb_dept.SelectedIndex = -1;
            cmb_emp.SelectedIndex = -1;
            cmb_jobcat.SelectedIndex = -1;
        }

        private void frm_rpt_genMonthly_sum_Load(object sender, EventArgs e)
        {            
            cmb_comp.Items.AddRange(Cls_Company.getAllCompany());
            cmb_comp.DisplayMember = "_Description";
            cmb_comp.ValueMember = "_Code";
            cmb_dept.Items.AddRange(Cls_Department.AllGetDepartments());
            cmb_dept.DisplayMember = "_Description";
            cmb_dept.ValueMember = "_Code";
            cmb_emp.Items.AddRange(cls_employee.Get_AllEmployees());
            cmb_emp.DisplayMember = "_Description";
            cmb_emp.ValueMember = "_Code";
            cmb_jobcat.Items.AddRange(Cls_JobCategory.Get_All_Category());
            cmb_jobcat.DisplayMember = "_Description";
            cmb_jobcat.ValueMember = "_Code";
        }

        private void ViewReport(DataSet ds)
        {
            ReportDocument rpt = new ReportDocument();
            rpt.Load("rpt_MonthlyAtt.rpt");
            rpt.SetDataSource(ds);
            DirLocation.ViewREPORT(rpt,"Monthly Attensance Report");
        }
    }
}