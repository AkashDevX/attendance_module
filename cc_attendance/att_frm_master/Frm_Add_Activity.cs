using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using SSLib;
using SSLib.Forms;
using SSLib.Classes;
using cc_attendance.att_cls_master;


namespace cc_attendance.att_frm_master
{
    public partial class Frm_Add_Activity : SSLib.Forms.FormDBMasterV02 
    {
        Cls_sch_m00_01schedule obj_schedul;
        Cls_sch_m00_01schedule ref_schedul;
        string sql;
        DBTransaction trnxn;
        public Frm_Add_Activity():base(LogIn.HR_Connection )
        {
            InitializeComponent();
            init();
            base.lst_masterlist.Hide();
            Setformobj();
            trnxn = new DBTransaction(LogIn.HR_Connection);

        }
        protected override void init()
        {
            base.init();
            ClearForm();
            this.MaximizeBox = false;
           
        }

        protected virtual void Setformobj()
        {
            obj_schedul = null;
            ref_schedul = null;
            obj_schedul = new Cls_sch_m00_01schedule();
            ref_schedul = new Cls_sch_m00_01schedule() ;
 
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            UnlockFields(true);
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_Id.Enabled = false;
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            txt_Id.Clear();
            txt_Desc.Clear();
            dtp_act_strt.Value = DateTime.Today;
            dtp_act_stp.Value = DateTime.Today;
            txt_stnd_run_invl.Clear();
            txt_stnd_run_freq.Clear();
            txt_Error_intvl.Clear();
            txt_err_freq.Clear();
            txt_lst_execpc.Clear();

        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);

            txt_Id.Enabled = unLock;
            txt_Desc.Enabled = unLock;
            dtp_act_strt.Enabled = unLock;
            dtp_act_stp.Enabled = unLock;
            txt_stnd_run_invl.Enabled  = unLock;
            txt_stnd_run_freq.Enabled =unLock ;
            txt_Error_intvl.Enabled = unLock;
            txt_err_freq.Enabled = unLock;
            txt_lst_execpc.Enabled = unLock;
        }

        protected override bool ischanged()
        {
            return base.ischanged();
            bool equal = false;
            if (!blank())
            {
                pass_veriable();
                equal = !obj_schedul.Equals(ref_schedul);
            }
            return equal;
        }

        protected virtual void pass_veriable()
        {
            obj_schedul._Code =txt_Id.Text.Trim ();
            obj_schedul._Description = txt_Desc.Text.Trim ();
            obj_schedul.StartOn = dtp_act_strt.Value ;
            obj_schedul.EndOn =dtp_act_stp.Value ;
            obj_schedul.Error_ReRun = decimal.Parse("00" + txt_stnd_run_invl.Text.Trim());
            obj_schedul.Error_Rerun_Freq = txt_stnd_run_freq.Text .Trim ();
            obj_schedul.RunEvry = decimal .Parse ("00" + txt_Error_intvl.Text .Trim ());
            obj_schedul.RunFreq =txt_err_freq.Text .Trim ();
            obj_schedul.Last_Exec_PC = txt_lst_execpc.Text.Trim();
        }
        protected virtual bool blank()
        {
            return 
            txt_Id.Text.Trim().Length == 0 &&
            txt_Desc.Text.Trim().Length == 0 &&
            txt_err_freq.Text.Trim().Length == 0 &&
            txt_lst_execpc.Text.Trim().Length == 0;
        }
        
        private  void Execut_trxn(string suc_msg, string unsc_msg)
        {
            if (trnxn.executeTrnxn())
            {
                cls_Error.ErrorMrssageBox(suc_msg, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(unsc_msg, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, trnxn.TrnxnError);
            }
        }

        protected override void Save(object sender, EventArgs e)
        {    
            this .pass_veriable();
            bool type = FormMode == "NEW";
            if (obj_schedul.Valid(type))
            {
                if (type)
                {
                    obj_schedul.Insert(trnxn);
                }
                else
                {
                    string sqlstmt = "UPDATE sch_m00_01schedule SET actvt_des = '" + obj_schedul._Description
                         + "',actvt_start_from ='" + obj_schedul.StartOn
                         + "',actvt_stop_on = '" + obj_schedul.EndOn
                         + "',std_run_interval ='" + obj_schedul.Error_ReRun
                         + "',std_run_freq ='" + obj_schedul.Error_Rerun_Freq
                         + "',error_run_interval ='" + obj_schedul.RunEvry
                         + "',error_run_freq ='" + obj_schedul.RunFreq
                         + "',last_exec_pc ='" + obj_schedul.Last_Exec_PC
                         + "' WHERE actvt_id ='" + ref_schedul._Code + "'";

                    obj_schedul.Update(sqlstmt, trnxn);
                }
                Execut_trxn("TRTSS", "TRSU");   
            }
            else
            {
                cls_Error.ErrorMrssageBox(obj_schedul.Error_Code , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_schedul.Error_String ); 
            }
        }

        protected override string SearchString()
        {
            sql = "SELECT actvt_id AS Code , actvt_des AS Description FROM sch_m00_01schedule WHERE actvt_id LIKE '%"+txtSrchCode.Text + "%' AND actvt_des LIKE '%"+txtSrchDesc.Text+"%'";
            return sql ;      
        }

        protected override void Delete()
        {
            obj_schedul.Delete(trnxn);
            this.Execut_trxn("TRTDS", "TRDU");
        }

        protected override string GetListsqlstmt()
        {
            sql = "SELECT actvt_id AS Code,actvt_des AS Description FROM sch_m00_01schedule ORDER BY actvt_des";
            return sql;
        }

        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string str = lst_masterlist.SelectedItem.ToString();
                obj_schedul = Cls_sch_m00_01schedule.Get_Activity(str.Remove(str.IndexOf('\t')));
                ref_schedul = Cls_sch_m00_01schedule.Get_Activity(str.Remove(str.IndexOf('\t')));

                if (obj_schedul != null && ref_schedul != null)
                {
                    txt_Id.Text = obj_schedul._Code;
                    txt_Desc.Text = obj_schedul._Description;
                    dtp_act_strt.Text = obj_schedul.StartOn.ToString();
                    dtp_act_stp.Text = obj_schedul.EndOn.ToString();
                    txt_stnd_run_invl.Text = obj_schedul.Error_ReRun.ToString();
                    txt_stnd_run_freq.Text = obj_schedul.Error_Rerun_Freq;
                    txt_Error_intvl.Text = obj_schedul.RunEvry.ToString();
                    txt_err_freq.Text = obj_schedul.RunFreq;
                    txt_lst_execpc.Text = obj_schedul.Last_Exec_PC;
                    base.btnDelete.Enabled = !obj_schedul.Has_Trnxn();
                }
            }

        }

        private void txt_stnd_run_invl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }

        private void txt_Error_intvl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }

        
    }
}
 
