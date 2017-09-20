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
using cc_attendance.att_cls_trnxn;

namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_schema_details : SSLib.Forms.FormDBMasterV02
    {
        Cls_schema_details objFrm;
        Cls_schema_details objRef;
        DBTransaction trnxn;
        string sql;

        public frm_schema_details()
            : base(LogIn.HR_Connection)
        {
            InitializeComponent();
            this.MaximizeBox = false;
            trnxn = new DBTransaction(LogIn.HR_Connection);
            SetFormObject();
            sql = string.Empty;
            init();
        }

        protected virtual void SetFormObject()
        {
            objFrm = new Cls_schema_details();
            objRef = new Cls_schema_details();
        }

        protected override void init()
        {
            base.init();
            lst_masterlist.Hide();
            lst_masterlist.BringToFront();
            ClearForm();
            LoadAllowedTables();
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            txtTableName.Clear();
            txtFieldId.Clear();
            txtFieldName.Clear();
            cbxDataType.SelectedIndex = 0;
            chkUsdInIns.Checked = false;
            chkRequired.Checked = false;
        }

        public void LoadAllTables()
        {
            DataTable dataTable = LogIn.HR_Connection.GetDataTable("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME");
            AutoCompleteStringCollection stringCollection = new AutoCompleteStringCollection();
            foreach (DataRow row in dataTable.Rows)
                stringCollection.Add(row[0].ToString());
            this.txtTableName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txtTableName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txtTableName.AutoCompleteCustomSource = stringCollection;
        }

        public void LoadAllowedTables()
        {
            string[] allowedTables = objFrm.AllowedTables();
            AutoCompleteStringCollection stringCollection = new AutoCompleteStringCollection();
            foreach (string allowedTable in allowedTables)
                stringCollection.Add(allowedTable.ToString());
            this.txtTableName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txtTableName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txtTableName.AutoCompleteCustomSource = stringCollection;
        }

        protected override string GetListsqlstmt()
        {
            sql = "SELECT table_name AS code, var_fieldID AS Description FROM ss_schema GROUP BY table_name, var_fieldID ORDER BY var_fieldID ASC";
            return sql;
        }

        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string code = lst_masterlist.SelectedItem.ToString();
                string tableName = code.Remove(code.IndexOf('\t'));
                code = code.Replace("\t", "");
                code = code.Replace("-", "");
                code = code.Replace(" ", "");
                string fieldName = code.Substring(tableName.Length, (code.Length - tableName.Length));
                objRef = Cls_schema_details.GetFieldAttributes(tableName, fieldName);
                objFrm = Cls_schema_details.GetFieldAttributes(tableName, fieldName);
                txtTableName.Text = objFrm._TableName;
                txtFieldId.Text = objFrm._FieldId;
                txtFieldName.Text = objFrm._FieldName;
                cbxDataType.SelectedIndex = objFrm._DataType == "string" ? cbxDataType.SelectedIndex = 0 : cbxDataType.SelectedIndex = 1;
                chkUsdInIns.Checked = objFrm._UsedInInstltn ? chkUsdInIns.Checked = true : chkUsdInIns.Checked = false;
                chkRequired.Checked = objFrm._IsRequired ? chkRequired.Checked = true : chkRequired.Checked = false;
            }
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            this.txtTableName.Enabled = unLock && FormMode == "NEW";
            this.txtFieldId.Enabled = unLock && FormMode == "NEW";
            this.txtFieldName.Enabled = unLock;
            this.cbxDataType.Enabled = unLock && FormMode == "NEW";
            this.chkUsdInIns.Enabled = unLock;
            this.chkRequired.Enabled = unLock;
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
        }

        protected virtual void PassVariables()
        {
            objFrm._TableName = this.txtTableName.Text.Trim();
            objFrm._FieldId = this.txtFieldId.Text.Trim();
            objFrm._FieldName = this.txtFieldName.Text.Trim();
            objFrm._DataType = this.cbxDataType.SelectedItem.ToString();
            objFrm._UsedInInstltn = Convert.ToBoolean(this.chkUsdInIns.Checked);
            objFrm._IsRequired = Convert.ToBoolean(this.chkRequired.Checked);
        }

        protected override void Save(object sender, EventArgs e)
        {
            PassVariables();
            if (objFrm.Valid(FormMode == "NEW"))
            {
                if (FormMode == "NEW")
                {
                    objFrm.Insert(trnxn);
                    objFrm.AddField(trnxn);
                }
                else
                {
                    objFrm.Update(GetUpdateStatemant(), trnxn);
                }
                ExecuteTrnxn("TRTSS", "TRUS");
            }
            else
            {
                cls_Error.ErrorMrssageBox(objFrm._Mstr_errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, objFrm._Mstr_errorstring);
            }
        }

        protected override void Delete(object sender, EventArgs e)
        {
            
        }

        private string GetUpdateStatemant()
        {
            char usdInIns = objFrm._UsedInInstltn ? '1' : '0';
            char isReq = objFrm._IsRequired ? '1' : '0';

            string sql = "UPDATE ss_schema SET var_fld_refname = '" + objFrm._FieldName
                + "', used_in_installation = '" + usdInIns
                + "', is_required = '" + isReq
                + "' WHERE var_fieldID = '" + objFrm._FieldId + "'";
            return sql;
        }

        private void ExecuteTrnxn(string sucMsg, string unSucMsg)
        {
            if (trnxn.executeTrnxn())
            {
                cls_Error.ErrorMrssageBox(sucMsg, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(unSucMsg, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, trnxn.TrnxnError);
            }
        }

        private void txtTableName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = e.KeyChar == ' ';
        }

        private void txtFieldId_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = e.KeyChar == ' ';
        }
    }
}