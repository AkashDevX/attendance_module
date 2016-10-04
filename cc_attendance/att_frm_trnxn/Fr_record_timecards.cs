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
using cc_attendance.att_utility;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Fr_record_timecards : Form
    {
        string sql = "";
        DBTransaction dbtrnx;
        DataTable dt;
        private int numSelectedRows = 0;
        private bool mbl_withmulti = false;
        private int selectedRow = 0;
        private DataRow[] currentRows;
        private int selRows = 0;
        private DateTime downloadDate = new DateTime();
        private int lastWkngPosition = 0;
        private bool exitClicked;
        public bool _withMultiClock
        {
            get { return mbl_withmulti; }
            set { mbl_withmulti = value; }
        }

        public Fr_record_timecards()
        {
            InitializeComponent();
            dbtrnx = new DBTransaction(LogIn.HR_Connection);
            dtp_searchdate.Value = DateTime.Today;
            initData();
        }

        private void initData()
        {
            rbtActive.Checked = true;
            int rbtnVal = 0;
            if (rbtActive.Checked)
            {
                rbtnVal = 1;
            }
            else if (rbtnInactive.Checked)
            {
                rbtnVal = 2;
            }
            cmbEmp.Items.Clear();
            cmbEmp.Items.AddRange(cls_employee.Get_AllEmployees(rbtnVal));
            cmbEmp.DisplayMember = "_Description";
            cmbEmp.ValueMember = "_Code";
            cmbEmp.SelectedIndex = -1;
            dgw_employee.DataSource = null;

            LoadAutoFill();
        }
        private void btn_add_Click(object sender, EventArgs e)
        {
            string message = "";
            Boolean errorExist = false;
            if (dgw_employee.DataSource != null)
            {
                btn_search.Enabled = false;
                dt = (DataTable)dgw_employee.DataSource;
                //DataView dtView = new DataView(dt);
                
                DataRow dr = dt.NewRow();
                dr["Employee Id"] = ((cls_employee)cmbEmp.SelectedItem)._Code;
                cls_employee tempemp = cls_employee.Get_EmployeeByID(((cls_employee)cmbEmp.SelectedItem)._Code);
                string downloadId = "TCR" + "-" + DateTime.Today.Day.ToString() + "-" + DateTime.Today.Month.ToString() + "-" + DateTime.Today.Year.ToString();
                downloadDate = DateTime.Today;
                if (tempemp != null)
                {
                    //if (txt_tin.Text != "")
                    //{
                    //    dr["In Date"] = dtp_in.Value.ToShortDateString();
                    //    dr["In Time"] = txt_tin.Text;
                    //}

                    if (txt_tin.Text != "" && txt_tout.Text != "")
                    {
                        if (dtp_in.Value.Date >= dtp_searchdate.Value.Date)
                        {
                            string error_string = ""; string error_code = "";
                            if (validateTime(out error_string, out error_code) == true)
                            {

                                dr["In Date"] = dtp_in.Value.ToShortDateString();
                                dr["In Time"] = txt_tin.Text;

                                dr["Out Date"] = dtp_out.Value.ToShortDateString();
                                dr["Out Time"] = txt_tout.Text;


                                //dtView.RowFilter = "[In Date] = #" + dr["In Date"].ToString().Trim() + "#";
                                //if (dtView.Count == 0)
                                //{
                                DateTime curInDateTime = DateTime.Parse((DateTime.Parse(dr["In Date"].ToString()).ToString("yyyy-MM-dd") + " " + DateTime.Parse(dr["In Time"].ToString()).ToString("HH:mm:ss")));
                                DateTime curOutDateTime = DateTime.Parse((DateTime.Parse(dr["Out Date"].ToString()).ToString("yyyy-MM-dd") + " " + DateTime.Parse(dr["Out Time"].ToString()).ToString("HH:mm:ss")));

                                foreach (DataRow gridRow in dt.Rows)
                                {
                                    DateTime gridInDateTime = DateTime.Parse((DateTime.Parse(gridRow["In Date"].ToString()).ToString("yyyy-MM-dd") + " " + DateTime.Parse(gridRow["In Time"].ToString()).ToString("HH:mm:ss")));
                                    DateTime gridOutDateTime = DateTime.Parse((DateTime.Parse(gridRow["Out Date"].ToString()).ToString("yyyy-MM-dd") + " " + DateTime.Parse(gridRow["Out Time"].ToString()).ToString("HH:mm:ss")));

                                    if (gridInDateTime > curInDateTime || gridOutDateTime < curInDateTime)
                                    {
                                        if (gridInDateTime > curInDateTime) 
                                        {
                                            if (gridInDateTime < curOutDateTime)
                                            {
                                                MessageBox.Show("\"Out time\" should be less than existing record \"In time\" and greater than your current \"In Time\"", "Incorrect \"Out Time\" Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                                return;
                                            }

                                        }
                                        else if (gridOutDateTime < curInDateTime)
                                        {
                                            if (gridOutDateTime > curOutDateTime)                                            
                                            {
                                                MessageBox.Show("\"Out time\" should be greater than existing record \"Out Time\" and your current \"In Time\" ","Incorrect \"Out Time\" Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Given \"Out time\" should be less than the existing \"in Time\" or greater than the existing \"out time\"", "Incorrect \"In Time\" Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Given \"In time\" should be less than the existing \"in Time\" or greater than the \"out time\"", "Incorrect \"In Time\" Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                        return;
                                    }

                                }

                                dr["In Date"] = dtp_in.Value.ToShortDateString();
                                dr["In Time"] = txt_tin.Text;

                                dr["Out Date"] = dtp_out.Value.ToShortDateString();
                                dr["Out Time"] = txt_tout.Text;

                                dr["Download Id"] = downloadId;
                                dr["Comments"] = txt_comment.Text;
                                dt.Rows.Add(dr);
                                dgw_employee.Rows[dgw_employee.Rows.Count - 1].Cells["select"].Value = false;
                                //}
                                //else
                                //{
                                //    message="This record is already exist.";
                                //    errorExist = true;
                                //}
                            }
                            else
                            {
                                message = error_string;
                                errorExist = true;
                            }
                        }
                        else
                        {
                            message = "New record cannot be earlier than the view record date.";
                            errorExist = true;
                        }
                    }
                    else
                    {
                            message = "In time or Out time is blank.";
                            errorExist = true;
                    }
                }
                else
                {
                    message="Cannot find Employee for this ID";
                    errorExist = true;
                }
            }
            else
            {
                message="Please load already exixting records add before add new records.";
                errorExist = true;
            }
            if (errorExist)
            {
                MessageBox.Show(message, "Add Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (getUnsavedChanges())
            {
                cmbEmp.Enabled = false;
                dtp_searchdate.Enabled = false;
            }
            btn_search.Enabled = true;
        }

        private void Fr_record_timecards_Load(object sender, EventArgs e)
        {
            btn_add.Enabled = false;
            btn_save.Enabled = false;
        }
        private void fillDataGrid()
        {
            if (dgw_employee.DataSource != null && dgw_employee.Rows.Count>0)
            {
                lastWkngPosition = dgw_employee.CurrentCell.RowIndex;
            }else
            {
                lastWkngPosition = 0;
            }
            if (dgw_employee.RowCount > 1) { dt.Clear(); }
            if (cmbEmp.SelectedIndex != -1)
            {
                sql = "select * from t00_01attendance_raw_data where ";
                if (_withMultiClock) { sql = "select * from t00_01_multi_clockins where "; }
                sql += " emp_id='" +((cls_employee)cmbEmp.SelectedItem)._Code + "' and";
                sql += " clock_in_date >= convert(datetime,'" + dtp_searchdate.Value.ToShortDateString() + "',102) ";
                //sql += " and confirmed in ('0','1')";
                sql += " order by clock_in_date, clock_in_time ";
                Console.WriteLine(sql);
                dt = LogIn.HR_Connection.GetDataTable(sql);
                dt.Columns.Add("select", typeof(bool));
                dt.Columns["select"].SetOrdinal(0);
                dt.Columns["emp_id"].ColumnName = ("Employee Id");
                dt.Columns["clock_in_date"].ColumnName = ("In Date");
                dt.Columns["clock_in_time"].ColumnName = ("In Time");
                dt.Columns["clock_out_time"].ColumnName = ("Out Time");
                dt.Columns["clock_out_date"].ColumnName = ("Out Date");
                dt.Columns["dept_id"].ColumnName = ("Department");
                dt.Columns["confirmed"].ColumnName = ("Confirmed");
                dt.Columns["downl_id"].ColumnName = ("Download Id");
                dt.Columns["record_seq"].ColumnName = ("Record Sequence");
                dt.Columns["work_rule"].ColumnName = ("Work Rule");
                dt.Columns["row_no"].ColumnName = ("Row Number"); 
                dt.Columns["wrkrule_status"].ColumnName = ("Workrule Status");
                dt.Columns["hrs_in_shift"].ColumnName = ("Hours In Shift");
                dt.Columns["att_comment"].ColumnName = ("Comments");

                dgw_employee.DataSource = dt;
                arrangeDataGrid();
            }
            else
            {
                //MessageBox.Show("Selected Employee is not valid", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show("Please select an employee to view attendance records", "Employee Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }
           
        }

        private void arrangeDataGrid()
        {
            dgw_employee.Columns[0].Visible = true;
            dgw_employee.Columns[0].HeaderText = "";
            dgw_employee.Columns[0].Width = 32;
            dgw_employee.Columns[1].Visible = true;
            dgw_employee.Columns[2].Visible = true;
            dgw_employee.Columns[3].Visible = true;
            dgw_employee.Columns[4].Visible = true;
            dgw_employee.Columns[5].Visible = true;
            dgw_employee.Columns[6].Visible = false;
            dgw_employee.Columns[7].Visible = true;
            dgw_employee.Columns[8].Visible = true;
            dgw_employee.Columns[9].Visible = false;
            dgw_employee.Columns[10].Visible = false;
            dgw_employee.Columns[11].Visible = false;
            dgw_employee.Columns[12].Visible = false;
            dgw_employee.Columns[13].Visible = false;
            dgw_employee.Columns[14].Visible = true ;
            for (int i = 0; i < dgw_employee.Columns.Count; i++)
            {
                dgw_employee.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                if(i>0)
                {
                    dgw_employee.Columns[i].ReadOnly = true;
                }
            }
            for (int i = 0; i < dgw_employee.Rows.Count; i++)
            {
                dgw_employee.Rows[i].Cells[0].Value = false;
            }
            if (lastWkngPosition > dgw_employee.Rows.Count-1)
            {
                lastWkngPosition = dgw_employee.Rows.Count-1;
            }
            if (dgw_employee.Rows.Count > 0)
            {
                dgw_employee.CurrentCell = dgw_employee[0, lastWkngPosition];
            }
        }


        private void btn_search_Click(object sender, EventArgs e)
        {       
            unSavedDataHandle();

            if (dgw_employee.DataSource != null)
            {
                btn_add.Enabled = true;
                btn_save.Enabled = true;
            }
            else
            {
                btn_add.Enabled = false;
                btn_save.Enabled = false;
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            Cls_Attendance_record mattrec = new Cls_Attendance_record();
            mattrec._Dbtrnx = this.dbtrnx; bool row_updated = false;
            mattrec._DownloadId="1234567890";
            DataTable dtChanges = dt.GetChanges(DataRowState.Added);
            if (dtChanges != null && dtChanges.Rows.Count > 0)
            {
                for( int i = 0;i<dtChanges.Rows.Count;i++)
                {
                    DataRow dr1 = dtChanges.Rows[i];
                    mattrec._EmployeeID = dr1["Employee Id"].ToString();
                    mattrec._DepartmentID = cls_employee.Get_EmployeeByID(dr1["Employee Id"].ToString())._Department;
                    mattrec._ClockInDate = DateTime.Parse(dr1["In Date"].ToString());
                    mattrec._ClockInTime = dr1["In Time"].ToString();
                    mattrec._ClockOutDate = DateTime.Parse(dr1["Out Date"].ToString());
                    mattrec._ClockOutTime = dr1["Out Time"].ToString();
                    mattrec._DownloadId = dr1["Download Id"].ToString();
                    mattrec._ConfirmState = '0';
                    mattrec._Comment = dr1["Comments"].ToString();
                    mattrec.Insert(false, _withMultiClock, i+1); // as the data will be recorded from the atendance regiser.

                    if (i == 0)
                    {
                        updateDownloadHdr(dr1, mattrec);
                    }
                    else
                    {
                        DataRow last = dtChanges.Rows[i - 1];
                        if (last["Download Id"].ToString().Trim() != dr1["Download Id"].ToString().Trim() )
                        {
                           updateDownloadHdr(dr1, mattrec);
                        }
                    }
                }
                if (mattrec._Dbtrnx.executeTrnxn())
                {
                    if (_withMultiClock) 
                    {
                        int recSeq = Cls_ConfMltDownData.update_multi_downloads(this.dbtrnx, ((cls_employee)cmbEmp.SelectedItem)._Code);
                        Cls_settings.updateRecSeq(recSeq, this.dbtrnx);
                        this.dbtrnx.executeTrnxn();
                    }
                    cls_Error.ErrorMrssageBox("TRTSS", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                    fillDataGrid();
                }
                else
                {
                    string errMessage = "\nPlease check whether the Download Machine \"Time Card Record(TCR)\" exists\n" + mattrec._Dbtrnx.TrnxnError;
                    cls_Error.ErrorMrssageBox("TRSU", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection, errMessage);
                }
            }
            cmbEmp.Enabled = true;
            dtp_searchdate.Enabled = true;
            btn_search.Enabled = true;
            btn_save.Enabled = false;
        }

        private Boolean updateDownloadHdr_del(DataRow dr)
        {
            Boolean success = false;
            DBTransaction dbtr = new DBTransaction(LogIn.HR_Connection);
            string sqlhdr = "select downl_id from dbo.t00_00download_hdr where downl_id='" + dr["Download Id"].ToString().Trim() + "'";
            string downloadId = LogIn.HR_Connection.GetSingleValue(sqlhdr);
            if (downloadId == null)
            {
                sqlhdr = "INSERT INTO t00_00download_hdr(downl_id,downl_date,downl_time,mac_id)"
                        + "VALUES('" + dr["Download Id"].ToString().Trim()
                        + "','" + downloadDate
                        + "','" + DateTime.Today.TimeOfDay.ToString()
                        + "','TCR')";
                Console.WriteLine(sqlhdr);
                dbtr.addSqlstmt(sqlhdr);
                success = dbtr.executeTrnxn();
            }
            else
            {
                success = true;
            }
            return success;
        }
        private void updateDownloadHdr(DataRow dr, Cls_Attendance_record mattrec)
        {
            string sqlhdr = "select downl_id from dbo.t00_00download_hdr where downl_id='" + dr["Download Id"].ToString().Trim() + "'";
            string downloadId = LogIn.HR_Connection.GetSingleValue(sqlhdr);
            if (downloadId == null)
            {
                sqlhdr = "INSERT INTO t00_00download_hdr(downl_id,downl_date,downl_time,mac_id)"
                        + "VALUES('" + dr["Download Id"].ToString().Trim()
                        + "','" + downloadDate
                        + "','" + DateTime.Today.TimeOfDay.ToString()
                        + "','TCR')";
                Console.WriteLine(sqlhdr);
                mattrec._Dbtrnx.addSqlstmt(sqlhdr);
            }
        }

        private void clearForm()
        {
            txt_tin.Clear();
            txt_tout.Clear();
        }

        private Boolean validateTime(out string error_string, out string error_code)
        {
            error_code = "INDET"; error_string = "";

            bool valid = true;
            for (int i = 0; i < 3; i++)
            {
                switch (i)
                {
                    case 0:
                        valid = Cls_attn_utility_methods.valid_time_format(txt_tin.Text, out error_code, out error_string);
                        error_string += "\nPlease check the in time";
                        if (valid)
                        {
                            txt_tin.Text = Cls_attn_utility_methods.re_format_time(txt_tin.Text);
                        }
                        break;
                    case 1:
                        valid = Cls_attn_utility_methods.valid_time_format(txt_tout.Text, out error_code, out error_string);
                        error_string += "\nPlease check the out time";
                        if (valid)
                        {
                            txt_tout.Text = Cls_attn_utility_methods.re_format_time(txt_tout.Text);
                        }
                        break;
                    case 2:
                        DateTime indt = dtp_in.Value.Add(Cls_attn_utility_methods.spanduration(txt_tin.Text));
                        DateTime outdt = dtp_out.Value.Add(Cls_attn_utility_methods.spanduration(txt_tout.Text));
                        valid = indt <= outdt;
                        error_string = "Clock out details are earlier than the clock in details";
                        break;

                }
                if (!valid) { break; }
            }
            return valid;
        }

        private bool getCurrentRows()
        {
            bool invalid_sel = false;
            dgw_employee.EndEdit();
            DataTable dt = (DataTable)dgw_employee.DataSource;
            selRows = 0;
            int numRows = dt.Rows.Count;
            if (numRows > 0)
            {
                currentRows = new DataRow[numRows];
                for (int i = 0; i < numRows; i++)
                {
                    if (Boolean.Parse(dgw_employee.Rows[i].Cells["select"].Value.ToString()) == true)
                    {
                        if (dgw_employee.Rows[i].Cells["Confirmed"].Value.ToString() == "2" || dgw_employee.Rows[i].Cells["Confirmed"].Value.ToString() == "3")
                        { invalid_sel = true; break; }
                        currentRows[selRows] = dt.Rows[i];
                        selRows++;

                    }
                }
            }
            return invalid_sel;
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            if (dgw_employee.DataSource != null)
            {
                bool invalid_sel = false;
                invalid_sel = getCurrentRows();
                if (invalid_sel)
                {
                    MessageBox.Show("You are not allowed to remove records with confirmed status in 2 and 3\nPlease select carefully");
                }
                else
                {
                    if (selRows > 0)
                    {
                        if (MessageBox.Show("You are about to permenantly delete the selected attendance record(s) from the database.\n"
                    + "Are you sure? ", "Cofirm", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.Yes)
                        {
                            String errorMessage = "";
                            DataRow Dr = null;
                            for (int i = 0; i < selRows; i++)
                            {
                                Dr = currentRows[i];
                                if (Dr != null)
                                {
                                    string downloadTag = (Dr["Download Id"].ToString().Trim()).Substring(0, 3);
                                    string confirm = Dr["Confirmed"].ToString().Trim();
                                    if (downloadTag == "TCR" && confirm == "0")
                                    {
                                        string sql = "delete from dbo.t00_01attendance_raw_data where emp_id='"
                                            + Dr["Employee Id"].ToString().Trim() + "' and row_no='" + Dr["Row Number"].ToString().Trim() + "'";
                                        dbtrnx.addSqlstmt(sql);
                                    }
                                    else
                                    {
                                        errorMessage = "Records without \"TCR\" in download header or confirmed,\n" +
                                            "cannot be removed using this \"Time Card Record\" operation.";
                                    }
                                    if (downloadTag == "TCR" && confirm == "")
                                    {
                                        Dr.Delete();
                                    }
                                }
                            }
                            if (errorMessage != "")
                            {
                                MessageBox.Show(errorMessage, "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            dbtrnx.executeTrnxn();
                            unSavedDataHandle();
                        }
                    }
                    else
                    {
                        MessageBox.Show("There are no selected records", "Selection  Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private Boolean getUnsavedChanges()
        {
            Boolean unSaved = false;
            if (dgw_employee.DataSource != null)
            {
                dt = (DataTable)dgw_employee.DataSource;
                DataTable changes = dt.GetChanges(DataRowState.Added);
                if (changes!=null && changes.Rows.Count > 0)
                {
                    unSaved = true;
                }
            }
            return unSaved;
        }
        private Boolean unSavedDataHandle()
        {
            Boolean save = true;
            if (getUnsavedChanges())
            {
                DialogResult resp;
                resp = MessageBox.Show("You have unsaved data. If you wish to save data, please click Yes.\nThen click save button to save data",
                        "Unsaved data", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.No)
                {
                    fillDataGrid();
                    cmbEmp.Enabled = true;
                    dtp_searchdate.Enabled = true;
                    save = false;
                }
                else
                {
                    cmbEmp.Enabled = false;
                    dtp_searchdate.Enabled = false;
                }
            }
            else if (exitClicked)
            {
                cmbEmp.Enabled = true;
                dtp_searchdate.Enabled = true;
                save = false;
            }
            else
            {
                fillDataGrid();
                cmbEmp.Enabled = true;
                dtp_searchdate.Enabled = true;
                save = false;
            }
            return save;
        }

        private void btn_Cancle_Click(object sender, EventArgs e)
        {
            if (dgw_employee.DataSource != null)
            {
                unSavedDataHandle();
            }
        }

        private void cmbEmp_SelectedIndexChanged(object sender, EventArgs e)
        {
            btn_add.Enabled = false;
            btn_save.Enabled = false;
            dgw_employee.DataSource = null;
        }

        private void dtp_searchdate_ValueChanged(object sender, EventArgs e)
        {
            btn_add.Enabled = false;
            btn_save.Enabled = false;
            dgw_employee.DataSource = null;
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            exitClicked = true;   
            this.Close();
        }

        private void Fr_record_timecards_FormClosing(object sender, FormClosingEventArgs e)
        {
            exitClicked = true;
            if (!unSavedDataHandle())
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void txt_tin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ":") { cls_Events.AllowNumbers(e); }
        }

        private void txt_tout_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ":") { cls_Events.AllowNumbers(e); }
        }

        private void dtp_in_ValueChanged(object sender, EventArgs e)
        {
            dtp_out.Value = dtp_in.Value;
        }

        private void txtEmpIds_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtEmpIds.Text.Trim().Length > 0)
                {
                    for (int i = 0; i < cmbEmp.Items.Count; i++)
                    {
                        if (((cls_employee)cmbEmp.Items[i])._Code == txtEmpIds.Text.Trim())
                            cmbEmp.SelectedIndex = i;
                    }
                }
            }
        }

        private void LoadAutoFill()
        {
            txtEmpIds.AutoCompleteCustomSource.Clear();
            cls_employee[] emps = cls_employee.Get_AllEmployeesEx(cls_employee.EmployeStatus.Active);
            foreach (cls_employee emplo in emps)
            {
                txtEmpIds.AutoCompleteCustomSource.Add(emplo._Code);
            }
        }

        private void LoadAutoFill(int val)
        {
            txtEmpIds.AutoCompleteCustomSource.Clear();
            if (val == 1)
            {
                
                cls_employee[] emps = cls_employee.Get_AllEmployeesEx(cls_employee.EmployeStatus.Active);
                foreach (cls_employee emplo in emps)
                {
                    txtEmpIds.AutoCompleteCustomSource.Add(emplo._Code);
                }
            }
            else if (val == 2)
            {
                cls_employee[] emps = cls_employee.Get_AllEmployeesEx(cls_employee.EmployeStatus.Inactive);
                foreach (cls_employee emplo in emps)
                {
                    txtEmpIds.AutoCompleteCustomSource.Add(emplo._Code);
                }
            }
            else
            {
                cls_employee[] emps = cls_employee.Get_AllEmployeesEx(cls_employee.EmployeStatus.All);
                foreach (cls_employee emplo in emps)
                {
                    txtEmpIds.AutoCompleteCustomSource.Add(emplo._Code);
                }
            }

        }

        private void rbtnAll_Click(object sender, EventArgs e)
        {
            txtEmpIds.Clear();
            LoadAutoFill(0);
            cmbEmp.SelectedIndex = -1;
            cmbEmp.Items.Clear();
            cmbEmp.Items.AddRange(cls_employee.Get_AllEmployees(0));
            cmbEmp.DisplayMember = "_Description";
            cmbEmp.ValueMember = "_Code";
            cmbEmp.SelectedIndex = -1;
        }

        private void rbtActive_Click(object sender, EventArgs e)
        {
            txtEmpIds.Clear();
            LoadAutoFill(1);
            cmbEmp.SelectedIndex = -1;
            cmbEmp.Items.Clear();
            cmbEmp.Items.AddRange(cls_employee.Get_AllEmployees(1));
            cmbEmp.DisplayMember = "_Description";
            cmbEmp.ValueMember = "_Code";
            cmbEmp.SelectedIndex = -1;
        }

        private void rbtnInactive_Click(object sender, EventArgs e)
        {
            txtEmpIds.Clear();
            LoadAutoFill(2);
            cmbEmp.SelectedIndex = -1;
            cmbEmp.Items.Clear();
            cmbEmp.Items.AddRange(cls_employee.Get_AllEmployees(2));
            cmbEmp.DisplayMember = "_Description";
            cmbEmp.ValueMember = "_Code";
            cmbEmp.SelectedIndex = -1;
        }

    }
}
