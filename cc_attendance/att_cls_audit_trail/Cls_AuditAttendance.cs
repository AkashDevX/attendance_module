using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using SSLib.Classes;
namespace cc_attendance.att_cls_audit_trail
{
    public class Cls_AuditAttendance
    {

        #region Properties      
        
        private string emp_id;
        public string EmployeeID
        {
            get { return emp_id; }
            set { emp_id = value; }
        }

        private DateTime clockInDate;
        public DateTime ClockInDate
        {
            get { return clockInDate; }
            set { clockInDate = value; }
        }

        private string clockInTime;
        public string ClockInTime
        {
            get { return clockInTime; }
            set { clockInTime = value; }
        }

        private string clockOutTime;
        public string ClockOutTime
        {
            get { return clockOutTime; }
            set { clockOutTime = value; }
        }

        private DateTime clockOutDate;
        public DateTime ClockOutDate
        {
            get { return clockOutDate; }
            set { clockOutDate = value; }
        }

        private string dept_id;
        public string DeptartmentID
        {
            get { return dept_id; }
            set { dept_id = value; }
        }

        private char confirmed;
        public char Confirmed
        {
            get { return confirmed; }
            set { confirmed = value; }
        }

        private string downl_id;
        public string DownloadID
        {
            get { return downl_id; }
            set { downl_id = value; }
        }

        private int reqSequence;
        public int ReqSequence
        {
            get { return reqSequence; }
            set { reqSequence = value; }
        }

        private string workrule_id;
        public string WorkruleID
        {
            get { return workrule_id; }
            set { workrule_id = value; }
        }

        private int row_no;
        public int RowNo
        {
            get { return row_no; }
            set { row_no = value; }
        }

        private int wrkrule_status;
        public int WrkruleStatus
        {
            get { return wrkrule_status; }
            set { wrkrule_status = value; }
        }

        private decimal hrsin_Shift;
        public decimal HoursInShift
        {
            get { return hrsin_Shift; }
            set { hrsin_Shift = value; }
        }

        private DateTime modifiedDate;
        public DateTime ModifiedDate
        {
            get { return modifiedDate; }
            set { modifiedDate = value; }
        }

        private string rec_type;
        public string RecordType
        {
            get { return rec_type; }
            set { rec_type = value; }
        }

        private static DataTable dtbAttHistry;
        public static DataTable AttendanceHistoryTable
        {
            get { return dtbAttHistry; }
            set { dtbAttHistry = value; }
        }

        private static DataSet dtsAttHistory;

        public static DataSet AttendanceHistoryDataSet
        {
            get { return Cls_AuditAttendance.dtsAttHistory; }
            set { Cls_AuditAttendance.dtsAttHistory = value; }
        }

        #endregion

        #region Constructors
        public Cls_AuditAttendance(string _empId, DateTime _clockInDate, string _clockInTime,DateTime _clockOutDate, string _clockOutTime,
            string _deptId, char _confirmed,string _downldID, int _reqSequeance, string _workRulID,int _rowNo,
            int _wrkRuleStatus, decimal _hrsInShift, DateTime _modfiedDate, string _recordType)
        {
            this.EmployeeID = _empId;
            this.ClockInDate = _clockInDate;
            this.ClockInTime = _clockInTime;
            this.ClockOutDate = _clockOutDate;
            this.ClockOutTime = _clockOutTime;
            this.DeptartmentID = _deptId;
            this.Confirmed = _confirmed;
            this.DownloadID = _downldID;
            this.ReqSequence = _reqSequeance;
            this.WorkruleID = _workRulID;
            this.RowNo = _rowNo;
            this.WrkruleStatus = _wrkRuleStatus;
            this.HoursInShift = _hrsInShift;
            this.ModifiedDate = _modfiedDate;
            this.RecordType = _recordType;
        }
        public Cls_AuditAttendance()
        {
        }
        public Cls_AuditAttendance(string _empId)
        {
            this.EmployeeID = _empId;
        }
        public Cls_AuditAttendance(DateTime _modifieddate)
        {
            this.ModifiedDate = _modifieddate;
        }

        #endregion

