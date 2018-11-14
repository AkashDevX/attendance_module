using System;
using System.Collections.Generic;
using System.Text;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;

namespace cc_attendance.att_cls_trnxn
{
    public class Cls_Attendance_record
    {
        private string mstr_empid = "";
        private DateTime mstr_clock_in_date ;
        private string mstr_clock_in_time = "";
        private DateTime mstr_clock_out_date ;
        private string mstr_clock_out_time = "";
        private string mstr_download_id = "";
        private char mstr_confirm_state = '0';
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        private int mstr_record_seq=0;
        private int mint_row_no = 0;
        private string mstr_dept_id = "";
        private DBTransaction dbtrnx;
        private string comment;

        public string _Comment
        {
            get { return comment; }
            set { comment = value; }
        }

        public string _EmployeeID
        {
            set { mstr_empid = value; }
            get { return mstr_empid; }
        }

        public DateTime _ClockInDate
        {
            set { mstr_clock_in_date = value; }
            get { return mstr_clock_in_date; }
        }

        public string _ClockInTime
        {
            set { mstr_clock_in_time = value; }
            get { return mstr_clock_in_time; }
        }

        public DateTime _ClockOutDate
        {
            set { mstr_clock_out_date = value; }
            get { return mstr_clock_out_date; }
        }

        public string _ClockOutTime
        {
            set { mstr_clock_out_time = value; }
            get { return mstr_clock_out_time; }
        }

        public string _DownloadId
        {
            set { mstr_download_id = value; }
            get { return mstr_download_id; }
        }

        public char _ConfirmState
        {
            set { mstr_confirm_state = value; }
            get { return mstr_confirm_state; }
        }

        public string _ErrorString
        {
            get { return mstr_errorstring; }
        }

        public string _ErrorCode
        {
            get { return mstr_errorcode; }
        }

        public int _RecordSeq
        {
            set { mstr_record_seq = value; }
            get { return mstr_record_seq; }
        }
        public int _MultiClockRow
        {
            set { mint_row_no = value; }
            get { return mint_row_no; }
        }

        public string _DepartmentID
        {
            set { mstr_dept_id = value; }
            get { return mstr_dept_id; }
        }

        public DBTransaction _Dbtrnx
        {
            set{dbtrnx=value;}
            get{return dbtrnx;}
        }

        public Cls_Attendance_record()
        {
            //
        }

        public Cls_Attendance_record(string employeeID,
            DateTime ckIndate, string ckIntime,
            DateTime ckOutdate, string ckOuttime,
            char confirmState, string dept_id,string down_id,int rec_seq, string comment)
        {
            this.mstr_record_seq=rec_seq;
            this.mstr_download_id = down_id;
            this.mstr_dept_id = dept_id;
            this.mstr_confirm_state = confirmState;
            this.mstr_clock_out_time = ckOuttime;
            this.mstr_clock_out_date = ckOutdate;
            this.mstr_clock_in_time = ckIntime;
            this.mstr_clock_in_date = ckIndate;
            this.mstr_empid = employeeID;
            this._Comment = comment;
        }

        public void Initialise()
        {
            mstr_clock_in_date = DateTime.Today;
            mstr_clock_in_time = "";
            mstr_clock_out_date = DateTime.Today;
            mstr_clock_out_time = "";
            mstr_confirm_state = '0';
            mstr_download_id = "";
            mstr_empid = "";
            mstr_errorcode = "";
            mstr_errorstring = "";
            mstr_record_seq = 0;
            _Comment = "";
        }

