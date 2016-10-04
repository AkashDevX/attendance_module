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
    public partial class FrmRosterViewer : Form
    {
        private DBTransaction trnxn = new DBTransaction(LogIn.HR_Connection);
        private DateTime rstr_dte;

        public DateTime DTRoster
        {
            get { return rstr_dte; }
            set { rstr_dte = value; }
        }

       
        public FrmRosterViewer()
        {
            InitializeComponent();
            init();
            lstRosterView.CheckBoxes = true;
        }
        public FrmRosterViewer(String dte_rs)
        {
            InitializeComponent();
            init();
            lstRosterView.CheckBoxes = true;
            this.DTRoster = DateTime.Parse(dte_rs);
        }


        private void btn_slctAll_Click(object sender, EventArgs e)
        {
            SelectAll((Button)sender, lstRosterView);
        }
        public void init()
        {
            ClearForm();
            
        }

        private void SelectAll(Button btn_selct, ListView lstvw)
        {
            if (lstRosterView.Items.Count > 0)
            {
                if (btn_selct.Text.Equals("Select All"))
                {
                    for (int i = 0; i < lstRosterView.Items.Count; i++)
                    {
                        lstvw.Items[i].Checked = true;
                    }
                    btn_selct.Text = "UnSelect All";
                }
                else
                {
                    for (int i = 0; i < lstRosterView.Items.Count; i++)
                    {
                        lstvw.Items[i].Checked = false;
                    }
                    btn_selct.Text = "Select All";
                }
            }
            else
            {
                MessageBox.Show("");
            }
 
        }
        private void SelectAll(bool checkItm, ListView lstview)
        {
            for (int i = 0; lstview.Items.Count < 0; i++)
            {
                lstview.Items[i].Checked = checkItm;
            }
        }
        public void ClearForm()
        {
            btn_slctAll.Text = "Select All";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lstRosterView.Items.Count > 0)
            {
                
                foreach (ListViewItem itm in lstRosterView.CheckedItems)
                {
                    string emp_id = itm.Text;
                    string sql = "DELETE FROM t01_02roster WHERE emp_id = '" + emp_id.ToString() + "' AND ros_date = '"+this.DTRoster.ToShortDateString()+"'";
                    string sql2 = " UPDATE t00_01attendance_raw_data SET confirmed = '0' WHERE emp_id = '" + emp_id.ToString() + "' AND clock_in_date = '" + this.DTRoster.ToShortDateString() + "'";
                    string sql3 = " DELETE FROM t00_01attendance_transit WHERE emp_id = '" + emp_id.ToString() + "' AND clock_in_date = '" + this.DTRoster.ToShortDateString() + "'";
                    Console.Write(sql);
                    if (!HasTransaction(emp_id))
                    {
                        DialogResult dr = MessageBox.Show("Are You Sure...?? you want to delete the record for the this of " + itm.Text + "", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                        if (dr == DialogResult.Yes)
                        {
                            Cls_Roster.Delete(trnxn, sql);
                            //Cls_Roster.Delete(trnxn,sql2);
                            Cls_Roster.Delete(trnxn, sql2);
                            Cls_Roster.Delete(trnxn, sql3);
                            ExecuteTrnxn("TRTSS", "TRSU");
                            itm.Remove();
                        }
                        //else
                        //{
                        //    this.Close();
                        //}
                    }
                    else
                    {
                        MessageBox.Show("You can't delete records for this date, Because the records has already been processed", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                }
            }
            else
            {
                MessageBox.Show("You can't delete records for this date");
            }
        }
        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.trnxn.executeTrnxn();
            if (sucess)
            {
                trnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Saved Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, trnxn.TrnxnError);
            }
        }


        private bool HasTransaction(string comn_emp)
        {
            bool success = false;
            string sql = "SELECT emp_id from t00_01attendance_raw_data WHERE confirmed =0";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            if (dr != null)
            {
                success = true;
            }
            else
            {
                success = false; 
            }
            return success;
        }

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}

        private void btn_process_Click(object sender, EventArgs e)
        {
            if (lstRosterView.Items.Count > 0)
            {
                string status = "";
                string id = "";
                foreach (ListViewItem itm in lstRosterView.CheckedItems)
                {
                    try
                    {
                        string emp_id = itm.Text;
                        id = emp_id;
                        string str = "SELECT confirmed from t00_01attendance_raw_data where emp_id ='" + emp_id.ToString() + "' and clock_in_date ='" + this.DTRoster.ToShortDateString() + "'";
                        string val = LogIn.HR_Connection.GetSingleValue(str);
                        //MessageBox.Show(val);
                        if (!val.Equals("0") || val.Equals("") || val.Equals(null))
                        {
                            string sql2 = " UPDATE t00_01attendance_raw_data SET confirmed = '0' WHERE emp_id = '" + emp_id.ToString() + "' AND clock_in_date = '" + this.DTRoster.ToShortDateString() + "'";
                            string sql3 = " DELETE FROM t00_01attendance_transit WHERE emp_id = '" + emp_id.ToString() + "' AND clock_in_date = '" + this.DTRoster.ToShortDateString() + "'";
                            Console.Write(sql2);
                            Console.Write(sql3);

                            //if (MessageBox.Show("Are You Sure...?? you want to Reprocess the record for the this of " + itm.Text + "", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
                            Cls_Roster.Delete(trnxn, sql2);
                            Cls_Roster.Delete(trnxn, sql3);
                            ExecuteTrnxn("TRTSS", "TRSU");

                        }
                        else
                        {
                            MessageBox.Show(emp_id + "not found");

                        }
                        
                    }
                    catch (Exception ex)
                    {
                       
                        MessageBox.Show("Employee " + id+" Status not found");
                        
                    }
                }
                
               // MessageBox.Show(status+" successfully processed", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("You can't delete records for this date");
            }
        }

        private void btn_refsh_Click(object sender, EventArgs e)
        {
            this.Refresh();

        }
    }

       

       
}
    
  




    
