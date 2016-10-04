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
    public partial class FrmMast_04Job_category : SSLib.Forms.FormDBMasterV02
    {
        Cls_JobCategory obj_frm;
        Cls_JobCategory obj_ref;
        string sql = "";
        DBTransaction dbtrnx;

        public FrmMast_04Job_category():base(LogIn.HR_Connection)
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
            obj_frm = null;
            obj_ref = null;
            obj_frm = new Cls_JobCategory();
            obj_ref = new Cls_JobCategory();
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_catid.Enabled = false;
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
            txt_catid.Clear();
            txt_catname.Clear();
            txt_desc.Clear();
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            chk_active.Checked=false;
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            txt_catid.Enabled = unLock;
            txt_catname.Enabled = unLock;
            txt_desc.Enabled = unLock;
            chk_active.Enabled = unLock;
        }

        protected override string GetListsqlstmt()
        {
            sql = "Select cat_id as Code,cat_name as Description from m00_03category ORDER BY cat_name";
            return sql;
        }

        protected override string SearchString()
        {
            sql = "select cat_id as Code,cat_name as Description from m00_03category where cat_name like '%"
                + txtSrchDesc.Text+ "%' and cat_id like '%" + txtSrchCode.Text + "%'";
            return sql;
        }

        protected virtual void PassVariables()
        {
            obj_frm._Description = txt_desc.Text.Trim();
            obj_frm._Active = chk_active.Checked ? '1' : '0';
            obj_frm._Code = txt_catid.Text.Trim();
            obj_frm._Name = txt_catname.Text.Trim();
        }

        protected override bool isBlank()
        {
            bool state = true;
            state = state && (txt_catid.Text.Trim().Length == 0);
            state = state && (txt_catname.Text.Trim().Length == 0);
            state = state && (txt_desc.Text.Trim().Length == 0);
            return state;
        }

        protected override bool ischanged()
        {
            bool changed = false;
            if (!isBlank())
            {
                PassVariables();
                changed = !obj_frm.Equals(obj_ref);
            }
            return changed;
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
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_frm._Errorstring);
            }
            

        }

        private string getUpdateStatement()
        {
            string sql = "UPDATE m00_03category SET cat_name = '" + obj_frm._Name
                + "', cat_desc = '" + obj_frm._Description
                + "', active_cat = '" + obj_frm._Active
                + "' where cat_id='" + obj_ref._Code + "'";
            return sql;
        }

        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string code = lst_masterlist.SelectedItem.ToString();
                obj_ref = Cls_JobCategory.getCategoryById(code.Remove(code.IndexOf('\t')));
                obj_frm = Cls_JobCategory.getCategoryById(code.Remove(code.IndexOf('\t')));
                txt_desc.Text = obj_frm._Description;
                chk_active.Checked = obj_frm._Active == '1' ? true : false;
                txt_catid.Text = obj_frm._Code;
                txt_catname.Text = obj_frm._Name;
                btnDelete.Enabled = !obj_ref.Has_Trnxn();
            }
        }

        protected override void Delete()
        {
            obj_frm.Delete(dbtrnx);
            this.ExecuteTrnxn("TRTDS", "TRDU");
        }

        private void ExecuteTrnxn(string suc_msg, string unsuc_msg)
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

        private void lbl_desc_Click(object sender, EventArgs e)
        {

        }


    }
}