        public bool Valid(bool toInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 5 && valid)
            {
                valid = isvalid(toInsert, i);
                i++;
            }
            if (valid)
            {
                mstr_errorcode = "";
                mstr_errorstring = "";
            }
            return valid;
        }
        public static DateTime get_earliest_unconfirmed()
        {
            DateTime mdt_early = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            string sql = "SELECT min(rdata.clock_in_date) as erl_in_date FROM t00_01attendance_raw_data rdata  " +
                         " WHERE rdata.clock_in_date NOT IN (" +
                         "  SELECT clock_in_date FROM t00_01attendance_transit trn " +
                         " WHERE (trn.abnormality IS NULL OR trn.abnormality <>'')) " +
                         " AND rdata.confirmed = '1' ";
            Console.WriteLine(sql);
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            if (dr != null)
            {
                if (dr["erl_in_date"].ToString().Length > 0)
                { mdt_early = DateTime.Parse(dr["erl_in_date"].ToString()); }
            }
            return mdt_early;

        }
        public static DateTime get_last_unconfirmed()
        {
            DateTime mdt_last = new DateTime();
            mdt_last = DateTime.Today;
            string sql = "SELECT min(rdata.clock_in_date) as lst_in_date FROM t00_01attendance_raw_data rdata  " +
                         " WHERE rdata.clock_in_date NOT IN (" +
                         "  SELECT clock_in_date FROM t00_01attendance_transit trn " +
                         " WHERE (trn.abnormality IS NULL OR trn.abnormality <>'')) " +
                         " AND rdata.confirmed = '1' ";
            Console.WriteLine(sql);
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            if (dr != null)
            {
                if (dr["lst_in_date"].ToString().Length > 0)
                { mdt_last = DateTime.Parse(dr["lst_in_date"].ToString()); }
            }
            return mdt_last;
        }
        private bool isvalid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._EmployeeID.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Employee ID ";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("t00_01attendance_raw_data", this._RecordSeq, "record_seq");
                        mstr_errorcode = "CSBUV";
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("t00_01attendance_raw_data", this._RecordSeq, "record_seq");
                        mstr_errorcode = "CVNRT";
                    }
                    break;
                case 3:
                    valid = this._RecordSeq != 0;
                    mstr_errorcode = "CCBNV";
                    break;
                case 4:
                    valid = this._DownloadId.Trim().Length != 0
                        && this._ClockInDate.ToString().Trim().Length != 0
                        && this._ClockInTime.Trim().Length != 0
                        && this._ClockOutDate.ToString().Trim().Length != 0
                        && this._ClockOutTime.Trim().Length != 0
                        && this._ConfirmState.ToString().Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    break;   
            }
            return valid;
        }

        public void Insert(bool isdownload,bool allowMulticlock, int recincrement)
        {
            //multiclicking
            _Dbtrnx.addSqlstmt(GetInsertStmt(isdownload,allowMulticlock, recincrement));
            //multiclicking
            if (!allowMulticlock) { Cls_settings.updateRecSeq(this._RecordSeq, _Dbtrnx); }
        }

        public void Update(string sql)
        {
            _Dbtrnx.addSqlstmt(sql);
        }

        public static void UpdateAttendanceRec(string sql,DBTransaction trnx)
        {
           trnx.addSqlstmt(sql);
        }

        public void DeleteAttendanceRec()
        {
            string sql_1 = "delete from t00_01attendance_raw_data where record_seq="+this._RecordSeq;//mod
            string sql_2 = "delete from t00_01attendance_transit where record_seq="+this._RecordSeq;//mod
            _Dbtrnx.addSqlstmts(new string[]{sql_1,sql_2});                                                            
        }
        public void AcceptAbnormality()
        {
            string sql_2 = "UPDATE t00_01attendance_transit SET abnormality='' where record_seq=" + this._RecordSeq + " AND abnormality <> 'NCLKREC'";//mod
           Cls_Attendance_record attRecc = Cls_Attendance_record.GetAttendanceRec(this._RecordSeq);
           if (!attRecc._ClockOutTime.Equals("00:00") || !attRecc._ClockInTime.Equals("00:00"))
           {
               sql_2 = "UPDATE t00_01attendance_transit SET abnormality='' where record_seq=" + this._RecordSeq;//mod
           }
           else
           {
               //when clock out is 00:00
           }
            
            _Dbtrnx.addSqlstmt(sql_2);
            //DO Not set to pending, always it should be reprocessed and then only accepted last. 
        }

        public void setToDownload()
        {
            string sql_1 = "Update t00_01attendance_raw_data set confirmed='0' where record_seq="+this._RecordSeq;//mod
            string sql_2 = "delete from t00_01attendance_transit where record_seq="+this._RecordSeq;//mod
            _Dbtrnx.addSqlstmts(new string[] { sql_1, sql_2 });                      
        }

        public void SetTopending()
        {
            string sql_1 = "Update t00_01attendance_raw_data set confirmed='1' where record_seq="+this._RecordSeq;//mod
            _Dbtrnx.addSqlstmt(sql_1);
        }

        public void Confirm()
        {
            string sql_1 = "Update t00_01attendance_raw_data set confirmed='2' where record_seq="+this._RecordSeq;//mod
            _Dbtrnx.addSqlstmt(sql_1);
        }
        
        public void Processed()
        {
            string sql_1 = "Update t00_01attendance_raw_data set confirmed='3' where record_seq="+this._RecordSeq;//mod
            _Dbtrnx.addSqlstmt(sql_1);
        }

        public string GetInsertStmt(bool isdownload, bool mltClkns, int recincrement)
        {
            //multiclocking .....
            string sql = "";
            if (mltClkns == true)
            {
                sql = "INSERT INTO t00_01_multi_clockins(emp_id";
                mstr_record_seq = 0;
            }
            else
            {
                sql = "INSERT INTO t00_01attendance_raw_data(emp_id";
                mstr_record_seq = Cls_attn_utility_methods.Get_Last_recseq(LogIn.HR_Connection) + recincrement;
            }
            //multiclocking
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_in_date", this._ClockInDate);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_in_time", this._ClockInTime);
            //if (!isdownload)
            //{
                sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_out_date", this._ClockOutDate);
                sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_out_time", this._ClockOutTime);
            //}
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "dept_id", this._DepartmentID);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "confirmed", this._ConfirmState);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "downl_id", this._DownloadId);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "record_seq", this._RecordSeq);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "att_comment", this._Comment);
            sql += ")values('" + this._EmployeeID + "'";           
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ClockInDate, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ClockInTime, true);
           // if (!isdownload)
           // {
                sql = cls_CreateInsert.InsertValueinSQL(sql, this._ClockOutDate, true);
                sql = cls_CreateInsert.InsertValueinSQL(sql, this._ClockOutTime, true);
           // }
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DepartmentID, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ConfirmState, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DownloadId, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RecordSeq, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Comment, true);
            sql += ")";
            Console.WriteLine(sql);
            return sql;
        }


        public static Cls_Attendance_record GetAttendanceRec(int recordSeq)
        {
            string sql = "";
            sql = "Select * from t00_01attendance_raw_data where  record_seq=" + recordSeq;
          
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Attendance_record matt=null;
            if (dr != null)
            {
                DateTime tmp_indate = new DateTime();//new create_date(1, 1, 1999).newdate;
                if (dr["clock_in_date"].ToString().Trim().Length != 0)
                { tmp_indate = DateTime.Parse(dr["clock_in_date"].ToString()).Date; }

                DateTime tmp_outdate = new DateTime(); //new create_date(1, 1, 1999).newdate;
                if (dr["clock_out_date"].ToString().Trim().Length != 0)
                { tmp_outdate = DateTime.Parse(dr["clock_out_date"].ToString()).Date; }


                matt = new Cls_Attendance_record(dr["emp_id"].ToString(),
                    tmp_indate, dr["clock_in_time"].ToString(),
                    tmp_outdate, dr["clock_out_time"].ToString(),
                    char.Parse(dr["confirmed"].ToString()), dr["dept_id"].ToString(),
                    dr["downl_id"].ToString(), int.Parse(dr["record_seq"].ToString()), dr["att_comment"].ToString());
            }
            return matt;
        }

        public static Cls_Attendance_record[] GetAttendanceRecs(string empid)
        {
            string sql = "Select * from t00_01attendance_raw_data where emp_id='"+ empid+"'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int i = dt.Rows.Count;
            Cls_Attendance_record[] mrec = null;
            if (i > 0)
            {
                mrec = new Cls_Attendance_record[i];
                i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    mrec[i++] = Cls_Attendance_record.GetAttendanceRec(int.Parse(dr["record_seq"].ToString()));
                }
            }
            return mrec;
        }

        public static Cls_Attendance_record[] GetAttendanceRecs(DateTime from,DateTime to)
        {
            string sql = "select * from t00_01attendance_raw_data where clock_in_date > "+from+" and clock_in_date < "+to;
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int i = dt.Rows.Count;
            Cls_Attendance_record[] mrec = null;
            if (i > 0)
            {
                mrec = new Cls_Attendance_record[i];
                i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    mrec[i++] = Cls_Attendance_record.GetAttendanceRec(int.Parse(dr["record_seq"].ToString()));
                }
            }
            return mrec;
        }

        public static Cls_Attendance_record[] GetAttendanceRecsByFromTo(DateTime _from, DateTime _to)
        {
            string sql = "select * from t00_01attendance_raw_data where CONVERT(VARCHAR,clock_in_date,111) >= '" + _from.ToString("yyyy/MM/dd") + "' and CONVERT(VARCHAR,clock_in_date,111) <= '" + _to.ToString("yyyy/MM/dd") + "' ORDER BY emp_id, clock_in_date";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int i = dt.Rows.Count;
            Cls_Attendance_record[] mrec = null;
            if (i > 0)
            {
                mrec = new Cls_Attendance_record[i];
                i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    mrec[i++] = Cls_Attendance_record.GetAttendanceRec(int.Parse(dr["record_seq"].ToString()));
                }
            }
            return mrec;
        }
        #region multi clockin attrecs
        public static Cls_Attendance_record GetMultiAttendanceRec(int rowno)
        {
            string sql = "";
            sql = "Select * from t00_01_multi_clockins where  row_no=" + rowno;

            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Attendance_record matt = null;
            if (dr != null)
            {
                DateTime tmp_indate = new DateTime();//new create_date(1, 1, 1999).newdate;
                if (dr["clock_in_date"].ToString().Trim().Length != 0)
                { tmp_indate = DateTime.Parse(dr["clock_in_date"].ToString()).Date; }

                DateTime tmp_outdate = new DateTime(); //new create_date(1, 1, 1999).newdate;
                if (dr["clock_out_date"].ToString().Trim().Length != 0)
                { tmp_outdate = DateTime.Parse(dr["clock_out_date"].ToString()).Date; }

                matt = new Cls_Attendance_record(dr["emp_id"].ToString(),
                    tmp_indate, dr["clock_in_time"].ToString(),
                    tmp_outdate, dr["clock_out_time"].ToString(),
                    char.Parse(dr["confirmed"].ToString()), dr["dept_id"].ToString(),
                    dr["downl_id"].ToString(), int.Parse(dr["record_seq"].ToString()), dr["att_comment"].ToString());
                matt._MultiClockRow = int.Parse(dr["row_no"].ToString());
            }
            return matt;
        }
        public DateTime latest_out_time(string emp_id, DateTime indate )
        {
            DateTime mdt_latestout = new DateTime();
            mdt_latestout = indate; string str_wrkruleid = "";
            // get the shift for the employee
            string sql = "SELECT * FROM m01_00employee WHERE emp_id = '" + emp_id + "' ";
            DataRow empdr = LogIn.HR_Connection.GetSingleRow(sql);
            if (empdr != null)
            {
                str_wrkruleid = Cls_Att_Rec_Transit.get_work_ruleid(emp_id, indate);
                if (str_wrkruleid != "")
                {
                    Cls_WorkRule mcls_wrkrule = Cls_WorkRule.GetWorkRuleById(str_wrkruleid);
                    mdt_latestout = mcls_wrkrule.latest_out_time(indate);
                }
            }
            return mdt_latestout;
        }
        public static Cls_Attendance_record GetAttendanceWoClockout(string empid, bool mltClkng)
        {
            //multiclocking
            string sql = "";
            if (mltClkng)
            {
                sql = "Select TOP 1 * from t00_01_multi_clockins where emp_id='" + empid
                + "' and (clock_out_time IS NULL OR (clock_out_date = clock_in_date AND clock_out_time='00:00'))  "
                + " and confirmed IN ('0','1') ORDER BY record_seq DESC ";
            }
            else
            {
                sql = "Select TOP 1 * from t00_01attendance_raw_data where emp_id='" + empid
                + "' and (clock_out_time IS NULL OR (clock_out_date = clock_in_date AND clock_out_time='00:00')) "
                + " and confirmed IN ('0','1') ORDER BY record_seq DESC";
            }
            Console.WriteLine(sql);
            DataRow dr = null;
            dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Attendance_record matt = null;
            
            if (dr != null)
            {
                if (mltClkng)
                {
                    matt = Cls_Attendance_record.GetMultiAttendanceRec(int.Parse(dr["row_no"].ToString()));                
                }
                else 
                { 
                    matt = Cls_Attendance_record.GetAttendanceRec(int.Parse(dr["record_seq"].ToString())); 
                }
            }
            return matt;
        }
        
        #endregion multiclokcin recs
    }
}
