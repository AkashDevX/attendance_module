using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using cc_attendance;
using cc_attendance.att_cls_trnxn;
using SSLib;
using SSLib.Classes;
namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_confm_att_bysel : Form
    {
        private string[] mary_sel ;
        private bool mbl_selall = false;
        private int mint_selidx = 0;
        private DBTransaction dtrnxn = new DBTransaction(LogIn.HR_Connection);

        public frm_confm_att_bysel()
        {
            InitializeComponent();
        }
        private void init()
        {
            load_selection();
            dtp_from.Value = DateTime.Today;
            dtp_from.Value = Cls_Attendance_record.get_earliest_unconfirmed();
            dtp_to.Value = Cls_Attendance_record.get_last_unconfirmed();
        }
        private void load_selection()
        {

            cmb_srchfr.Items.Clear();
             mary_sel = new string[3] {  "dept_id", "emp_id", "cat_id" } ;
            cmb_srchfr.Items.Add("Departments");
            cmb_srchfr.Items.Add("Employees");
            cmb_srchfr.Items.Add("Job Categories");
            cmb_srchfr.SelectedIndex = -1;
        }

        private void frm_confm_att_bysel_Load(object sender, EventArgs e)
        {
            init();
        }

        private void cmb_srchfr_SelectedIndexChanged(object sender, EventArgs e)
        {
            btn_search_Click(sender, e);
        }
        private void load_data_togrid()
        {   string sql = "EXEC sp_att_conf_select '" + dtp_from.Value.ToShortDateString() + "', '" + dtp_to.Value.ToShortDateString() + "', '" + mary_sel[cmb_srchfr.SelectedIndex] + "'";
            Console.WriteLine(sql);
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            //
            Console.WriteLine(dt.Rows.Count.ToString());
            //
            dt.Columns.Add("Select", typeof(bool));
            dt.Columns["Select"].SetOrdinal(0);
            dt.Columns.Add("Comments", typeof(string));
            dt.Columns["Comments"].SetOrdinal(4);
            dgv_down.DataSource = dt;

            dgv_down.Columns["code"].ReadOnly       = true;
            dgv_down.Columns["fld_des"].ReadOnly    = true;
            dgv_down.Columns["records"].ReadOnly    = true;

            dgv_down.Columns["Select"].Width = 50; 
            dgv_down.Columns["records"].Width   = 50;
            dgv_down.Columns["Comments"].Width  = 200;

            for (short i = 0; i < dgv_down.RowCount; i++)
            {
                dgv_down.Rows[i].Cells["Select"].Value = false;
                dgv_down.Rows[i].Cells["Comments"].Value = "";
            }
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No records identified for your selection");
            }
        }
        private void btn_search_Click(object sender, EventArgs e)
        {
            mint_selidx = cmb_srchfr.SelectedIndex;
            if (cmb_srchfr.SelectedIndex != -1)
            {
                load_data_togrid();
                mbl_selall = false;
            }
        }
        
        private void btn_selall_Click(object sender, EventArgs e)
        {
            if (mbl_selall)
            {
                btn_selall.Text = "&Select All";
                mbl_selall = false;
            }
            else
            {
                mbl_selall = true;
                btn_selall.Text = "&Unselect All";
            }
            int rows = dgv_down.RowCount;
            for (int i = 0; i < rows; i++)
            {
                dgv_down.Rows[i].Cells["Select"].Value = mbl_selall;
            }
        }
        private void btn_confirm_Click(object sender, EventArgs e)
        {
            string sql = "";
            if (mint_selidx >= 0)
            {
                // disable all the fields
                enable_selections(false);
                int rows = dgv_down.RowCount; bool mbl_error = false;
                for (int i = 0; i < rows; i++)
                {
                    if(dgv_down.Rows[i].Cells["Select"].Value.ToString().Trim().Length > 0 && 
                            dgv_down.Rows[i].Cells["Select"].Value.ToString() == "True" )
                    {
                        // get the update statement for each selected record
                        sql = "EXEC sp_att_conf_update'" + dtp_from.Value.ToShortDateString() + "', '" + dtp_to.Value.ToShortDateString() + "', '" + mary_sel[mint_selidx] + "','" + dgv_down.Rows[i].Cells["code"].Value.ToString() + "'";
                        Console.WriteLine(sql);
                        dtrnxn.addSqlstmt(sql);
                        mbl_error = execute_trn(i);
                    }
                }
                if (mbl_error)
                {
                    cls_Error.ErrorMrssageBox("TRNCS", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, "Failed for some selections");
                }
                else
                {
                    cls_Error.ErrorMrssageBox("PRSU", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                    btn_search_Click(sender, e);
                }
                enable_selections(true);
            }
        }
        private bool execute_trn(int i)
        {
            bool mbl_error = false;
            if (dtrnxn.executeTrnxn())
            {
                dgv_down.Rows[i].Cells["Comments"].Value = "Confirmed";
            }
            else
            {
                mbl_error = true;
                dgv_down.Rows[i].Cells["Comments"].Value = "Failed " + dtrnxn.TrnxnError;
            }
            return mbl_error;
        }

        private void enable_selections(bool enablesel)
        {
            dtp_from.Enabled    = enablesel;
            dtp_to.Enabled      = enablesel;
            cmb_srchfr.Enabled  = enablesel;
            btn_confirm.Enabled = enablesel;
            btn_reset.Enabled   = enablesel;
            btn_exit.Enabled    = enablesel;
            btn_search.Enabled  = enablesel;
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}