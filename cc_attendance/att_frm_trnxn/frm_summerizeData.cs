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
using cc_attendance.att_cls_trnxn;


namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_summerizeData : SSLib.Forms.FormDBMasterV02
    {
        private Cls_Summerize_Data clsSum = new Cls_Summerize_Data();
        private int lastWkngPosition = 0;
        private bool mbl_selall = true;

        public frm_summerizeData(): base(LogIn.HR_Connection)
        {
            InitializeComponent();
            this.MaximizeBox = false;
            base.btnNew.Visible = false;
            //base.btnPrint.Visible = false;
            base.btnConfirm.Visible = false;
            base.btnDelete.Visible = false;
            base.btnEdit.Visible = false;
            base.lst_masterlist.Hide();
        }

        protected override string GetListsqlstmt()
        {
            string sql = "select downl_id as 'Code',downl_date as 'Description' from t00_00download_hdr";
            return sql;
        }

        protected override void FillData()
        {
            if (cmb_cat.SelectedIndex != -1)
            {
                if (dtp_startDate.Value.Date <= dtp_endDate.Value.Date)
                {
                    string startDate = dtp_startDate.Value.Date.ToShortDateString();
                    string endDate = dtp_endDate.Value.Date.ToShortDateString();
                    fillDataGrid(startDate, endDate);
                }
                else
                {
                    MessageBox.Show("Selected duration is invalid.", "Invalid duration.",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvSumUser.DataSource = null;
                }
            }
            else
            {
                MessageBox.Show("Please Select a Job category.", "Invalid selection.",
                       MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void fillDataGrid(string satrtDate, string endDate)
        {
            if (dgvSumUser.DataSource != null && dgvSumUser.Rows.Count > 0)
            {
                lastWkngPosition = dgvSumUser.CurrentCell.RowIndex;
            }
            else
            {
                lastWkngPosition = 0;
            }
            string catid = ((Cls_JobCategory)cmb_cat.SelectedItem)._Code;
            DataTable dtEmpSum = clsSum.getEmployees(dtp_startDate.Value, dtp_endDate.Value, catid);
            // set the rest of the columns
            string sql = ""; string[] stat_des = new string[4]{"Not Ready", "Ready","Already Summarised","Conflict"};
            foreach (DataRow dr in dtEmpSum.Rows)
            {
               //Status Discription
                sql = "EXEC sp_recs_statcount_emp '" + dr["Employee Id"].ToString() + "','" + dtp_startDate.Value.ToShortDateString() + "','" + dtp_endDate.Value.ToShortDateString()
 + "','0'";
                Console.WriteLine(sql);
                dr["Unconfirmed"] = int.Parse("0" + LogIn.HR_Connection.GetSingleValue(sql));

                sql = "EXEC sp_recs_statcount_emp '" + dr["Employee Id"].ToString() + "','" + dtp_startDate.Value.ToShortDateString() + "','" + dtp_endDate.Value.ToShortDateString()
 + "','1'";
                dr["Num of Conf Records"] = int.Parse("0" + LogIn.HR_Connection.GetSingleValue(sql));

                sql = "EXEC sp_recs_statcount_emp '" + dr["Employee Id"].ToString() + "','" + dtp_startDate.Value.ToShortDateString() + "','" + dtp_endDate.Value.ToShortDateString()
 + "',''";
                 dr["Num of All Records"] = int.Parse("0" + LogIn.HR_Connection.GetSingleValue(sql));
                 sql = "EXEC sp_recs_statcount_emp '" + dr["Employee Id"].ToString() + "','" + dtp_startDate.Value.ToShortDateString() + "','" + dtp_endDate.Value.ToShortDateString()
+ "','2'";
                dr["Summarised"] = int.Parse("0" + LogIn.HR_Connection.GetSingleValue(sql));
               
               if(int.Parse(dr["Unconfirmed"].ToString())>0){dr["status"] = 0;}
               //else if(dr["Num of Conf Records"].ToString()!=dr["Num of All Records"].ToString())
               //{ dr["status"] = 0;  }//
               else if (dr["Num of Conf Records"].ToString() == dr["Num of All Records"].ToString())
               { dr["status"] = 1; }
               else if (int.Parse(dr["Summarised"].ToString()) == int.Parse(dr["Num of All Records"].ToString()))
               { dr["status"] = 2; } // already summarised
               else if (int.Parse(dr["Summarised"].ToString())>0 && int.Parse(dr["Summarised"].ToString()) < int.Parse(dr["Num of All Records"].ToString()))
               { dr["status"] = 3;} // conflict

               dr["Status Discription"] = stat_des[int.Parse(dr["status"].ToString())];
               //if (dr["status"].ToString() == "2") { dr.Delete(); }- will not show the summarised recs
            }

            dgvSumUser.DataSource = dtEmpSum;
            dgvSumUser.Sort(dgvSumUser.Columns["status"], ListSortDirection.Ascending);
            arrangeDataGrid();
            if (dtEmpSum.Rows.Count == 0) { MessageBox.Show("No records for this selection"); }
            else { base.btnSave.Enabled = true; }
            dtEmpSum.NewRow();
        }
            

        private void arrangeDataGrid()
        {
            dgvSumUser.Columns["select"].Width = 32;
            dgvSumUser.Columns["select"].HeaderText = "Sel";

            dgvSumUser.Columns["Employee Id"].Width = 100;
            dgvSumUser.Columns["Employee Id"].ReadOnly = true;

            dgvSumUser.Columns["Employee Name"].Width = 205;
            dgvSumUser.Columns["Employee Name"].ReadOnly = true;
            
            dgvSumUser.Columns["Num of Conf Records"].Width = 100;
            dgvSumUser.Columns["Num of Conf Records"].Visible = true;
            dgvSumUser.Columns["Num of Conf Records"].ReadOnly = true;

            dgvSumUser.Columns["Num of All Records"].Width = 100;
            dgvSumUser.Columns["Num of All Records"].Visible = true;
            dgvSumUser.Columns["Num of All Records"].ReadOnly = true;

            dgvSumUser.Columns["Total Attendance"].Width = 50;
            dgvSumUser.Columns["Total Attendance"].Visible = true;
            dgvSumUser.Columns["Total Attendance"].ReadOnly = true;


            dgvSumUser.Columns["Status"].Visible = true;
            dgvSumUser.Columns["Status"].ReadOnly = true;

            //dgvSumUser.Columns["Download Id"].Width = 130;
            //dgvSumUser.Columns["Download Id"].ReadOnly = true;
            //dgvSumUser.Columns["Download Id"].Visible = true;


            dgvSumUser.Columns["Status Discription"].Width = 130;
            dgvSumUser.Columns["Status Discription"].ReadOnly = true;
            dgvSumUser.Columns["Status Discription"].Visible = true;

           dgvSumUser.AllowUserToAddRows = false;
          for (int i = 0; i < dgvSumUser.Columns.Count; i++)
            {
                dgvSumUser.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgvSumUser.ColumnHeadersHeight = 100;
            if (lastWkngPosition > dgvSumUser.Rows.Count - 1)
            {
                lastWkngPosition = dgvSumUser.Rows.Count - 1;
            }
            if (dgvSumUser.Rows.Count > 0)
            {
                dgvSumUser.CurrentCell = dgvSumUser[0, lastWkngPosition];
            }
        }

       

        protected override void  Save(object sender, EventArgs e)
        {
            dgvSumUser.EndEdit();
            Boolean success = true;
            Boolean recSelected = false;
            int proRecs = 0;
            string msg = "";
            for (int i = 0; i < dgvSumUser.Rows.Count; i++)
            {
                if (dgvSumUser.Rows[i].Cells["select"] != null && (Boolean.Parse(dgvSumUser.Rows[i].Cells["select"].Value.ToString()) == true))
                {
                    Console.WriteLine((bool.Parse(dgvSumUser.Rows[i].Cells["select"].Value.ToString())).ToString());
                    if(dgvSumUser.Rows[i].Cells["Status"].Value.ToString() == "1")
                    {
                        string startDate =dtp_startDate.Value.Date.ToShortDateString();
                        string endDate =dtp_endDate.Value.Date.ToShortDateString();
                        success = success & (clsSum.update_rawdata(dgvSumUser.Rows[i].Cells["Employee Id"].Value.ToString().Trim(), out msg, startDate, endDate));
                        dgvSumUser.Rows[i].Cells["Status Discription"].Value = msg;
                        proRecs++;
                    }
                    recSelected = true;
                }
            }
            if (success & proRecs > 0)
            {
                MessageBox.Show("Records successfully summarized.", "Summerize records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FillData();
                arrangeDataGrid();
                btnCancel.Enabled = true;
            }
            else if(!success)
            {
                MessageBox.Show("Summarizing failures occured.\nCheck Status Discription for details.", "Summerize records",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnCancel.Enabled = false;
            }
            else if (recSelected & proRecs == 0)
            {
                MessageBox.Show("Selected records are in Already summerized or Not ready for this operation\n Please select records in Redy to summarize status.", "Invalid selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!recSelected)
            {
                MessageBox.Show("Please select records to summarize", "Invalid selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        protected override void Cancel(object sender, EventArgs e)
        {
            FillData();
        }

        private void btn_viewRec_Click(object sender, EventArgs e)
        {
            FillData();
        }

        private void frm_summerizeData_Load(object sender, EventArgs e)
        {
            cmb_cat.Items.Clear(); //cat_id cat_name
            Cls_JobCategory dd = new Cls_JobCategory(); 
            cmb_cat.Items.AddRange(Cls_JobCategory.Get_All_Category());
            cmb_cat.DisplayMember = "_Description";
            cmb_cat.ValueMember = "_Code";

        }

        private void selall_Click(object sender, EventArgs e)
        {
            if (dgvSumUser.DataSource != null)
            {
                 DataTable dgt = (DataTable)dgvSumUser.DataSource;
                 for (int i = 0; i < dgt.Rows.Count; i++)
                {
                    if (dgvSumUser.Rows[i].Cells["status"].Value.ToString() == "1")
                    { dgvSumUser.Rows[i].Cells["select"].Value = mbl_selall; }
                    else { dgvSumUser.Rows[i].Cells["select"].Value = false; }
                }
                if (mbl_selall)
                {
                    selall.Text = "De-select all";
                    mbl_selall = false;
                }
                else
                {
                    selall.Text = "Select All";
                    mbl_selall = true;
                }
            }
        }

        
    }
}