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
    public partial class frm_rpt_attreg : cc_attendance.att_frm_reports.frm_report_master
    {
        private string mstr_selection = "";
        private string mstr_status = "";
        private bool mbl_showstatus = true;
        private string mstr_title = "";
        private string title_ext = "";
        private DBTransaction mstr_trnxn;
        cls_pyrProcess_state objpr = new cls_pyrProcess_state();
        public bool ShowStatus { get { return mbl_showstatus; } set { mbl_showstatus = value; } }
        public string ReportTitle { get { return mstr_title; } set { mstr_title = value; } }
        public frm_rpt_attreg()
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
            txt_empid .Text = "";
            txt_empname.Text = "";
            load_combos();
            cmb_dept.SelectedIndex = -1;
            mstr_status = "%%";
            rd_all.Checked = true;
            btn_Conf_pyrl.Hide();
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
        }
        private void set_form_paras()
        {
            lbl_status.Visible = ShowStatus;
            rd_all.Visible = ShowStatus;
            rd_conf.Visible = ShowStatus;
            rd_na.Visible = ShowStatus;
            rd_nc.Visible = ShowStatus;
            rd_pro.Visible = ShowStatus;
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
            cmb_jobcat.Items.Clear();
            cmb_jobcat.Items.AddRange(Cls_JobCategory.Get_All_Category());// (Cls_JobCategory.Get_All_Category());
            cmb_jobcat.DisplayMember = "_Name";
            cmb_jobcat.ValueMember = "_Code";
            cmb_jobcat.SelectedIndex = -1;          
        }
        protected override string get_sql()
        {
            mstr_selection = "";
            string empid = "%%"; string empname = "%%"; string deptid = "%%"; string jbcat = "%%";
            if (txt_empid.Text != "") { empid = "%"+txt_empid.Text + "%"; mstr_selection += "\nID = " + empid; }
            if (txt_empname.Text != "") { empname = "%"+txt_empname.Text + "%"; mstr_selection += "\nName = " + empname; }
            if (cmb_dept.SelectedIndex != -1) { deptid = ((Cls_Department)cmb_dept.SelectedItem)._Code + "%"; mstr_selection += "\nDepartment = " + deptid; }
            if (cmb_jobcat.SelectedIndex != -1)
            {
                jbcat = ((Cls_JobCategory)cmb_jobcat.SelectedItem)._Code + "%"; mstr_selection += "\nJob Category = " + jbcat;
            }
            title_ext = "\nfor the period " + dtp_from.Value.ToShortDateString() + " - " + dtp_to.Value.ToShortDateString();
            string sql = ""; string parameters = "";
            switch (Procedure_name)
            {
                case "sp_att_list":
                parameters = "'" + empid + "',"
                   + "'" + dtp_from.Value + "','" + dtp_to.Value + "','"
                   + empname + "','" + deptid + "','"
                   + mstr_status + "','" + jbcat + "'";
                break;

                case "sp_att_analysis":
                parameters = "'" + empid + "',"
                   + "'" + dtp_from.Value + "','" + dtp_to.Value + "','"
                   + empname + "','" + deptid + "','" + jbcat + "'"; ;
                break;
           
            case "sp_pyrl_wrkg":
                string yyyymmfr = dtp_from.Value.Year.ToString() + dtp_from.Value.Month.ToString().PadLeft(2, '0');
                string yyyymmto = dtp_to.Value.Year.ToString() + dtp_to.Value.Month.ToString().PadLeft(2, '0');
                parameters = "'" + empid + "','" + empname + "','" + deptid + "','"
                  + yyyymmfr + "','" + yyyymmto + "','" + jbcat + "'"; ;
                title_ext = yyyymmfr+" - " +yyyymmto;
                break;
                
            }
            sql = "EXEC " + Procedure_name + parameters;
            Console.WriteLine(sql);
            return sql;
        }
        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            string yymm = dtp_from.Value.Year.ToString() + dtp_from.Value.Month.ToString().PadLeft(2, '0');
            bool _continue=true;
            if (Procedure_name == "sp_pyrl_wrkg")
            {
                _continue = (null == objpr.checkState(yymm)) || ("1" == objpr.checkState(yymm));
            }
            if (_continue)
            {
                if (dtp_from.Value.Date < dtp_to.Value.Date)
                {
                    #region view report
                    
                    Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                    base.btn_vwreport_Click(sender, e);
                    if (Report_doc.IsLoaded)
                    {
                        Report_doc.SetParameterValue("Title", ReportTitle + " " + title_ext);
                        Report_doc.SetParameterValue("paras", mstr_selection);
                        Report_doc.SetParameterValue("Company", "All Companies");
                        Report_doc.SetParameterValue("address", " --");
                       
                        if (cmb_dept.SelectedIndex > -1)
                        {
                            Cls_Company mcls_com = Cls_Company.getCompanyById(getCompanyIdByDept(((Cls_Department)cmb_dept.SelectedItem)._Code.Trim()));

                            Report_doc.SetParameterValue("Company", mcls_com._Description);
                            Report_doc.SetParameterValue("address", mcls_com._Address1 + "\n" + mcls_com._Address2 + "\n" + mcls_com._Address3 + "\n" + mcls_com._Address4);
                        }
                    }
                    
                    // DO NOT DELETE - This is to confirm the payroll if the workings of payroll is loaded
                    string sql = "select * from t04_01monthly_pyrl WHERE yymm='" + yymm + "' AND confirmed=1";
                    Console.WriteLine(sql);
                    DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
                    if (Report_doc.IsLoaded && (Procedure_name == "sp_pyrl_wrkg") && (dt.Rows.Count == 0))
                    {
                        btn_Conf_pyrl.Show();
                    }
                    else
                    {
                        btn_Conf_pyrl.Hide();
                    }
                    #endregion
                }
                else
                    MessageBox.Show("Please select right time period", "Attendance analysis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Allowances has changed.!.Process\npayroll again.", "Process payroll", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        
        private void rd_all_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_all.Checked) { mstr_status = "%%"; init_others(sender); }

        }
        private void rd_na_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_na.Checked) { mstr_status = "0"; init_others(sender); }
        }
        private void rd_nc_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_nc.Checked) { mstr_status = "1"; init_others(sender); }

        }
        private void rd_conf_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_conf.Checked) { mstr_status = "2"; init_others(sender); }

        }
        private void rd_pro_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_pro.Checked) { mstr_status = "3"; init_others(sender); }

        }
        private void init_others(object sender)
        {
            rd_all.Checked = rd_all == (RadioButton)sender;
            rd_conf.Checked = rd_conf == (RadioButton)sender;
            rd_nc.Checked = rd_nc == (RadioButton)sender;
            rd_pro.Checked = rd_pro == (RadioButton)sender;
            rd_na.Checked = rd_na == (RadioButton)sender;
        }

        private void frm_rpt_attreg_Load(object sender, EventArgs e)
        {
            set_parameters();
            set_form_paras();
        }

        private bool execute_trnxn(string msg)
        {
            bool success = mstr_trnxn.executeTrnxn();
            if (success)
            {
                cls_Error.ErrorMrssageBox("PRSU", "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection, msg);
            }
            else
            {
                cls_Error.ErrorMrssageBox("PRUS", "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, msg + mstr_trnxn.TrnxnError);
            }
            return success;
        }
        private string getCompanyIdByDept(string deptID)
        {
            string compID = "";
            string sql = "SELECT comp_id FROM m00_01dept WHERE dept_id='" + deptID + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            if (dr != null)
            {
                compID = dr["comp_id"].ToString().Trim();
            }
            return compID;
        }
        private void btn_Conf_pyrl_Click(object sender, EventArgs e)
        {
           
            if ((Procedure_name == "sp_pyrl_wrkg"))
            {
                DialogResult continueConfirm = DialogResult.No;
                continueConfirm = MessageBox.Show("This operation permanently confirm payroll calculation"
                    +" \nfor the selected period and can't reverse the process."
                    +" \nDo you wish to continue?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (continueConfirm == DialogResult.Yes)
                {
                    Boolean success = true;
                    string yymm = dtp_from.Value.Year.ToString() + dtp_from.Value.Month.ToString().PadLeft(2, '0');
                    string sql = "UPDATE t04_01monthly_pyrl SET confirmed=1 WHERE yymm='" + yymm + "' AND confirmed=0";
                    mstr_trnxn.addSqlstmt(sql);
                    success = execute_trnxn("Confirmation of Payroll for month " + dtp_from.Value.Year.ToString() + "/" + dtp_from.Value.Month.ToString().PadLeft(2, '0'));
                    if (success)
                    {
                        btn_Conf_pyrl.Hide();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please load the relevent Payroll working report to confirm.", "Payroll Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btn_Conf_pyrl.Hide();
            }
        }
         
    }
}

