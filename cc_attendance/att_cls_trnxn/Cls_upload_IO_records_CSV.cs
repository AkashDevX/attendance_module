using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;


namespace cc_attendance.att_cls_trnxn
{
    class Cls_upload_IO_records_CSV
    {
        #region Private Variables
        private string errorText = "";
        private int rowId;
        private string empId = "";
        private string clockInDate = "";
        private string clockInTime = "";
        private string clockOutDate = "";
        private string clockOutTime = "";
        private string error = "";
        private char validRec = 'P';
        private string fileName = "";
        #endregion

        #region Public Properties
        public string ErrorText
        {
            get { return errorText; }
            set { errorText = value; }
        }

        public int RowId
        {
            get { return rowId; }
            set { rowId = value; }
        }

        public string EmpId
        {
            get { return empId; }
            set { empId = value.PadLeft(int.Parse(Cls_settings.Get_Setting("EIDL")._Setting_Value), '0'); }
        }

        public string ClockInDate
        {
            get { return clockInDate; }
            set { clockInDate = value; }
        }

        public string ClockInTime
        {
            get { return clockInTime; }
            set { clockInTime = value; }
        }

        public string ClockOutDate
        {
            get { return clockOutDate; }
            set { clockOutDate = value; }
        }

        public string ClockOutTime
        {
            get { return clockOutTime; }
            set { clockOutTime = value; }
        }

        public string Error
        {
            get { return error; }
            set { error = value; }
        }

        public char ValidRec
        {
            get { return validRec; }
            set { validRec = value; }
        }

        public string FileName
        {
            get { return fileName; }
            set { fileName = value; }
        }
        #endregion

        #region ENUM
        public enum ERRORS
        {
            EMPTY_VALUES_FOUND = 0,
            EMPLOYEE_NOT_FOUND = 1,
            INVALID_CLOCK_IN_DATE = 2,
            INVALID_CLOCK_IN_TIME = 3,
            INVALID_CLOCK_OUT_DATE = 4,
            INVALID_CLOCK_OUT_TIME = 5,
            INVALID_DURATION = 6,
            DUPLICATE_CLOCK_IN_DATES = 7,
            DUPLICATE_CLOCK_OUT_DATES = 8
        }
        #endregion

        #region Constructors
        public Cls_upload_IO_records_CSV() { }
        public Cls_upload_IO_records_CSV(int rID, string eID, string clkInDt, string clkInTm, string clkOutDt,
            string clkOutTm, string err, char vld, string fName, string dId)
        {
            this.RowId = rID;
            this.EmpId = eID;
            this.ClockInDate = clkInDt;
            this.ClockInTime = clkInTm;
            this.ClockOutDate = clkOutDt;
            this.ClockOutTime = clkOutTm;
            this.Error = err;
            this.ValidRec = vld;
            this.FileName = fName;
        }
        #endregion

        #region ifc_masterobject Members
        public void Insert(DBTransaction trnxn, DataTable dt)
        {
            trnxn.addSqlstmts(GetInsertStmts(dt));
        }

        public void Update(string sqlstmt, DBTransaction trnxn)
        {
            trnxn.addSqlstmt(sqlstmt);
        }

        public void Delete(string sqlstmt, DBTransaction trnxn)
        {
            trnxn.addSqlstmt(sqlstmt);
        }

        public bool Valid(bool toInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 2 && valid)
            {
                valid = IsValid(toInsert, i);
                i++;
            }
            return valid;
        }

