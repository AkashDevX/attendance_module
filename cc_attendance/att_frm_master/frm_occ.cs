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
    public partial class frm_occ : SSLib.Forms.FormDBMasterV02
    {
        private DBTransaction m_bltin;
        
        Cls_Occ Frm_occ;
        Cls_Occ frm_occ2;
        
         
        public frm_occ()
            : base(LogIn.HR_Connection)
        {
            InitializeComponent();
            SetformObject();
            base.lst_masterlist.Hide();
           // public DBTransaction bltinTrnxn { get { return m_bltin; } set { m_bltin = value; } }
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            init();
        }
        DBTransaction Trnxn;
        protected override void init()
        {
            base.init();
            LoadParentOc();
            UnlockFields(false);
            this.MaximizeBox = false;
            lst_masterlist.BringToFront();

        }
        public void LoadParentOc()
        {
           cmbOCC.Items.Clear();

            Console.WriteLine(FormMode);
            cmbOCC.Items.AddRange(Cls_Occ.getParentOcc(FormMode == "NEW" || FormMode == "View",txtCode.Text));
            cmbOCC.DisplayMember = "_Desc";
            cmbOCC.ValueMember = "_Code";

        }
        protected virtual void SetformObject()
        {
            Frm_occ = new Cls_Occ();
            frm_occ2 = new Cls_Occ();
        }
        protected override void EnabletoCreateNew()
        {
            init();
            base.EnabletoCreateNew();
            LoadParentOc();
            ClearForm();
            UnlockFields(true);
        }
        protected override void EnableToEdit()
        {
            init();
            base.EnableToEdit();
            LoadParentOc();
            UnlockFields(true);
            txtCode.Enabled = false;
            if (chkParent.Checked==true)
            {
               
                cmbOCC.Enabled = false;
            }
        }
        protected override void Delete()
        {
            string sql = "Delete from s08_00occ where occ='"+this.txtCode.Text+"'";
            bool retVal=Frm_occ.Delete(sql,this.Trnxn);
            ExecuteTrnxn("TRTDS", "TRDU",retVal);
        }
        protected override void UnlockFields(bool unLock)
        {
            txtDescptn.Enabled = unLock;
            txtCode.Enabled = unLock;
            cmbOCC.Enabled = unLock;
            chkParent.Enabled = unLock;
        }
        protected override void ClearForm()
        {
            txtCode.Clear();
            txtDescptn.Clear();
            cmbOCC.SelectedIndex = -1;
            cmbOCC.Text = "";
            chkParent.Checked = false;
        }
       
        protected override string GetListsqlstmt()
        {
            string sqlstmt = "SELECT occ AS Code, occ_description AS Description "
                                + "FROM s08_00occ ORDER BY occ";
            return sqlstmt;
        }
        protected override string SearchString()
        {
            string sqlstmt = "SELECT occ AS Code, occ_description AS Description "
                + "FROM s08_00occ WHERE occ LIKE '%" + this.txtSrchCode.Text + "%' AND "
                + "occ_description LIKE '%" + this.txtSrchDesc.Text + "%' ORDER BY occ";
            return sqlstmt;
        }
       
        protected virtual void Passvariables()
        {
            Frm_occ._Parent = "";
            Frm_occ._Code= Convert.ToInt32(txtCode.Text);
            Frm_occ._Desc = txtDescptn.Text;
            if (cmbOCC.SelectedIndex!=-1)
            Frm_occ._Parent = ((Cls_Occ)cmbOCC.SelectedItem)._Code.ToString().Trim();
        if (chkParent.Checked == true)
        {
            Frm_occ._isParent = '1';
        }
        else
        {
            Frm_occ._isParent = '0';
        }
        }
        protected virtual bool IsBlank()
        {
            return
             txtCode.Text.Trim().Length == 0 &&
             txtDescptn.Text.Trim().Length == 0 &&
             cmbOCC.SelectedIndex == -1;
        }
        protected override bool ischanged()
        {
            bool equal = false;
            if (!IsBlank())
            {
                Passvariables();
                equal = !Frm_occ.Equals(frm_occ2);
            }
            return equal;
        }
        protected override void Save(object sender, EventArgs e)
        {
            bool isComplete;
            Passvariables();
            bool trn_type = FormMode == "NEW";
           
            if (Frm_occ.Valid(trn_type))
            {
                if (trn_type)
                {
                    isComplete=Frm_occ.Insert(Trnxn);
                   
                }
                else
                {
                    string sql = "UPDATE s08_00occ "
                        + "SET  occ_description='" + Frm_occ._Desc
                        + "', parent_occ='" + Frm_occ._Parent+"',isParent='"+Frm_occ._isParent
                        + "' WHERE occ='"+ Frm_occ._Code + "'";
                    Console.WriteLine(sql);
                    isComplete=Frm_occ.Update(sql, Trnxn);
                   
                }


                ExecuteTrnxn("TRTSS", "TRSU",isComplete);

               
            }
       
            else
            {
                cls_Error.ErrorMrssageBox(Frm_occ._ErrorCode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection,Frm_occ._ErrorDesc);
            }
            
        }
        private void ExecuteTrnxn(string Sucess, string Failuer,bool complete)
        {
            
            if (complete)
            {
                //bltinTrnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                this.ClearForm();
                UnlockFields(false);
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, Trnxn.TrnxnError);
            }
        }

        protected override void FillData()
        {
            base.FillData();
            if (lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                this.Frm_occ = Cls_Occ.getOcByID(((MasterList)lst_masterlist.SelectedItem).ListCode);
                this.frm_occ2 = Cls_Occ.getOcByID(((MasterList)lst_masterlist.SelectedItem).ListCode);
                txtDescptn.Text = Frm_occ._Desc;
                txtCode.Text = Frm_occ._Code.ToString();
                cmbOCC.SelectedText = Cls_Occ.getDescription(Frm_occ._Parent);
                if (Frm_occ._isParent == '1')
                {
                    chkParent.Checked = true;
                    cmbOCC.Enabled = false;
                }
                else
                {
                    chkParent.Checked = false;
                }
                Console.WriteLine(Cls_Occ.getDescription(Frm_occ._Parent));
                //((Cls_Occ)cmbOCC.SelectedItem)._Code.ToString() = Frm_occ._Parent;
            } 
        }

        private void chkParent_CheckedChanged(object sender, EventArgs e)
        {
            if (chkParent.Checked == true)
            {
                Frm_occ._Parent = "";
                this.cmbOCC.Enabled = false;
                cmbOCC.SelectedIndex = -1;
                cmbOCC.Text = "";
            }
            else
            {
                this.cmbOCC.Enabled = true;
            }
        }

      
        }
}