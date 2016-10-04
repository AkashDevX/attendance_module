using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using cc_attendance.att_cls_master;
using SSLib;
using SSLib.Classes;

namespace cc_attendance.att_frm_master
{
    public partial class Frm_EasyRosterSetup : Form
    {

        private List<Rosterdata> lstExisting = new List<Rosterdata>();
        private DBTransaction trnxn = new DBTransaction(LogIn.HR_Connection);
        private FrmRosterProgress prog;
        private string error;

        public Frm_EasyRosterSetup()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            LoadEmployees(cls_employee.GetEmployeesByCompDepartmentCategory("", "", ""));
            LoadWorkRules();
            LoadCompany();
            LoadDepartments();
            LoadJobcategories();
            LoadRosterDates();
            ClearForm();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            trnxn.ShowinConsole();
        }

        private void LoadEmployees(cls_employee[] employeeList)
        {
            lstEmployees.Items.Clear();
            cls_employee[] employees = employeeList;

            foreach (cls_employee employee in employees)
            {
                Application.DoEvents();
                ListViewItem item = new ListViewItem();
                item.Text = employee._Code;
                item.SubItems.Add(employee._EpfNo);
                item.SubItems.Add(employee._Description);
                item.SubItems.Add(Cls_Shift.GetShiftById(employee._DefaultShift)._Description);
                item.Tag = employee;
                item.ToolTipText = "Name: " + employee._Description + "\n" +
                                    "Company: " + Cls_Company.getCompanyById(Cls_Department.GetDepartmentByDeptId(employee._Department)._CompanyId)._Description + "\n" +
                                    "Department: " + Cls_Department.GetDepartmentByDeptId(employee._Department)._Description + "\n" +
                                    "Category: " + Cls_JobCategory.getCategoryById(employee._Category)._Description + "\n" +
                                    "Designation: " + Cls_Designation.GetDesignationByDesigId(employee._Designation)._Description + "\n" +
                                    "Default Shift: " + Cls_Shift.GetShiftById(employee._DefaultShift)._Description + "\n" +                                    
                                    "EPF No: " + employee._EpfNo + "\n" +
                                    "Currunt Salary: " + employee._CurrentSalary.ToString() + "\n";
                                    
                lstEmployees.Items.Add(item);
            }

            lblempCount.Text = employees.Length.ToString();
        }

        private void LoadCompany()
        {
            cmbComp.Items.Clear();
            Cls_Company[] companies = Cls_Company.getAllCompany();
            cmbComp.Items.AddRange(companies);
            cmbComp.DisplayMember = "_Description";
            cmbComp.ValueMember = "_Code";
            cmbComp.SelectedIndex = -1;
        }

        private void LoadDepartments()
        {
            cmbDept.Items.Clear();
            Cls_Department[] departments = Cls_Department.AllGetDepartments();
            cmbDept.Items.AddRange(departments);
            cmbDept.DisplayMember = "_Description";
            cmbDept.ValueMember = "_Code";
            cmbDept.SelectedIndex = -1;
        }

        private void LoadJobcategories()
        {
            cmbJobc.Items.Clear();
            Cls_JobCategory[] josCats = Cls_JobCategory.Get_All_Category();
            cmbJobc.Items.AddRange(josCats);
            cmbJobc.DisplayMember = "_Description";
            cmbJobc.ValueMember = "_Code";
            cmbJobc.SelectedIndex = -1;
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show("Form date cannot be greater than to date", "Invalid date", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                dtpFrom.Value = DateTime.Today.Date;
                return;
            }
            else
            {
                LoadDays(dtpFrom.Value, dtpTo.Value);
            }
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show("To date cannot be less than from date", "Invalid date", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                dtpTo.Value = dtpFrom.Value.AddDays(1);
                return;
            }
            else
            {
                LoadDays(dtpFrom.Value,dtpTo.Value);
            }
        }

        private void LoadDays(DateTime dateFrom, DateTime dateTo)
        {
            lstDates.Items.Clear();
            TimeSpan tmps = dateTo.Subtract(dateFrom);
            int dayCount = tmps.Days + 1;
            for (int i = 0; i < dayCount; i++)
            {
                Application.DoEvents();
                ListViewItem item = new ListViewItem();

                DateTime tempDate = dateFrom.AddDays(i);
                item.Text = tempDate.ToString("yyyy-MM-dd");
                item.SubItems.Add(dateFrom.AddDays(i).ToString("dddd"));
                string sql = "SET DATEFIRST 1; SELECT holiday FROM fn_mercantileday('" + tempDate.ToString("yyyy-MM-dd") + "')";
                if (int.Parse(SSLib.Classes.LogIn.HR_Connection.GetSingleValue(sql)) > 0)
                {
                    item.SubItems.Add("Mercantile Day");
                }
                lstDates.Items.Add(item);
            }
        }

