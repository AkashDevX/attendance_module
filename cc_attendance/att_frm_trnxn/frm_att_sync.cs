using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;


namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_att_sync : Form
    {
        private DBConnection mbltin;
        private DBTransaction mblt_trnxn;
        private DBTransaction mhr_tr = new DBTransaction(LogIn.HR_Connection);
        public DBConnection BuiltInCon { get { return mbltin; } set { mbltin = value; } }
        public frm_att_sync()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            cmb_sync.Items.Add("Departments");
            cmb_sync.Items.Add("Employees");
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (cmb_sync.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the data to synchronize", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                btn_exit.Enabled = false;
                btn_ok.Enabled = false;
                mblt_trnxn = new DBTransaction(BuiltInCon);
                switch (cmb_sync.SelectedItem.ToString())
                {
                    case "Departments":
                        sync_depts();
                        break;
                    case "Employees":
                        sync_employees();
                        break;
                }
                btn_exit.Enabled = true;
                btn_ok.Enabled = true;
            }
       }
        private void sync_depts()
        {
            string sql = "SELECT * FROM Depart WHERE synchd = '0'";
            DataTable dt = BuiltInCon.GetDataTable(sql); // get the table from the built in db
            if (dt.Rows.Count > 0)
            {
                bool sel = false;
                foreach (DataRow dr in dt.Rows)
                {
                    sql = "SELECT * FROM m00_01dept WHERE dept_id ='" + dr["depart_id"].ToString() + "'";
                    DataRow drh = LogIn.HR_Connection.GetSingleRow(sql);
                    if (drh == null)
                    {
                        sel = true;
                        sql = "SELECT dept_name FROM m00_01dept WHERE LOWER(dept_name) ='" + dr["depart_name"].ToString().ToLower() + "'";
                        string m_dpnm = LogIn.HR_Connection.GetSingleValue(sql);
                        if (m_dpnm == null || m_dpnm.Trim().Length == 0)
                        {
                            sql = "INSERT INTO m00_01dept (dept_id,dept_name,comp_id,active_dept)" +
                                    " VALUES ('" + dr["depart_id"].ToString() + "','" + dr["depart_name"].ToString() +
                                    "','DEFCOM','1')";
                        }
                        else
                        {
                            sql = "INSERT INTO m00_01dept (dept_id,dept_name,comp_id,active_dept)" +
                                  " VALUES ('" + dr["depart_id"].ToString() + "','" + dr["depart_name"].ToString() + "-01" +
                                  "','DEFCOM','1')";
                        }
                        mhr_tr.addSqlstmt(sql);
                    }
                    sql = "UPDATE Depart SET synchd = '1' WHERE depart_id='" + dr["depart_id"].ToString() + "'";
                    mblt_trnxn.addSqlstmt(sql);

                }
                if (sel)
                {
                    execute();
                }
                else
                {
                    if (mblt_trnxn.executeTrnxn())
                    {
                        MessageBox.Show("No Synchronization required\nAll Department Details up-to-date");
                    }
                }
            }
            else
            {
                MessageBox.Show("No Synchronization required\nAll Department Details up-to-date"); 
            }
        }
        private void sync_employees()
        {
            string sql = "SELECT * FROM Employee WHERE synchd = '0'";
            DataTable dt = BuiltInCon.GetDataTable(sql); // get the table from the built in db
            if (dt.Rows.Count > 0)
            {
                bool sel = false;
                foreach (DataRow dr in dt.Rows)
                {
                    sql = "SELECT * FROM m01_00employee WHERE emp_id ='" + dr["emp_id"].ToString() + "'";
                    DataRow drh = LogIn.HR_Connection.GetSingleRow(sql);
                    if (drh == null)
                    {
                        // check with the card id.
                        sql = "SELECT * FROM m01_00employee WHERE emp_id ='" + dr["card_id"].ToString() + "'";
                        DataRow drh2 = LogIn.HR_Connection.GetSingleRow(sql);
                        // if not found set the card id as the employee id
                        // if found ignore
                        if (drh2 == null)
                        {
                            sel = true;
                            sql = "SELECT emp_name FROM m01_00employee WHERE LOWER(emp_name) ='" + dr["emp_name"].ToString().ToLower() + "'";
                            string m_dpnm = LogIn.HR_Connection.GetSingleValue(sql);
                            if (m_dpnm == null || m_dpnm.Trim().Length == 0)
                            {
                                sql = "INSERT INTO m01_00employee (emp_id,dept_id,emp_name,active)" +
                                        " VALUES ('" + dr["card_id"].ToString().Trim() + "','" + dr["depart_id"].ToString() + "','" + dr["emp_name"].ToString() +
                                        "','1')";
                            }
                            else
                            {
                                sql = "INSERT INTO m01_00employee (emp_id,dept_id,emp_name,active)" +
                                      " VALUES ('" + dr["card_id"].ToString().Trim() + "','" + dr["depart_id"].ToString() + "','" + dr["emp_name"].ToString() + "-01" +
                                      "','1')";
                            }
                            mhr_tr.addSqlstmt(sql);
                        }
                    }
                    else
                    {
                        // replace with the card id
                        sel = true;
                        sql = "UPDATE m01_00employee SET emp_id = '" + dr["card_id"].ToString().Trim() + "' WHERE emp_id ='" + dr["emp_id"].ToString() + "'";
                        mhr_tr.addSqlstmt(sql);
                    }
                    sql = "UPDATE Employee SET synchd = '1' WHERE emp_id='" + dr["emp_id"].ToString() + "'";
                    mblt_trnxn.addSqlstmt(sql);

                }
                if (sel)
                {
                    execute();
                }
                else
                {
                    if (mblt_trnxn.executeTrnxn())
                    {
                        MessageBox.Show("No Synchronization required\nAll Employee Details up-to-date");
                    }
                }
            }
            else
            {
                MessageBox.Show("No Synchronization required\nAll Employee Details up-to-date"); 

            }
        }
        private void execute()
        {
            if (mhr_tr.executeTrnxn())
            {
               mblt_trnxn.executeTrnxn();
               MessageBox.Show("Synchrozation completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Errors encountered.\nProcess abandoned!\n"+mhr_tr.TrnxnError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void update_builtdb()
        {
            mblt_trnxn.executeTrnxn();
        }
    }
}