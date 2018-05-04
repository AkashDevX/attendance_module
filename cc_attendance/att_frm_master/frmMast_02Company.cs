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
using System.Text.RegularExpressions;

namespace cc_attendance.att_frm_master
{
    public partial class frmMast_02Company : SSLib.Forms.FormDBMasterV02
    {
        Cls_Company obj_frm;
        Cls_Company obj_ref;
        string sql="";
        DBTransaction dbtrnx;

        public frmMast_02Company():base(LogIn.HR_Connection)
        {
            InitializeComponent();
            dbtrnx = new DBTransaction(LogIn.HR_Connection);
            SetformObject();
            base.lst_masterlist.Hide();
            init();
        }

        private void frmMast_02Company_Load(object sender, EventArgs e)
        {
            
        }

        protected override void init()
        {
            base.init();
            ClearForm();
            this.MaximizeBox = false;
        }

        protected virtual void SetformObject()
        {
            obj_frm = new Cls_Company();
            obj_ref = new Cls_Company();
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_comp_id.Enabled = false;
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
            txt_comp_id.Clear();
            txt_compname.Clear();
            txt_add1.Clear();
            txt_add2.Clear();
            txt_add3.Clear();
            txt_add4.Clear();
            txtSrchCode.Clear();
            txtSrchDesc.Clear();

            Regnotxt.Clear ();
            Bnkcodtxt.Clear ();
            Brnchtxt.Clear ();
            Acctxt.Clear();
            Tptxt.Clear ();
            faxtxt.Clear ();
            mailtxt.Clear ();
            txtPrcsdt.Clear();
            txtDOC.Clear();

        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            txt_comp_id.Enabled = unLock;
            txt_compname.Enabled = unLock;
            txt_add1.Enabled = unLock;
            txt_add2.Enabled = unLock;
            txt_add3.Enabled = unLock;
            txt_add4.Enabled = unLock;
            
            Regnotxt.Enabled = unLock;
            Bnkcodtxt.Enabled = unLock;
            Brnchtxt.Enabled = unLock;
            Acctxt.Enabled = unLock;
            Tptxt.Enabled = unLock;
            faxtxt.Enabled = unLock;
            mailtxt.Enabled = unLock;
            txtDOC.Enabled = unLock;
            txtPrcsdt.Enabled = unLock;

        }

        protected override string GetListsqlstmt()
        {
            sql = "Select comp_id as code,comp_name as Description from m00_00comp ORDER BY comp_name";
            return sql;
        }

        protected override string SearchString()
        {
            sql = "select comp_id as code,comp_name as Description from m00_00comp where comp_name like '%" + txtSrchDesc.Text
                +"%' and comp_id like '%"+txtSrchCode.Text+"%'";

            return sql;
        }

        protected virtual void PassVariables()
        {
            obj_frm._ProcessDate = 0;
            obj_frm._Address1 = txt_add1.Text.Trim();
            obj_frm._Address2 = txt_add2.Text.Trim();
            obj_frm._Address3 = txt_add3.Text.Trim();
            obj_frm._Address4 = txt_add4.Text.Trim();
            obj_frm._Code = txt_comp_id.Text.Trim();
            obj_frm._Description = txt_compname.Text.Trim();
            obj_frm._CompanyRegNo = Regnotxt.Text.Trim();
            obj_frm._CompnayBankCode = Bnkcodtxt.Text.Trim();
            obj_frm._CompanyBankBranch = Brnchtxt.Text.Trim();
            obj_frm._CompnayAccountNo = Acctxt.Text.Trim();
            obj_frm._TelephoneNo = Tptxt.Text.Trim();
            obj_frm._FaxNo = faxtxt.Text.Trim();
            obj_frm._EmailAddress = mailtxt.Text.Trim();
            if (txtPrcsdt.Text.Trim().Length > 0)
                obj_frm._ProcessDate = Convert.ToInt32(txtPrcsdt.Text.Trim());
            else
                obj_frm._ProcessDate = 0;
            obj_frm._DOC = txtDOC.Text.Trim();

        }
  
