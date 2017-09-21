using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using SSLib;
using SSLib.Classes;
using SSLib.Forms;
using cc_attendance.att_cls_master;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_utility;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_upload_IO_records_CSV : FormDBMasterV02
    {
        Cls_upload_IO_records_CSV[] objFrm;
        DBTransaction trnxn;
        string fileName;
        DateTime downloadDate;
        string downloadId;
        string sql;

        public Frm_upload_IO_records_CSV()
            : base(LogIn.HR_Connection)
        {
            InitializeComponent();
            this.MaximizeBox = false;
            init();
        }

        protected override void init()
        {
            base.init();
            lst_masterlist.BringToFront();
            lst_masterlist.Hide();
            trnxn = new DBTransaction(LogIn.HR_Connection);
            sql = string.Empty;
            fileName = string.Empty;
            downloadDate = DateTime.Today;
            ClearForm();
            LoadEmployees();
        }

        protected void LoadEmployees()
        {
            cbxEmpId.Items.Clear();
            cbxEmpId.Items.AddRange(cls_employee.Get_AllActiveEmployees());
            cbxEmpId.DisplayMember = "_Description";
            cbxEmpId.ValueMember = "_Code";
            cbxEmpId.SelectedIndex = -1;
        }

        protected override string GetListsqlstmt()
        {
            string sql = "SELECT DISTINCT file_name AS Code, ' ' AS Description FROM tmp_io_records ORDER BY file_name";
            return sql;
        }

        protected override string SearchString()
        {
            string sql = "SELECT DISTINCT file_name AS Code, ' ' AS Description FROM tmp_io_records WHERE file_name LIKE '%" + txtSrchDesc.Text.Trim() + "%' ORDER BY file_name";
            return sql;
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            txtCSVFilePath.Clear();
            cbxEmpId.SelectedIndex = -1;
            txtRowID.Clear();
            dtpClockInDate.Value = DateTime.Now;
            dtpClockInTime.Value = DateTime.Now;
            dtpClockOutDate.Value = DateTime.Now;
            dtpClockOutTime.Value = DateTime.Now;
            lstIORecords.Items.Clear();
        }

        protected override void FillData()
        {
            base.FillData();
            if (lst_masterlist.SelectedIndex > -1)
            {
                lstIORecords.Items.Clear();

                string selectedItem = lst_masterlist.SelectedItem.ToString();
                fileName = selectedItem.Remove(selectedItem.IndexOf('\t'));
                objFrm = Cls_upload_IO_records_CSV.GetAllInOutRecords(((MasterList)lst_masterlist.SelectedItem).ListCode);
                LoadListView(objFrm);

                if (!Cls_upload_IO_records_CSV.HasInvalidData(fileName)) { btnSave.Enabled = true; } else { btnSave.Enabled = false; }
                btnDelete.Enabled = true;
            }
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            this.txtCSVFilePath.Enabled = unLock;
            this.btnBrowse.Enabled = unLock;
            this.cbxEmpId.Enabled = false;
            this.txtRowID.Enabled = false;
            this.dtpClockInDate.Enabled = false;
            this.dtpClockInTime.Enabled = false;
            this.dtpClockOutDate.Enabled = false;
            this.dtpClockOutTime.Enabled = false;
            this.btnEdt.Enabled = false;
            this.btnCncl.Enabled = false;
            this.lstIORecords.Enabled = unLock;
            this.btnEditSelected.Enabled = unLock;
            this.btnDeleteSelected.Enabled = unLock;
            this.btnValidate.Enabled = unLock;
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm();
            UnlockFields(true);
            btnSave.Enabled = false;
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);
            btnSave.Enabled = false;
        }

        private void EnableFlds(bool enabled)
        {
            foreach (Control control in gbxEditRecord.Controls)
            {
                control.Enabled = enabled;
            }
        }

        private void ResetFields()
        {
            cbxEmpId.Text = string.Empty;
            txtRowID.Clear();
            dtpClockInDate.Value = DateTime.Parse(DateTime.Now.ToLongDateString());
            dtpClockInTime.Value = DateTime.Parse(DateTime.Now.ToString("HH:mm"));
            dtpClockOutDate.Value = DateTime.Parse(DateTime.Now.ToLongDateString());
            dtpClockOutTime.Value = DateTime.Parse(DateTime.Now.ToString("HH:mm"));
        }

        private void btnEditSelected_Click(object sender, EventArgs e)
        {
            ResetFields();
            DateTime tempDate;
            TimeSpan tempTime;
            if (lstIORecords.SelectedItems.Count > 0)
            {
                EnableFlds(true);
                Cls_upload_IO_records_CSV selectedRecord = Cls_upload_IO_records_CSV.GetInOutRecordsByRowID(int.Parse(lstIORecords.SelectedItems[0].SubItems[0].Text));
                cls_employee employee = cls_employee.Get_EmployeeByID(selectedRecord.EmpId);
                if (employee != null)
                {
                    cbxEmpId.Text = employee._Description;
                }
                else
                {
                    cbxEmpId.Text = string.Empty;
                }

                if (DateTime.TryParse(selectedRecord.ClockInDate, out tempDate))
                {
                    dtpClockInDate.Value = Convert.ToDateTime(selectedRecord.ClockInDate);
                }
                else
                {
                    dtpClockInDate.Value = DateTime.Parse(DateTime.Now.ToShortDateString());
                }

                if (TimeSpan.TryParse(selectedRecord.ClockInTime, out tempTime))
                {
                    dtpClockInTime.Value = Convert.ToDateTime(selectedRecord.ClockInTime);
                }
                else
                {
                    dtpClockInTime.Value = DateTime.Parse(DateTime.Now.ToString("HH:mm"));
                }

                if (DateTime.TryParse(selectedRecord.ClockOutDate, out tempDate))
                {
                    dtpClockOutDate.Value = Convert.ToDateTime(selectedRecord.ClockOutDate);
                }
                else
                {
                    dtpClockOutDate.Value = DateTime.Parse(DateTime.Now.ToShortDateString());
                }

                if (TimeSpan.TryParse(selectedRecord.ClockOutTime, out tempTime))
                {
                    dtpClockOutTime.Value = Convert.ToDateTime(selectedRecord.ClockOutTime);
                }
                else
                {
                    dtpClockOutTime.Value = DateTime.Parse(DateTime.Now.ToString("HH:mm"));
                }

                txtRowID.Text = selectedRecord.RowId.ToString();
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Browse";
            openFileDialog.DefaultExt = "csv";
            openFileDialog.Filter = "CSV Files (*.csv)|*.csv";
            openFileDialog.FilterIndex = 1;

            try
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Cls_upload_IO_records_CSV temp = new Cls_upload_IO_records_CSV();
                    txtCSVFilePath.Text = openFileDialog.FileName;
                    DataSet dataSet = CSVManager.GetDataFromCSV(txtCSVFilePath.Text.Trim());
                    if (dataSet.Tables.Count <= 0) { MessageBox.Show("Error reading CSV file.", "Browse", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        temp.FileName = new FileInfo(txtCSVFilePath.Text).Name;
                        if (temp.Valid(true))
                        {
                            UploadCSV(dataSet, temp);
                        }
                        else
                        {
                            if (MessageBox.Show(temp.ErrorText, "Delete Data", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            {
                                temp.Delete("DELETE FROM tmp_io_records WHERE file_name = '" + temp.FileName + "'", trnxn);
                                ExecuteTransaction();
                                UploadCSV(dataSet, temp);
                            }
                            else
                            {
                                return;
                            }
                        }
                    }
                    LoadListView(Cls_upload_IO_records_CSV.GetAllInOutRecords(temp.FileName));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UploadCSV(DataSet ds, Cls_upload_IO_records_CSV ioRecords)
        {
            ioRecords.Insert(trnxn, ds.Tables[0]);
            if (trnxn.executeTrnxn())
            {
                Console.WriteLine("Stored in the temporary table.");
            }
            ValidateRecords(ioRecords);
        }

        private void ValidateRecords(Cls_upload_IO_records_CSV tempRecord)
        {
            foreach (Cls_upload_IO_records_CSV record in Cls_upload_IO_records_CSV.GetAllInOutRecords())
            {
                Cls_valid objValid = tempRecord.GetErrors(record);
                tempRecord.Update("UPDATE tmp_io_records SET error = '" + objValid.ErrorText + "', valid = '" + objValid.ValidRec + "' WHERE row_id = " + record.RowId, trnxn);
                if (trnxn.executeTrnxn())
                {
                    Console.WriteLine("Validated");
                }
            }

            MessageBox.Show("File uploaded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtCSVFilePath.Clear();
        }

        private void ValidateRecords(bool toLoadListView)
        {
            foreach (Cls_upload_IO_records_CSV record in Cls_upload_IO_records_CSV.GetAllInOutRecords(fileName))
            {
                Cls_valid objValid = record.GetErrors(record);
                record.Update("UPDATE tmp_io_records SET error = '" + objValid.ErrorText + "', valid = '" + objValid.ValidRec + "' WHERE row_id = " + record.RowId, trnxn);
                if (trnxn.executeTrnxn())
                {
                    Console.WriteLine("Validated");
                }
            }

            if (toLoadListView)
            {
                LoadListView();
            }
        }

        private void ExecuteTransaction()
        {
            if (trnxn.executeTrnxn())
            {
                Console.WriteLine("Executed Successfully.");
            }
            else
            {
                Console.WriteLine("Error Executing.");
            }
        }

        private void LoadListView(Cls_upload_IO_records_CSV[] records)
        {
            lstIORecords.Items.Clear();
            foreach (Cls_upload_IO_records_CSV record in records)
            {
                ListViewItem item = new ListViewItem();
                item.Text = record.RowId.ToString();
                item.SubItems.Add(record.EmpId);
                item.SubItems.Add(record.ClockInDate);
                item.SubItems.Add(record.ClockInTime);
                item.SubItems.Add(record.ClockOutDate);
                item.SubItems.Add(record.ClockOutTime);
                item.SubItems.Add(record.Error);
                item.SubItems.Add(record.ValidRec.ToString());
                lstIORecords.Items.Add(item);
            }
            if (!Cls_upload_IO_records_CSV.HasInvalidData(fileName))
            {
                objFrm = Cls_upload_IO_records_CSV.GetAllInOutRecords(fileName);
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
            }
        }

        private void LoadListView()
        {
            lstIORecords.Items.Clear();
            foreach (Cls_upload_IO_records_CSV record in Cls_upload_IO_records_CSV.GetAllInOutRecords(fileName))
            {
                ListViewItem item = new ListViewItem();
                item.Text = record.RowId.ToString();
                item.SubItems.Add(record.EmpId);
                item.SubItems.Add(record.ClockInDate);
                item.SubItems.Add(record.ClockInTime);
                item.SubItems.Add(record.ClockOutDate);
                item.SubItems.Add(record.ClockOutTime);
                item.SubItems.Add(record.Error);
                item.SubItems.Add(record.ValidRec.ToString());
                lstIORecords.Items.Add(item);
            }
            if (!Cls_upload_IO_records_CSV.HasInvalidData(fileName))
            {
                objFrm = Cls_upload_IO_records_CSV.GetAllInOutRecords(fileName);
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
            }

        }

        private void btnEdt_Click(object sender, EventArgs e)
        {
            Cls_upload_IO_records_CSV record = new Cls_upload_IO_records_CSV();
            if (cbxEmpId.Text.Length > 0)
            {
                record.EmpId = ((cls_employee)(cbxEmpId.SelectedItem))._Code;
            }
            else
            {
                MessageBox.Show("Please select the employee.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            record.ClockInDate = dtpClockInDate.Value.ToString("yyyy-MM-dd");
            record.ClockInTime = dtpClockInTime.Value.ToString("HH:mm");
            record.ClockOutDate = dtpClockOutDate.Value.ToString("yyyy-MM-dd");
            record.ClockOutTime = dtpClockOutTime.Value.ToString("HH:mm");
            record.RowId = int.Parse(txtRowID.Text.Trim());

            string sql = "UPDATE tmp_io_records SET emp_id = '" + record.EmpId
                + "', clock_in_date = '" + record.ClockInDate
                + "', clock_in_time = '" + record.ClockInTime
                + "', clock_out_date = '" + record.ClockOutDate
                + "', clock_out_time = '" + record.ClockOutTime
                + "' WHERE row_id = '" + record.RowId + "'";

            trnxn.addSqlstmt(sql);
            ExecuteTransaction();
            ValidateRecords(record);
            ResetFields();
            EnableFlds(false);
            LoadListView(Cls_upload_IO_records_CSV.GetAllInOutRecords(fileName));
            if (!Cls_upload_IO_records_CSV.HasInvalidData(fileName)) { btnSave.Enabled = true; } else { btnSave.Enabled = false; }
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            ValidateRecords(true);
        }

        private void btnCncl_Click(object sender, EventArgs e)
        {
            ResetFields();
            EnableFlds(false);
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (lstIORecords.SelectedItems.Count > 0)
            {
                Console.WriteLine(lstIORecords.SelectedItems[0].SubItems[0].ToString());
                if (MessageBox.Show("Are you sure you want to delete the selected record from the record list?", "Delete Selected", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Cls_upload_IO_records_CSV record = Cls_upload_IO_records_CSV.GetInOutRecordsByRowID(int.Parse(lstIORecords.SelectedItems[0].SubItems[0].Text));
                    record.Delete("DELETE FROM tmp_io_records WHERE row_id = '" + record.RowId + "\'", trnxn);
                    ExecuteTransaction();
                    if (record.RowId.ToString() == txtRowID.Text.Trim())
                    {
                        ResetFields();
                        EnableFlds(false);
                    }
                    ValidateRecords(true);
                }
            }
        }

        protected override void Save(object sender, EventArgs e)
        {
            base.Save(sender, e); 
            Cls_Attendance_record attRec = new Cls_Attendance_record();
            attRec._Dbtrnx = this.trnxn;
            attRec._DownloadId = "1234567890";
            int i = 0;
            downloadId = "TCR" + DateTime.Today.Year.ToString() + DateTime.Today.Month.ToString("d2") + DateTime.Today.Day.ToString("d2");
            //Cls_upload_IO_records_CSV record = null;
            foreach (Cls_upload_IO_records_CSV record in objFrm)
            {
                attRec._EmployeeID = record.EmpId;
                attRec._DepartmentID = cls_employee.Get_EmployeeByID(record.EmpId)._Department;
                attRec._ClockInDate = Convert.ToDateTime(record.ClockInDate);
                attRec._ClockInTime = record.ClockInTime;
                attRec._ClockOutDate = Convert.ToDateTime(record.ClockOutDate);
                attRec._ClockOutTime = record.ClockOutTime;
                attRec._DownloadId = downloadId;
                attRec._ConfirmState = '0';
                //previousRecord = record;
                attRec.Insert(false, false, i + 1);
                if (i == 0)
                {
                    UpdateDownloadHeader(attRec);
                }
                i++;
            }
            if (attRec._Dbtrnx.executeTrnxn())
            {
                MessageBox.Show("Transaction saved successfully.", "Success", MessageBoxButtons.OK,MessageBoxIcon.Information);
                Cls_upload_IO_records_CSV temp = new Cls_upload_IO_records_CSV();
                temp.Delete("DELETE FROM tmp_io_records WHERE file_name = '" + fileName + "'", trnxn);
                ExecuteTransaction();
                
            }
            else
            {
                MessageBox.Show("Transaction failed.", "Fail",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            init();
        }

        protected override void Delete()
        {
            base.Delete();
            Cls_upload_IO_records_CSV temp = new Cls_upload_IO_records_CSV();
            temp.Delete("DELETE FROM tmp_io_records WHERE file_name = '" + fileName + "'", trnxn);
            ExecuteTransaction();
            ValidateRecords(true);
        }

        private void UpdateDownloadHeader(Cls_Attendance_record attendanceRecord)
        {
            string sql = "SELECT downl_id FROM t00_00download_hdr WHERE downl_id = '" + downloadId + "'";
            string dnloadId = LogIn.HR_Connection.GetSingleValue(sql);
            if (dnloadId == null)
            {
                sql = "INSERT INTO t00_00download_hdr(downl_id, downl_date, downl_time, mac_id)"
                 + " VALUES('" + downloadId
                 + "', '" + downloadDate
                 + "', '" + DateTime.Today.TimeOfDay.ToString()
                + "','TCR')";
                attendanceRecord._Dbtrnx.addSqlstmt(sql);
            }
        }
    }
}