        #region Methods
        public static Cls_AuditAttendance[] GetAttendanceHistory()
        {
            Cls_AuditAttendance[] obj_aduAtt = null;
            string sql = "SELECT emp_id as EmployeeID, clock_in_date as 'Clock In Date', clock_in_time AS 'In Time', clock_out_date AS 'Clock Out Date', " +
                         "clock_out_time AS 'Out Time', dept_id AS DepartmentID, confirmed AS Confirmed, downl_id AS 'DownloadID', " +
                         "wrkrule_status AS 'Workrule Status', record_seq AS 'Record Sequence', work_rule AS Workrule, row_no AS 'Row No', " +
                         "hrs_in_shift AS 'Hours In Shift', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM t00_01attendance_raw_data_History " +
                         "ORDER BY modified_date, emp_id  ASC";
            AttendanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AttendanceHistoryDataSet.Tables[0];
            obj_aduAtt = new Cls_AuditAttendance[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {
                    obj_aduAtt[i] = new Cls_AuditAttendance(dr["EmployeeID"].ToString(), DateTime.Parse(dr["Clock In Date"].ToString()), dr["In Time"].ToString(),
                       DateTime.Parse(dr["Clock Out Date"].ToString()), dr["Out Time"].ToString(), dr["DepartmentID"].ToString(), Convert.ToChar(dr["Confirmed"]),
                       dr["DownloadID"].ToString(), int.Parse("0" + dr["Record Sequence"].ToString()), dr["Workrule"].ToString(), int.Parse("0" + dr["Row No"].ToString()),
                       int.Parse("0" + dr["Workrule Status"].ToString()), decimal.Parse("0" + dr["Hours In Shift"].ToString()), (DateTime)dr["Modified Date"], dr["Transaction Type"].ToString());
                   
                }
            }
            AttendanceHistoryTable = dtb;
            return obj_aduAtt;
        }
        public static Cls_AuditAttendance[] GetAttendanceHistory(DateTime _date, string _recType)
        {
            Cls_AuditAttendance[] obj_aduAtt = null;
            string sql = "SELECT emp_id as EmployeeID, clock_in_date as 'Clock In Date', clock_in_time AS 'In Time', clock_out_date AS 'Clock Out Date', " +
                         "clock_out_time AS 'Out Time', dept_id AS DepartmentID, confirmed AS Confirmed, downl_id AS 'DownloadID', " +
                         "wrkrule_status AS 'Workrule Status', record_seq AS 'Record Sequence', work_rule AS Workrule, row_no AS 'Row No', " +
                         "hrs_in_shift AS 'Hours In Shift', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM t00_01attendance_raw_data_History " +
                         "WHERE CONVERT(VARCHAR,modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "'" +
                         "AND rec_type LIKE '" + _recType + "' " +
                         "ORDER BY modified_date, emp_id  ASC";

            AttendanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AttendanceHistoryDataSet.Tables[0];
            obj_aduAtt = new Cls_AuditAttendance[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {

                    obj_aduAtt[i] = new Cls_AuditAttendance(dr["EmployeeID"].ToString(), DateTime.Parse(dr["Clock In Date"].ToString()), dr["In Time"].ToString(),
                       DateTime.Parse(dr["Clock Out Date"].ToString()), dr["Out Time"].ToString(), dr["DepartmentID"].ToString(), Convert.ToChar(dr["Confirmed"]),
                       dr["DownloadID"].ToString(), int.Parse("0" + dr["Record Sequence"].ToString()), dr["Workrule"].ToString(), int.Parse("0" + dr["Row No"].ToString()),
                       int.Parse("0" + dr["Workrule Status"].ToString()), decimal.Parse("0" + dr["Hours In Shift"].ToString()), (DateTime)dr["Modified Date"], dr["Transaction Type"].ToString());

                }
            }
            AttendanceHistoryTable = dtb;
            return obj_aduAtt;
        }
        public static Cls_AuditAttendance[] GetAttendanceHistory(DateTime _date, string _recType, string _empID)
        {
            Cls_AuditAttendance[] obj_aduAtt = null;
            string sql = "SELECT emp_id as EmployeeID, clock_in_date as 'Clock In Date', clock_in_time AS 'In Time', clock_out_date AS 'Clock Out Date', " +
                         "clock_out_time AS 'Out Time', dept_id AS DepartmentID, confirmed AS Confirmed, downl_id AS 'DownloadID', " +
                         "wrkrule_status AS 'Workrule Status', record_seq AS 'Record Sequence', work_rule AS Workrule, row_no AS 'Row No', " +
                         "hrs_in_shift AS 'Hours In Shift', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM t00_01attendance_raw_data_History " +
                         "WHERE CONVERT(VARCHAR,modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "' " +
                         "AND rec_type LIKE '" + _recType + "' " +
                         "AND emp_id LIKE '" + _empID + "'";

            AttendanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AttendanceHistoryDataSet.Tables[0];
            obj_aduAtt = new Cls_AuditAttendance[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {

                    obj_aduAtt[i] = new Cls_AuditAttendance(dr["EmployeeID"].ToString(), DateTime.Parse(dr["Clock In Date"].ToString()), dr["In Time"].ToString(),
                       DateTime.Parse(dr["Clock Out Date"].ToString()), dr["Out Time"].ToString(), dr["DepartmentID"].ToString(), Convert.ToChar(dr["Confirmed"]),
                       dr["DownloadID"].ToString(), int.Parse("0" + dr["Record Sequence"].ToString()), dr["Workrule"].ToString(), int.Parse("0" + dr["Row No"].ToString()),
                       int.Parse("0" + dr["Workrule Status"].ToString()), decimal.Parse("0" + dr["Hours In Shift"].ToString()), (DateTime)dr["Modified Date"], dr["Transaction Type"].ToString());

                }
            }
            AttendanceHistoryTable = dtb;
            return obj_aduAtt;
        }
        public static DataTable GetAllAlwanceHistory(DateTime _dateFrom, DateTime _dateTo, string _rec_type, string _empId, string _empName)
        {
            string sql = "SELECT attRaw.emp_id as EmployeeID, clock_in_date as 'Clock In Date', clock_in_time AS 'In Time', clock_out_date AS 'Clock Out Date', " +
                         "clock_out_time AS 'Out Time', attRaw.dept_id AS DepartmentID, confirmed AS Confirmed, downl_id AS 'DownloadID', " +
                         "wrkrule_status AS 'Workrule Status', record_seq AS 'Record Sequence', work_rule AS Workrule, row_no AS 'Row No', " +
                         "hrs_in_shift AS 'Hours In Shift', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +

                        "FROM t00_01attendance_raw_data_History attRaw " +
                        "INNER JOIN m01_00employee emp_hist ON emp_hist.emp_id = attRaw.emp_id "+
                        "WHERE CONVERT(VARCHAR,attRaw.modified_date,111) >= '" + _dateFrom.ToString("yyyy/MM/dd") + "' " +
                        "AND CONVERT(VARCHAR,attRaw.modified_date,111) <= '" + _dateTo.ToString("yyyy/MM/dd") + "' " +
                        "AND attRaw.rec_type LIKE '" + _rec_type + "' " +
                        "AND attRaw.emp_id LIKE '" + _empId + "' " +
                        "AND emp_hist.emp_name LIKE '" + _empName + "' " +
                        "ORDER BY attRaw.modified_date, attRaw.emp_id  ASC";

            AttendanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AttendanceHistoryDataSet.Tables[0];
            return dtb;
        }
        public static Cls_AuditAttendance[] GetAttendanceHistory(DateTime _from, DateTime _to, string _recType)
        {
            Cls_AuditAttendance[] obj_aduAtt = null;
            string sql = "SELECT emp_id as EmployeeID, clock_in_date as 'Clock In Date', clock_in_time AS 'In Time', clock_out_date AS 'Clock Out Date', " +
                         "clock_out_time AS 'Out Time', dept_id AS DepartmentID, confirmed AS Confirmed, downl_id AS 'DownloadID', " +
                         "wrkrule_status AS 'Workrule Status', record_seq AS 'Record Sequence', work_rule AS Workrule, row_no AS 'Row No', " +
                         "hrs_in_shift AS 'Hours In Shift', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM t00_01attendance_raw_data_History " +
                         "WHERE CONVERT(VARCHAR,modified_date,111) >= '" + _from.ToString("yyyy/MM/dd") + "'" +
                         "AND CONVERT(VARCHAR,modified_date,111) <= '" + _from.ToString("yyyy/MM/dd") + "'" +
                         "AND rec_type LIKE '" + _recType + "' " +
                         "ORDER BY modified_date, emp_id  ASC";

            AttendanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AttendanceHistoryDataSet.Tables[0];

            obj_aduAtt = new Cls_AuditAttendance[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {

                    obj_aduAtt[i] = new Cls_AuditAttendance(dr["EmployeeID"].ToString(), DateTime.Parse(dr["Clock In Date"].ToString()), dr["In Time"].ToString(),
                       DateTime.Parse(dr["Clock Out Date"].ToString()), dr["Out Time"].ToString(), dr["DepartmentID"].ToString(), Convert.ToChar(dr["Confirmed"]),
                       dr["DownloadID"].ToString(), int.Parse("0" + dr["Record Sequence"].ToString()), dr["Workrule"].ToString(), int.Parse("0" + dr["Row No"].ToString()),
                       int.Parse("0" + dr["Workrule Status"].ToString()), decimal.Parse("0" + dr["Hours In Shift"].ToString()), (DateTime)dr["Modified Date"], dr["Transaction Type"].ToString());

                }
            }
            AttendanceHistoryTable = dtb;
            return obj_aduAtt;
        }
        public static Cls_AuditAttendance[] GetAttendanceHistory(string _recType)
        {
            Cls_AuditAttendance[] obj_aduAtt = null;
            string sql = "SELECT emp_id as EmployeeID, clock_in_date as 'Clock In Date', clock_in_time AS 'In Time', clock_out_date AS 'Clock Out Date', " +
                         "clock_out_time AS 'Out Time', dept_id AS DepartmentID, confirmed AS Confirmed, downl_id AS 'DownloadID', " +
                         "wrkrule_status AS 'Workrule Status', record_seq AS 'Record Sequence', work_rule AS Workrule, row_no AS 'Row No', " +
                         "hrs_in_shift AS 'Hours In Shift', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM t00_01attendance_raw_data_History " +
                         "WHERE rec_type LIKE '" + _recType + "' " +
                         "ORDER BY modified_date, emp_id  ASC";

            AttendanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AttendanceHistoryDataSet.Tables[0];

            obj_aduAtt = new Cls_AuditAttendance[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {
                    obj_aduAtt[i] = new Cls_AuditAttendance(dr["EmployeeID"].ToString(), DateTime.Parse(dr["Clock In Date"].ToString()), dr["In Time"].ToString(),
                       DateTime.Parse(dr["Clock Out Date"].ToString()), dr["Out Time"].ToString(), dr["DepartmentID"].ToString(), Convert.ToChar(dr["Confirmed"]),
                       dr["DownloadID"].ToString(), int.Parse("0" + dr["Record Sequence"].ToString()), dr["Workrule"].ToString(), int.Parse("0" + dr["Row No"].ToString()),
                       int.Parse("0" + dr["Workrule Status"].ToString()), decimal.Parse("0" + dr["Hours In Shift"].ToString()), (DateTime)dr["Modified Date"], dr["Transaction Type"].ToString());

                }
            }
            AttendanceHistoryTable = dtb;
            return obj_aduAtt;
        }
        public static Cls_AuditAttendance[] GetAttendanceHistoryDate(string _recType)
        {
            Cls_AuditAttendance[] obj_aduAtt = null;
            string sql = "SELECT DISTINCT(CONVERT(VARCHAR,modified_date,101))AS modified_date FROM t00_01attendance_raw_data_History " +
                         "WHERE rec_type LIKE '" + _recType + "'";

            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);
            obj_aduAtt = new Cls_AuditAttendance[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {
                    obj_aduAtt[i] = new Cls_AuditAttendance(DateTime.Parse(dr["modified_date"].ToString()));

                }
            }
            AttendanceHistoryTable = dtb;
            return obj_aduAtt;
        }
        public static Cls_AuditAttendance[] GetEmployeeIDsByDate(DateTime _date, string _rec_type)
        {
            Cls_AuditAttendance[] obj_adutAtt = null;
            string sql = "SELECT DISTINCT emp_id FROM t00_01attendance_raw_data_History " +
                         "WHERE CONVERT(VARCHAR, modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "' " +
                         "AND rec_type LIKE '" + _rec_type + "'";
            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);
            obj_adutAtt = new Cls_AuditAttendance[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i];
                obj_adutAtt[i] = new Cls_AuditAttendance(dr["emp_id"].ToString());
            }
            return obj_adutAtt;
        }
        #endregion
    }
}