        protected override bool isBlank()
        {
            bool state = true;
            state = state && (txt_comp_id.Text.Trim().Length == 0);
            state = state && (txt_compname.Text.Trim().Length == 0);
            state = state && (txt_add1.Text.Trim().Length == 0);
            state = state && (txt_add2.Text.Trim().Length == 0);
            state = state && (txt_add3.Text.Trim().Length == 0);
            state = state && (txt_add4.Text.Trim().Length == 0);
 
            state = state && (Regnotxt.Text.Trim().Length == 0);
            state = state && (Bnkcodtxt.Text.Trim().Length == 0);
            state = state && (Brnchtxt.Text.Trim().Length == 0);
            state = state && (Acctxt.Text.Trim().Length == 0);
            state = state && (Tptxt.Text.Trim().Length == 0);
            state = state && (faxtxt.Text.Trim().Length == 0);
            state = state && (mailtxt.Text.Trim().Length == 0);
            state = state && (txtPrcsdt.Text.Trim().Length == 0);
            state = state && (txtDOC.Text.Trim().Length == 0);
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
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection,obj_frm ._Errorstring );
            }
        }

        private string getUpdateStatement()
        {
            string sql = "UPDATE m00_00comp SET comp_name = '" + obj_frm._Description
                + "', comp_address1 = '" + obj_frm._Address1
                + "', comp_address2 = '" + obj_frm._Address2
                + "', comp_address3 = '" + obj_frm._Address3
                + "', comp_address4 = '" + obj_frm._Address4
                + "', comp_reg_no = '" + obj_frm._CompanyRegNo
                + "', comp_bankcode = '" + obj_frm._CompnayBankCode
                + "', comp_branch = '" + obj_frm._CompanyBankBranch
                + "', comp_accno = '" + obj_frm._CompnayAccountNo
                + "', tel_no= '" + obj_frm._TelephoneNo
                + "', fax_no = '" + obj_frm._FaxNo
                + "', email_addr= '" + obj_frm._EmailAddress
                + "', process_date='"+obj_frm._ProcessDate.ToString()
                + "', doc='"+obj_frm._DOC
                +"' where comp_id='" + obj_ref._Code + "'";
              
            return sql;
        }
        
        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string code = lst_masterlist.SelectedItem.ToString();
                obj_ref = Cls_Company.getCompanyById(code.Remove(code.IndexOf('\t') ));
                obj_frm = Cls_Company.getCompanyById(code.Remove(code.IndexOf('\t') ));

                txt_add1.Text = obj_frm._Address1;
                txt_add2.Text = obj_frm._Address2;
                txt_add3.Text = obj_frm._Address3;
                txt_add4.Text = obj_frm._Address4;
                txt_comp_id.Text = obj_frm._Code;
                txt_compname.Text = obj_frm._Description;
                btnDelete.Enabled = !obj_ref.Has_Trnxn();

                Regnotxt.Text =obj_frm ._CompanyRegNo ;
                Bnkcodtxt.Text =obj_frm ._CompnayBankCode ;
                Brnchtxt.Text =obj_frm ._CompanyBankBranch ;
                Acctxt.Text =obj_frm ._CompnayAccountNo ;
                Tptxt.Text =obj_frm ._TelephoneNo ;
                faxtxt.Text=obj_frm ._FaxNo ;
                mailtxt.Text = obj_frm._EmailAddress;
                txtDOC.Text = obj_frm._DOC;
                if(obj_frm._ProcessDate>0)
                txtPrcsdt.Text = obj_frm._ProcessDate.ToString();
                
            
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

       

        private void Tptxt_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
      //      if (!char.IsControl(e.KeyChar)
      //&& !char.IsDigit(e.KeyChar)
      //&& e.KeyChar != '.')
      //      {
      //          e.Handled = true;
      //      }

      //      // only allow one decimal point
      //      if (e.KeyChar == '.'
      //          && (sender as TextBox).Text.IndexOf('.') > -1)
      //      {
      //          e.Handled = true;
      //      }
        }

        private void txtPrcsdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e); 
        }

        private void txtPrcsdt_TextChanged(object sender, EventArgs e)
        {

        }

        

    }
}