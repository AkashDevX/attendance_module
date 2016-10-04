using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using DBInitializer;
using cc_attendance.att_cls_master;
namespace DB_Initializer
{
    public partial class Frm_Initializer : Form
    {
        DBTransaction Trnxn;
        public Frm_Initializer()
        {
            InitializeComponent();
            Trnxn = new DBTransaction(LogIn.HR_Connection);

            LoadMachines();
        }

        private void Frm_Initializer_Load(object sender, EventArgs e)
        {
            this.Enabled = false;
            backgroundWorker1.RunWorkerAsync();
            

        }

        public void LoadMachines()
        {
            cmb_mac.Items.Clear();
            Cls_AttendanceMachine[] machines = Cls_AttendanceMachine.getAllMachine();
            cmb_mac.Items.AddRange(machines);
            cmb_mac.DisplayMember = "_Description";
            cmb_mac.SelectedIndex = -1;
            
        }


        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            DataBaseInitializer[] objDbInt = null;
            if (backgroundWorker1.CancellationPending != false)
            {
                e.Cancel = true;
            }
            else
            {
                if (lst_downIds.InvokeRequired)
                {
                    objDbInt = DataBaseInitializer.GetAllDownloadIDs();

                    for (int i = 0; i < objDbInt.Length; i++)
                    {
                        ListViewItem item = new ListViewItem();
                        item.Text = objDbInt[i].DownloadId;
                        item.SubItems.Add(objDbInt[i].DownloadDate.ToString("yyyy/MM/dd"));
                        item.SubItems.Add(objDbInt[i].MachineId);
                        item.SubItems.Add(Cls_AttendanceRaqData.GetRecordCount(objDbInt[i].DownloadId, '%').ToString());

                        if (Cls_AttendanceRaqData.HasConfirmORProcessed(objDbInt[i].DownloadId))
                        {
                            item.SubItems.Add("Yes");
                            item.ForeColor = Color.Red;

                        }
                        else
                        {
                            item.SubItems.Add("No");
                            item.ForeColor = Color.Green;
                        }
                       
                        AddListBoxItem(item);

                        decimal prec = (Convert.ToDecimal(i + 1) / Convert.ToDecimal(objDbInt.Length)) * 100;

                        backgroundWorker1.ReportProgress(Convert.ToInt32(prec));
                    }
                }
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            tp_progress.Value = e.ProgressPercentage;
            tp_lb_loder.Text = "Loading " + e.ProgressPercentage.ToString() + "%";
        }

        private delegate void AddListBoxItemDelegate(ListViewItem item);

        private void AddListBoxItem(ListViewItem item)
        {
            if (this.lst_downIds.InvokeRequired)
            {
                // This is a worker thread so delegate the task.
                this.lst_downIds.Invoke(new AddListBoxItemDelegate(this.AddListBoxItem), item);
            }
            else
            {
                // This is the UI thread so perform the task.
                this.lst_downIds.Items.Add(item);
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled == false)
            {
                tp_progress.Value = 0;
                tp_lb_loder.Text = "Completed";
                lbl_itemCount.Text = "Toatal Item Count: " + lst_downIds.Items.Count.ToString();

            }
            else
            {
                tp_progress.Value = 0;
                tp_lb_loder.Text = "Canceled";
            }
            this.Enabled = true;
        }

        private void con_checkDep_Click(object sender, EventArgs e)
        {
            if (lst_downIds.SelectedItems.Count > 0)
            {
                Frm_Dependancies frm_dep = new Frm_Dependancies();
                frm_dep.MdiParent = this.MdiParent; ;
                Frm_Dependancies.DownloadId = lst_downIds.SelectedItems[0].Text;
                frm_dep.Show();
            }
            else
            {
                return;
            }
        }

