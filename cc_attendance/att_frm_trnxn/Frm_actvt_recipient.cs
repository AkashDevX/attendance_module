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
using cc_scheduled_payroll.sch_cls_trnxns;
using cc_scheduled_payroll.sch_utilities;
using cc_attendance.att_utility;
namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_actvt_recipient : SSLib.Forms.FormDBMasterV02
    {

        private Cls_actvt_recipient[] obj_ActvRcpnt;

        private List<Cls_actvt_recipient> lstActvRcpnt;

        private DBTransaction m_bltin;
        public DBTransaction bltinTrnxn { get { return m_bltin; } set { m_bltin = value; } }

        public Frm_actvt_recipient(): base(LogIn.HR_Connection)
        {
            InitializeComponent();
            m_bltin = new DBTransaction(LogIn.HR_Connection);
            init();
           
           
        }

        protected override void init()
        {
            base.init();
            base.lst_masterlist.Hide();
            SetFormObject();
            LoadRecipientList();
            LoadActivities();
            UnlockFields(false);
        }

        private void LoadRecipientList()
        {
            lst_rcpnt.Items.Clear();
            Cls_std_recipient[] objRecipient = Cls_std_recipient.Get_std_recipient();
            foreach (Cls_std_recipient recpnt in objRecipient)
            {
                ListViewItem item = new ListViewItem();
                item.Text = recpnt._Code.ToString();
                item.SubItems.Add(recpnt.Name);
                item.SubItems.Add(recpnt.Phone_No);
                item.SubItems.Add(recpnt.Mail);
                lst_rcpnt.Items.Add(item);
            }
        }

        private void LoadActivities()
        {
            cmb_actvty.Items.Clear();
            Cls_sch_m00_01schedule[] objShdls = Cls_sch_m00_01schedule.Get_AllscheduleActivity();
            cmb_actvty.Items.AddRange(objShdls);
            cmb_actvty.DisplayMember = "_Description";
            cmb_actvty.ValueMember = "_Code";
        }

        protected override void Save(object sender, EventArgs e)
        {
           
            this.SaveRecords();

            
            
        }

        protected override void Delete()
        {
            string sql = "DELETE sch_m01_01actvtmsgrcpnts WHERE activity_id = '" + obj_ActvRcpnt[0].Activity_ID + "'";
            bltinTrnxn.addSqlstmt(sql);
            ExecuteTrnxn("TRTDS", "TRDU");
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            cmb_actvty.Enabled = unLock;
            lst_rcpnt.Enabled = unLock;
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

        protected override void ClearForm()
        {
            base.ClearForm();
            cmb_actvty.Text = "";
            cmb_actvty.SelectedIndex = -1;
            CheckAll(false);

        }

        protected override string GetListsqlstmt()
        {
            string sqlstmt = "SELECT actvt_id AS Code, actvt_des As Description FROM sch_m00_01schedule WHERE actvt_id IN (SELECT DISTINCT activity_id FROM sch_m01_01actvtmsgrcpnts) ORDER BY actvt_des";
            return sqlstmt;
        }

        protected override string SearchString()
        {
            string sql = "SELECT DISTINCT actvt_id AS Code, actvt_des As Description FROM sch_m01_01actvtmsgrcpnts shdAct " +
                         "INNER JOIN sch_m00_01schedule shdl ON shdl.actvt_id = shdAct.activity_id "
                           + "WHERE actvt_id like '%" + txtSrchCode.Text + "%' and actvt_des like '%" + txtSrchDesc.Text + "%' ORDER BY actvt_des";
            return sql;
        }

        protected override void FillData()
        {
            if (base.lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                base.FillData();
                obj_ActvRcpnt = Cls_actvt_recipient.Get_recipients_for_activity(((MasterList)lst_masterlist.SelectedItem).ListCode);


                if (obj_ActvRcpnt.Length>0)
                {
                    cmb_actvty.Text = Cls_sch_m00_01schedule.Get_Activity(obj_ActvRcpnt[0].Activity_ID)._Description;
                    for (int i = 0; i < obj_ActvRcpnt.Length; i++)
                    {
                        for (int x = 0; x < lst_rcpnt.Items.Count; x++)
                        {
                            if (obj_ActvRcpnt[i].Recipient_ID == lst_rcpnt.Items[x].Text)
                            {
                                lst_rcpnt.Items[x].Checked = true;
                            }
                        }
                    }

                   
                }
            }
            btnDelete.Enabled = obj_ActvRcpnt.Length > 0;
        }

        private void CheckAll(bool status)
        {
            for (int x = 0; x < lst_rcpnt.Items.Count; x++)
            {
                lst_rcpnt.Items[x].Checked = status;                
            }
        }

        private void SaveRecords()
        {
             bool trn_type = FormMode == "NEW";
            string actvtyID = "";
            lstActvRcpnt.Clear();

            if (cmb_actvty.SelectedIndex > -1)
            {
                actvtyID = ((Cls_sch_m00_01schedule)cmb_actvty.SelectedItem)._Code;
                if (!RecordExicts(actvtyID))
                {
                    if (lst_rcpnt.CheckedItems.Count != 0)
                    {
                        for (int i = 0; i < lst_rcpnt.CheckedItems.Count; i++)
                        {
                            Cls_actvt_recipient rcpint = new Cls_actvt_recipient();

                            rcpint.Activity_ID = actvtyID;
                            rcpint.Recipient_ID = lst_rcpnt.CheckedItems[i].Text;
                            rcpint.Phone_Nos = lst_rcpnt.CheckedItems[i].SubItems[2].Text;
                            rcpint.Email = lst_rcpnt.CheckedItems[i].SubItems[3].Text;
                            lstActvRcpnt.Add(rcpint);
                        }

                        if (trn_type)
                        {
                            Cls_actvt_recipient.Insert_actvt_recipients(bltinTrnxn, lstActvRcpnt.ToArray());
                        }
                        else
                        {
                            Delete();
                            Cls_actvt_recipient.Insert_actvt_recipients(bltinTrnxn, lstActvRcpnt.ToArray());
                        }
                        ExecuteTrnxn("TRTSS", "TRSU");
                    }
                    else
                    {
                        MessageBox.Show("No recipient found", "Activity not found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("No need to add a new record, please edit the existing record \nIf you want to add recipients for this activity", "Activity not found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please select an activity","Activity not found",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void SetFormObject()
        {
            lstActvRcpnt = new List<Cls_actvt_recipient>();
        }

        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.bltinTrnxn.executeTrnxn();
            if (sucess)
            {
                //this.bltinTrnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                this.ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, bltinTrnxn.TrnxnError);
            }
        }

        private bool RecordExicts(string actvtyID)
        {
            return Cls_attn_utility_methods.ValueFoundInTable("sch_m01_01actvtmsgrcpnts",actvtyID,"activity_id");
        }
    }
}