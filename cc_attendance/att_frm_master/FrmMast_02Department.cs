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
    public partial class FrmMast_02Department : SSLib.Forms.FormDBMasterV02
    {
        private DBTransaction m_bltin;
        public DBTransaction bltinTrnxn { get { return m_bltin; } set { m_bltin = value; } }
        public FrmMast_02Department():base(LogIn.HR_Connection)
        {
            InitializeComponent();
            base.lst_masterlist.Hide();
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            init();
        }
        #region private variables
        Cls_Department obj_frm = null, obj_ref = null;
        DBTransaction Trnxn;
        #endregion

        #region Protected override/virtual Methods
        protected override void init()
        {
            base.init();
            SetFormObject();
            cmb_comp.Items.Clear();
            cmb_comp.Items.AddRange(Cls_Company.getAllCompany());
            cmb_comp.DisplayMember = "_Description";
            cmb_comp.ValueMember = "_Code";
            UnlockFields(false);
            this.MaximizeBox = false;
        }
        protected virtual void SetFormObject()
        {
            obj_frm = new Cls_Department();
            obj_ref = new Cls_Department();
        }
        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_deptid.Enabled = false;
            
        }
        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            txt_deptid.Enabled = unLock;
            txt_dptname.Enabled = unLock;
            cmb_comp.Enabled = unLock;
            chk_activate.Enabled = unLock;
        }
        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm();
            UnlockFields(true);
        }
        protected override void ClearForm()
        {
            base.ClearForm();
            txt_deptid.Clear();
            txt_dptname.Clear();
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            cmb_comp.SelectedIndex = -1;
            chk_activate.Checked = false;
        }
        protected override string GetListsqlstmt()
        {
            string sqlstmt = "SELECT dept_id AS Code, dept_name As Description FROM m00_01dept ORDER BY dept_name";
 
            return sqlstmt;
        }
        protected override string SearchString()
        {
            string sql = "SELECT dept_id AS Code, dept_name As Description FROM m00_01dept "
                         + "WHERE dept_id like '%" + txtSrchCode.Text + "%' and dept_name like '%" + txtSrchDesc.Text + "%' ORDER BY dept_name";
            return sql;
        }
        protected virtual void PassVariables()
        {
           
             obj_frm._Active = chk_activate.Checked ?'1':'0';
             obj_frm._Code = txt_deptid.Text.Trim();
            if (cmb_comp.SelectedIndex != -1)
            { obj_frm._CompanyId = ((Cls_Company)cmb_comp.SelectedItem)._Code.Trim();}
            obj_frm._Description = txt_dptname.Text.Trim();
           
        }
        protected virtual bool IsBlank()
        {
            bool state = true;
            state = state && txt_deptid.Text.Trim().Length == 0; 
            state = state && txt_dptname.Text.Trim().Length ==0;
            state=state &&  cmb_comp.SelectedIndex==-1 ;
            return state;
           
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
                 //  string sqlstmt = "INSERT INTO Depart(depart_id, upper_depart_id,depart_name,synchd)"
                 //+ " VALUES ('" + obj_frm._Code + "','"
                 //+ obj_frm._Code.ToUpper() + "','"
                 //+ obj_frm._Description + "','1') ";
                   ////this.bltinTrnxn.addSqlstmt(sqlstmt);

               }
               else
               {
                   string sqlstmt = "UPDATE m00_01dept "
                                    + "SET  dept_name='" + obj_frm._Description
                                    + "',comp_id='" + obj_frm._CompanyId+ "', "
                                    + "active_dept='" + obj_frm._Active + "' "
                                    + " WHERE dept_id='" + obj_frm._Code + "'";
                   obj_frm.Update(sqlstmt, Trnxn);
                   //sqlstmt = "UPDATE Depart set upper_depart_id = '"+obj_frm._Code.ToUpper() +"',"
                   //         + " depart_name ='" + obj_frm._Description + "'"
                   //         + ", synchd ='1'"
                   //         + " WHERE depart_id ='" + obj_frm._Code + "'";
                   //this.bltinTrnxn.addSqlstmt(sqlstmt);
               }
               ExecuteTrnxn("TRTSS", "TRSU");
           }
           else
           {
               cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_frm._ErrorString);
           }

        }
        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                obj_frm = Cls_Department.GetDepartmentByDeptId(((MasterList)lst_masterlist.SelectedItem).ListCode);
                obj_ref = Cls_Department.GetDepartmentByDeptId(((MasterList)lst_masterlist.SelectedItem).ListCode);

                if (obj_frm != null && obj_ref != null)
                {
                    txt_deptid.Text = obj_frm._Code;
                    txt_dptname.Text = obj_frm._Description;
                    setCompCmb(obj_frm._CompanyId);
                    chk_activate.Checked = obj_frm._Active == '1';
                    btnDelete.Enabled = !obj_frm.Has_Trnxn();
                }
            }
        }
        private void setCompCmb(string cmpcode)
        {
            int i = 0;
            cmb_comp.SelectedIndex = -1;
            foreach (object cmp in cmb_comp.Items)
            {
                if (((Cls_Company)cmp)._Code == cmpcode)
                { cmb_comp.SelectedIndex = i; break; }
                i++;
            }
        }
        protected override void Delete()
        {
            obj_frm.Delete(Trnxn);
            string sql = "DELETE Depart WHERE depart_id='" + obj_frm._Code + "'";
            //this.bltinTrnxn.addSqlstmt(sql);
            ExecuteTrnxn("TRTDS", "TRDU");
        }
        protected override void Print(object sender, EventArgs e)
        {
            base.Print(sender, e);
        }
        #endregion

        #region Private Methods
        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.Trnxn.executeTrnxn();
            if (sucess)
            {
               //this.bltinTrnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                this.ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, Trnxn.TrnxnError);
            }
        }
        #endregion
    }
}