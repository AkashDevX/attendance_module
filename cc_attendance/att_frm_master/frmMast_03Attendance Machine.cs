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
    public partial class frmMast_03Attendance_Machine : SSLib.Forms.FormDBMasterV02
    {
        Cls_AttendanceMachine obj_frm;
        Cls_AttendanceMachine obj_ref;
        string sql = "";
        DBTransaction dbtrnx;

        public frmMast_03Attendance_Machine():base(LogIn.HR_Connection)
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
            this.MaximizeBox = false;
        }

        protected virtual void SetformObject()
        {
            obj_frm = new Cls_AttendanceMachine();
            obj_ref = new Cls_AttendanceMachine();
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            txt_macid.Enabled = false;
            
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm();
            chkCom.Checked = false;
            ChkNetwork.Checked = false;
            chkProtocol.Checked = false;
            chkUSB.Checked = false;
            chkUsingModem.Checked = false;
            UnlockFields(true);
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            txt_macid.Clear();
            txt_macname.Clear();
            txt_location.Clear();
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            txtComPort.Clear();
            txtLicen.Clear();
            txtMachine.Clear();
            txtPassword.Clear();
            txtPortNum.Clear();
            txtTcpIp.Clear();
            txtTel.Clear();
            txtTimeOut.Clear();
            txtWaitTime.Clear();
            txtBaudRt.Clear();

            chkProtocol.Checked = false;
            ChkNetwork.Checked = false;
            chkCom.Checked = false;
            chkUSB.Checked = false;
            chkProtocol.Checked = false;
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);

            txt_macid.Enabled = unLock;
            txt_macname.Enabled = unLock;
            txt_location.Enabled = unLock;
            txtBaudRt.Enabled = unLock;
            txtLicen.Enabled = unLock;
            txtMachine.Enabled = unLock;
            chkCom.Enabled = unLock;
            ChkNetwork.Enabled = unLock;
            chkUSB.Enabled = unLock;
            txtTcpIp.Enabled = unLock;
            txtPortNum.Enabled = unLock;
            txtPassword.Enabled = unLock;
            txtTimeOut.Enabled = unLock;
            txtComPort.Enabled = unLock;
            txtWaitTime.Enabled = unLock;
            txtTel.Enabled = unLock;
            chkUsingModem.Enabled = unLock;
            chkProtocol.Enabled = unLock;
        }

        protected override string GetListsqlstmt()
        {
            sql = "Select mac_id as Code,mac_name as Description from m03_00attendance_machine";
            return sql;
        }

        protected override string SearchString()
        {
            sql = "select mac_id as Code,mac_name as Description from m03_00attendance_machine where mac_name like '%" 
                + txtSrchDesc.Text+ "%' and mac_id like '%" + txtSrchCode.Text + "%'";

            return sql;
        }

        protected virtual void PassVariables()
        {
            obj_frm._Code = txt_macid.Text.Trim();
            obj_frm._Description = txt_macname.Text.Trim();
            obj_frm._Location = txt_location.Text.Trim();
            obj_frm.MachineNum = txtMachine.Text.Trim().ToString();
            obj_frm.LlicenNum = txtLicen.Text.ToString();
            obj_frm.BaudRate = txtBaudRt.Text.ToString();

            #region Check USB
            if (chkUSB.Checked == true)
            {
                obj_frm.IsUsb = "1";
            }
            else
            {
                obj_frm.IsUsb = "0";
            }
            #endregion

            #region Comport
            if (chkCom.Checked == true)
            {
                obj_frm.IsComport = "1";
                obj_frm.ComportNum =txtComPort.Text.ToString();
            }
            else
            {
                obj_frm.IsComport = "0";
                obj_frm.ComportNum = "";
            }
            #endregion

            #region Network
            if (ChkNetwork.Checked == true)
            {
                obj_frm.Isnetwork = "1";
                obj_frm.TCPIPN = txtTcpIp.Text.ToString();
                obj_frm.PortNUmber = txtPortNum.Text.ToString();
                obj_frm.PasswordN = txtPassword.Text.ToString();
                obj_frm.TimeResponse = txtTimeOut.Text.ToString();

            }
            else
            {
                obj_frm.Isnetwork = "0";
                obj_frm.TCPIPN = "";
                obj_frm.PortNUmber = "";
                obj_frm.PasswordN = "";
                obj_frm.TimeResponse = "";

            }
            #endregion

            #region if Protocol
            if (chkProtocol.Checked == true)
            {
                obj_frm.IsProtocol = "1";
            }
            else
            {
                obj_frm.IsProtocol = "0";
            }
            #endregion
            
            #region UsingModem
            if (chkUsingModem.Checked == true)
            {
                obj_frm.ISModem = "1";
                obj_frm.WaitTime = txtWaitTime.Text.ToString();
                obj_frm.TelephoneNum = txtTel.Text.ToString();
            }
            else
            {
                obj_frm.ISModem = "0";
                obj_frm.WaitTime = "0";
                obj_frm.TelephoneNum = "";
            }
            #endregion

        }

        protected override bool isBlank()
        {
            bool state = true;
            state = state && (txt_macid.Text.Trim().Length == 0);
            state = state && (txt_macname.Text.Trim().Length == 0);
            state = state && (txt_location.Text.Trim().Length == 0);
            return state;
        }

        protected override bool ischanged()
        {
            if (!isBlank())
            {
                PassVariables();
                return !obj_frm.Equals(obj_ref);
            }
            return false;
        }

        protected override void Save(object sender, EventArgs e)
        {
            this.PassVariables();
            if ((this.FormMode == "NEW") && obj_frm.Valid(true))
            {
                obj_frm.Insert(dbtrnx);
                if (obj_frm._Errorcode.Trim().Length == 0 && obj_frm._Errorstring.Trim().Length == 0)
                {
                    this.ExecuteTrnxn("TRTSS", "TRSU");
                }
                else
                {
                    MessageBox.Show(obj_frm._Errorstring);
                    cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "", LogIn.HR_Connection);
                }
            }
            else if (this.FormMode != "NEW" && obj_frm.Valid(false))
            {
                obj_frm.Update(getUpdateStatement(), dbtrnx);
                this.ExecuteTrnxn("TRTSS", "TRSU");
            }
            else
            {
                MessageBox.Show(obj_frm._Errorstring);
                //cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "", LogIn.HR_Connection);
            }
        }

        private string getUpdateStatement()
        {
            string sql = "UPDATE m03_00attendance_machine SET mac_name = '"+obj_frm._Description
                + "', location = '" + obj_frm._Location + "',nMachineNum='" + obj_frm.MachineNum
                + "',nLicenNum='" + obj_frm.LlicenNum + "',nBaudRate='" + obj_frm.BaudRate
                + "',IsUsb='" + obj_frm.IsUsb + "',IsCom='" + obj_frm.IsComport
                + "',IsNetwork='" + obj_frm.Isnetwork + "',isProtocol='" + obj_frm.IsProtocol
                + "',nCompNum='" + obj_frm.ComportNum + "',nWaitdTime='" + obj_frm.WaitTime
                + "',nTeleNum='" + obj_frm.TelephoneNum + "',IpAddress='" + obj_frm.TCPIPN
                + "',netPortNum='" + obj_frm.PortNUmber + "',nPasword='" + obj_frm.PasswordN
                + "',nTimeOut='" + obj_frm.TimeResponse + "',isModem='" + obj_frm.ISModem + "' where mac_id='" + obj_ref._Code + "'";

            Console.WriteLine(sql.ToString());
            return sql;         
        }

        protected override void LoadInitialData()
        {
            base.LoadInitialData();
            UnlockFields(false);
        }

        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                string code = lst_masterlist.SelectedItem.ToString();
                obj_ref = Cls_AttendanceMachine.getMachineById(code.Remove(code.IndexOf('\t')));
                obj_frm = Cls_AttendanceMachine.getMachineById(code.Remove(code.IndexOf('\t')));

                txt_macid.Text = obj_frm._Code;
                txt_macname.Text = obj_frm._Description;
                txt_location.Text = obj_frm._Location;

                //=========================
                txtMachine.Text=obj_frm.MachineNum.ToString();
                txtLicen.Text = obj_frm.LlicenNum.ToString();
                txtBaudRt.Text = obj_frm.BaudRate.ToString();

                #region Check USB -ok
                if (obj_frm.IsUsb == "1")
                {
                    chkUSB.Checked = true;
                }
                else
                {
                    chkUSB.Checked = false;
                }
                #endregion

                #region Comport
                if (obj_frm.IsComport == "1")
                {
                    chkCom.Checked = true;
                    txtComPort.Text = obj_frm.ComportNum.ToString(); //obj_frm.ComportNum
                }
                else
                {
                    chkCom.Checked = false;
                    txtComPort.Text = "";
                }
                #endregion

                #region UsingModem
                if (obj_frm.ISModem == "1")
                {
                    chkUsingModem.Checked = true;
                    txtWaitTime.Text = obj_frm.WaitTime.ToString();
                    txtTel.Text = obj_frm.TelephoneNum.ToString();
                }
                else
                {
                    chkUsingModem.Checked = false;
                    txtWaitTime.Text = "";
                    txtTel.Text = "";
                }
                #endregion

                #region Network
                if (obj_frm.Isnetwork == "1")
                {
                    ChkNetwork.Checked = true;
                    txtTcpIp.Text = obj_frm.TCPIPN.ToString();
                    txtPortNum.Text = obj_frm.PortNUmber.ToString();
                    txtPassword.Text = obj_frm.PasswordN.ToString();
                    txtTimeOut.Text = obj_frm.TimeResponse.ToString();

                }
                else
                {
                    ChkNetwork.Checked = false;
                    txtTcpIp.Text = "";
                    txtPortNum.Text = "";
                    txtPassword.Text = "";
                    txtTimeOut.Text = "";

                }
                #endregion

                #region if Protocol
                if (obj_frm.IsProtocol == "1")
                {
                    chkProtocol.Checked = true;
                    
                }
                else
                {
                    chkProtocol.Checked = false;
                }
                #endregion
                txtTel.Enabled = false;
                txtWaitTime.Enabled = false;
                txtComPort.Enabled = false;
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
                cls_Error.ErrorMrssageBox(suc_msg, "", LogIn.HR_Connection);
                this.Saved = true;
                ClearForm();
            }
            else
            { cls_Error.ErrorMrssageBox(unsuc_msg, "", LogIn.HR_Connection); }

        }

        protected override void Print(object sender, EventArgs e)
        {
            base.Print(sender, e);
        }

        private void chkCom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCom.Checked == true)
            {
                grpCom.Enabled = true;
                txtComPort.Enabled = true;
                txtTel.Enabled = false;
            }
            else
            {
                grpCom.Enabled = false;
            }            
        }

        private void ChkNetwork_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkNetwork.Checked == true)
            {
                grpNetwork.Enabled = true;
            }
            else
            {
                grpNetwork.Enabled = false;
            }
            
        }

        private void chkUsingModem_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUsingModem.Checked == true)
            {
                txtWaitTime.Enabled = true;
                txtTel.Enabled = true;
            }
            else
            {
                txtWaitTime.Enabled = false;
                txtTel.Enabled = false;
            }
        }

        private void txtMachine_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txtBaudRt_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txtLicen_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txtWaitTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txtComPort_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txtTimeOut_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txtPortNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }



              

    }
}

