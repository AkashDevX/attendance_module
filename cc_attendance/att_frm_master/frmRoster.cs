using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Forms;
using SSLib.Classes;
using cc_attendance.att_cls_master;

namespace cc_attendance.att_frm_master
{
    public partial class frmRoster : FormDBMasterV02
    {
        Cls_Roster _objRoster = new Cls_Roster();
        DataSet _dsRoster = new DataSet();

        public frmRoster()
        {
            InitializeComponent();
            loadWorkRules();
            loadEmployee();
           // UnlockFields(false);
        }

        private void loadWorkRules()
        {
            cmbWorkRule2.Items.Clear();
            cmbWorkRule2.Items.AddRange(Cls_WorkRule.GetAllWorkRules());
            cmbWorkRule2.DisplayMember = "_Description";
            cmbWorkRule2.ValueMember = "_Code";
            cmbWorkRule2.SelectedIndex = -1;
        }

        private void loadEmployee()
        {
            cmbEmployeid.Items.Clear();
            cmbEmployeid.Items.AddRange(cls_employee.Get_AllEmployees());
            cmbEmployeid.DisplayMember = "_Description";
            cmbEmployeid.ValueMember = "_Code";
            cmbEmployeid.SelectedIndex = -1;
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);

            cmbEmployeid.Enabled = unLock;
            cmbWorkRule1.Enabled = !unLock;
            cmbWorkRule2.Enabled = unLock;
            dtp1.Enabled =unLock;
            dtp2.Enabled =  !unLock;
            cmdAdd.Enabled = unLock;
            cmdRemove.Enabled = unLock;
            cmdView.Enabled = !unLock;
            gridEmp1.Enabled = unLock;
            gridEmp2.Enabled = unLock;
            //grpAdd.Enabled = unLock;
        }

        protected virtual void passVariables()
        {
            _objRoster.EmployeeID = ((cls_employee)cmbEmployeid.SelectedItem)._Code;
            _objRoster.WorkRuleId = ((Cls_WorkRule)cmbWorkRule2.SelectedItem)._Code;
            _objRoster.RosterDate = dtp1.Value.Date;
        }

        protected override void FillData()
        {
            base.FillData();
        }

