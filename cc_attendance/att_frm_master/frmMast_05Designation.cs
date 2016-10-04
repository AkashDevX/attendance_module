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

namespace cc_attendance.att_frm_master
{
    public partial class frmMast_05Designation : SSLib.Forms.FormDBMasterV02
    {
        Cls_Designation obj_frm;
        Cls_Designation obj_ref;
        string sql = "";
        DBTransaction dbtrnx;

        public frmMast_05Designation():base(LogIn.HR_Connection)
        {
            InitializeComponent();
            dbtrnx = new DBTransaction(LogIn.HR_Connection);
            SetformObject();
            base.lst_masterlist.Hide();
            init();
        }

        protected override void init()
        {
            base.init();
            UnlockFields(false);
            this.MaximizeBox = false;
            
        }

        protected virtual void SetformObject()
        {
            obj_frm = new Cls_Designation();
            obj_ref = new Cls_Designation();
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_descid.Enabled = false;
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm(); 
            UnlockFields(true);
        }

        protected override void  ClearForm()
        {
 	        base.ClearForm();
            txt_descid.Clear();
            txt_descname.Clear();
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            chk_active.Checked = false;
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            txt_descid.Enabled = unLock;
            txt_descname.Enabled = unLock;
            chk_active.Enabled = unLock;
        }

        protected override string GetListsqlstmt()
        {
            sql = "Select desig_id as code,desig_name as Description from m00_02designation ORDER BY desig_name";
            return sql;
        }

        protected override string SearchString()
        {
            sql = "Select desig_id as code,desig_name as Description from m00_02designation where desig_name like '%" + txtSrchDesc.Text
                +"%' and desig_id like '%"+txtSrchCode.Text+"%'";

            return sql;
        }

        protected virtual void PassVariables()
        {
            obj_frm._Code = txt_descid.Text.Trim();
            obj_frm._Description = txt_descname.Text.Trim();
            obj_frm._Active = chk_active.Checked ? '1' : '0';
        }
         
        protected override bool isBlank()
        {
            bool state = true;
            state = state && (txt_descid.Text.Trim().Length == 0);
            state = state && (txt_descname.Text.Trim().Length == 0);
            return state;
        }

        protected override bool ischanged()
        {
            if (!isBlank())
            {
                PassVariables();
                return !obj_frm.Equals(obj_ref);
            }
            return false;
        }

        protected override void Save(object sender, EventArgs e)
        {
            this.PassVariables();
            if (obj_frm.Valid(FormMode == "NEW"))
            {
                if (FormMode == "NEW")
                {
                    // insert
                    obj_frm.Insert(dbtrnx);
                }
                else
                {
                    // update
                    obj_frm.Update(getUpdateStatement(), dbtrnx);
                }
                ExecuteTrnxn("TRTSS", "TRSU");
            }
            else
            {
                // display error
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_frm._ErrorString);
            }
        }

        private string getUpdateStatement()
        {
            string sql = "UPDATE m00_02designation SET desig_name = '" + obj_frm._Description
                + "', active_desig = '" + obj_frm._Active
                + "' where desig_id='" + obj_frm._Code + "'";
            return sql;
        }
        
        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string code = lst_masterlist.SelectedItem.ToString();
                obj_ref = Cls_Designation.GetDesignationByDesigId(code.Remove(code.IndexOf('\t') ));
                obj_frm = Cls_Designation.GetDesignationByDesigId(code.Remove(code.IndexOf('\t') ));

                //chk_active.Checked = obj_frm._Active == '1' ? chk_active.Checked = true : false;
              
                chk_active.Checked = obj_frm._Active == '1';
                
                txt_descid.Text = obj_frm._Code;
                txt_descname.Text = obj_frm._Description;
                btnDelete.Enabled = !obj_ref.Has_Trnxn();
            }
        }

        protected override void Delete()
        {
            obj_frm.Delete(dbtrnx);
            this.ExecuteTrnxn("TRTDS", "TRDU");
        }

        private void ExecuteTrnxn(string suc_msg,string unsuc_msg)
        {
            if (dbtrnx.executeTrnxn())
            {
                cls_Error.ErrorMrssageBox(suc_msg, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            { 
                cls_Error.ErrorMrssageBox(unsuc_msg, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, dbtrnx.TrnxnError);
            }

        }

        protected override void Print(object sender, EventArgs e)
        {
            base.Print(sender, e);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }
    }
}