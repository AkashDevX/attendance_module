using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using SSLib;
using SSLib.Classes;
using SSLib.Forms;
using cc_attendance.att_cls_master;
using System.Text.RegularExpressions;


namespace cc_attendance.att_frm_master
{
    public partial class Frm_Recipient : SSLib.Forms .FormDBMasterV02 
    {
        Cls_std_recipient recipr_obj;
        Cls_std_recipient recipr_ref;
        string sql;
        DBTransaction trsnxn;


        public Frm_Recipient():base(LogIn.HR_Connection)
        {
            InitializeComponent();
            set_formobj();
            init();
            base.lst_masterlist.Hide();
            ClearForm();
            this.MaximizeBox = false;
            trsnxn = new DBTransaction(LogIn.HR_Connection);
        }
        protected override void init()
        {
            base.init();
            ClearForm();
            this.MaximizeBox = false;
            base.btnDelete.Enabled = true;
        }

        private void load_emp(cls_employee[] emplys)
        {
            txt_rcpnt_id.AutoCompleteCustomSource.Clear();
            foreach (cls_employee emp in emplys)
            {
                txt_rcpnt_id.AutoCompleteCustomSource.Add(emp._Code);  
            }
        }
        protected virtual void set_formobj()
        {
            recipr_obj = null;
            recipr_ref = null;
            recipr_obj = new Cls_std_recipient();
            recipr_ref = new Cls_std_recipient(); 
        }

        private void Frm_Recipient_Load(object sender, EventArgs e)
        {
            cls_employee[] emplys = (cls_employee.Get_AllActiveEmployees());
            load_emp(emplys);
        }
        protected override void  UnlockFields(bool unLock)
        {
 	         base.UnlockFields(unLock);

            txt_rcpnt_id.Enabled = unLock;
            txt_repnt_name.Enabled = unLock ;
            txt_rcpnt_tp.Enabled = unLock;
            txt_rcpnt__mail.Enabled  = unLock ;
        }
        protected override string GetListsqlstmt()
        {
            sql = "SELECT recipient_id AS Code , recipient_name  AS Description FROM sch_m01_00recipients ORDER BY  recipient_name ";
            return sql;

        }
        protected override void Delete()
        {
           
            
            recipr_obj.Delete(trsnxn);
            this.Execut_trxn("TRTDS", "TRDU");
        }

        protected override string SearchString()
        {
            
            sql = "SELECT recipient_id AS Code , recipient_name AS Description FROM sch_m01_00recipients WHERE recipient_id LIKE '%" + txtSrchCode.Text + "%' AND recipient_name LIKE '%" + txtSrchDesc.Text + "%'";
            return sql;
            
        }
        protected virtual void pass_veriable()
        {
            recipr_obj._Code = txt_rcpnt_id.Text.Trim();
            recipr_obj.Name = txt_repnt_name.Text.Trim();
            recipr_obj.Phone_No = txt_rcpnt_tp.Text.Trim();
            recipr_obj.Mail = txt_rcpnt__mail.Text.Trim();
        }

        protected override void Save(object sender, EventArgs e)
        {

            this.pass_veriable();
            bool type = FormMode == "NEW";
            if (recipr_obj.Valid(type))
            {
                if (type)
                {
                    
                    recipr_obj.Insert(trsnxn);
                }
                else
                {
                    string sqlstmt = "UPDATE sch_m01_00recipients SET recipient_name = '" + recipr_obj.Name
                         + "',std_phone_nos ='" + recipr_obj.Phone_No
                         + "',email = '" + recipr_obj.Mail
                         + "' WHERE recipient_id ='" + recipr_ref._Code + "'";

                    recipr_obj.Update(sqlstmt, trsnxn);

                }
                Execut_trxn("TRTSS", "TRSU");
            }
            else
            {
                cls_Error.ErrorMrssageBox(recipr_obj.Error_Code, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, recipr_obj.Error_String);
            }
        }

        private void Execut_trxn(string suc_msg, string unsc_msg)
        {
            if (trsnxn.executeTrnxn())
            {
                cls_Error.ErrorMrssageBox(suc_msg, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(unsc_msg, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, trsnxn.TrnxnError);
            }
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            UnlockFields(true);
        }

        protected override void FillData() 
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
              
                recipr_obj = Cls_std_recipient.Getrecipnt_activity(((MasterList)lst_masterlist.SelectedItem).ListCode );
                recipr_ref = Cls_std_recipient.Getrecipnt_activity(((MasterList)lst_masterlist.SelectedItem).ListCode);

                if (recipr_obj != null && recipr_ref != null)
                {
                    txt_rcpnt_id.Text = recipr_obj._Code;
                    txt_repnt_name.Text = recipr_obj.Name;
                    txt_rcpnt_tp.Text = recipr_obj.Phone_No;
                    txt_rcpnt__mail.Text = recipr_obj.Mail;
                }
            }
            
            
        }
        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields (true);
            txt_rcpnt_id.Enabled = false;
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            txt_rcpnt_id.Clear();
            txt_repnt_name.Clear();
            txt_rcpnt_tp.Clear();
            txt_rcpnt__mail.Clear();
        }

        private void txt_rcpnt_id_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cls_employee emp = cls_employee.Get_EmployeeByID(txt_rcpnt_id.Text.Trim());
                if (emp != null)
                {
                    txt_repnt_name.Text = emp._Description;
                }
                else
                {
                    txt_repnt_name.Clear();
                }
            }
        }

        public bool IsValid(string emailaddress)
        {
            try
            {
                string email = emailaddress;
                Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                Match match = regex.Match(email);
                if (match.Success)
                    return true;
                else
                    return false;
            }
            catch (FormatException ex)
            {
                return false;
            }
        }

        private void txt_rcpnt__mail_TextChanged(object sender, EventArgs e)
        {
            if (txt_rcpnt__mail.Text.Length > 0)
            {
                if (IsValid(txt_rcpnt__mail.Text))
                {
                    Console.WriteLine("Is correct");
                    errorProvider1.Clear();
                }
                else
                {
                    errorProvider1.SetError(txt_rcpnt__mail, "Invalid Email");
                }
            }
        }

        private void txt_rcpnt_tp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }


        
    }
}

