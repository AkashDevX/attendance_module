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
    public partial class frmMast_06WorkRule : SSLib.Forms.FormDBMasterV02
    {
        Cls_WorkRule obj_frm;
        Cls_WorkRule obj_ref;
        string sql = "";
        DBTransaction dbtrnx;

        public frmMast_06WorkRule():base(LogIn.HR_Connection)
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
            ClearForm();
            this.MaximizeBox = false;
        }

        protected virtual void SetformObject()
        {
            obj_frm = new Cls_WorkRule();
            obj_ref = new Cls_WorkRule();
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_wrid.Enabled = false;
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
            txt_wrid.Clear();
            txt_wrname.Clear();
            txt_grace.Clear();
            txt_duration.Clear();
            txt_NmlHrs.Clear();
            txt_OtHrs.Clear();
            txt_DblOthrs.Clear();
            dt_endt.Text = "";
            dt_stt.Text = "";
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);

            if (unLock && this.FormMode != "NEW")
            {
                txt_wrid.ReadOnly = obj_ref.Has_Trnxn();
            }
            else
            {
                txt_wrid.ReadOnly = !unLock;
            }
            txt_wrid.Enabled = unLock;
            txt_wrname.ReadOnly = !unLock;
            dt_stt.Enabled = unLock;
            dt_endt.Enabled = false;
            txt_grace.ReadOnly = !unLock;
            txt_duration.ReadOnly = !unLock;
            txt_NmlHrs.ReadOnly = !unLock;
            txt_OtHrs.ReadOnly = !unLock;
            txt_DblOthrs.ReadOnly = !unLock;
        }

        protected override string GetListsqlstmt()
        {
            sql = "Select rule_id as Code,rule_name as Description from m01_01work_rule ORDER BY rule_name";
            return sql;
        }

        protected override string SearchString()
        {
            sql = "Select rule_id as Code,rule_name as Description from m01_01work_rule where rule_name like '%"
                + txtSrchDesc.Text + "%' and rule_id like '%" + txtSrchCode.Text + "%' ORDER BY rule_name";

            return sql;
        }

        protected virtual void PassVariables()
        {
            obj_frm._Code = txt_wrid.Text.Trim();
            obj_frm._Description = txt_wrname.Text.Trim();
            obj_frm._StartTime = dt_stt.Value;
            obj_frm._Duration = decimal.Parse("0" + txt_duration.Text.Trim());
            obj_frm._GracePeriod = decimal.Parse("0" + txt_grace.Text.Trim());
            obj_frm._hrsNormal = decimal.Parse("0" + txt_NmlHrs.Text.Trim());
            obj_frm._hrsOt = decimal.Parse("0" + txt_OtHrs.Text.Trim());
            obj_frm._hrsDot = decimal.Parse("0" + txt_DblOthrs.Text.Trim());
        }

        protected override bool isBlank()
        {
            bool state = true;
            state = state && (txt_wrid.Text.Trim().Length == 0);
            state = state && (txt_wrname.Text.Trim().Length == 0);
            state = state && (txt_duration.Text.Trim().Length == 0);
            state = state && (txt_grace.Text.Trim().Length == 0);
            return state;
        }
        protected override bool ischanged()
        {
            bool changed = false;
            if (!isBlank())
            {
                PassVariables();
                changed= !obj_frm.Equals(obj_ref);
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
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_frm._ErrorString);
            }
        }

        private string getUpdateStatement()
        {
            string sql = "UPDATE m01_01work_rule SET rule_name = '" + obj_frm._Description
                + "', start_time = '" + obj_frm._StartTime
                + "', duration = '" + obj_frm._Duration
                + "', grace_period = '" + obj_frm._GracePeriod
                + "', hrs_normal = '" + obj_frm._hrsNormal
                + "', hrs_OT = '" + obj_frm._hrsOt
                + "', hrs_DOT = '" + obj_frm._hrsDot
                + "' where rule_id = '" + obj_frm._Code
                + "'";
            return sql;
        }

        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string code = lst_masterlist.SelectedItem.ToString();
                obj_ref = Cls_WorkRule.GetWorkRuleById(code.Trim().Remove(code.IndexOf('\t')));
                obj_frm = Cls_WorkRule.GetWorkRuleById(code.Trim().Remove(code.IndexOf('\t')));

                txt_wrid.Text = obj_frm._Code;
                txt_wrname.Text = obj_frm._Description;
                dt_stt.Value = obj_frm._StartTime;
                dt_endt.Value = obj_frm._StartTime.AddHours(double.Parse(obj_frm._Duration.ToString()));
                txt_duration.Text = obj_frm._Duration.ToString();
                txt_grace.Text = obj_frm._GracePeriod.ToString();
                btnDelete.Enabled = !obj_ref.Has_Trnxn();
                txt_NmlHrs.Text = obj_frm._hrsNormal.ToString();
                txt_OtHrs.Text = obj_frm._hrsOt.ToString();
                txt_DblOthrs.Text = obj_frm._hrsDot.ToString();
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

        private void txt_duration_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }

        private void txt_grace_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }

        private void txt_duration_TextChanged(object sender, EventArgs e)
        {
            dt_endt.Text =  dt_stt.Value.AddHours(double.Parse("0"+txt_duration.Text)).ToString();
        }

        private void txt_NmlHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e);}
        }

        private void txt_OtHrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e);}
        }

        private void txt_DblOthrs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e);}
        }
    }
}