        private void LoadWorkRules()
        {
            cmbWorkrule.Items.Clear();
            Cls_WorkRule[] rules = Cls_WorkRule.GetAllWorkRules();
            cmbWorkrule.Items.AddRange(rules);
            cmbWorkrule.DisplayMember = "_Description";
            cmbWorkrule.ValueMember = "_Code";
            cmbWorkrule.SelectedIndex = -1;
        }

        private void btnSelectAllEmps_Click(object sender, EventArgs e)
        {
            SelectAll((Button)sender, lstEmployees);
        }

        private void SelectAll(Button btnSelectAll,ListView lstView)
        {
            if (lstView.Items.Count > 0)
            {
                if (btnSelectAll.Text.Equals("Select All"))
                {
                    for (int i = 0; i < lstView.Items.Count; i++)
                    {
                        lstView.Items[i].Checked = true;
                    }
                    btnSelectAll.Text = "UnSelect All";
                }
                else
                {
                    for (int i = 0; i < lstView.Items.Count; i++)
                    {
                        lstView.Items[i].Checked = false;
                    }
                    btnSelectAll.Text = "Select All";
                }
            }
            else
            {
                MessageBox.Show("No Items found for selecting", "Item(s) not found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void SelectAll(bool checkedItems, ListView lstView)
        {
            
                for (int i = 0; i < lstView.Items.Count; i++)
                {
                    lstView.Items[i].Checked = checkedItems;
                }
            
        }

        private void btnSelectAllDays_Click(object sender, EventArgs e)
        {

            SelectAll((Button)sender, lstDates);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        public void ClearForm()
        {
            SelectAll(false, lstEmployees);
            btnSelectAllDays.Text = "Select All";
            btnSelectAllEmps.Text = "Select All";
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            cmbWorkrule.SelectedIndex = -1;
            lstDates.Items.Clear();

            cmbComp.SelectedIndex = -1;
            cmbDept.SelectedIndex = -1;
            cmbJobc.SelectedIndex = -1;

            EnabaleNew(false);
        }

        private void EnabaleNew(bool status)
        {
            grpDates.Enabled = status;
            grmEmployees.Enabled = status;
            btnSave.Enabled = status;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string compId = "";
            string deptId = "";
            string jobId = "";

            btnSelectAllEmps.Text = "Select All";

            if (cmbComp.SelectedIndex > -1)
            {
                Cls_Company comapany = (Cls_Company)cmbComp.SelectedItem;
                compId = comapany._Code;
            }

            if (cmbDept.SelectedIndex > -1)
            {
                Cls_Department department = (Cls_Department)cmbDept.SelectedItem;
                deptId = department._Code;
            }

            if (cmbJobc.SelectedIndex > -1)
            {
                Cls_JobCategory jobCat = (Cls_JobCategory)cmbJobc.SelectedItem;
                jobId = jobCat._Code;
            }

            LoadEmployees(cls_employee.GetEmployeesByCompDepartmentCategory(compId, deptId, jobId));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           
            if (IsOkToSave())
            {
                prog = new FrmRosterProgress();
                prog.MdiParent = this.MdiParent;
                prog.lblMessage.Visible = true;
                prog.Show();
                this.Cursor = Cursors.WaitCursor;
                this.Enabled = false;

                PassVariables();

                if (lstExisting.Count > 0)
                {
                    DialogResult dlg = MessageBox.Show("Duplicate record(s) found in the saving records \nIf you click Yes program will ignore the duplicate(s) and continue the saving\nIf you click No program will show the duplicate record(s) and will not continue the saving", "Duplicate data Found", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
                    switch (dlg)
                    {
                        case DialogResult.Yes:
                            ExecuteTrnxn("TRTSS", "TRSU");
                            LoadRosterDates();
                            break;
                        case DialogResult.No:
                            FrmRosterViewer rostView = new FrmRosterViewer();
                            rostView.lstRosterView.Columns.Add("Date", 200);
                            LoadRosterData(lstExisting, rostView.lstRosterView);
                            rostView.ShowDialog();
                            break;

                    }
                }
                else
                {
                    ExecuteTrnxn("TRTSS", "TRSU");
                    LoadRosterDates();
                }

                this.Cursor = Cursors.Default;
                prog.lblMessage.Visible = false;
                prog.Close();
                this.Enabled = true;
            }
            else
            {
                MessageBox.Show(error, "Error saving", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            


        }

        private bool IsOkToSave()
        {
            bool success = false;
            if (lstEmployees.CheckedItems.Count == 0)
            {
                success = false;
                error = "Please select at least one employee to save the record";
            }
            else if (lstDates.CheckedItems.Count == 0)
            {
                success = false;
                error = "Please select at least one day to save the record";
            }
            else if (cmbWorkrule.SelectedIndex < 0)
            {
                success = false;
                error = "Please select a work rule first";
            }
            else
            {
                success = true;
            }

            return success;
        }

        private bool FindExistsRecords(string empId,DateTime rosterDate)
        {
            string sql = "SELECT * FROM t01_02roster WHERE emp_id = '"+empId+"' AND ros_date = '" + rosterDate .ToString() +"'";
            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);
            return dtb.Rows.Count > 0;
        }

        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.trnxn.executeTrnxn();
            if (sucess)
            {
                trnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Saved Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);               
                ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, trnxn.TrnxnError);
            }
        }

        private void LoadRosterDataByDate(DateTime date, ListView lstView)
        {
            lstView.Items.Clear();
            foreach (Cls_Roster roster in Cls_Roster.GetRosterByEmpDate(date))
            {
                //lstEmployees.FindItemWithText(roster.EmployeeID).Checked = true;
                ListViewItem item = new ListViewItem();
                cls_employee employee = cls_employee.Get_EmployeeByID(roster.EmployeeID);
                Cls_WorkRule workRule = Cls_WorkRule.GetWorkRuleById(roster.WorkRuleId);
                item.Text = roster.EmployeeID;
                item.SubItems.Add(employee._EpfNo);
                item.SubItems.Add(employee._Description);
                item.SubItems.Add(workRule._Description);
                item.SubItems.Add(workRule._StartTime.ToString("hh:mm tt"));
                item.SubItems.Add(workRule._StartTime.AddHours((double)workRule._hrsNormal).ToString("hh:mm tt"));
                lstView.Items.Add(item);
            }
        }
        private void LoadRosterData(List<Rosterdata> listRoster, ListView lstView)
        {
            lstView.Items.Clear();
            foreach (Rosterdata roster in listRoster)
            {
                ListViewItem item = new ListViewItem();
                cls_employee employee = cls_employee.Get_EmployeeByID(roster.EmpId);
                Cls_WorkRule workRule = Cls_WorkRule.GetWorkRuleById(roster.WorkRule);
                item.Text = roster.EmpId;
                item.SubItems.Add(employee._EpfNo);
                item.SubItems.Add(employee._Description);
                item.SubItems.Add(workRule._Description);
                item.SubItems.Add(workRule._StartTime.ToString("hh:mm tt"));
                item.SubItems.Add(workRule._StartTime.AddHours((double)workRule._hrsNormal).ToString("hh:mm tt"));
                item.SubItems.Add(roster.RosterDate.ToString("yyyy-MM-dd"));
                lstView.Items.Add(item);
            }
            
        }

        private void PassVariables()
        {
            lstExisting.Clear();
            int itemCount = lstEmployees.CheckedItems.Count * lstDates.Items.Count;
            int totCount = lstEmployees.CheckedItems.Count * lstDates.Items.Count;
            prog.progRost.Maximum = totCount;
            
            if (cmbWorkrule.SelectedIndex > -1)
            {
                Cls_WorkRule rule = (Cls_WorkRule)cmbWorkrule.SelectedItem;
       
               
                foreach (ListViewItem empItem in lstEmployees.CheckedItems)
                {
                    Application.DoEvents();
                    foreach (ListViewItem dateItem in lstDates.CheckedItems)
                    {
                        Application.DoEvents();
                        if (!FindExistsRecords(empItem.Text, DateTime.Parse(dateItem.Text)))
                        {
                            string _sql = "INSERT INTO t01_02roster(emp_id,ros_date,work_rule)VALUES('" + empItem.Text + "','" + dateItem.Text + "','" + rule._Code + "')";
                            prog.lblMessage.Text = "Saving Roster Data " + Convert.ToString(itemCount) + "\\" + totCount.ToString() +
                                "\n \nThis will take some times to complete the task";
                            trnxn.addSqlstmt(_sql);
                            
                            itemCount--;
                            prog.progRost.Value = itemCount;
                            Console.WriteLine(_sql);
                        }
                        else
                        {
                            lstExisting.Add(new Rosterdata(empItem.Text, DateTime.Parse(dateItem.Text), rule._Code));
                        }
                    }
                }
            }
            
        }

        private void LoadRosterDates()
        {
            string sql = "SELECT DISTINCT ros_date FROM t01_02roster ORDER BY ros_date";
            DataTable tbl = LogIn.HR_Connection.GetDataTable(sql);
            lstRosterDates.Items.Clear();
            foreach (DataRow dr in tbl.Rows)
            {
                ListViewItem item = new ListViewItem();
                DateTime comndate = DateTime.Parse(dr[0].ToString());
                item.Text = comndate.ToString("yyyy-MM-dd");
                item.SubItems.Add(Cls_Roster.GetRosterByEmpDate(comndate).Length.ToString());
                if (HasTransaction(comndate))
                    item.ForeColor = Color.Red;
                lstRosterDates.Items.Add(item);
            }
        }


        private bool HasTransaction(DateTime comndate)
        {
            bool success = false;
            string sql = "SELECT COUNT(clock_in_date) AS rec_count FROM t00_01attendance_raw_data WHERE clock_in_date = '" + comndate.ToString() + "' AND confirmed <> '0'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);

            if (dr!=null)
            {
                success = int.Parse(dr[0].ToString())>0;
            }
            else
            {

                sql = "SELECT COUNT(att_date) AS rec_count FROM t03_01_processed_clock_in WHERE att_date = '" + comndate.ToString() + "'";
                dr = LogIn.HR_Connection.GetSingleRow(sql);

                if (dr != null)
                {
                    success = int.Parse(dr[0].ToString()) > 0;
                }
            }
            return success;
        }

        private void btnRemoveEmp_Click(object sender, EventArgs e)
        {
            RemoveAt(btnSelectAllEmps,lstEmployees);
        }

        private void RemoveAt(Button btnSelectAll,ListView lstView)
        {
            btnSelectAll.Text = "Select All";
            foreach (ListViewItem item in lstView.CheckedItems)
            {
                item.Remove();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            RemoveAt(btnSelectAllDays,lstDates);
        }

        private void lstRosterDates_DoubleClick(object sender, EventArgs e)
        {
            if (lstRosterDates.SelectedItems.Count > 0)
            {
                FrmRosterViewer rostView = new FrmRosterViewer(lstRosterDates.SelectedItems[0].Text);
                rostView.Text = "Roster Viewer - " + lstRosterDates.SelectedItems[0].Text;
                //rostView.DTRoster =((DateTime)lstRosterDates.SelectedItems[0]).Date;
                //rostView.DTRoster = Convert.ToDateTime(lstRosterDates.SelectedItems[0]);
                //rostView.DTRoster = (Convert.ToDateTime ( lstRosterDates.SelectedItems[0]));
                LoadRosterDataByDate(DateTime.Parse(lstRosterDates.SelectedItems[0].Text), rostView.lstRosterView);
                // rostView.MdiParent = this.MdiParent;
                rostView.ShowDialog();
            }

        }
 

        private void tlsDelete_Click(object sender, EventArgs e)
        {
            if (lstRosterDates.CheckedItems.Count > 0)
            {
                foreach (ListViewItem item in lstRosterDates.CheckedItems)
                {
                    DateTime comnDate = DateTime.Parse(item.Text);
                    string sql = "DELETE FROM t01_02roster where ros_date = '" + comnDate.ToString() + "'";
                    if (!HasTransaction(comnDate))
                    {
                        Cls_Roster.Delete(trnxn, sql);
                        if (MessageBox.Show("Are you sure you want to delete the record for the this of " + item.Text + " date \nIf you click delete this program will remove all the employee roster data for the selected date", "Confirm Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
                        {
                            ExecuteTrnxn("TRTSS", "TRSU");
                            item.Remove();
                        }
                    }
                    else
                    {
                        MessageBox.Show("You can't delete records for this date, Because the records has already been processed", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a date to delete", "Confirm Deleting", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            ClearForm();
            EnabaleNew(true);
        }

        private void cmbWorkrule_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbWorkrule.SelectedIndex > -1)
            {
                Cls_WorkRule workRule = (Cls_WorkRule)cmbWorkrule.SelectedItem;
                lblStartTime.Text = workRule._StartTime.ToString("hh:mm tt");
                lblEndtime.Text = workRule._StartTime.AddHours((double)workRule._hrsNormal).ToString("hh:mm tt");
            }
        }

        private void btn_refrsh_Click(object sender, EventArgs e)
        {
            this.Refresh();
            LoadRosterDates();
        }
               
    }

    public class Rosterdata
    {
        private string empId;

        public string EmpId
        {
            get { return empId; }
        }
        private DateTime rosterDate;

        public DateTime RosterDate
        {
            get { return rosterDate; }
        }
        private string workRule;

        public string WorkRule
        {
            get { return workRule; }
        }

        public Rosterdata(string empId, DateTime rosterDate, string workRule)
        {
            this.empId = empId;
            this.rosterDate = rosterDate;
            this.workRule = workRule;
        }
    }
  
}