        private void lst_downIds_MouseDown(object sender, MouseEventArgs e)
        {
  
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_sel_all_Click(object sender, EventArgs e)
        {
            if (btn_sel_all.Text.Equals("Select All"))
            {
                for (int i = 0; i < lst_downIds.Items.Count; i++)
                {
                    if(lst_downIds.Items[i].SubItems[4].Text!="Yes")
                    lst_downIds.Items[i].Checked = true;
                }
                btn_sel_all.Text = "Unselect";
            }
            else
            {
                for (int i = 0; i < lst_downIds.Items.Count; i++)
                {
                    lst_downIds.Items[i].Checked = false;
                }
                btn_sel_all.Text = "Select All";
            }

            if (lst_downIds.CheckedItems.Count <= 0) { btn_sel_all.Text = "Select All"; }
        }

        private void lst_downIds_ItemCheck(object sender, ItemCheckEventArgs e)
        {


            if (lst_downIds.Items[e.Index].SubItems[4].Text.Equals("Yes"))
            {
 
                e.NewValue = CheckState.Unchecked;
            }
            else
            {
                if (e.CurrentValue == CheckState.Unchecked)
                {
                    e.NewValue = CheckState.Checked;
                }
                else
                {
                    e.NewValue = CheckState.Unchecked;
                }

            }
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            lst_downIds.Items.Clear();
            if(backgroundWorker1.IsBusy!=true)
            backgroundWorker1.RunWorkerAsync();
        }

        private void cont_dele_selct_Click(object sender, EventArgs e)
        {
            if (lst_downIds.CheckedItems.Count <= 0)
            {
                MessageBox.Show("Please select your items to delete", "No Item found for deleting", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (MessageBox.Show("Do you want to delete all the data which belongs to the selected ID(s)?", "Confirm deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                
                for (int i = 0; i < lst_downIds.Items.Count; i++)
                {
                    if (lst_downIds.Items[i].Checked == true)
                    {
                        Cls_AttendanceRaqData.DeleteRawDataByUsingDownloadID(Trnxn, lst_downIds.Items[i].Text);
                        lst_downIds.Items.Remove(lst_downIds.Items[i]);
                        i -= 1;
                        lbl_itemCount.Text = "Toatal Item Count: " + lst_downIds.Items.Count.ToString();
                    }
                }
                this.ExecuteTrnxn("TRTDS", "TRDU");
            }
            else
            {
                return;
            }
        }

        private void ExecuteTrnxn(string suc_msg, string unsuc_msg)
        {
            if (Trnxn.executeTrnxn())
            {
                cls_Error.ErrorMrssageBox(suc_msg, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
            }
            else
            {
                cls_Error.ErrorMrssageBox(unsuc_msg, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, Trnxn.TrnxnError);
            }

        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            cont_dele_selct_Click(sender, e);
        }

        private void con_tp_copyHeader_Click(object sender, EventArgs e)
        {
            if (lst_downIds.SelectedItems.Count > 0)
            {
               Clipboard.SetText(lst_downIds.SelectedItems[0].Text,TextDataFormat.Text);
            }
            else
            {
                return;
            }
        }

        private void btn_filter_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            lst_downIds.Items.Clear();
            DataBaseInitializer[] objDbInt = null;
            string mac_id = "%";
            if (cmb_mac.SelectedIndex > -1)
            {
                mac_id = "%" + ((Cls_AttendanceMachine)cmb_mac.SelectedItem)._Code + "%";
            }
            string sql = "SELECT downl_id, downl_date, mac_id FROM t00_00download_hdr WHERE downl_date >= '" + dtp_from.Value.ToString("yyyy-MM-dd") +
                "' AND downl_date <= '" + dtp_to.Value.ToString("yyyy-MM-dd") + "' AND mac_id LIKE '" + mac_id.ToString() + "' ORDER BY downl_date";
            objDbInt = DataBaseInitializer.GetAllDownloadIDs(sql);
            if (objDbInt != null)
            {
                for (int i = 0; i < objDbInt.Length; i++)
                {
                    Application.DoEvents();
                    ListViewItem item = new ListViewItem();
                    item.Text = objDbInt[i].DownloadId;
                    item.SubItems.Add(objDbInt[i].DownloadDate.ToString("yyyy/MM/dd"));
                    item.SubItems.Add(objDbInt[i].MachineId);
                    item.SubItems.Add(Cls_AttendanceRaqData.GetRecordCount(objDbInt[i].DownloadId, '%').ToString());

                    if (Cls_AttendanceRaqData.HasConfirmORProcessed(objDbInt[i].DownloadId))
                    {
                        item.SubItems.Add("Yes");
                        item.ForeColor = Color.Red;

                    }
                    else
                    {
                        item.SubItems.Add("No");
                        item.ForeColor = Color.Green;
                    }
                    
                    AddListBoxItem(item);
                }
            }
            this.Cursor = Cursors.Default;
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            Reset();
            btn_refresh_Click(sender, e);
        }

        private void Reset()
        {
            cmb_mac.SelectedIndex = -1;
            cmb_mac.SelectedValue = null;
            cmb_mac.SelectedText = "";
            dtp_from.Value = DateTime.Today;
            dtp_to.Value = DateTime.Today;

        }
    }
}