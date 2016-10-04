using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_trnxn;

namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_conferm_Att_data : Form
    {
        DBConnection dbcon;
        string sql = "";

        public frm_conferm_Att_data()
        {
            InitializeComponent();
            this.MaximizeBox = false;

            dbcon = LogIn.HR_Connection;
        }
        private void frm_conferm_Att_data_Load(object sender, EventArgs e)
        {
            sql = "Select DISTINCT hdr.downl_id as 'Download ID',hdr.downl_date as 'Download Date',hdr.downl_time as 'Download Time',hdr.mac_id as 'Description'" +
                 " from t00_00download_hdr  hdr INNER JOIN t00_01attendance_raw_data rdata ON "+
                 " rdata.downl_id = hdr.downl_id AND rdata.confirmed IN ('0','1')" +
                 " ORDER BY hdr.downl_date, hdr.downl_id";
            Console.WriteLine(sql);
            this.fillDataGrid();
        }
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private void btn_reset_Click(object sender, EventArgs e)
        {
            txt_downrom.Clear();
            txt_downto.Clear();
            for (short i = 0; i < dgv_down.RowCount; i++)
            {
                dgv_down.Rows[i].Cells[0].Value = false;
            }
        }
        private void btn_con_Click(object sender, EventArgs e)
        {
            bool mbl_error = false;
            DBTransaction dtrnxn = new DBTransaction(LogIn.HR_Connection);
            for (short i = 0; i < dgv_down.RowCount; i++)
            {
                if (!mbl_error)
                {
                    #region continue to process
                    if (dgv_down.Rows[i].Cells[4].Value.ToString() != "")
                    { 
                        dgv_down.Rows[i].Cells[0].Value = false;
                        mbl_error = true;
                        cls_Error.ErrorMrssageBox("PRUS", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, "Data in row "+(i+1).ToString()+ " not ready for confirmation");
                        break;

                    }
                    try
                    {
                        
                        if (dgv_down.Rows[i].Cells[0].Value.ToString().Trim().Length > 0 && 
                            dgv_down.Rows[i].Cells[0].Value.ToString() == "True"  )
                        {
                            if (dgv_down.Rows[i].Cells[4].Value.ToString().Length == 0)
                            {
                                // why not update the full set atonce?
                                sql = "UPDATE t00_01attendance_raw_data SET confirmed = '2' WHERE " +
                                      " downl_id='" + dgv_down.Rows[i].Cells[1].Value.ToString() + "'" +
                                      " AND confirmed = '1'";
                                dtrnxn.addSqlstmt(sql);
                                dgv_down.Rows[i].Cells[4].Value = "Confirmed";
                            }
                            else
                            {
                                mbl_error = true;
                                cls_Error.ErrorMrssageBox("PRUS", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, "Data not ready for confirmation");
                            }
                        }

                    }
                    catch (Exception ee)
                    {
                        mbl_error = true;
                        cls_Error.ErrorMrssageBox("PRUS", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection,ee.Message);
                    }
                    #endregion 
                }
                else { break; }
            }
            if (!mbl_error)
            {
                if (dtrnxn.executeTrnxn())
                {
                    cls_Error.ErrorMrssageBox("PRSU", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                }
                else
                {
                    cls_Error.ErrorMrssageBox("TRNCS", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection,dtrnxn.TrnxnError);
                }
            }
        }
        private void btn_search_Click(object sender, EventArgs e)
        {
            sql = "Select DISTINCT hdr.downl_id as 'Download ID',hdr.downl_date as 'Download Date',hdr.downl_time as 'Download Time',hdr.mac_id as 'Description'" +
                  " from t00_00download_hdr  hdr INNER JOIN t00_01attendance_raw_data rdata ON " +
                  " rdata.downl_id = hdr.downl_id AND rdata.confirmed IN ('0','1')" +
                  " WHERE hdr.downl_date>=convert( datetime,'" + dtp_from.Value + "',102)" +
                  " AND hdr.downl_date<=convert( datetime,'" + dtp_to.Value + "',102)" +
                  " ORDER BY hdr.downl_date, hdr.downl_id"; 

            Console.WriteLine(sql);
            this.fillDataGrid();
        }
        private void txt_downto_TextChanged(object sender, EventArgs e)
        {
            txt_downrom.Text = txt_downrom.Text == "" ? "1" : txt_downrom.Text;
            txt_downto.Text = txt_downto.Text == "" ? "0" : txt_downto.Text;
            int start = int.Parse(txt_downrom.Text)-1;
            int end = int.Parse(txt_downto.Text);
            start =start < 0 ? 0 : start;
            for (int i = start; i < end && i < dgv_down.RowCount; i++)
            {
                dgv_down.Rows[i].Cells[0].Value = true;
            }
        }
        private void fillDataGrid()
        {
            DataTable dt = dbcon.GetDataTable(sql);
            dt.Columns.Add("Select", typeof(bool));
            dt.Columns["Select"].SetOrdinal(0);
            dgv_down.DataSource = dt;
            dgv_down.Columns[1].ReadOnly = true;
            dgv_down.Columns[2].ReadOnly = true;
            dgv_down.Columns[3].ReadOnly = true;
            for (short i = 0; i < dgv_down.RowCount; i++)
            {
                dgv_down.Rows[i].Cells["Select"].Value = false;
                dgv_down.Rows[i].Cells[4].Value = "";
                string down_id = dgv_down.Rows[i].Cells[1].Value.ToString();
                sql = "select TOP 1 emp_id from t00_01attendance_transit where downl_id='" + down_id + "' and abnormality is NOT NULL and abnormality <>''";
                if (dbcon.GetDataTable(sql).Rows.Count> 0)
                {
                    dgv_down.Rows[i].Cells[0].ReadOnly = true;
                    dgv_down.Rows[i].Cells[4].Value = "Abnormalities Exist";
                }
            }
        }
    }
}