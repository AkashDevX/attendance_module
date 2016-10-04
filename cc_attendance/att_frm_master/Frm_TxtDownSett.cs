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
using SSLib.UserControls;
using SSLib.Utilities;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using System.IO;
using System.Configuration;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_TxtDownSett : SSLib.Forms.FormDBMasterV02
    {
        #region private variables
        Cls_TxtDwonSett obj_frm = new Cls_TxtDwonSett(), obj_ref = new Cls_TxtDwonSett();
   
        DBTransaction Trnxn;
        private DBTransaction m_bltin;
        public DBTransaction bltinTrnxn { get { return m_bltin; } set { m_bltin = value; } }
        #endregion
        public Frm_TxtDownSett():base(LogIn.HR_Connection)
        {
            InitializeComponent();
            LoadMachineNames();
            init();
            Trnxn = new DBTransaction(LogIn.HR_Connection);
        }

        private void LoadMachineNames()
        {
            cmb_machines.Items.Clear();
            Cls_AttendanceMachine[] cls_attm = Cls_AttendanceMachine.getAllMachine();
            cmb_machines.Items.AddRange(cls_attm);
            cmb_machines.DisplayMember = "_Description";
            cmb_machines.ValueMember = "_code";
            cmb_machines.SelectedIndex = -1;

        }

        protected virtual void SetFormObject()
        {
            obj_frm = new Cls_TxtDwonSett();
            obj_ref = new Cls_TxtDwonSett();
        }
        protected override string SearchString()
        {
            string sql = "SELECT sett_id  AS Code, sett_desc As Description FROM m05_txt_downSettings "
                      + "WHERE sett_id like '%" + txtSrchCode.Text + "%' and sett_desc like '%" + txtSrchDesc.Text + "%' ORDER BY sett_desc";
            return sql;
        }
        protected override void init()
        {
            base.init();
            ClearForm();
            base.lst_masterlist.Hide();
            base.btnDelete.Enabled = true;

        }        
        protected override void ClearForm()
        {
            base.ClearForm();
            txt_sett_ID.Clear();
            txt_set_desc.Clear();
            cmb_machines.Text = "";
            cmb_machines.SelectedIndex = -1;
            rdo_id_notstable.Enabled = true;
            rdo_id_stable.Enabled = false;

            num_dateLength.Value = 0;
            num_datepos.Value = 0;
            num_dateStart.Value = 0;

            num_idlenght.Value = 0;
            num_idpos.Value = 0;
            num_idStart.Value = 0;

            num_timeLength.Value = 0;
            num_timepos.Value = 0;
            num_timeStart.Value = 0;

            chk_writepos.Checked = false;
            chk_standerd.Checked = false;
            txt_replaceChar.Clear();
            txt_textPath.Clear();
            UnlockFields(false);
           
        }
        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
           
            txt_sett_ID.Enabled = unLock;
            txt_set_desc.Enabled = unLock;
            cmb_machines.Enabled = unLock;
            rdo_id_notstable.Enabled = unLock;
            rdo_id_stable.Enabled = unLock;
            if (rdo_id_notstable.Checked)
            {
                grp_notStable.Enabled = unLock;
                grp_stable.Enabled = false;
            }
            else
            {
                grp_notStable.Enabled = false;
                grp_stable.Enabled = unLock;
            }
            chk_standerd.Enabled = unLock;

            if (chk_writepos.Checked)
            {
                txt_textPath.Enabled = true;
            }
            else
            {
                txt_textPath.Enabled = false;
            }
            chk_writepos.Enabled = unLock;
            txt_replaceChar.Enabled = unLock;
            btn_Path.Enabled = unLock;
        }
        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            UnlockFields(true);
            cmb_dateFromat.SelectedIndex = 0;
            txt_textPath.Enabled = true;

        }
        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
        }
        protected override string GetListsqlstmt()
        {
            string sqlString = "SELECT sett_id  AS Code, mac_name As Description " +
            "FROM m05_txt_downSettings mtd " +
            "INNER JOIN m03_00attendance_machine atm ON mtd.mac_id = atm.mac_id" +
            " ORDER BY atm.mac_name";
            return sqlString;
        }
        protected override void FillData()
        {
            base.FillData();
            int itIdx = 0;
            obj_frm = Cls_TxtDwonSett.GetSettingsBySettID(((MasterList)lst_masterlist.SelectedItem).ListCode);
            obj_ref = Cls_TxtDwonSett.GetSettingsBySettID(((MasterList)lst_masterlist.SelectedItem).ListCode);
            txt_sett_ID.Text = obj_frm._Code;
            txt_set_desc.Text = obj_frm._Description;
            txt_replaceChar.Text = obj_frm._Replace_CharList;
            txt_textPath.Text = obj_frm._Pos_TextPath;
            foreach (Cls_AttendanceMachine atm in cmb_machines.Items)
            {
                if(atm._Code == obj_frm._mac_ID){
                cmb_machines.SelectedText = atm._Description;
                cmb_machines.SelectedValue = obj_frm._mac_ID;
                cmb_machines.SelectedIndex = itIdx;
                }
                itIdx++;
            }

            if (obj_frm._Is_Standerd == 1)
            {
                chk_standerd.Checked = true;
            }
            else
            {
                chk_standerd.Checked = false;
            }

            if (obj_frm._Is_Stable == 1)
            {
                rdo_id_stable.Checked = true;
                rdo_id_notstable.Checked = false;
                grp_stable.Enabled = false;
            }
            else
            {
                rdo_id_notstable.Checked = true;
                rdo_id_stable.Checked = false;
                grp_notStable.Enabled = false;
            }

            num_idpos.Value = obj_frm._EmpID_Pos;
            num_idStart.Value = obj_frm._EmpID_StartPos;
            num_idlenght.Value = obj_frm._EmpID_Legnth;

            num_dateStart.Value = obj_frm._Date_StartPos;
            num_datepos.Value = obj_frm._Date_Pos;
            num_dateLength.Value = obj_frm._Date_Legnth;

            num_timeStart.Value = obj_frm._Time_StartPos;
            num_timeLength.Value = obj_frm._Time_Legnth;
            num_timepos.Value = obj_frm._Time_Pos;

            if (obj_frm._Write_Pos_text == 1)
            {
                chk_writepos.Checked = true;
            }
            else
            {
                chk_writepos.Checked = false;
            }
            cmb_machines.Enabled = false;

            cmb_dateFromat.SelectedIndex = int.Parse(obj_frm.ExistingDateFormat.ToString()); 
        }
        protected override void Delete()
        {
            obj_frm.Delete(Trnxn);
            ExecuteTrnxn("TRTDS", "TRDU");
        }
        protected override void Save(object sender, EventArgs e)
        {
            Passvariables();
            bool trn_type = FormMode == "NEW";
            if (obj_frm.Valid(trn_type))
            {
                if (trn_type)
                {
                    obj_frm.Insert(Trnxn);
                    ExecuteTrnxn("TRTSS", "TRSU");
                }
                else
                {
                    string sql = "UPDATE m05_txt_downSettings SET " +

                    "sett_desc = '" + obj_frm._Description +
                    "', mac_id = '" + obj_frm._mac_ID +
                    "', is_stable = " + obj_frm._Is_Stable +
                    ", emp_id_pos = " + obj_frm._EmpID_Pos +
                    ", date_pos = " + obj_frm._Date_Pos +
                    ", time_pos = " + obj_frm._Time_Pos +
                    ", emp_id_startpos = " + obj_frm._EmpID_StartPos +
                    ", emp_id_length = " + obj_frm._EmpID_Legnth +
                    ", date_startpos = " + obj_frm._Date_StartPos +
                    ", date_length = " + obj_frm._Date_Legnth +
                    ", time_startpos = " + obj_frm._Time_StartPos +
                    ", time_length = " + obj_frm._Time_Legnth +
                    ", replace_charlist = '" + obj_frm._Replace_CharList +
                    "', write_pos_text = '" + obj_frm._Write_Pos_text +
                    "', pos_textPath = '" + obj_frm._Pos_TextPath +
                    "', is_standerd = " + obj_frm._Is_Standerd  +
                    ", cur_dateformat = '" + obj_frm.ExistingDateFormat + "' WHERE sett_id = '" + obj_frm._Code + "'";
                    Console.WriteLine(sql);
                    obj_frm.Update(sql, Trnxn);
                    ExecuteTrnxn("TRTDS", "TRDU");
                }

            }
            else
            {
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_frm._ErrorString);
            }
        }
        protected virtual void Passvariables()
        {
            obj_frm._Code = txt_sett_ID.Text;
            obj_frm._Description = txt_set_desc.Text;
            obj_frm._Replace_CharList = txt_replaceChar.Text;
            if (cmb_machines.SelectedIndex > -1)
            {
                obj_frm._mac_ID = ((Cls_AttendanceMachine)cmb_machines.SelectedItem)._Code;
            }
            else
            {
                obj_frm._mac_ID = "";
            }
            if (chk_standerd.Checked == true)
            {
                obj_frm._Is_Standerd = 1;
            }
            else
            {
                obj_frm._Is_Standerd = 0;
            }
            if (rdo_id_stable.Checked == true)
            {
                obj_frm._Is_Stable = 1;
            }
            else 
            {
                obj_frm._Is_Stable = 0;
            }

            obj_frm._EmpID_Pos = Convert.ToInt32( num_idpos.Value);
            obj_frm._EmpID_StartPos = Convert.ToInt32(num_idStart.Value);
            obj_frm._EmpID_Legnth = Convert.ToInt32(num_idlenght.Value);

            obj_frm._Time_Pos = Convert.ToInt32(num_timepos.Value);
            obj_frm._Time_StartPos = Convert.ToInt32(num_timeStart.Value);
            obj_frm._Time_Legnth = Convert.ToInt32(num_timeLength.Value);

            obj_frm._Date_Pos = Convert.ToInt32(num_datepos.Value);
            obj_frm._Date_StartPos = Convert.ToInt32(num_dateStart.Value);
            obj_frm._Date_Legnth = Convert.ToInt32(num_dateLength.Value);

            if (chk_writepos.Checked == true)
            {
                obj_frm._Write_Pos_text = 1;
                obj_frm._Pos_TextPath = txt_textPath.Text;
            }
            else
            {
                obj_frm._Write_Pos_text = 0;
                obj_frm._Pos_TextPath = txt_textPath.Text;
            }

            obj_frm.ExistingDateFormat = char.Parse(cmb_dateFromat.SelectedIndex.ToString());
        }

        #region Private Methods
        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.Trnxn.executeTrnxn();
            if (sucess)
            {
                this.Trnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                this.ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, Trnxn.TrnxnError);
            }
        }
        #endregion
        private void rdo_id_notstable_CheckedChanged(object sender, EventArgs e)
        {
            grp_notStable.Enabled = true;
            grp_stable.Enabled = false;
        }
        private void rdo_id_stable_CheckedChanged(object sender, EventArgs e)
        {
            grp_notStable.Enabled = false;
            grp_stable.Enabled = true;
        }

        private void btn_Path_Click(object sender, EventArgs e)
        {
            SaveFileDialog svp = new SaveFileDialog();
            svp.Title = "Save Positon Text File";
            svp.Filter = "Text Document|*.txt";
            if (svp.ShowDialog()==DialogResult.OK)
            {
                txt_textPath.Text = svp.FileName;
            }
        }

        private void chk_standerd_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_standerd.Checked)
            {
                num_idpos.Value = 2;
                num_datepos.Value = 6;
                num_timepos.Value = 6;

                num_idStart.Value = 1;
                num_idlenght.Value = 10;

                num_dateStart.Value = 10;
                num_dateLength.Value = 8;

                num_timeStart.Value = 18;
                num_timeLength.Value = 6;
            }
            else
            {
                num_idpos.Value = 0;
                num_datepos.Value = 0;
                num_timepos.Value = 0;

                num_idStart.Value = 0;
                num_idlenght.Value = 0;

                num_dateStart.Value = 0;
                num_dateLength.Value = 0;

                num_timeStart.Value = 0;
                num_timeLength.Value = 0;
            }
        }
    }
}