        private void SetDatagRid(string ruleID, DateTime rosDate)
        {
            DataGridTableStyle gridStyl = new DataGridTableStyle();
            int colNum=0;
            //EmpId,EmpName,DepName,RosDate,workRulName
            string _sql = "SELECT "+//_rost.work_rule,_emp.dept_id,EmpId
                          "_rost.emp_id as EmpId,_emp.emp_name as EmpName,_dep.dept_name as DepName,"+
                          "_rost.ros_date as RosDate,_wrkrl.rule_name as workRulName " +
                          "FROM t01_02roster _rost inner join m01_00employee _emp on _emp.emp_id=_rost.emp_id " +
                          "inner join m00_01dept _dep on _dep.dept_id=_emp.dept_id " +
                          "inner join m01_01work_rule _wrkrl on _wrkrl.rule_id=_rost.work_rule " +
                          "Where _rost.work_rule='" + ruleID  + "' and _rost.ros_date='" + rosDate + "'" +
                          "order by _rost.emp_id";

            Console.WriteLine(_sql.ToString());
            _dsRoster = LogIn.HR_Connection.GetDataSet(_sql);
            CurrencyManager _curMgr;
            _curMgr = (System.Windows.Forms.CurrencyManager)this.BindingContext[_dsRoster.Tables[0]];
            gridStyl.MappingName = _dsRoster.Tables[0].TableName;

            #region EmployeeID
            DataGridTextBoxColumn _txtEmId=new DataGridTextBoxColumn(_curMgr.GetItemProperties()["EmpId"]);
            gridStyl.GridColumnStyles.Add(_txtEmId);
            gridStyl.GridColumnStyles[colNum].MappingName="EmpId";
            gridStyl.GridColumnStyles[colNum].HeaderText="Employee ID";
            gridStyl.GridColumnStyles[colNum].Alignment=HorizontalAlignment.Left;
            gridStyl.GridColumnStyles[colNum].NullText=string.Empty;
            gridStyl.GridColumnStyles[colNum].Width = 80;
            colNum++;
            #endregion

            #region Employee Name
            DataGridTextBoxColumn _txtEmpname=new DataGridTextBoxColumn(_curMgr.GetItemProperties()["EmpName"]);
            gridStyl.GridColumnStyles.Add(_txtEmpname);
            gridStyl.GridColumnStyles[colNum].MappingName = "EmpName";
            gridStyl.GridColumnStyles[colNum].HeaderText = "Employee Name";
            gridStyl.GridColumnStyles[colNum].Alignment = HorizontalAlignment.Left;
            gridStyl.GridColumnStyles[colNum].NullText = string.Empty;
            gridStyl.GridColumnStyles[colNum].Width = 150;
            colNum++;
            #endregion

            #region Department
            DataGridTextBoxColumn _txDep = new DataGridTextBoxColumn(_curMgr.GetItemProperties()["DepName"]);
            gridStyl.GridColumnStyles.Add(_txDep);
            gridStyl.GridColumnStyles[colNum].MappingName = "DepName";
            gridStyl.GridColumnStyles[colNum].HeaderText = "Department Name";
            gridStyl.GridColumnStyles[colNum].Alignment = HorizontalAlignment.Left;
            gridStyl.GridColumnStyles[colNum].NullText = string.Empty;
            gridStyl.GridColumnStyles[colNum].Width = 120;
            colNum++;
            #endregion

            #region Roster Date
            DataGridTextBoxColumn _txtDt = new DataGridTextBoxColumn(_curMgr.GetItemProperties()["RosDate"]);
            gridStyl.GridColumnStyles.Add(_txtDt);
            gridStyl.GridColumnStyles[colNum].MappingName = "RosDate";
            gridStyl.GridColumnStyles[colNum].HeaderText = " Date ";
            gridStyl.GridColumnStyles[colNum].Alignment = HorizontalAlignment.Left;
            gridStyl.GridColumnStyles[colNum].NullText = string.Empty;
            gridStyl.GridColumnStyles[colNum].Width = 100;
            colNum++;
            #endregion

            #region WorkRule
            DataGridTextBoxColumn _txtwrk = new DataGridTextBoxColumn(_curMgr.GetItemProperties()["workRulName"]);
            gridStyl.GridColumnStyles.Add(_txtwrk);
            gridStyl.GridColumnStyles[colNum].MappingName = "workRulName";
            gridStyl.GridColumnStyles[colNum].HeaderText = "Work Rule ";
            gridStyl.GridColumnStyles[colNum].Alignment = HorizontalAlignment.Left;
            gridStyl.GridColumnStyles[colNum].NullText = string.Empty;
            gridStyl.GridColumnStyles[colNum].Width = 140;
            colNum++;
            #endregion            

            gridEmp1.DataSource = _dsRoster;
            gridEmp1.DataMember = _dsRoster.Tables[0].TableName;        
        }

        private void cmdView_Click(object sender, EventArgs e)
        {
            string _rulId = ((Cls_WorkRule)cmbWorkRule1.SelectedItem)._Code;
            DateTime _rsdate = dtp1.Value;
            SetDatagRid(_rulId, _rsdate);
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            //EmpId,EmpName,DepName,RosDate,workRulName
            gridEmp1.Enabled = true;
            passVariables();
            int rwNum = -1;
            if ("" == txtRow.Text.ToString())
            {

            }
            else
            {
                rwNum = int.Parse("0" + "1");
                _dsRoster.Tables[0].Rows[rwNum]["emp_name"] = cmbEmployeid.SelectedItem.ToString();
                _dsRoster.Tables[0].Rows[rwNum]["ros_date"] = dtp1.Value;
                _dsRoster.Tables[0].Rows[rwNum]["rule_name"] = cmbWorkRule2.SelectedItem.ToString();
            }         
              
        }

        private void gridEmp1_CurrentCellChanged(object sender, EventArgs e)
        {
            			
            //cmdDeletRow.Enabled=true;

            //this.cmbJobNumber.Enabled=false;			
						
            //int r=dg_jbz.CurrentCell.RowNumber;
            //txtgridrow.Text=r.ToString();

            //txtRefDoc.Text=dsExpJob.Tables[0].Rows[r]["RefCode"].ToString(); 
            //txtTransport.Text=dsExpJob.Tables[0].Rows[r]["Amount"].ToString(); 
            //txtOutChargeRemark.Text=dsExpJob.Tables[0].Rows[r]["Remark"].ToString(); 
            //txtvat.Text=dsExpJob.Tables[0].Rows[r]["VAT"].ToString();
            //set_exp_combo(dsExpJob.Tables[0].Rows[r]["expenseCode"].ToString());	
         }
           



    }
}