using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using SSLib.Classes;
namespace cc_attendance.att_cls_audit_trail
{
    public class Cls_AuditAllowances
    {
        #region Properties
        private string emp_id;
        public string EmployeeID
        {
            get { return emp_id; }
            set { emp_id = value; }
        }

        private string allowance_code;
        public string AllowanceCode
        {
            get { return allowance_code; }
            set { allowance_code = value; }
        }

        private decimal amount_applied;
        public decimal AmountApplied
        {
            get { return amount_applied; }
            set { amount_applied = value; }
        }

        private string strat_from;
        public string StratFrom
        {
            get { return strat_from; }
            set { strat_from = value; }
        }

        private string end_by;
        public string EndBy
        {
            get { return end_by; }
            set { end_by = value; }
        }

        private DateTime modified_date;
        public DateTime ModifiedDate
        {
            get { return modified_date; }
            set { modified_date = value; }
        }

        private string rec_type;
        public string RecordType
        {
            get { return rec_type; }
            set { rec_type = value; }
        }

        private static DataTable dtbAlwHistry;
        public static DataTable AllowanceHistoryTable
        {
            get { return dtbAlwHistry; }
            set { dtbAlwHistry = value; }
        }

        private static DataSet dtsAlwHistory;

        public static DataSet AllowanceHistoryDataSet
        {
            get { return Cls_AuditAllowances.dtsAlwHistory; }
            set { Cls_AuditAllowances.dtsAlwHistory = value; }
        }

        #endregion

        #region Constructors
         public Cls_AuditAllowances()
        {
        }
        public Cls_AuditAllowances(string _emp_id)
        {
            this.EmployeeID = _emp_id;
        }
        public Cls_AuditAllowances(DateTime _date)
        {
            this.ModifiedDate = _date;
        }
        public Cls_AuditAllowances(string _empId, string _alwnceCode, decimal _amountAplld,
            string _startFrom, string _endBy, DateTime _modifedDate, string _recType)
        {
            this.emp_id = _empId;
            this.AllowanceCode = _alwnceCode;
            this.AmountApplied = _amountAplld;
            this.StratFrom = _startFrom;
            this.ModifiedDate = _modifedDate;
            this.RecordType = _recType;
        }
       
        #endregion

