using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using SSLib;
using SSLib.Classes;
using DBInitializer;
namespace DB_Initializer
{
    public partial class Frm_Dependancies : Form
    {
        private static string download_id;
        int recSize;
        DBTransaction Trnxn;
        public static string DownloadId
        {
            get { return download_id; }
            set { download_id = value; }
        }
        public Frm_Dependancies()
        {
            InitializeComponent();
            
            Trnxn = new DBTransaction(LogIn.HR_Connection);
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
           
            Cls_AttendanceRaqData[] objAtt = null;
            if (backgroundWorker1.CancellationPending != false)
            {
                e.Cancel = true;
            }
            else
            {
                if (lst_raw.InvokeRequired)
                {
                    objAtt = Cls_AttendanceRaqData.GetAllAttendanceRecByDownID(DownloadId, '%');
                    recSize = objAtt.Length;
                    for (int i = 0; i < objAtt.Length; i++)
                    {
                        ListViewItem item = new ListViewItem();
                        item.Checked = false;
                        item.Text = objAtt[i].EmployeeID;
                        item.SubItems.Add(objAtt[i].ClockInDate.ToString("yyyy/MM/dd"));
                        item.SubItems.Add(objAtt[i].ClockInTime);
                        item.SubItems.Add(objAtt[i].ClockOutDate.ToString("yyyy/MM/dd"));
                        item.SubItems.Add(objAtt[i].ClockOutTime);
                        item.SubItems.Add(objAtt[i].Confirmed.ToString());
                        item.SubItems.Add(objAtt[i].DownloadId);
                        if (objAtt[i].Confirmed == '0')
                        {
                            item.ForeColor = Color.Green;
                        }
                        if (objAtt[i].Confirmed == '1')
                        {
                            item.ForeColor = Color.Green;
                        }
                        if (objAtt[i].Confirmed == '2')
                        {
                            item.ForeColor = Color.Blue;
                        }
                        if (objAtt[i].Confirmed == '3')
                        {
                            item.ForeColor = Color.Red;
                        }
                        item.SubItems.Add(objAtt[i].SequenceNo.ToString());
                        AddListBoxItem(item,lst_raw);

                        decimal prec = (Convert.ToDecimal(i + 1) / Convert.ToDecimal(objAtt.Length)) * 100;
                       
                        Thread.Sleep(50);
                        backgroundWorker1.ReportProgress(Convert.ToInt32(prec));
                    }
                }
            }
        }


        private delegate void AddListBoxItemDelegate(ListViewItem item, ListView lst);

        private void AddListBoxItem(ListViewItem item, ListView lst)
        {
            if (lst.InvokeRequired)
            {
                // This is a worker thread so delegate the task.
                lst.Invoke(new AddListBoxItemDelegate(this.AddListBoxItem), item,lst);
            }
            else
            {
                // This is the UI thread so perform the task.
                lst.Items.Add(item);
            }
        }

        private void Frm_Dependancies_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            backgroundWorker1.RunWorkerAsync();

        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            tb_lb_loder.Text = "Loading " + e.ProgressPercentage.ToString() + "%";
            tp_progress.Value = e.ProgressPercentage;
            
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled == false)
            {
                tp_progress.Value = 0;
                tb_lb_loder.Text = "Completed";
                lbl_itemCount.Text = "Toatal Item Count: " + lst_raw.Items.Count.ToString();
            }
            else
            {
                tp_progress.Value = 0;
                tb_lb_loder.Text = "Canceled";
            }
            this.Cursor = Cursors.Default;
        }

        private void Frm_Dependancies_FormClosing(object sender, FormClosingEventArgs e)
        {
            backgroundWorker1.CancelAsync();
        }

        private void btn_sel_all_Click(object sender, EventArgs e)
        {
            if (btn_sel_all.Text.Equals("Select All"))
            {
                for (int i = 0; i < lst_raw.Items.Count; i++)
                {
                    if (lst_raw.Items[i].SubItems[5].Text != "3" && lst_raw.Items[i].SubItems[5].Text != "2")
                        lst_raw.Items[i].Checked = true;
                }
                btn_sel_all.Text = "Unselect";
            }
            else
            {
                for (int i = 0; i < lst_raw.Items.Count; i++)
                {
                    lst_raw.Items[i].Checked = false;
                }
                btn_sel_all.Text = "Select All";
            }

            if (lst_raw.CheckedItems.Count <= 0) { btn_sel_all.Text = "Select All"; }
        }

        private void lst_raw_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (Cls_AttendanceRaqData.HasConfirmORProcessedByStatus(lst_raw.Items[e.Index].SubItems[5].Text))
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

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lst_raw.CheckedItems.Count <= 0)
            {
                MessageBox.Show("Please select your items to delete", "No Item found for deleting", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (MessageBox.Show("Do you want to delete this record[s]?", "Confirm deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {

                for (int i = 0; i < lst_raw.Items.Count; i++)
                {
                    if (lst_raw.Items[i].Checked == true && !Cls_AttendanceRaqData.HasConfirmORProcessedByStatus(lst_raw.Items[i].SubItems[5].Text))
                    {
                        Cls_AttendanceRaqData.DeleteRawDataByUsingSequenceNo(Trnxn, lst_raw.Items[i].SubItems[7].Text);
                        lst_raw.Items.Remove(lst_raw.Items[i]);
                        i -= 1;
                        lbl_itemCount.Text = "Toatal Item Count: " + lst_raw.Items.Count.ToString();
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
    }
}