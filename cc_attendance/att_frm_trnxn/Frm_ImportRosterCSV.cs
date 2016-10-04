using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using cc_attendance.att_utility;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_cls_master;
using SSLib.Forms;
using System.IO;
namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_ImportRosterCSV : FormDBMasterV02
    {
        private string fileName;
        private DBTransaction trnxn;
        private Cls_TempRoster[] objTempRost;
       

        public Frm_ImportRosterCSV(): base(LogIn.HR_Connection)
        {
            InitializeComponent();
            trnxn = new DBTransaction(LogIn.HR_Connection);
            init();
        }
        
        protected override void init()
        {
            base.init();           
            LoadEmployees();
            LoadWorkRules();
            UnlockFields(false);
            txt_csv.Enabled = false;
            btn_upload.Enabled = false;
            base.lst_masterlist.Hide();
            base.btnEdit.Enabled = false;
            
        }

        #region Private Methods
  
        private DataTable CreateTable()
        {
            DataTable dtpTemp = new DataTable("Roster");
            dtpTemp.Columns.Add("emp_id", typeof(string));
            dtpTemp.Columns.Add("roster_date", typeof(DateTime));
            dtpTemp.Columns.Add("work_rule", typeof(string));
            return dtpTemp;
        }       

        private void UploadSCV(DataSet dts,Cls_TempRoster tempR)
        {
            tempR.Insert(trnxn, dts.Tables[0]);
            if (trnxn.executeTrnxn())
            {
                lbl_status.Text = "Uploded to tempory table";
            }
            ValidateRecords(tempR);
        }

        private void ExecuteTransaction()
        {
            if (trnxn.executeTrnxn())
            {
                MessageBox.Show("Executed Successfully","Successfull",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error Executing", "Unsuccessfull",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);

            }
        }

        private void ValidateRecords(Cls_TempRoster tempR)
        {
            foreach (Cls_TempRoster rost in Cls_TempRoster.GetAllRosters())
            {
                ClsValid objVal = tempR.GetErrorS(rost);
                
                tempR.Update(trnxn, "UPDATE tmp_t01_02roster SET error_msg = '" + objVal.ErrorText + "', valid = '" + objVal.ValidStatus + "' WHERE rowno = " + rost.Rowno);
                if (trnxn.executeTrnxn())
                {
                    lbl_status.Text = "Validated";
                }
            }

            MessageBox.Show("File uploding completed", "Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txt_csv.Clear();
            lbl_status.Text = "";
        }        

        private void LoadListView(Cls_TempRoster[] rosters)
        {
            lst_rosters.Items.Clear();
            foreach (Cls_TempRoster objRost in rosters)
            {
                ListViewItem item = new ListViewItem();
                item.Text = objRost.Rowno.ToString();
                item.SubItems.Add(objRost.EmployeeID);
                item.SubItems.Add(objRost.Filename);
                item.SubItems.Add(objRost.RosterDate.ToString("yyyy/MM/dd"));
                item.SubItems.Add(objRost.WorkRule);
                item.SubItems.Add(objRost.Errormsg);
                item.SubItems.Add(objRost.ValidStatus.ToString());
                item.SubItems.Add(objRost.EmployeeID);
                lst_rosters.Items.Add(item);
                
            }
            if(!Cls_TempRoster.HasInvalidData()){
                objTempRost = Cls_TempRoster.GetAllRosters();
                btnSave.Enabled = true;
            }
           
        }

        private void LoadListView()
        {
            lst_rosters.Items.Clear();
            foreach (Cls_TempRoster objRost in Cls_TempRoster.GetAllRosters())
            {
                ListViewItem item = new ListViewItem();
                item.Text = objRost.Rowno.ToString();
                item.SubItems.Add(objRost.EmployeeID);
                item.SubItems.Add(objRost.Filename);
                item.SubItems.Add(objRost.RosterDate.ToString("yyyy/MM/dd"));
                item.SubItems.Add(objRost.WorkRule);
                item.SubItems.Add(objRost.Errormsg);
                item.SubItems.Add(objRost.ValidStatus.ToString());
                item.SubItems.Add(objRost.EmployeeID);
                lst_rosters.Items.Add(item);

            }
            if (!Cls_TempRoster.HasInvalidData())
            {
                objTempRost = Cls_TempRoster.GetAllRosters();
                btnSave.Enabled = true;
            }

        }

        private void LoadEmployees()
        {
            cmb_emp.Items.Clear();
            cmb_emp.Items.AddRange(cls_employee.Get_AllActiveEmployees());
            cmb_emp.DisplayMember = "_Description";
            cmb_emp.ValueMember = "_Code";
            cmb_emp.SelectedIndex = -1;

        }

        private void LoadWorkRules()
        {
            cmb_workrule.Items.Clear();
            cmb_workrule.Items.AddRange(Cls_WorkRule.GetAllWorkRules());
            cmb_workrule.DisplayMember = "_Description";
            cmb_workrule.ValueMember = "_Code";
            cmb_workrule.SelectedIndex = -1;

        }

        private void ClearEdit()
        {
            txt_name.Clear();
            dtp_date.Value = DateTime.Now;
            cmb_workrule.Text = "";
            cmb_emp.Text = "";
            txt_rowNo.Clear();
            btn_editSelct.Enabled = true;
            btn_delSelct.Enabled = true;
            UnlockFields(false);
        }

        private bool IsInvalidRoster()
        {
            bool invalid = false;
            for (int i = 0; i < lst_rosters.Items.Count; i++)
            {
                invalid = lst_rosters.Items[i].SubItems[5].Text.Trim().Length > 0;
                if (invalid)
                {
                    return invalid;
                }
                else
                {
                    invalid = lst_rosters.Items[i].SubItems[6].Text.Trim().Equals("0");
                    if (invalid)
                    {
                        
                        return invalid;
                    }
                    else
                    {
                        invalid = false;
                    }
                }
            }

            return invalid; 
        }

        private void TransferData()
        {
            
            foreach (Cls_TempRoster objtemp in objTempRost)
            {
                //find duplicate in original roster table and remove them first
                Cls_TempRoster.RemoveDuplicatesOrgnRost(objtemp, trnxn);

                string _sql = "INSERT INTO t01_02roster(emp_id,ros_date,work_rule)VALUES('" + objtemp.EmployeeID + "','" + objtemp.RosterDate + "','" + objtemp.WorkRule + "')";
                trnxn.addSqlstmt(_sql);              
                string delSql = "DELETE tmp_t01_02roster WHERE file_name = '" + objtemp.Filename + "'";
                trnxn.addSqlstmt(delSql);    
            }
            ExecuteTransaction();
            this.Saved = true;
            this.ClearForm();
        }
      
        #endregion

        #region Overded Methods
        
    
        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm();
            txt_csv.Enabled = true;
            btn_upload.Enabled = true;
            btn_editSelct.Enabled = false;
            btn_delSelct.Enabled = false;
            txt_rowNo.Enabled = false; ;
            UnlockFields(false);
            btnSave.Enabled = false;
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            txt_csv.Enabled = false;
            btn_upload.Enabled = false;
            btn_delSelct.Enabled = false;
            UnlockFields(true);
            btnSave.Enabled = false;
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            txt_name.Clear();
            txt_csv.Clear();
            dtp_date.Value = DateTime.Now;
            cmb_workrule.Text = "";
            cmb_emp.Text = "";
            lst_rosters.Items.Clear();
            txt_rowNo.Clear();
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            group_edt.Enabled = unLock;

        }

        protected override void Cancel(object sender, EventArgs e)
        {
            base.Cancel(sender, e);

            btn_editSelct.Enabled = false;
            btn_delSelct.Enabled = false;
        }

        protected override string GetListsqlstmt()
        {
            string sqlstmt = "SELECT DISTINCT file_name AS Code, ' ' As Description FROM tmp_t01_02roster ORDER BY file_name";
            return sqlstmt;
        }

        protected override string SearchString()
        {
            string sqlstmt = "SELECT DISTINCT file_name AS Code, ' ' As Description FROM tmp_t01_02roster WHERE file_name LIKE '%" + txtSrchDesc.Text.Trim() + "%' ORDER BY file_name";
            return sqlstmt;
        }

        protected override void FillData()
        {
            base.FillData();
            if (lst_masterlist.SelectedIndex > -1)
            {
                objTempRost = Cls_TempRoster.GetAllRosters(((MasterList)lst_masterlist.SelectedItem).ListCode);
                LoadListView(objTempRost);


                txt_csv.Enabled = false;
                btn_upload.Enabled = false;
                btnSave.Enabled = true;
                btnPrint.Enabled = false;
                btnDelete.Enabled = objTempRost.Length > 0;
                btn_validate.Enabled = objTempRost.Length > 0;
            }
        }

        protected override void View(object sender, EventArgs e)
        {
            base.View(sender, e);

        }

        protected override void Save(object sender, EventArgs e)
        {

            if (lst_rosters.Items.Count > 0)
            {
                if (IsInvalidRoster())
                {
                    MessageBox.Show("Please check errors in the roster before transfering data","Invalid Roster",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    return;
                }
                else
                {
                    TransferData();                    
                }
            }
        }

        protected override void Delete()
        {
            Cls_TempRoster tempR = objTempRost[0];
            tempR.Delete(trnxn, "DELETE tmp_t01_02roster WHERE file_name = '" + tempR.Filename + "'");
            ExecuteTransaction();
            ValidateRecords(false);
            ClearForm();
            
        }

        #endregion

        #region Events

        private void btn_update_Click(object sender, EventArgs e)
        {
            Cls_TempRoster tempR = new Cls_TempRoster();

            if (cmb_emp.Text.Length>0)
            {
                tempR.EmployeeID = ((cls_employee)(cmb_emp.SelectedItem))._Code;
            }
            else
            {
                MessageBox.Show("Please select the Employee ", "Employee Not Selected", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            tempR.RosterDate = dtp_date.Value;

            if (cmb_workrule.Text.Length > 0)
            {
                tempR.WorkRule = ((Cls_WorkRule)cmb_workrule.SelectedItem)._Code;
            }
            else
            {
                MessageBox.Show("Please select the workrule you apply", "Workrule Not Selected", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            tempR.Rowno = int.Parse(txt_rowNo.Text.Trim());
            string sql = "UPDATE tmp_t01_02roster SET emp_id = '" + tempR.EmployeeID + "', "
                + " ros_date = '" + tempR.RosterDate.ToString("yyyy/MM/dd") + "', work_rule = '" + tempR.WorkRule + "' WHERE rowno = '" + tempR.Rowno + "'";
            trnxn.addSqlstmt(sql);
            ExecuteTransaction();
            ValidateRecords(tempR);
            LoadListView(Cls_TempRoster.GetAllRosters());
            ClearEdit();
        }

        private void lst_rosters_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (lst_rosters.CheckedItems.Count > 1)
            {
                for (int i = 0; i < lst_rosters.CheckedItems.Count; i++)
                {
                    if (lst_rosters.CheckedItems[i].Index != e.Item.Index)
                    {
                        lst_rosters.CheckedItems[i].Checked = false;
                    }
                }
            }
            btn_editSelct.Enabled = e.Item.Checked;
            btn_delSelct.Enabled = e.Item.Checked;

        }

        private void btn_editSelct_Click(object sender, EventArgs e)
        {
            if (lst_rosters.CheckedItems.Count > 0)
            {
                Cls_TempRoster objRost = Cls_TempRoster.GetRosterByRowNo(int.Parse(lst_rosters.CheckedItems[0].Text));
                cls_employee emp = cls_employee.Get_EmployeeByID(objRost.EmployeeID);
                Cls_WorkRule work = Cls_WorkRule.GetWorkRuleById(objRost.WorkRule);
                if (emp != null)
                {
                    cmb_emp.Text = emp._Description;
                    txt_name.Text = objRost.Filename;

                }
                else
                {
                    MessageBox.Show("No employee found for the selected record", "Invalid Employee Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cmb_emp.Text = "";
                }
                if (work != null)
                {
                    cmb_workrule.Text = work._Description;
                }
                else
                {
                    MessageBox.Show("No workrule found for the selected record", "Invalid Workrule Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cmb_workrule.Text = "";
                }
                dtp_date.Value = objRost.RosterDate;
                txt_rowNo.Text = objRost.Rowno.ToString();
                EnableToEdit();
            }
            else
            {
                MessageBox.Show("Please select an item to edit", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            ClearEdit();
        }

        private void btn_delSelct_Click(object sender, EventArgs e)
        {
            if (lst_rosters.CheckedItems.Count > 0)
            {
                if (MessageBox.Show("Are sure you want to delete selected record from the roster", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Cls_TempRoster objRost = Cls_TempRoster.GetRosterByRowNo(int.Parse(lst_rosters.CheckedItems[0].Text));
                    objRost.Delete(trnxn, "DELETE tmp_t01_02roster WHERE rowno = " + objRost.Rowno);
                    ExecuteTransaction();
                    ValidateRecords(true);
                    
                }
            }
        }

        private void btn_upload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Please select your CSV File";
            openFileDialog1.Filter = " Comma-Separated Values(CSV)|*.CSV";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                fileName = openFileDialog1.FileName;
                txt_csv.Text = fileName;
                DataSet dts = CSVManager.GetDataFromCSV(fileName);
                if (dts.Tables.Count <= 0) { MessageBox.Show("Error when downloading CSV file, please make sure you have inserted data correctly", "Empty values found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
                if (dts.Tables[0].Rows.Count > 0)
                {
                    Cls_TempRoster tempR = new Cls_TempRoster();

                    #region Uploading data
                    tempR.Filename = new FileInfo(fileName).Name;
                    if (tempR.Valid(true))
                    {
                        UploadSCV(dts, tempR);
                    }
                    else
                    {
                        if (MessageBox.Show(tempR.ErrorText, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            tempR.Delete(trnxn, "DELETE tmp_t01_02roster WHERE file_name = '" + tempR.Filename + "'");
                            ExecuteTransaction();
                            UploadSCV(dts, tempR);
                        }
                        else
                        {
                            return;
                        }

                    }


                    #endregion

                    LoadListView(Cls_TempRoster.GetAllRosters());
                }
                else
                {
                    MessageBox.Show("Error when downloading CSV file, please make sure you have inserted column names correctly", "Error Uploading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                }

            }
        }
        
        #endregion

        private void btn_validate_Click(object sender, EventArgs e)
        {
            ValidateRecords(true);
        }

        private void ValidateRecords(bool loadList)
        {
            foreach (Cls_TempRoster rost in Cls_TempRoster.GetAllRosters())
            {
                ClsValid objVal = rost.GetErrorS(rost);

                rost.Update(trnxn, "UPDATE tmp_t01_02roster SET error_msg = '" + objVal.ErrorText + "', valid = '" + objVal.ValidStatus + "' WHERE rowno = " + rost.Rowno);
                if (trnxn.executeTrnxn())
                {
                    lbl_status.Text = "Validated";
                }
            }

            MessageBox.Show("Validated completed", "Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txt_csv.Clear();
            lbl_status.Text = "";

            if (loadList)
            {
                LoadListView();
            }
        }

        private void Frm_ImportRosterCSV_LocationChanged(object sender, EventArgs e)
        {

        }

        private void Frm_ImportRosterCSV_Load(object sender, EventArgs e)
        {
          //  btn_validate.Enabled = base.lst_masterlist.Items.Count > 0;
        }
        
    }
}