        #region Methods
        public static Cls_AuditAllowances[] GetAllAlwanceHistory()
        {
           Cls_AuditAllowances[] obj_adutEmp = null;
           string sql = "SELECT emp_id AS 'Employee ID', allownace_code AS 'Allowance Code', amount_applied AS 'Amount Applied', " +
                        "start_from AS 'Start From', endby AS 'End By', row_id as 'Row ID', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM m04_01allowance_emp_history " +
                        "ORDER BY modified_date, emp_id  ASC";
           AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = AllowanceHistoryDataSet.Tables[0];
           obj_adutEmp = new Cls_AuditAllowances[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               DataRow dr = dtb.Rows[i]; ;
               Cls_AuditAllowances obj_emp = null;
               if (dr != null)
               {
                   obj_adutEmp[i] = new Cls_AuditAllowances(dr["Employee ID"].ToString(), dr["Allowance Code"].ToString(),
                  (decimal)dr["Amount Applied"], dr["Start From"].ToString(), dr["End By"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
               }
           }
           AllowanceHistoryTable = dtb;
           return obj_adutEmp;
        }
        public static Cls_AuditAllowances[] GetAllAlwanceHistory(DateTime _date, string _recType)
        {
            Cls_AuditAllowances[] obj_adutEmp = null;
            string sql = "SELECT emp_id AS 'Employee ID', allownace_code AS 'Allowance Code', amount_applied AS 'Amount Applied', " +
                         "start_from AS 'Start From', endby AS 'End By', row_id as 'Row ID', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM m04_01allowance_emp_history " +
                         "WHERE CONVERT(VARCHAR,modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "'" +
                         "AND rec_type LIKE '" + _recType + "' " +
                         "ORDER BY modified_date, emp_id  ASC";

            AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AllowanceHistoryDataSet.Tables[0];
            obj_adutEmp = new Cls_AuditAllowances[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                Cls_AuditAllowances obj_emp = null;
                if (dr != null)
                {
                    obj_adutEmp[i] = new Cls_AuditAllowances(dr["Employee ID"].ToString(), dr["Allowance Code"].ToString(),
                  (decimal)dr["Amount Applied"], dr["Start From"].ToString(), dr["End By"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
                }
            }
            AllowanceHistoryTable = dtb;
            return obj_adutEmp;
        }
        public static Cls_AuditAllowances[] GetAllAlwanceHistory(DateTime _date, string _recType, string _empID)
        {
            Cls_AuditAllowances[] obj_adutEmp = null;
            string sql = "SELECT emp_id AS 'Employee ID', allownace_code AS 'Allowance Code', amount_applied AS 'Amount Applied', " +
                         "start_from AS 'Start From', endby AS 'End By', row_id as 'Row ID', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM m04_01allowance_emp_history " +
                         "WHERE CONVERT(VARCHAR,modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "'" +
                         "AND rec_type LIKE '" + _recType + "' " +
                         "AND emp_id LIKE '" + _empID + "' " +
                         "ORDER BY modified_date, emp_id  ASC";

            AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AllowanceHistoryDataSet.Tables[0];
            obj_adutEmp = new Cls_AuditAllowances[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {
                    obj_adutEmp[i] = new Cls_AuditAllowances(dr["Employee ID"].ToString(), dr["Allowance Code"].ToString(),
                  (decimal)dr["Amount Applied"], dr["Start From"].ToString(), dr["End By"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
                }
            }
            AllowanceHistoryTable = dtb;
            return obj_adutEmp;
        }
        public static DataTable GetAllAlwanceHistory(DateTime _dateFrom, DateTime _dateTo, string _rec_type, string _empId, string _empName)
        {
            string sql = "SELECT empAlw.emp_id AS 'Employee ID', allownace_code AS 'Allowance Code', amount_applied AS 'Amount Applied', " +
                        "start_from AS 'Start From', endby AS 'End By', empAlw.row_id as 'Row ID', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM m04_01allowance_emp_history empAlw " +
                        "INNER JOIN m01_00employee emp_hist ON emp_hist.emp_id = empAlw.emp_id " +
                        "WHERE CONVERT(VARCHAR,empAlw.modified_date,111) >= '" + _dateFrom.ToString("yyyy/MM/dd") + "' " +
                        "AND CONVERT(VARCHAR,empAlw.modified_date,111) <= '" + _dateTo.ToString("yyyy/MM/dd") + "' " +
                        "AND empAlw.rec_type LIKE '" + _rec_type + "' " +
                        "AND empAlw.emp_id LIKE '" + _empId + "' " +
                        "AND emp_hist.emp_name LIKE '" + _empName + "' " +
                        "ORDER BY empAlw.modified_date, empAlw.emp_id  ASC";

            AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AllowanceHistoryDataSet.Tables[0];
            return dtb;
        }
        public static Cls_AuditAllowances[] GetAllAlwanceHistory(DateTime _from, DateTime _to, string _recType)
        {
            Cls_AuditAllowances[] obj_adutEmp = null;
            string sql = "SELECT emp_id AS 'Employee ID', allownace_code AS 'Allowance Code', amount_applied AS 'Amount Applied', " +
                         "start_from AS 'Start From', endby AS 'End By', row_id as 'Row ID', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM m04_01allowance_emp_history " +
                         "WHERE CONVERT(VARCHAR,modified_date,101) >= '" + _from.ToString("yyyy/MM/dd") + "'" +
                         "AND CONVERT(VARCHAR,modified_date,101) <= '" + _to.ToString("yyyy/MM/dd") + "'" +
                         "AND rec_type LIKE '" + _recType + "' " +
                         "ORDER BY empAlw.modified_date, empAlw.emp_id  ASC";

            
            AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AllowanceHistoryDataSet.Tables[0];
            obj_adutEmp = new Cls_AuditAllowances[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                Cls_AuditAllowances obj_emp = null;
                if (dr != null)
                {
                    obj_adutEmp[i] = new Cls_AuditAllowances(dr["Employee ID"].ToString(), dr["Allowance Code"].ToString(),
                  (decimal)dr["Amount Applied"], dr["Start From"].ToString(), dr["End By"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
                }
            }
            AllowanceHistoryTable = dtb;
            return obj_adutEmp;
        }
        public static Cls_AuditAllowances[] GetAllAlwanceHistoryDate(string _recType)
        {
            Cls_AuditAllowances[] obj_adutEmp = null;
            string sql = "SELECT DISTINCT(CONVERT(VARCHAR,modified_date,101))AS modified_date FROM m04_01allowance_emp_history " +
                         "WHERE rec_type LIKE '" + _recType + "'";


            AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AllowanceHistoryDataSet.Tables[0];
            obj_adutEmp = new Cls_AuditAllowances[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;
                if (dr != null)
                {
                    obj_adutEmp[i] = new Cls_AuditAllowances(DateTime.Parse(dr["modified_date"].ToString()));
                }
            }
            AllowanceHistoryTable = dtb;
            return obj_adutEmp;
        }
        public static Cls_AuditAllowances[] GetAllAlwanceHistory(string _recType)
        {
            Cls_AuditAllowances[] obj_adutEmp = null;
            string sql = "SELECT emp_id AS 'Employee ID', allownace_code AS 'Allowance Code', amount_applied AS 'Amount Applied', " +
                         "start_from AS 'Start From', endby AS 'End By', row_id as 'Row ID', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                         "FROM m04_01allowance_emp_history " +
                         "WHERE rec_type LIKE '" + _recType + "' " +
                         "ORDER BY modified_date, emp_id  ASC";


            AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AllowanceHistoryDataSet.Tables[0];
            obj_adutEmp = new Cls_AuditAllowances[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i]; ;

                if (dr != null)
                {
                    obj_adutEmp[i] = new Cls_AuditAllowances(dr["Employee ID"].ToString(), dr["Allowance Code"].ToString(),
                  (decimal)dr["Amount Applied"], dr["Start From"].ToString(), dr["End By"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
                }
            }
            AllowanceHistoryTable = dtb;
            return obj_adutEmp;
        }
        public static Cls_AuditAllowances[] GetEmployeeIDsByDate(DateTime _date, string _rec_type)
        {
            Cls_AuditAllowances[] obj_adutAlw = null;
            string sql = "SELECT DISTINCT emp_id FROM dbo.m04_01allowance_emp_history " +
                         "WHERE CONVERT(VARCHAR, modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "' " +
                         "AND rec_type LIKE '" + _rec_type + "'";

            AllowanceHistoryDataSet = LogIn.HR_Connection.GetDataSet(sql);
            DataTable dtb = AllowanceHistoryDataSet.Tables[0];
            obj_adutAlw = new Cls_AuditAllowances[dtb.Rows.Count];
            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                DataRow dr = dtb.Rows[i];
                obj_adutAlw[i] = new Cls_AuditAllowances(dr["emp_id"].ToString());
            }
            return obj_adutAlw;
        }
        #endregion


    }
}
