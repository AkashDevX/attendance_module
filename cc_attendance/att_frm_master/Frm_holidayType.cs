using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib.Classes;
using SSLib.Forms;
using SSLib;
using cc_attendance.att_cls_master;
namespace cc_attendance.att_frm_master
{
    public partial class Frm_holidayType : FormDBMasterV02
    {
        private DBTransaction Trnxn;
        Cls_HolidayType obj_frm;
        Cls_HolidayType obj_ref;

        public Frm_holidayType(): base(LogIn.HR_Connection)
        {
            InitializeComponent();
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            init();
        }

        protected override void init()
        {
            base.init();
            SetformObject();
            base.lst_masterlist.Hide();
        }

        protected void SetformObject()
        {
            obj_frm = new Cls_HolidayType();
            obj_ref = new Cls_HolidayType();
        }

        protected override void Save(object sender, EventArgs e)
        {
            PassVariables();
            if (obj_frm.Valid(FormMode == "NEW"))
            {
                if (FormMode == "NEW")
                {
                    // insert
                    obj_frm.Insert(Trnxn);
                }
                else
                {
                    // update
                    obj_frm.Update(getUpdateStatement(), Trnxn);
                }
                ExecuteTrnxn("TRTSS", "TRSU");
            }
            else
            {
                // display error
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_frm._ErrorString);
            }
        }

        protected override void Delete()
        {
            obj_frm.Delete(Trnxn);
            this.ExecuteTrnxn("TRTDS", "TRDU");
        }

        protected override string GetListsqlstmt()
        {
            return "SELECT hol_id AS Code, hol_desc AS Description FROM m01_04holiday_type order by hol_id ASC";
        }

        protected override string SearchString()
        {
            string sqlstmt = "SELECT hol_id AS Code, '' AS Description "
                + "FROM m01_04holiday_type WHERE hol_id LIKE '%" + this.txtSrchCode.Text + "%' AND "
                + "hol_desc LIKE '%" + this.txtSrchDesc.Text + "%' order by hol_id";
            return sqlstmt;
        }

        protected override void FillData()
        {
            base.FillData();
            string code = lst_masterlist.SelectedItem.ToString().Trim() ;
            obj_ref = Cls_HolidayType.GetHolidayByHolID(code.Remove(code.IndexOf('\t')));
            obj_frm = Cls_HolidayType.GetHolidayByHolID(code.Remove(code.IndexOf('\t')));
            btnDelete.Enabled = !obj_ref.Has_Trnxn();
            btnEdit.Enabled = !obj_frm.Has_Trnxn();
            txt_id.Text = obj_frm._Code;
            txt_desc.Text = obj_frm._Description;

        }

        private void PassVariables()
        {
            obj_frm._Code = txt_id.Text;
            obj_frm._Description = txt_desc.Text;
        }

        private string getUpdateStatement()
        {
           return "UPDATE m01_04holiday_type SET hol_id = '"+ obj_frm._Code +"', hol_desc = '" + obj_frm._Description + "' WHERE hol_id = '" + obj_ref._Code + "'";
        }

        private void ExecuteTrnxn(string suc_msg, string unsuc_msg)
        {
            if (Trnxn.executeTrnxn())
            {
                cls_Error.ErrorMrssageBox(suc_msg, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(unsuc_msg, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, Trnxn.TrnxnError);
            }

        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm();
            UnlockFields(true);
        }
        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_id.Enabled = false;
        }
        protected override void ClearForm()
        {
            base.ClearForm();
            txt_id.Clear();
            txt_desc.Clear();
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            txt_id.Enabled = unLock;
            txt_desc.Enabled = unLock;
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

        
    }
}