        public bool IsValid(bool ToInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = !Cls_attn_utility_methods.ValueFoundInTable("tmp_io_records", this.FileName, "file_name");
                    ErrorText = "The file " + this.FileName + " has already been downloaded. Do you want to delete previous data and insert new data again?";
                    break;
            }
            return valid;
        }
        #endregion

        #region Other Methods
        public Cls_upload_IO_records_CSV[] GetInOutRecordsByFileName(string fileName)
        {
            string sql = "SELECT * FROM tmp_io_records WHERE file_name = '" + fileName.ToString().Trim() + "'";
            DataTable tblIORecords = LogIn.HR_Connection.GetDataTable(sql);
            int size = tblIORecords.Rows.Count;
            Cls_upload_IO_records_CSV[] objIORecords = new Cls_upload_IO_records_CSV[size];
            int i = 0;
            foreach (DataRow row in tblIORecords.Rows)
            {
                objIORecords[i] = new Cls_upload_IO_records_CSV();
                objIORecords[i].RowId = int.Parse(row["row_id"].ToString());
                objIORecords[i].EmpId = row["emp_id"].ToString();
                objIORecords[i].ClockInDate = row["clock_in_date"].ToString();
                objIORecords[i].ClockInTime = row["clock_in_time"].ToString();
                objIORecords[i].ClockOutDate = row["clock_out_date"].ToString();
                objIORecords[i].ClockOutTime = row["clock_out_time"].ToString();
                objIORecords[i].Error = row["error"].ToString();
                objIORecords[i].ValidRec = Convert.ToChar(row["valid"].ToString());
                objIORecords[i].FileName = row["file_name"].ToString();
                if (i == size - 1) { break; }
                i++;
            }
            return objIORecords;
        }

        public static Cls_upload_IO_records_CSV GetInOutRecordsByRowID(int rowId)
        {
            string sql = "SELECT * FROM tmp_io_records WHERE row_id = '" + rowId + "'";
            DataTable tblIORecords = LogIn.HR_Connection.GetDataTable(sql);
            int size = tblIORecords.Rows.Count;
            Cls_upload_IO_records_CSV objIORecord = new Cls_upload_IO_records_CSV();
            int i = 0;
            foreach (DataRow row in tblIORecords.Rows)
            {
                objIORecord.RowId = int.Parse(row["row_id"].ToString());
                objIORecord.EmpId = row["emp_id"].ToString();
                objIORecord.ClockInDate = row["clock_in_date"].ToString();
                objIORecord.ClockInTime = row["clock_in_time"].ToString();
                objIORecord.ClockOutDate = row["clock_out_date"].ToString();
                objIORecord.ClockOutTime = row["clock_out_time"].ToString();
                objIORecord.Error = row["error"].ToString();
                objIORecord.ValidRec = Convert.ToChar(row["valid"].ToString());
                objIORecord.FileName = row["file_name"].ToString();
                if (i == size - 1) { break; }
                i++;
            }
            return objIORecord;
        }

        public static Cls_upload_IO_records_CSV[] GetAllInOutRecords()
        {
            string sql = "SELECT * FROM tmp_io_records";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dataRow = null;
            int rowCount = dataTable.Rows.Count;
            Cls_upload_IO_records_CSV[] objIORecords = new Cls_upload_IO_records_CSV[rowCount];
            if (rowCount > 0)
            {
                for (int i = 0; i < rowCount; i++)
                {
                    dataRow = dataTable.Rows[i];
                    objIORecords[i] = Cls_upload_IO_records_CSV.GetInOutRecordsByRowID(int.Parse(dataRow["row_id"].ToString()));
                    Console.WriteLine(dataRow["row_id"].ToString());
                }
            }
            return objIORecords;
        }

        public static Cls_upload_IO_records_CSV[] GetAllInOutRecords(string fileName)
        {
            string sql = "SELECT * FROM tmp_io_records WHERE file_name = '" + fileName + "'";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dataRow = null;
            int rowCount = dataTable.Rows.Count;
            Cls_upload_IO_records_CSV[] objRecords = new Cls_upload_IO_records_CSV[rowCount];
            if (rowCount > 0)
            {
                for (int i = 0; i < rowCount; i++)
                {
                    dataRow = dataTable.Rows[i];
                    objRecords[i] = Cls_upload_IO_records_CSV.GetInOutRecordsByRowID(int.Parse(dataRow["row_id"].ToString()));
                }
            }
            return objRecords;
        }

        public static bool CheckDuplicateClockInDates(string fileName, string empId)
        {
            string sql = "SELECT emp_id, clock_in_date, COUNT(*) FROM tmp_io_records WHERE file_name = '" + fileName + "' AND emp_id = '" + empId + "' GROUP BY emp_id, clock_in_date  HAVING COUNT(*) > 1";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            if (dataTable.Rows.Count == 0)
            {
                return true;
            }
            return false;
        }

        public static bool CheckDuplicateClockOutDates(string fileName, string empId)
        {
            string sql = "SELECT emp_id, clock_out_date, COUNT(*) FROM tmp_io_records WHERE file_name = '" + fileName + "' AND emp_id = '" + empId + "' GROUP BY emp_id, clock_out_date  HAVING COUNT(*) > 1";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            if (dataTable.Rows.Count == 0)
            {
                return true;
            }
            return false;
        }

        public Cls_valid GetErrors(Cls_upload_IO_records_CSV record)
        {
            bool validRec = false;
            DateTime tempDate;
            TimeSpan tempTime;
            Cls_valid errorMessage = null;

            if ((record.EmpId == "") || (record.ClockInDate == "") || (record.ClockInTime == "") || (record.ClockOutDate == "") || (record.ClockOutTime == ""))
            {
                errorMessage = new Cls_valid(ERRORS.EMPTY_VALUES_FOUND.ToString(), '0');
                return errorMessage;
            }
            else
            {
                validRec = (cls_employee.Get_EmployeeByID(record.EmpId)) != null;
                if (!validRec)
                {
                    errorMessage = new Cls_valid(ERRORS.EMPLOYEE_NOT_FOUND.ToString(), '0');
                    return errorMessage;
                }
                else
                {
                    validRec = DateTime.TryParse(record.ClockInDate, out tempDate);
                    if (!validRec)
                    {
                        errorMessage = new Cls_valid(ERRORS.INVALID_CLOCK_IN_DATE.ToString(), '0');
                        return errorMessage;
                    }
                    else
                    {
                        validRec = TimeSpan.TryParse(record.ClockInTime, out tempTime);
                        if (!validRec)
                        {
                            errorMessage = new Cls_valid(ERRORS.INVALID_CLOCK_IN_TIME.ToString(), '0');
                            return errorMessage;
                        }
                        else
                        {
                            validRec = DateTime.TryParse(record.ClockOutDate, out tempDate);
                            if (!validRec)
                            {
                                errorMessage = new Cls_valid(ERRORS.INVALID_CLOCK_OUT_DATE.ToString(), '0');
                                return errorMessage;
                            }
                            else
                            {
                                validRec = TimeSpan.TryParse(record.ClockOutTime, out tempTime);
                                if (!validRec)
                                {
                                    errorMessage = new Cls_valid(ERRORS.INVALID_CLOCK_OUT_TIME.ToString(), '0');
                                    return errorMessage;
                                }
                                else
                                {
                                    validRec = (Convert.ToDateTime(record.ClockInDate) < (Convert.ToDateTime(record.clockOutDate))) || ((Convert.ToDateTime(record.clockInDate) == Convert.ToDateTime(record.ClockOutDate)) && (TimeSpan.Parse(record.clockInTime) < TimeSpan.Parse(record.clockOutTime)));
                                    if (!validRec)
                                    {
                                        errorMessage = new Cls_valid(ERRORS.INVALID_DURATION.ToString(), '0');
                                        return errorMessage;
                                    }
                                    else
                                    {
                                        validRec = CheckDuplicateClockInDates(record.fileName, record.empId);
                                        if (!validRec)
                                        {
                                            errorMessage = new Cls_valid(ERRORS.DUPLICATE_CLOCK_IN_DATES.ToString(), '0');
                                            return errorMessage;
                                        }
                                        else
                                        {
                                            validRec = CheckDuplicateClockOutDates(record.fileName, record.empId);
                                            if (!validRec)
                                            {
                                                errorMessage = new Cls_valid(ERRORS.DUPLICATE_CLOCK_OUT_DATES.ToString(), '0');
                                                return errorMessage;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return new Cls_valid("", '1');
        }

        private string[] GetInsertStmts(DataTable dataTable)
        {
            List<string> lstSql = new List<string>();
            try
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DataRow dataRow = dataTable.Rows[i];

                    this.FileName = this.FileName;
                    this.EmpId = dataRow["emp_id"].ToString();
                    this.ClockInDate = dataRow["clock_in_date"].ToString();
                    this.ClockInTime = dataRow["clock_in_time"].ToString();
                    this.ClockOutDate = dataRow["clock_out_date"].ToString();
                    this.ClockOutTime = dataRow["clock_out_time"].ToString();
                    this.Error = "";
                    this.ValidRec = 'P';

                    lstSql.Add("INSERT INTO tmp_io_records(emp_id, clock_in_date, clock_in_time, clock_out_date, clock_out_time, error, valid, file_name)"
                    + "VALUES('" + this.EmpId + "', '"
                    + this.ClockInDate + "', '"
                    + this.ClockInTime + "', '"
                    + this.ClockOutDate + "', '"
                    + this.ClockOutTime + "', '"
                    + this.Error + "', '"
                    + this.ValidRec + "', '"
                    + this.FileName + "')");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            return lstSql.ToArray();
        }

        public static bool HasInvalidData(string fileName)
        {
            return LogIn.HR_Connection.GetDataTable("SELECT * FROM tmp_io_records WHERE file_name = '" + fileName + "' AND valid = '0' OR valid = 'P'").Rows.Count > 0;
        }
        #endregion
    }

    public class Cls_valid
    {
        private string errorText;
        public string ErrorText
        {
            get { return errorText; }
            set { errorText = value; }
        }

        private char validRec;
        public char ValidRec
        {
            get { return validRec; }
            set { validRec = value; }
        }

        public Cls_valid(string errorText, char validRec)
        {
            this.ErrorText = errorText;
            this.ValidRec = validRec;
        }
    }
}


