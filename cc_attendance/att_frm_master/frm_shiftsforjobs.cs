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
using cc_attendance.att_utility;

namespace cc_attendance.att_frm_master
{
    public partial class frm_shiftsforjobs : SSLib.Forms.FormDBMasterV02
    {
        Cls_JobCategory obj_frm;
        Cls_JobCategory obj_ref;
        string sql = "";
        DBTransaction dbtrnx;

        public frm_shiftsforjobs() : base(LogIn.HR_Connection)
        {
            InitializeComponent();
            dbtrnx = new DBTransaction(LogIn.HR_Connection);
            base.lst_masterlist.Hide();
            Setformobject();
            init();
            this.btnNew.Enabled = false;
            Dg_shifts_in_job.Enabled = false;
            Dg_shifts_in_job.Columns[0].HeaderText = "Shift Name";
            Dg_shifts_in_job.Columns[0].Width = 140;
        }

        protected virtual void Setformobject()
        {
            obj_frm = new Cls_JobCategory();
            obj_ref = new Cls_JobCategory();
        }

        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
        }       

        private void frm_shiftsforjobs_Load(object sender, EventArgs e)
        {
            DgComCol_Shift_name.Items.AddRange(Cls_Shift.GetAllShifts());
            DgComCol_Shift_name.DisplayMember = "_Description";
            DgComCol_Shift_name.ValueMember = "_Code";
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm();
            UnlockFields(true);
            this.btnNew.Enabled = false;
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            txt_jobcat.Clear();
            Dg_shifts_in_job.RowCount = 1;
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            this.btnSave.Enabled = false;
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            Dg_shifts_in_job.Enabled = unLock;
        }

        protected override string GetListsqlstmt()
        {
            sql = "Select cat_id as Code,cat_name as Description from m00_03category";
            return sql;
        }

        protected override string SearchString()
        {
            sql = "select cat_id as Code,cat_name as Description from m00_03category where cat_name like '%"
                + txtSrchDesc.Text + "%' and cat_id like '%" + txtSrchCode.Text + "%'";
            return sql;
        }

        protected virtual void PassVariables()
        {
            int i = Dg_shifts_in_job.Rows.Count-1;
            Dg_shifts_in_job.Columns[0].Name = "Shift Name";
            Cls_shiftinajob_category[] mjob = new Cls_shiftinajob_category[i];
            i = 0;
            foreach (DataGridViewRow dr in Dg_shifts_in_job.Rows)
            {
                if (i < mjob.Length)
                {
                    mjob[i] = new Cls_shiftinajob_category();
                    mjob[i]._JobcategoryId = obj_frm._Code;
                    mjob[i++]._ShiftInJobCategory = dr.Cells["Shift Name"].Value.ToString();
                }
            }
            obj_frm._shift_codesfor_job = mjob;
        }
        
        protected override bool isBlank()
        {
            return (Dg_shifts_in_job.RowCount == 1) && (txt_jobcat.Text.Trim().Length!=0);
        }

        protected override bool ischanged()
        {
            if (isBlank())
            {
                PassVariables();
                return !obj_frm.Equals(obj_ref);
            }
            return false;
        }

        protected override void Save(object sender, EventArgs e)
        {
            this.PassVariables();

            if ((this.FormMode == "EDIT" && obj_frm.Valid(false)))
            {
                obj_frm.UpdateJobCategories(dbtrnx);
                this.ExecuteTrnxn("TRTSS", "TRSU");
                this.Saved = true;
                ClearForm();
                
            }
            else
            {
                MessageBox.Show(obj_frm._Errorstring);
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "", LogIn.HR_Connection);
            }
        }

        protected override void FillData()
        {
            selShift.Visible = true;
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string code = lst_masterlist.SelectedItem.ToString();
                obj_ref = Cls_JobCategory.getCategoryById(code.Remove(code.IndexOf('\t')));
                obj_frm = Cls_JobCategory.getCategoryById(code.Remove(code.IndexOf('\t')));
                btnDelete.Enabled = !obj_frm.Has_Trnxn();

                txt_jobcat.Text = obj_frm._Name;
                for (int i = 0; i < obj_frm._shift_codesfor_job.Length; i++)
                {
                    Dg_shifts_in_job.Rows.Add();
                    Dg_shifts_in_job.Rows[i].Cells[0].Value = obj_frm._shift_codesfor_job[i]._ShiftInJobCategory;
                    Dg_shifts_in_job.Rows[i].Cells[1].Value = obj_frm._shift_codesfor_job[i]._ShiftInJobCategory;
                }
            }
        }

        private void ExecuteTrnxn(string suc_msg, string unsuc_msg)
        {
            if (dbtrnx.executeTrnxn())
            {
                cls_Error.ErrorMrssageBox(suc_msg, "", LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            { cls_Error.ErrorMrssageBox(unsuc_msg, "", LogIn.HR_Connection); }

        }

        protected override void Delete()
        {
            base.Delete();
            obj_frm.DeleteJobCategories(dbtrnx);
            this.ExecuteTrnxn("TRTSS", "TRSU");
        }

        protected override void Print(object sender, EventArgs e)
        {
            base.Print(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

