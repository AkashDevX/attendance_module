using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_master;

namespace cc_attendance.att_cls_trnxn
{
    public class Cls_Att_Rec_Transit
    {
        private Cls_Attendance_record mstr_row_rec;
        private string mstr_ab = "";
        private string msr_anal_wr = "";
        private DBTransaction mstr_trnx;
        private string mstr_error_code = "";
        private string mstr_error_string = "";

        public Cls_Attendance_record _RowRecord
        {
            set { mstr_row_rec = value; }
            get { return mstr_row_rec; }
        }

        public string _Abnormality
        {
            set { mstr_ab = value; }
            get { return mstr_ab; }
        }

        public string _Analysed_wkrule
        {
            set { msr_anal_wr = value; }
            get { return msr_anal_wr; }
        }

        public string _ErrorCode
        {
            get { return mstr_error_code; }
        }

        public string _ErrorString
        {
            get { return mstr_error_string; }
        }

        public DBTransaction _DBTrnxn
        {
            set { mstr_trnx = value; }
            get { return mstr_trnx; }
        }

        public Cls_Att_Rec_Transit()
        {
            //_RowRecord = new Cls_Attendance_record();
        }

        public void Analyse()
        {
            AssignWorkRule();
            if (this._Analysed_wkrule.Trim().Length == 0)
                this._Abnormality = "No Abnormality";
            else if (this._RowRecord._ClockOutDate.Trim().Length == 0 || this._RowRecord._ClockOutTime.Trim().Length == 0)
            {
                this._Abnormality = "No Clock out Record";
            }
            else if (WorkHrsAbnormal())
            {
                this._Abnormality = "Work hour Mismatch";
            }
            else if (AttendnaceRecAbnormal())
            {
                this._Abnormality = "Conflict with leave Record";
            }
            else
            {
                this._Abnormality = "";
            }           
        }

        public void insert()
        {
            this._DBTrnxn.addSqlstmt(genarateInsertStatement());
        }

        private string genarateInsertStatement()
        {
            string sql = "INSERT INTO t00_01attendance_transit(emp_id";
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_in_date", this._RowRecord._ClockInDate);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_in_time", this._RowRecord._ClockInTime);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_out_date", this._RowRecord._ClockOutDate);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_out_time", this._RowRecord._ClockOutTime);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "abnormality", this._Abnormality);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "work_rule", this._Analysed_wkrule);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "dept_id", this._RowRecord._DepartmentID);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "downl_id", this._RowRecord._DownloadId);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "record_seq", this._RowRecord._RecordSeq);
            sql += ")values('" + this._RowRecord._EmployeeID + "'";
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._ClockInDate, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, float.Parse(this._RowRecord._ClockInTime), false);
            if (this._RowRecord._ClockOutTime!="")
            {
                sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._ClockOutDate, true);
                sql = cls_CreateInsert.InsertValueinSQL(sql, float.Parse(this._RowRecord._ClockOutTime), false);
            }
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Abnormality, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Analysed_wkrule, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._DepartmentID, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._DownloadId, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._RecordSeq, false);
            sql += ")";
            return sql;
        }

        public void AssignWorkRule()
        {
            string sql= "select * from t01_02roster where emp_id='"+this._RowRecord._EmployeeID+"'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            if (dr != null)
            {
                this._Analysed_wkrule = dr["work_rule"].ToString();
            }
            else
            {
                try
                {
                    string shiftid = cls_employee.Get_EmployeeByID(this._RowRecord._EmployeeID)._DefaultShift;
                    int dayofweek = (int)DateTime.Parse(this._RowRecord._ClockInDate).DayOfWeek;
                    this._Analysed_wkrule = Cls_Shift.GetShiftById(shiftid)._Workrules_inshift[dayofweek]._WorkRule;
                }
                catch (NullReferenceException ee)
                { System.Windows.Forms.MessageBox.Show("Cannot find respective default shift for Employee"); }
            }

        }

        public bool WorkHrsAbnormal()
        {
            float tin = float.Parse(this._RowRecord._ClockInTime);
            float tout = float.Parse(this._RowRecord._ClockOutTime);
            float duration = tout - tin;
            if (duration < 0)
            { duration += 2400; }
            return duration/100 > Cls_WorkRule.GetWorkRuleById(this._Analysed_wkrule)._Duration;
        }

        public bool AttendnaceRecAbnormal()
        {
            //
            return false;
        }

        public static Cls_Att_Rec_Transit[] getAllRecords(string abnormility)
        {
            string sql = "Select record_seq,emp_id,work_rule,abnormality from t00_01attendance_transit "
                        + "where abnormality='" + abnormility + "' GROUP by emp_id,abnormality,work_rule,record_seq";

            if (abnormility == "")
            { sql = "Select * from t00_01attendance_transit where abnormality is null"; }
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int i = dt.Rows.Count;
            Cls_Att_Rec_Transit[] att_rec_tr = new Cls_Att_Rec_Transit[i];
            if (i > 0)
            {
                i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    att_rec_tr[i] = new Cls_Att_Rec_Transit();
                    att_rec_tr[i]._RowRecord = Cls_Attendance_record.GetAttendanceRec(int.Parse(dr["record_seq"].ToString()));
                    att_rec_tr[i]._Analysed_wkrule = dr["work_rule"].ToString();
                    att_rec_tr[i++]._Abnormality = dr["abnormality"].ToString();
                }
            }
            return att_rec_tr;
        }
        public static Cls_Att_Rec_Transit[] getAllRecordsByEmpId(string pemp_id)
        {
            string sql = "Select * from t00_01attendance_transit where abnormality ='Work hour Mismatch' and emp_id='" + pemp_id + "'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int i = dt.Rows.Count;
            Cls_Att_Rec_Transit[] att_rec_tr = new Cls_Att_Rec_Transit[i];
            if (i > 0)
            {
                i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    att_rec_tr[i] = new Cls_Att_Rec_Transit();
                    att_rec_tr[i]._RowRecord = Cls_Attendance_record.GetAttendanceRec(int.Parse(dr["record_seq"].ToString()));
                    att_rec_tr[i]._Analysed_wkrule = dr["work_rule"].ToString();
                    att_rec_tr[i++]._Abnormality = dr["abnormality"].ToString();
                }
            }
            return att_rec_tr;
        }

        public void deleteTransitRec(DBTransaction dbtrnx)
        {
            dbtrnx.addSqlstmt("delete from t00_01attendance_transit where record_seq=" + this._RowRecord._RecordSeq);
        }
    }
}

