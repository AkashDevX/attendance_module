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
    public partial class Frm_Shifts : FormDBMasterV02
    {
        public Frm_Shifts():base(LogIn.HR_Connection)
        {
            InitializeComponent();
            base.lst_masterlist.Hide();
            SetFormObject();
            init();
        }
        #region Private Variables
        Cls_Shift obj_frm = null, obj_ref = null;
        DBTransaction Trnxn = new DBTransaction(LogIn.HR_Connection);
        DataSet ds = new DataSet();
        DataGridViewComboBoxColumn dg_com;
        
        #endregion

        #region protected override/virtual Methods
        protected override void init()
        {
            base.init();
            InitializeGrid();
            LoadGrid();
            UnlockFields(false);
            this.MaximizeBox = false;
        }
        protected virtual void SetFormObject()
        {
            obj_frm = new Cls_Shift();
            obj_ref = new Cls_Shift();
        }
        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_shiftid.Enabled = false;
            
        }
        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            UnlockFields(true);
        }
        protected override void ClearForm()
        {
            base.ClearForm();
            txt_shiftid.Clear();
            txt_shiftname.Clear();
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            for (int i = 0; i < 7; i++)
            {
                dg_workrules.Rows[i].Cells[0].Value = null;
            }
            
        }
        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            txt_shiftid.Enabled = unLock; 
            txt_shiftname.Enabled = unLock;
            dg_workrules.Enabled = unLock;
        }
        protected override string GetListsqlstmt()
        {
            return "SELECT shift_id AS Code, scheme_name AS Description FROM m01_03shift";
        }
        protected override string SearchString()
        {
            return "SELECT shift_id AS Code, scheme_name AS Description FROM m01_03shift "
                + "WHERE shift_id LIKE '%"+txtSrchCode.Text+"%'"
                +" AND scheme_name LIKE '%"+txtSrchDesc.Text+"%'";
        }
        protected virtual void PassVariables()
        {
            obj_frm._Code = txt_shiftid.Text;
            obj_frm._Description = txt_shiftname.Text;
            
            obj_frm._Workrules_inshift = new Cls_Wrkrl_dow[7];
            int row_no = 0;
            foreach (DataGridViewRow r in dg_workrules.Rows)
            {
                obj_frm._Workrules_inshift[row_no] = new Cls_Wrkrl_dow();
                obj_frm._Workrules_inshift[row_no]._DayOfWeek = ds.Tables["tbl_shift"].Rows[row_no]["dow"].ToString();
                if ( r.Cells[0].Value!=null)
                {
                    obj_frm._Workrules_inshift[row_no]._WorkRule = r.Cells[0].Value.ToString(); 
                }
                obj_frm._Workrules_inshift[row_no]._ShiftId = txt_shiftid.Text;
                row_no++;
            }
        }
        protected virtual bool IsBlank()
        {
            return  txt_shiftid.Text.Trim().Length == 0 &&
                    txt_shiftname.Text.Trim().Length == 0 ;
        }
        protected override bool ischanged()
        {
            bool equal = false;
            if (!IsBlank())
            {
                PassVariables();
                equal = !obj_frm.Equals(obj_ref);
            }
            return equal;
        }
        protected override void Save(object sender, EventArgs e)
        {
            this.PassVariables();
            bool trn_type = FormMode == "NEW";
            if (obj_frm.Valid(trn_type))
            {
                if (trn_type)
                {
                    obj_frm.Insert(Trnxn);
                }
                else
                {
                    string sqlstmt = "UPDATE m01_03shift "
                                +"SET scheme_name='"+obj_frm._Description+"' "
                                +"WHERE shift_id='"+obj_frm._Code+"'"; 
                    obj_frm.Update(sqlstmt, Trnxn);
                    obj_frm.update_work_rules(Trnxn);
                }
                ExecuteTrnxn("TRTSS", "TRSU");
            }
            else
            {
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, "Shift ID duplicated");
           
               // cls_Error.ErrorMrssageBox(obj_frm._Errorcode,SSLib.Classes.LogIn.HR_Connection);
            }

        }
        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem !=null)
            {
                base.FillData();
                obj_frm = Cls_Shift.GetShiftById(((MasterList)lst_masterlist.SelectedItem).ListCode);
                obj_ref = Cls_Shift.GetShiftById(((MasterList)lst_masterlist.SelectedItem).ListCode);

                txt_shiftid.Text = obj_frm._Code;
                txt_shiftname.Text = obj_frm._Description;
                obj_frm.GetWorkruleForShift();
                int j = 0;
                    foreach (Cls_Wrkrl_dow wd in obj_frm._Workrules_inshift)
                    {
                            dg_workrules.Rows[j].Cells[0].Value = Cls_WorkRule.GetWorkRuleById(obj_frm._Workrules_inshift[j]._WorkRule)._Code;
                            j++;
                    }
                
                btnDelete.Enabled = !obj_frm.Has_Trnxn();
            }
        }
        protected override void Delete()
        {
            obj_frm.Delete(Trnxn);
            ExecuteTrnxn("TRTDS", "TRDU");
        }
        protected override void Print(object sender, EventArgs e)
        {
            base.Print(sender, e);
        }
        #endregion
        #region Private Methods
        void InitializeGrid()
        {
           
                ds.Tables.Clear();
                ds.Tables.Add("tbl_shift");

                ds.Tables["tbl_shift"].Columns.Add("day_of_week", typeof(string));
                ds.Tables["tbl_shift"].Columns.Add("dow", typeof(string));

                DataGridViewTextBoxColumn dg_text = null;
                dg_text = new DataGridViewTextBoxColumn();
                dg_text.DataPropertyName = "day_of_week";
                dg_text.HeaderText = "Day Of Week";
                dg_text.ReadOnly = true;
                dg_text.Width = 200;
                dg_workrules.Columns.Add(dg_text);
               

                dg_com = new DataGridViewComboBoxColumn();
                dg_com.Items.AddRange(Cls_WorkRule.GetAllWorkRules());
                dg_com.DisplayMember = "_Description";
                dg_com.ValueMember = "_Code";
                dg_com.HeaderText = "Work Rule";
                dg_com.Width = 385;
                dg_com.DisplayIndex = 2;
            
                dg_workrules.Columns.Add(dg_com);

                dg_text = new DataGridViewTextBoxColumn();
                dg_text.DataPropertyName = "dow";
                dg_text.HeaderText = "DOW";
                dg_text.Visible = false;
                dg_workrules.Columns.Add(dg_text);

 
                dg_text = new DataGridViewTextBoxColumn();
                dg_text.DataPropertyName = "work_rule_id";
                dg_text.HeaderText = "Work Rule Id";
                dg_text.Visible = false;
                dg_workrules.DataSource = ds.Tables["tbl_shift"];
                dg_workrules.Columns.Add(dg_text);
            
        }
               
        void LoadGrid()
        {
            Cls_Shift sh= new Cls_Shift();
            for (int i = 0; i < 7; i++)
            {
                DataRow row = ds.Tables["tbl_shift"].NewRow();
                row["day_of_week"] = sh.GetDayDescriptionByDayId(i.ToString());
                row["dow"] = i;
                ds.Tables["tbl_shift"].Rows.Add(row);
            }
        }
        private void ExecuteTrnxn(string Success, string Failuer)
        {
            bool success = false;
            success = this.Trnxn.executeTrnxn();
            if (success)
            { 
                cls_Error.ErrorMrssageBox(Success, LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            { cls_Error.ErrorMrssageBox(Failuer, LogIn.HR_Connection); }
        }
        
        #endregion
    }
}