using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;
using cc_attendance.att_frm_trnxn;
using System.IO;
using System.Configuration;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using SSLib.Forms;

namespace cc_attendance.att_frm_master
{
    public partial class frmNewRoster : FormDBMasterV02
    {

        public frmNewRoster(): base(LogIn.HR_Connection)  
        {
            InitializeComponent();
            loadWorkRules();
            loadEmployee();
            loadDepartment();
            base.lst_masterlist.Hide();
            init();
        }

        Cls_Roster _objRoster = new Cls_Roster();
        DataSet _dsRoster = new DataSet();
        DataSet _dsGrid2 = new DataSet();
        DBTransaction trnxn = new DBTransaction(LogIn.HR_Connection);
        ReportDocument _repDoc = new ReportDocument();
        ReportDocument _rpCj = new ReportDocument();

        int _countDatagrid2 ;
        int _countDatagrid1 ;

        #region Methods
       
        protected override void LoadInitialData()
        {
            base.LoadInitialData();
            UnlockFields(false);
            SetDatagRid("", DateTime.Today);
            
        }

        protected override string GetListsqlstmt()
        { 
            string _sqlStmt = "SELECT distinct(_rost.ros_date) as code,wrkRul.rule_name as description from t01_02roster _rost inner join m01_01work_rule wrkRul on wrkRul.rule_id=_rost.work_rule";
            return _sqlStmt;           
        }

        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                DateTime _date = DateTime.Parse(((MasterList)lst_masterlist.SelectedItem).ListCode);
                _objRoster.RosterDate = _date;
                string rulIdDes = ((MasterList)lst_masterlist.SelectedItem).ListDescription;
                string rulId = Cls_WorkRule.GetWorkRuleByNmae(rulIdDes)._Code;
                _objRoster.WorkRuleId = rulId;
                gridEmp1.DataSource = null;
                gridEmp2.DataSource = null;
                SetDatagRid(rulId, _date);
                setDataGrid2(rulId, _date);
                btnDelete.Enabled = true;
            }
        }
        protected override void Delete()
        {
            _objRoster.Delete(trnxn);
            this.ExecuteTrnxn("TRTDS", "TRDU");
            _dsRoster.Clear();
            _dsGrid2.Clear();

        }
        private void setDataGrid2(string rulieID,DateTime _rosDate)
        {            
            
            DataGridTableStyle gridStyl = new DataGridTableStyle();
            int colNum = 0;
            string _sqlother = "select distinct(em.emp_id)as empId,em.emp_name as empName,dep.dept_name as DepName," +
                                "sft.scheme_name as shift from m01_00employee em " +
                                "inner join m01_03shift sft on sft.shift_id=em.default_shift " +
                                "inner join m00_01dept dep on dep.dept_id=em.dept_id " +
                                "where em.emp_id not in (select distinct(rt.emp_id) from t01_02roster rt WHERE rt.work_rule='" + rulieID + "' And rt.ros_date='" + _rosDate + "')";

            Console.WriteLine(_sqlother);
            _dsGrid2 = LogIn.HR_Connection.GetDataSet(_sqlother);
            CurrencyManager curMgr;
            curMgr = (System.Windows.Forms.CurrencyManager)this.BindingContext[_dsGrid2.Tables[0]];
            gridStyl.MappingName = _dsRoster.Tables[0].TableName;

            GridColumnStylesCollection columnStyles = gridStyl.GridColumnStyles;

            DataGridViewTextBoxColumn dg_text = null;
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Employee ID ";
            dg_text.DataPropertyName = "empId";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Width = 100;
            gridEmp2.Columns.Add(dg_text);
            colNum++;
        
            DataGridViewTextBoxColumn dg_text1= new DataGridViewTextBoxColumn();
            dg_text1.HeaderText = "Shift/WorkRule";
            dg_text1.DataPropertyName = "shift";
            dg_text1.DisplayIndex = colNum;
            dg_text1.ReadOnly = true;
            dg_text1.Width = 115;
            gridEmp2.Columns.Add(dg_text1);
            colNum++;

            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Department";
            dg_text.DataPropertyName = "DepName";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Width = 140;
            gridEmp2.Columns.Add(dg_text);
            colNum++;

            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Employee Name";
            dg_text.DataPropertyName = "empName";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Visible = false;
            dg_text.Width = 0;
            gridEmp2.Columns.Add(dg_text);
            colNum++;

            gridEmp2.DataSource = _dsGrid2;
            _countDatagrid1 = _dsGrid2.Tables[0].Rows.Count;
            gridEmp2.DataMember = _dsGrid2.Tables[0].TableName;

        }
        
        private void SetDatagRid(string ruleID, DateTime rosDate)
        {
            DataGridTableStyle gridStyl = new DataGridTableStyle();
            int colNum = 0;
            string _sql = "SELECT " +
                          "_rost.emp_id as EmpId,_emp.emp_name as EmpName,_dep.dept_name as DepName," +
                          "_rost.ros_date as RosDate,_wrkrl.rule_name as workRulName,_wrkrl.rule_id as rulID " +
                          "FROM t01_02roster _rost inner join m01_00employee _emp on _emp.emp_id=_rost.emp_id " +
                          "inner join m00_01dept _dep on _dep.dept_id=_emp.dept_id " +
                          "inner join m01_01work_rule _wrkrl on _wrkrl.rule_id=_rost.work_rule " +
                          "Where _rost.work_rule='" + ruleID + "' and _rost.ros_date='" + rosDate + "'" +
                          "order by _rost.emp_id";

            Console.WriteLine(_sql.ToString());
            _dsRoster = LogIn.HR_Connection.GetDataSet(_sql);
           
            DataGridViewTextBoxColumn dg_text = null;
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Employee ID ";
            dg_text.DataPropertyName = "EmpId";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Width = 100;
            gridEmp1.Columns.Add(dg_text);
            colNum++;

            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Employee Name";
            dg_text.DataPropertyName = "EmpName";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Width = 155;
            gridEmp1.Columns.Add(dg_text);
            colNum++;

            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Department Name";
            dg_text.DataPropertyName = "DepName";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Width = 210;
            gridEmp1.Columns.Add(dg_text);
            colNum++;

            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Schedule Date";
            dg_text.DataPropertyName = "RosDate";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Width = 115;
            gridEmp1.Columns.Add(dg_text);
            colNum++;            

            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Shift / WorkRule";
            dg_text.DataPropertyName = "workRulName";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Width = 155;
            gridEmp1.Columns.Add(dg_text);
            colNum++;

            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "";
            dg_text.DataPropertyName = "rulID";
            dg_text.DisplayIndex = colNum;
            dg_text.ReadOnly = true;
            dg_text.Visible = false;
            dg_text.Width = 0;
            gridEmp1.Columns.Add(dg_text);
            colNum++;

            gridEmp1.DataSource = _dsRoster;
            gridEmp1.DataMember = _dsRoster.Tables[0].TableName;
            _countDatagrid2=_dsRoster.Tables[0].Rows.Count;
        }

        private bool checkExistdata()
        {
            bool _exist = true;

            string _empId, _rulID;
            DateTime _rostDate;

            _empId = ((cls_employee)cmbEmployeid.SelectedItem)._Code;
            _rulID = ((Cls_WorkRule)cmbWorkRule2.SelectedItem)._Code;
            _rostDate = dtp1.Value;

            int totrows = _dsRoster.Tables[0].Rows.Count;
            for (int rwnum = 0; totrows > rwnum; rwnum++)
            {
                _objRoster.EmployeeID = _dsRoster.Tables[0].Rows[rwnum]["EmpId"].ToString();
                _objRoster.WorkRuleId = _dsRoster.Tables[0].Rows[rwnum]["rulID"].ToString();
                _objRoster.RosterDate = DateTime.Parse(_dsRoster.Tables[0].Rows[rwnum]["RosDate"].ToString());

                if (_empId == _objRoster.EmployeeID && _rulID == _objRoster.WorkRuleId )
                {
                    _exist=false;
                }
            }

            return _exist;
        }

        protected override void init()
        {
            base.init();
            ClearForm();
        }

        protected virtual void Passvariables()
        {
            _objRoster.EmployeeID = ((cls_employee)cmbEmployeid.SelectedItem)._Code;
            _objRoster.WorkRuleId = ((Cls_WorkRule)cmbWorkRule2.SelectedItem)._Code;
            _objRoster.RosterDate = dtp1.Value.Date;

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

        private void loadDepartment()
        {
            cmbDep.Items.Clear();
            cmbDep.Items.AddRange(Cls_Department.GetAllActiveDepartments());
            cmbDep.DisplayMember = "_Description";
            cmbDep.ValueMember = "_Code";
            cmbDep.SelectedIndex = -1;
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (cmbEmployeid.SelectedIndex > -1 && cmbDep.SelectedIndex > -1 && cmbWorkRule2.SelectedIndex > -1)
            {
                if (checkExistdata())
                {

                    int _row = 0;
                    if (txtRow.Text == "-1")
                    {
                        DataRow tdr = _dsRoster.Tables[0].NewRow();
                        _dsRoster.Tables[0].Rows.Add(tdr);
                        _row = _dsRoster.Tables[0].Rows.Count - 1;

                    }
                    else
                    {
                        _row = int.Parse("0" + txtRow.Text);
                    }

                    Passvariables();
                    _dsRoster.Tables[0].Rows[_row]["RosDate"] = _objRoster.RosterDate;
                    _dsRoster.Tables[0].Rows[_row]["DepName"] = ((Cls_Department)cmbDep.SelectedItem)._Code;
                    _dsRoster.Tables[0].Rows[_row]["EmpId"] = _objRoster.EmployeeID;
                    _dsRoster.Tables[0].Rows[_row]["rulID"] = _objRoster.WorkRuleId;
                    _dsRoster.Tables[0].Rows[_row]["EmpName"] = (cls_employee.Get_EmployeeByID(_objRoster.EmployeeID))._Description;
                    _dsRoster.Tables[0].Rows[_row]["workRulName"] = (Cls_WorkRule.GetWorkRuleById(_objRoster.WorkRuleId))._Description;
                    
                    _row = 0;
                    txtRow.Text = "-1";
                }
                else
                {
                    MessageBox.Show("Select Different Employee ID..!.", "Repeat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Invalid Data.\nPlease check input fir","Invalid");
            }

        }

        private void gridEmp1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (FormMode == "NEW" || FormMode == "EDIT")
            {
                int r = 0;
                r = gridEmp1.CurrentCell.RowIndex;
                txtRow.Text = r.ToString();
                dtp1.Value = DateTime.Parse(_dsRoster.Tables[0].Rows[r]["RosDate"].ToString());
                set_Emp_combo(_dsRoster.Tables[0].Rows[r]["EmpId"].ToString());
                set_workRulcombo(_dsRoster.Tables[0].Rows[r]["rulID"].ToString());
                set_Department(getEmpDepCode(_dsRoster.Tables[0].Rows[r]["EmpId"].ToString()));
                cmdAdd.Enabled = true;
                cmdRemove.Enabled = true;
            }        
        }

        private void set_Emp_combo(string empcode)
        {
            int i = 0;
            cmbEmployeid.SelectedIndex = -1;
            foreach (object emp in cmbEmployeid.Items)
            {
                if (((cls_employee)emp)._Code == empcode)
                { cmbEmployeid.SelectedIndex = i; break; }
                i++;
            }
        }

        private void set_Department(string depcode)
        {
            int i = 0;
            cmbDep.SelectedIndex = -1;
            foreach (object dep in cmbDep.Items)
            {
                if (((Cls_Department)dep)._Code == depcode)
                {
                    cmbDep.SelectedIndex = i; break;
                }
                i++;
            }
        }

        private void set_workRulcombo(string _workrul)
        {

            int ii = 0;
            cmbWorkRule2.SelectedIndex = -1;
            foreach (object objc in cmbWorkRule2.Items)
            {
                if(((Cls_WorkRule)objc)._Code==_workrul)
                {
                    cmbWorkRule2.SelectedIndex = ii;
                    break;
                }
                ii++;
            }
        }

        private void cmdRemove_Click(object sender, EventArgs e)
        {
            #region dd
            if (txtRow.Text!="-1")
            {
                _dsRoster.Tables[0].Rows[gridEmp1.CurrentRow.Index].Delete();
                cmbEmployeid.SelectedIndex = -1;
                cmbWorkRule2.SelectedIndex = -1;
                cmbDep.SelectedIndex = -1;
            }
            else
            {
                MessageBox.Show("Select Row for Delete", "Row Select");
            }
            #endregion
        }

        protected override void Save(object sender, EventArgs e)
        {
            //Passvariables();
           
            #region  Old Method
            /*
            bool trn_type = FormMode == "NEW";
            if (_objRoster.Valid(trn_type))
            {
                if (trn_type)
                {
                    int totrows = _dsRoster.Tables[0].Rows.Count;
                    for (int rwnum = 0; totrows > rwnum; rwnum++)
                    {
                        _objRoster.EmployeeID = _dsRoster.Tables[0].Rows[rwnum]["EmpId"].ToString();
                        string _wrkRl = _dsRoster.Tables[0].Rows[rwnum]["workRulName"].ToString();
                        _objRoster.WorkRuleId = Cls_WorkRule.GetWorkRuleByNmae(_wrkRl)._Code;
                        _objRoster.RosterDate = DateTime.Parse(_dsRoster.Tables[0].Rows[rwnum]["RosDate"].ToString());
                        insrtSql(trnxn);
                    }                   
                  
                }
                else
                {
                    string _sql = "DELETE from t01_02roster WHERE ros_date='" + _objRoster.RosterDate + "' AND work_rule='" + _objRoster.WorkRuleId + "'";
                    trnxn.addSqlstmt(_sql);
                    insrtSql(trnxn);
                }
              
                ExecuteTrnxn("TRTSS", "TRSU");
            }
            else
            {
                cls_Error.ErrorMrssageBox(_objRoster._ErrorCode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, _objRoster._ErrorString);
            }
             * */
            #endregion

            #region New Method
           
            bool trn_type = FormMode == "NEW" || FormMode == "EDIT";
            bool trn = FormMode == "NEW";

            if (_objRoster.Valid(trn))
            {
                if (trn_type )
                {
                    int totrows;

                    if (FormMode == "EDIT")
                    {
                       totrows= _dsRoster.Tables[0].Rows.Count;
                        for (int rwnum = 0; totrows > rwnum; rwnum++)
                        {
                            string checkdeleted = _dsRoster.Tables[0].Rows[rwnum].RowState.ToString();
                            if (checkdeleted != "Deleted")
                            {
                                _objRoster.EmployeeID = _dsRoster.Tables[0].Rows[rwnum]["EmpId"].ToString();
                                string _wrkRl = _dsRoster.Tables[0].Rows[rwnum]["workRulName"].ToString();
                                _objRoster.WorkRuleId = Cls_WorkRule.GetWorkRuleByNmae(_wrkRl)._Code;
                                _objRoster.RosterDate = DateTime.Parse(_dsRoster.Tables[0].Rows[rwnum]["RosDate"].ToString());
                                string _sql = "DELETE FROM t01_02roster WHERE ros_date='" + _objRoster.RosterDate + "' and work_rule='" + _objRoster.WorkRuleId + "'";
                                trnxn.addSqlstmt(_sql);
                            }
                            
                        }
                    }
                    totrows = _dsRoster.Tables[0].Rows.Count;
                    for (int rwnum = 0; totrows > rwnum; rwnum++)
                    {
                        string checkdeleted = _dsRoster.Tables[0].Rows[rwnum].RowState.ToString();
                        if (checkdeleted != "Deleted")
                        {
                            _objRoster.EmployeeID = _dsRoster.Tables[0].Rows[rwnum]["EmpId"].ToString();
                            string _wrkRl = _dsRoster.Tables[0].Rows[rwnum]["workRulName"].ToString();
                            _objRoster.WorkRuleId = Cls_WorkRule.GetWorkRuleByNmae(_wrkRl)._Code;
                            _objRoster.RosterDate = DateTime.Parse(_dsRoster.Tables[0].Rows[rwnum]["RosDate"].ToString());
                            insrtSql(trnxn);
                        }
                    }
                }
             ExecuteTrnxn("TRTSS", "TRSU");
            }
            
            #endregion
        }

        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.trnxn.executeTrnxn();
            if (sucess)
            {
                trnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Saved Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, trnxn.TrnxnError);
            }
        }        

        private void insrtSql(DBTransaction trn)
        {
            string _sql = "INSERT INTO t01_02roster(emp_id,ros_date,work_rule)VALUES('" + _objRoster.EmployeeID + "','" + _objRoster.RosterDate + "','" + _objRoster.WorkRuleId + "')";
            trn.addSqlstmt(_sql);
            Console.WriteLine(_sql);
        }

        protected override void Print(object sender, EventArgs e)
        {
            base.Print(sender, e);           

            string _dataSetPath = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("ds_att");
            string _reportPath = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("reports_att");

            try
            {
                string _datasetName = _dataSetPath + "dsRoster.xsd";
                if (!File.Exists(_datasetName))
                {
                    _dsRoster.WriteXml(_datasetName);
                }
             
                _rpCj.Load(_reportPath + "rpt_roster.rpt");
                _rpCj.Database.Tables[0].SetDataSource(_dsRoster);

                if (!File.Exists(_reportPath + "rpt_roster.rpt"))
                {
                    MessageBox.Show("Report Not Exist !!");
                }
                DirLocation.ViewREPORT(_rpCj, "To Be Permanent Employee List");

                _rpCj.SetParameterValue("notShedEmp", _countDatagrid2.ToString());
                _rpCj.SetParameterValue("OtShedEmp", _countDatagrid1.ToString());
                
            }
            catch (Exception _er)
            {
                MessageBox.Show(_er.ToString());
            }
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            UnlockFields(true);
            cmdAdd.Enabled = true;
            cmdRemove.Enabled = true;
            SetDatagRid("", DateTime.Today);
            _dsRoster.Clear();
            _dsGrid2.Clear();
        }
       
        protected override void ClearForm()
        {
            base.ClearForm();
            cmbEmployeid.SelectedIndex = -1;
            cmbWorkRule2.SelectedIndex = -1;
            cmbDep.SelectedIndex = -1;
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            cmdAdd.Enabled = false;
            cmdRemove.Enabled = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string _f = gridEmp1.CurrentCell.RowIndex.ToString();
            MessageBox.Show(_f);
        }

        private void gridEmp1_Click(object sender, EventArgs e)
        {
            if (FormMode == "NEW" || FormMode == "EDIT")
            {
                txtRow.Text = gridEmp1.CurrentCell.RowIndex.ToString();
            }
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            dtp1.Enabled = unLock;
            cmbEmployeid.Enabled = unLock;
            cmbWorkRule2.Enabled = unLock;
            cmbDep.Enabled = unLock;
            gridEmp1.Enabled = unLock;
            
        }

        private void cmbEmployeid_SelectedIndexChanged(object sender, EventArgs e)
        {   
            if(cmbEmployeid.SelectedIndex>-1)
            {
                string _EmpCode = ((cls_employee)cmbEmployeid.SelectedItem)._Code;
                set_Department(getEmpDepCode(_EmpCode));                
            }
        }

        private string getEmpDepCode(string _empID)
        {
            string _dep = LogIn.HR_Connection.GetSingleValue("SELECT dept_id from m01_00employee WHERE emp_id='" + _empID + "'");
            return _dep;
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            cmdAdd.Enabled = true;
        }

        protected override string SearchString()
        {
            string _sqlStmt = "SELECT distinct(_rost.ros_date) AS code,wrkRul.rule_name AS description FROM t01_02roster _rost INNER JOIN m01_01work_rule wrkRul ON wrkRul.rule_id=_rost.work_rule WHERE _rost.ros_date like '%"+ txtSrchCode.Text +" %'AND wrkRul.rule_name like '%" + txtSrchDesc.Text + "%'ORDER BY _rost.ros_date";
            return _sqlStmt; 
            
        }
                
        #endregion

        private void btn_import_Click(object sender, EventArgs e)
        {
            Frm_ImportRosterCSV frmCsv = new Frm_ImportRosterCSV();
            frmCsv.MdiParent = frmNewRoster.ActiveForm;
            frmCsv.Show();
        }
     

    }
}