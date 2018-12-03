using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;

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
            this._Abnormality = ""; this._Analysed_wkrule = "";
            if(!Cls_attn_utility_methods.ValueFoundInTable("m01_00employee",this._RowRecord._EmployeeID,"emp_id"))
            {
                this._Abnormality = "NOEMP";
            }
            else
            {
                AssignWorkRule();
                if (this._Analysed_wkrule.Trim().Length == 0)
                {
                    this._Abnormality = "NWRKRL"; 
                }
                else if (invalid_clck_time())
                {
                    this._Abnormality = "NCLKREC";
                }
                else if (ClockinDataAbnormal())
                {
                    this._Abnormality = "ABNINFO";
                }
                else if (WorkHrsAbnormal())
                {
                    this._Abnormality = "DURMSM";
                }
                else if (AttendnaceRecAbnormal())
                {
                    this._Abnormality = "CNFLVE";
                }
            }
        }
        private bool invalid_clck_time()
        {
            bool abnormal = false;
            if (this._RowRecord._ClockOutDate.ToString().Trim().Length == 0 || this._RowRecord._ClockOutTime.Trim().Length == 0)
            {
                abnormal = true;
            }
            else if (this._RowRecord._ClockOutDate == this._RowRecord._ClockInDate && this._RowRecord._ClockOutTime=="00:00")
            {
                abnormal = true;
            }
            return abnormal;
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
            if (this._RowRecord._ClockOutTime != "")
            {
                sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_out_date", this._RowRecord._ClockOutDate);
                sql = cls_CreateInsert.InsertFldNameinSQL(sql, "clock_out_time", this._RowRecord._ClockOutTime);
            }
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "abnormality", this._Abnormality);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "work_rule", this._Analysed_wkrule);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "dept_id", this._RowRecord._DepartmentID);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "downl_id", this._RowRecord._DownloadId);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "record_seq", this._RowRecord._RecordSeq);
            sql += ")values('" + this._RowRecord._EmployeeID + "'";
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._ClockInDate, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._ClockInTime, true);
            if (this._RowRecord._ClockOutTime!="")
            {
                sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._ClockOutDate, true);
                sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._ClockOutTime, true);
            }
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Abnormality, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Analysed_wkrule, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._DepartmentID, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._DownloadId, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._RowRecord._RecordSeq, false);
            sql += ")";
            Console.WriteLine(sql);
            return sql;
        }

        public void AssignWorkRule()
        {
            this._Analysed_wkrule = "";
            this._Analysed_wkrule = Cls_Att_Rec_Transit.get_work_ruleid(this._RowRecord._EmployeeID, this._RowRecord._ClockInDate);

        }
        public static string get_work_ruleid(string empid, DateTime indate)
        {
            string str_wrkruleid = "";
            string sql = "SELECT * from t01_02roster where emp_id='" + empid + "' and ros_date='" + indate + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            if (dr != null)
            {
                str_wrkruleid = dr["work_rule"].ToString();
            }
            else
            {
                try
                {
                    string shiftid = cls_employee.Get_EmployeeByID(empid)._DefaultShift;
                    // int dayofweek = (int)DateTime.Parse(this._RowRecord._ClockInDate).DayOfWeek;
                    int dayofweek = (int)indate.DayOfWeek;
                    str_wrkruleid = Cls_Shift.GetShiftById(shiftid)._Workrules_inshift[dayofweek]._WorkRule;
                }
                catch (NullReferenceException ee)
                {
                    Console.WriteLine(ee.Message);
                }
            }
            return str_wrkruleid;
        }

        public bool WorkHrsAbnormal()
        {
            bool abnormal = false;
            DateTime time_in = this._RowRecord._ClockInDate.Add(Cls_attn_utility_methods.spanduration(this._RowRecord._ClockInTime));
           
            DateTime time_out = this._RowRecord._ClockOutDate.Add(Cls_attn_utility_methods.spanduration(this._RowRecord._ClockOutTime));

            Cls_WorkRule mworlkr = Cls_WorkRule.GetWorkRuleById(this._Analysed_wkrule);
            TimeSpan stdworkhr = new TimeSpan(0, (int)(mworlkr._Duration * 60), 0);
            TimeSpan atwork = time_out - time_in;
            int alwd_hrvariation = int.Parse("0"+Cls_attn_utility_methods.get_setting_value("NONABHR", LogIn.HR_Connection));
            TimeSpan alwd_wrkhr = new TimeSpan(0,(alwd_hrvariation*60),0);
            
            if (stdworkhr != atwork)
            {
               if (alwd_wrkhr + stdworkhr   < atwork)
                { abnormal = true; }
                else if ( stdworkhr - alwd_wrkhr > atwork)
                {abnormal = true;}
            }

            return abnormal;
        }
        /// <summary>
        /// This checks if the start and end times for the day is abnormal. 
        /// Because one can work for the correct duration of the shift but in and out times may look
        /// wiered
        /// </summary>
        /// <returns></returns>
        public bool ClockinDataAbnormal()
        {
            bool abnormal = false;

            DateTime time_in = this._RowRecord._ClockInDate.Add(Cls_attn_utility_methods.spanduration(this._RowRecord._ClockInTime));

            
            DateTime time_out = this._RowRecord._ClockOutDate.Add(Cls_attn_utility_methods.spanduration(this._RowRecord._ClockOutTime));

            Cls_WorkRule mworlkr = Cls_WorkRule.GetWorkRuleById(this._Analysed_wkrule);
            TimeSpan stdworkhr = new TimeSpan(0, (int)(mworlkr._Duration * 60), 0);

            TimeSpan stdstart = new TimeSpan(mworlkr._StartTime.Hour,mworlkr._StartTime.Minute,mworlkr._StartTime.Second);

            DateTime allowed_in = this._RowRecord._ClockInDate.Add(stdstart);
            allowed_in = allowed_in.AddMinutes(double.Parse(mworlkr._GracePeriod.ToString()));
            double non_ablatein = double.Parse("0" + Cls_attn_utility_methods.get_setting_value("NONABLTEIN", LogIn.HR_Connection));
            allowed_in =  allowed_in.AddMinutes(non_ablatein); 


            DateTime allowed_out  = time_in.Add(stdworkhr);
            allowed_out  = allowed_out.AddMinutes(double.Parse(mworlkr._GracePeriod.ToString())*(-1));
            double non_aberlyout = double.Parse("0"+Cls_attn_utility_methods.get_setting_value("NONABERLOT", LogIn.HR_Connection));
            allowed_out = allowed_out.AddMinutes(non_aberlyout * (-1));

           
            // duration 
            if (allowed_in < time_in || allowed_out > time_out)
            {
                abnormal = true;
            }

            return abnormal;

        }
       
        public bool AttendnaceRecAbnormal()
        {
            //
            return false;
        }

        public static Cls_Att_Rec_Transit[] getAllRecords(string abnormility,string _dept_id)
        {

            //string sql = "Select record_seq,emp_id,work_rule,abnormality from t00_01attendance_transit "
            //            + "where abnormality='" + abnormility + "' GROUP by emp_id,abnormality,work_rule,record_seq";

            string sql = "Select tr.record_seq,tr.emp_id,tr.work_rule,tr.abnormality from t00_01attendance_transit tr "   
                     + "where tr.abnormality='" + abnormility + "' GROUP by tr.emp_id,tr.abnormality,tr.work_rule,tr.record_seq";         
            
            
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

        public static Cls_Att_Rec_Transit[] getAllRecordsByEmpId(string pemp_id, string pabnrm)
        {
            string sql = "Select * from t00_01attendance_transit where abnormality ='" + pabnrm + "' "
                        +"and emp_id='" + pemp_id + "'";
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

        #region modification get All abnormilities for employee - 2011-04-06

        public static Cls_Att_Rec_Transit[] getAllAbnmByEmployee(string pEmpID)
        {
            string _sqlNew = "EXEC sp_allabn_emp '" + pEmpID + "' ";
            Console.WriteLine(_sqlNew);
            DataTable _dt = LogIn.HR_Connection.GetDataTable(_sqlNew);
            int i = _dt.Rows.Count;
            Cls_Att_Rec_Transit[] att_rec_tr = new Cls_Att_Rec_Transit[i];
            if (i > 0)
            {
                i = 0;
                foreach (DataRow dr in _dt.Rows)
                {
                    att_rec_tr[i] = new Cls_Att_Rec_Transit();
                    att_rec_tr[i]._RowRecord = Cls_Attendance_record.GetAttendanceRec(int.Parse(dr["record_seq"].ToString()));
                    att_rec_tr[i]._Analysed_wkrule = dr["work_rule"].ToString();
                    att_rec_tr[i]._Abnormality = dr["abnormality"].ToString();
                    i++;
                }
            }
            return att_rec_tr;
        }

        #endregion

        public static cls_employee[] getAllEmployeesAbm(string ab_type, string dept_id)
        {
            cls_employee[] emp_abm = null;

            string sql = "Select DISTINCT trn.emp_id FROM t00_01attendance_transit trn"
                               + " INNER JOIN m01_00employee emp ON emp.emp_id = trn.emp_id ";
                              
            
            if (ab_type == "ALL")
            {
                //- sql +=  " WHERE abnormality NOT IN('NOEMP', 'NWRKRL')";
                sql += " WHERE abnormality NOT IN('') AND trn.dept_id LIKE '" + dept_id + "'";
            }
            else
            {
                sql += " where abnormality ='" + ab_type + "' AND trn.dept_id LIKE '" + dept_id  + "'";
            }
            Console.WriteLine(sql);

            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int i = 0;
            if (dt.Rows.Count > 0)
            {
                emp_abm = new cls_employee[dt.Rows.Count];
                foreach (DataRow dr in dt.Rows)
                {
                    emp_abm[i] = cls_employee.Get_EmployeeByID(dr["emp_id"].ToString());
                    i++;
                }
            }
            return emp_abm;
        }
        public void update_raw_work_rule(DBTransaction dbtrnx)
        {
            dbtrnx.addSqlstmt("UPDATE t00_01attendance_raw_data SET work_rule = '"+this._Analysed_wkrule+"' where record_seq=" + this._RowRecord._RecordSeq);

        }
        public void deleteTransitRec(DBTransaction dbtrnx)
        {
            dbtrnx.addSqlstmt("delete from t00_01attendance_transit where record_seq=" + this._RowRecord._RecordSeq);
        }
        public static Cls_Att_Rec_Transit[] get_records_to_process()
        {
            string sql = "SELECT trn.* FROM  t00_01attendance_transit  trn INNER JOIN t00_01attendance_raw_data rawd " +
                        "ON rawd.record_seq = trn.record_seq  " +
                        "WHERE rawd.confirmed='2' ORDER BY trn.emp_id, trn.clock_in_date, trn.record_seq ";
            Console.WriteLine(sql);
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
    }
}

