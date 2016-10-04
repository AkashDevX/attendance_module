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
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;
using cc_attendance.att_cls_trnxn;



namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_ConfMltDownData : SSLib.Forms.FormDBMasterV02
    {
        private DataSet dsMltClk = null;
        private Cls_ConfMltDownData mltClkRec = null;
        private int numSelectedRows =0;
        private int selectedRow = 0;
        private string mstr_active_button = "";
        private int lastPosition = 0;
        private bool reload = false;
        private bool mbl_selall = true;
        

        public frm_ConfMltDownData(): base(LogIn.HR_Connection)
        {
            InitializeComponent();
            base.lst_masterlist.Hide();
            mltClkRec = new Cls_ConfMltDownData();
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            btnConfirm.Visible = false;
            btnSave.Enabled = false;
        }

        protected override string GetListsqlstmt()
        {
            string sql = "select emp.emp_id as 'Code',emp.emp_name as 'Description' "
                        + "from t00_01_multi_clockins mlt,m01_00employee emp "
                        + "where mlt.emp_id = emp.emp_id and confirmed in ('0','1')"
                        + "group by emp.emp_id,emp.emp_name ORDER BY emp.emp_id";
            return sql;
        }

        protected override void FillData()
        {

            Boolean notSaved = false;
            mbl_selall = true;
            selall.Text = "Select All";


            string empid = ""; string empName = "";
            
               notSaved = mltClkRec.unSavedModifications();
               DialogResult resp = DialogResult.No;
               if (notSaved)
               {
                   resp= MessageBox.Show("You have unsaved data in the current table.\nDo you want to save modifications.\n if yes, click yes.", "Unsaved Modifications", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
               }
               if (resp == DialogResult.No)
               {
                   if ((lst_masterlist.SelectedIndex != -1))
                   {
                       empid = ((MasterList)lst_masterlist.SelectedItem).ListCode.ToString().Trim();
                       empName = ((MasterList)lst_masterlist.SelectedItem).ListDescription.ToString().Trim();
                   }
                   else if (lst_masterlist.SelectedItems.Count == 0)
                   {
                       if (reload)
                       {
                           reload = false;
                           empid = lblId.Text;
                           empName = cls_employee.Get_EmployeeByID(empid)._Description;
                       }
                       else
                       {
                           dgvMltClock.DataSource = null; empid = ""; empName = "";
                           //lblId.Text = "";
                           //lblName.Text = "";
                       }
                   }
                   if (empid != "")
                   {
                       fillDataGrid(empid);
                       lblId.Text = empid;
                       lblName.Text = empName;
                   }
               }
               else
               {
                   btnSave.Enabled = true;
               }
               ((DataTable)dgvMltClock.DataSource).AcceptChanges();
            //}
        }

        private void fillDataGrid(string empid)
        {
            if (dgvMltClock.DataSource != null && dgvMltClock.Rows.Count>0)
            {
                lastPosition = dgvMltClock.CurrentCell.RowIndex;
            }
            else
            {
                lastPosition = 0;
            }
            dsMltClk = mltClkRec.getMultipleClockRec(empid, dtStart.Value.ToShortDateString(), dtEnd.Value.ToShortDateString());
            dgvMltClock.DataSource = dsMltClk.Tables[0];
            int numR = dgvMltClock.Rows.Count;
            for (int i = 0; i < numR; i++)
            {
                dgvMltClock.Rows[i].Cells["select"].Value = false;
            }
            if (dgvMltClock.Rows.Count == 0)
            {
                lblId.Text = "";
                lblName.Text = "";
            }
            else if (dgvMltClock.Rows.Count > 0)
            {
                //lblId.Text = dgvMltClock.Rows[0].Cells["Employee Name"].Value.ToString();
                //lblName.Text = dgvMltClock.Rows[0].Cells["Employee Id"].Value.ToString();
            }
            arrangeDataGrid();
            ((DataTable)dgvMltClock.DataSource).AcceptChanges();
            txt_intime.ReadOnly = true;
            txt_outtime.ReadOnly = true;
            dtp_indate.Enabled = false;
            dtp_out.Enabled = false;
            arrangeDataGrid();
        }

        private Boolean getCurrentRows()
        {
            dgvMltClock.EndEdit();
            numSelectedRows = 0;
            if (dgvMltClock.DataSource != null)
            {
                int numRows = dgvMltClock.Rows.Count;
                if (numRows > 0)
                {
                    for (int i = 0; i < numRows; i++)
                    {
                        if (Boolean.Parse(dgvMltClock.Rows[i].Cells["select"].Value.ToString()) == true)
                        {
                            numSelectedRows++;
                            selectedRow = i; 
                        }
                    }
                }
            }
            return (numSelectedRows>0);
        }

        private void arrangeDataGrid()
        {

            
            dgvMltClock.Columns[0].Width = 32; // select
            dgvMltClock.Columns[1].Width = 100; // emp id
            dgvMltClock.Columns[2].Width = 75;
            dgvMltClock.Columns[3].Width = 50;
            dgvMltClock.Columns[4].Width = 50;
            dgvMltClock.Columns[5].Width = 75;
            dgvMltClock.Columns[10].Width = 75;
            //dgvMltClock.Columns[15].Width = 75;
            dgvMltClock.ColumnHeadersHeight = 32;
            dgvMltClock.Columns[0].HeaderText = "";
        //    dgvMltClock.Columns[1].Visible = false;
        //    //dgvMltClock.Columns[2].Visible = false;
            dgvMltClock.Columns[7].Visible = false;
            //dgvMltClock.Columns[8].Visible = false;
            dgvMltClock.Columns[9].Visible = false;
        //    dgvMltClock.Columns[11].Visible = true;
            dgvMltClock.Columns[12].Visible = false;
            dgvMltClock.Columns[13].Visible = true;
            dgvMltClock.AllowUserToAddRows = false;
            for (int i = 0; i < dgvMltClock.Columns.Count; i++)
            {
                dgvMltClock.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                if (i > 0)
                {
                    dgvMltClock.Columns[i].ReadOnly = true;
                }
            }
            if (lastPosition > dgvMltClock.Rows.Count - 1)
            {
                lastPosition = dgvMltClock.Rows.Count - 1;
            }
            if (dgvMltClock.Rows.Count > 0)
            {
                dgvMltClock.CurrentCell = dgvMltClock[0, lastPosition];
            } 
        }


        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string error_string=""; string error_code="";
            if (validateTime(out error_string,out error_code) == true)
            {
                DataTable dt = (DataTable)dgvMltClock.DataSource;
                int mstr_current_row = selectedRow;
                // start shifting from the last row to the selected row.
                int cur_row = dt.Rows.Count - 1;
                if (mstr_active_button == "ch_out")
                {
                    #region ch_out
                    dt.Rows[mstr_current_row]["Out Date"] = dtp_out.Value;
                    dt.Rows[mstr_current_row]["Out Time"] = txt_outtime.Text;
                    dt.Rows[mstr_current_row]["Confirmed"] = 0;
                    dt.Rows[mstr_current_row]["select"] = false;
                    mstr_active_button = "";
                    #endregion
                }
                else if (mstr_active_button == "ch_in")
                {
                    #region ch_in
                    dt.Rows[mstr_current_row]["In Date"] = dtp_indate.Value;
                    dt.Rows[mstr_current_row]["In Time"] = txt_intime.Text;
                    dt.Rows[mstr_current_row]["Confirmed"] = 0;
                    dt.Rows[mstr_current_row]["select"] = false;
                    mstr_active_button = "";
                    #endregion
                }
                else if (mstr_active_button == "ins_out" || mstr_active_button == "ins_in")
                {
                    if (dt.Rows[cur_row]["Out Date"].ToString() != "")
                    {

                        // then add a row to the data table and move the contents of the last row to the new one
                        dt.Rows.Add(dt.NewRow());
                        dt.Rows[cur_row + 1]["Employee Id"] = dt.Rows[cur_row]["Employee Id"].ToString();
                        dt.Rows[cur_row + 1]["In Date"] = dt.Rows[cur_row]["In Date"].ToString();
                        dt.Rows[cur_row + 1]["In Time"] = dt.Rows[cur_row]["In Time"].ToString();
                        dt.Rows[cur_row + 1]["Out Time"] = dt.Rows[cur_row]["Out Time"].ToString();
                        dt.Rows[cur_row + 1]["Out Date"] = dt.Rows[cur_row]["Out Date"].ToString();
                        dt.Rows[cur_row + 1]["Department"] = dt.Rows[cur_row]["Department"].ToString();
                        dt.Rows[cur_row + 1]["Confirmed"] = dt.Rows[cur_row]["Confirmed"].ToString();
                        dt.Rows[cur_row + 1]["Download Id"] = dt.Rows[cur_row]["Download Id"].ToString();
                        dt.Rows[cur_row + 1]["Work Rule"] = dt.Rows[cur_row]["Work Rule"].ToString();
                        dt.Rows[cur_row + 1]["Record Sequence"] = dt.Rows[cur_row]["Record Sequence"].ToString();
                        dt.Rows[cur_row + 1]["Row Number"] = dt.Rows[cur_row]["Row Number"].ToString();
                        dt.Rows[cur_row + 1]["Work Rule Status"] = dt.Rows[cur_row]["Work Rule Status"].ToString();
                        dt.Rows[cur_row + 1]["Hours For Shift"] = dt.Rows[cur_row]["Hours For Shift"].ToString();
                        dt.Rows[cur_row + 1]["select"] = false;
                        dt.Rows[cur_row + 1]["Confirmed"] = 0;

                        
                    }
                    // now move in of current  to out of current, and out of pre to in of current

                    while (cur_row > mstr_current_row)
                    {
                        dt.Rows[cur_row]["Out Date"] = DateTime.Parse(dt.Rows[cur_row]["In Date"].ToString());
                        dt.Rows[cur_row]["Out Time"] = dt.Rows[cur_row]["In Time"].ToString();

                        if (dt.Rows[cur_row - 1]["Out Date"].ToString() != "")
                        {
                            dt.Rows[cur_row]["In Date"] = DateTime.Parse(dt.Rows[cur_row - 1]["Out Date"].ToString());
                            dt.Rows[cur_row]["In Time"] = dt.Rows[cur_row - 1]["Out Time"].ToString();
                        }
                        else
                        {
                            dt.Rows[cur_row]["In Date"] = DateTime.Parse(dt.Rows[cur_row-1]["In Date"].ToString());
                            dt.Rows[cur_row]["In Time"] = dt.Rows[cur_row-1]["In Time"].ToString();
                        }
                        dt.Rows[cur_row]["Confirmed"] = 0;

                        cur_row--;
                    }
                    //now insert the new clock out time into the current row
                    if (cur_row == mstr_current_row)
                    {
                        if (mstr_active_button == "ins_out")
                        {
                            dt.Rows[cur_row]["Out Date"] = dtp_out.Value;
                            dt.Rows[cur_row]["Out Time"] = txt_outtime.Text;
                            dt.Rows[cur_row]["Confirmed"] = 0;
                            mstr_active_button = "";
                        }
                        else
                        {
                            dt.Rows[cur_row]["Out Date"] = DateTime.Parse(dt.Rows[cur_row]["In Date"].ToString());
                            dt.Rows[cur_row]["Out Time"] = dt.Rows[cur_row]["In Time"].ToString();

                            dt.Rows[cur_row]["In Date"] = dtp_indate.Value;
                            dt.Rows[cur_row]["In Time"] = txt_intime.Text;
                            dt.Rows[cur_row]["Confirmed"] = 0;
                            mstr_active_button = "";
                        }
                    }
                }
                mltClkRec.acceptChanges(dt.Rows[cur_row]["Employee Id"].ToString());
                FillData();

                dtp_indate.Enabled = false;
                txt_intime.ReadOnly = true;

                dtp_out.Enabled = false;
                txt_outtime.ReadOnly = true;

                UnlockFields(true);
                this.Saved = true;
                this.ClearForm();
                this.toolBar1.Enabled = true;
                SetModes(false, "", false, false);
                
           }
            else
            {
                cls_Error.ErrorMrssageBox(error_code, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, error_string);

                btnSave.Enabled = true;
                
                if (mstr_active_button == "ins_out" || mstr_active_button == "ch_out")
                {
                  txt_outtime.Select();
                }
                else if (mstr_active_button == "ins_in" || mstr_active_button == "ch_in")
                {
                      txt_intime.Select();
                }
            }
            btnCancel.Enabled = true;
            btnExit.Enabled = true;
        }

        private void btn_ins_in_Click(object sender, EventArgs e)
        {
            if (getCurrentRows() && numSelectedRows == 1)
            {
                if (selectedRow != dgvMltClock.Rows.Count - 1)
                {
                    dtp_out.Enabled = false;
                    txt_outtime.ReadOnly = true;
                    dtp_indate.Enabled = true;
                    txt_intime.ReadOnly = false;
                    btnSave.Enabled = true;
                    syncTimesToRow(selectedRow);
                    mstr_active_button = "ins_in";
                }
                 
                else
                {
                    MessageBox.Show("This operation is not valid for last row.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select only a single record to for this operation.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ins_out_Click(object sender, EventArgs e)
        {
            if (getCurrentRows() && numSelectedRows == 1 )
            {
                if (selectedRow != dgvMltClock.Rows.Count - 1)
                {
                    dtp_indate.Enabled = false;
                    txt_intime.ReadOnly = true;
                    dtp_out.Enabled = true;
                    txt_outtime.ReadOnly = false;
                    btnSave.Enabled = true;
                    syncTimesToRow(selectedRow);
                    mstr_active_button = "ins_out";
                }
                else
                {
                    MessageBox.Show("This operation is not valid for last row.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select only a single record to for this operation.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ch_in_Click(object sender, EventArgs e)
        {
            if (getCurrentRows() && numSelectedRows == 1)
            {
                dtp_out.Enabled = false;
                txt_outtime.ReadOnly = true;
                dtp_indate.Enabled = true;
                txt_intime.ReadOnly = false;
                btnSave.Enabled = true;
                syncTimesToRow(selectedRow);
                mstr_active_button = "ch_in";
            }
            else
            {
                MessageBox.Show("Please select only a single record to for this operation.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ch_out_Click(object sender, EventArgs e)
        {
            if (getCurrentRows() && numSelectedRows == 1)
            {
                dtp_indate.Enabled = false;
                txt_intime.ReadOnly = true;
                dtp_out.Enabled = true;
                txt_outtime.ReadOnly = false;
                btnSave.Enabled = true;
                syncTimesToRow(selectedRow);
                mstr_active_button = "ch_out";
            }
            else
            {
                MessageBox.Show("Please select only a single record to for this operation.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_rem_Click(object sender, EventArgs e)
        {
            if (getCurrentRows())
            {
                    DialogResult confirm = MessageBox.Show("Selected record(s) will be permanantly deleted from the database. \nDo you wish to continue?",
                       "Delete Record Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
                    if (DialogResult.Yes == confirm)
                    {
                        // delete only the unconfirmed records
                        DataTable dt = (DataTable)dgvMltClock.DataSource;
                        DataRow[] selRows; bool selok = true;
                        selRows = new DataRow[numSelectedRows];
                        int count = 0;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (Boolean.Parse(dgvMltClock.Rows[i].Cells["select"].Value.ToString()) == true )
                            {
                                if (dgvMltClock.Rows[i].Cells["Confirmed"].Value.ToString() == "0")
                                {
                                    selRows[count] = dt.Rows[i];
                                    count++;
                                }
                                else { selok = false;  break;}
                            }
                        }
                        if (selok)
                        {
                            for (int i = 0; i < selRows.Length; i++)
                            {
                                mltClkRec.deleteRows(int.Parse(selRows[i]["Row Number"].ToString()), selRows[i]["Employee Id"].ToString());
                            }
                            FillData();
                        }
                        else
                        {
                            MessageBox.Show("Please select only unconfirmed records to remove", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }



                    }
                
            }
            else
            {
                MessageBox.Show("Please select one or more records to remove", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void syncTimesToRow(int rowNum)
        {
            DataTable dt = (DataTable)dgvMltClock.DataSource;
            dtp_indate.Value = DateTime.Parse(dt.Rows[rowNum]["In Date"].ToString());
            txt_intime.Text = dt.Rows[rowNum]["In Time"].ToString();

            if (dt.Rows[rowNum]["Out Date"].ToString() != "")
            {
                dtp_out.Value = DateTime.Parse(dt.Rows[rowNum]["Out Date"].ToString());
                txt_outtime.Text = dt.Rows[rowNum]["Out Time"].ToString();
            }
            else
            {
                dtp_out.Value = DateTime.Parse(dt.Rows[rowNum]["In Date"].ToString());
                txt_outtime.Text = dt.Rows[rowNum]["In Time"].ToString();
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (getCurrentRows() && numSelectedRows > 0)
            {
                DataRow[] selRows; bool selok = true;
                selRows = new DataRow[numSelectedRows];
                DataTable dt = (DataTable)dgvMltClock.DataSource;
                int count = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (Boolean.Parse(dgvMltClock.Rows[i].Cells["select"].Value.ToString()) == true)
                    {
                        if (decimal.Parse(dgvMltClock.Rows[i].Cells["Hours For Shift"].Value.ToString()) >= 0)
                        {
                            selRows[count] = dt.Rows[i];
                            count++;
                        }
                        else { selok = false; break; }
                    }
                }
                if (selok)
                {
                    if (mltClkRec.confirmRecord(selRows))
                    {
                        MessageBox.Show("The selected record(s) were confirmed successfully", "Record Confirmation",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FillData();
                    }
                    else
                    {
                        MessageBox.Show("Records could not be confirmed", "Operation Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Selected records carried negative hours\n Pls recheck your selection", "Opertion Aborted",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select recods to accept", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void txt_outtime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ":") { cls_Events.AllowNumbers(e); }

        }

        private void txt_intime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ":") { cls_Events.AllowNumbers(e); }

        }

        private Boolean validateTime(out string error_string, out string error_code)
        {
            //Boolean valid = false;
            error_code = "INDET"; error_string = "";
            
            bool valid = true;
            for (int i = 0; i < 3; i++)
            {
                switch (i)
                {
                    case 0:
                        valid = Cls_attn_utility_methods.valid_time_format(txt_intime.Text, out error_code, out error_string);
                        error_string += "\nPlease check the in time";
                        if (valid)
                        {
                            txt_intime.Text = Cls_attn_utility_methods.re_format_time(txt_intime.Text);
                        }
                        break;
                    case 1:
                        valid = Cls_attn_utility_methods.valid_time_format(txt_outtime.Text, out error_code, out error_string);
                        error_string += "\nPlease check the out time";
                        if (valid)
                        {
                            txt_outtime.Text=Cls_attn_utility_methods.re_format_time(txt_outtime.Text);
                        }
                        break;
                    case 2:
                        DateTime indt = dtp_indate.Value.Add(Cls_attn_utility_methods.spanduration(txt_intime.Text));
                        DateTime outdt = dtp_out.Value.Add(Cls_attn_utility_methods.spanduration(txt_outtime.Text));
                        valid = indt < outdt;
                        error_string = "Clock out details are earlier than the clock in details";
                        break;

                }
                if (!valid) { break; }
            }
            return valid;
        }

        protected override void Cancel(object sender, EventArgs e)
        {
           Boolean notSaved = mltClkRec.unSavedModifications();
           DialogResult resp = DialogResult.No;
           if (notSaved)
           {
               resp= MessageBox.Show("You have unsaved data in the current table.\nDo you want to save modifications.\n if yes, click yes.", "Unsaved Modifications", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
           }
           if (resp == DialogResult.No)
           {
               base.Cancel(sender, e);
               txt_intime.ReadOnly = true;
               txt_outtime.ReadOnly = true;
               dtp_indate.Enabled = false;
               dtp_out.Enabled = false;
               if (dgvMltClock.DataSource != null)
               {
                   ((DataTable)dgvMltClock.DataSource).RejectChanges();
               }
               btnSave.Enabled = false;
           }
           else
           {
               btnSave.Enabled = true;
           }
        }

        protected override void Exit(object sender, EventArgs e)
        {
            if (mltClkRec.unSavedModifications())
            {
                DialogResult resp = MessageBox.Show("You have unsaved data in the current table.\nDo you want to save modifications.\n if yes, click yes.", "Unsaved Modifications", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.No)
                {
                  
                    base.Exit(sender, e);
                }
                else
                {
                    btnSave.Enabled = true;
                }
            }
            else { base.Exit(sender, e); }
            
        }

        private void dgvMltClock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMltClock.DataSource != null)
            {
                lastPosition = dgvMltClock.CurrentCell.RowIndex;
            }
        }

        private void btn_reload_Click(object sender, EventArgs e)
        {
            if (lblId.Text.Trim().Length >0) 
            {
                reload = true;
                FillData(); 
            }
        }

        private void selall_Click(object sender, EventArgs e)
        {
            DataTable dgt = (DataTable)dgvMltClock.DataSource;
            for (int i = 0; i < dgt.Rows.Count; i++)
            {
                dgvMltClock.Rows[i].Cells["select"].Value = mbl_selall;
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