using System;
using System.Collections.Generic;
using System.Text;
using SSLib.Classes;
using System.Data;
using cc_attendance.att_utility;
namespace cc_attendance.att_cls_audit_trail
{
   public class Cls_AuditEmpMstr
    {

        #region private variables
        private string mstr_code = "";
        private string mstr_des = "";
        private string mstr_comp = "";
        private string mstr_address1 = "";
        private string mstr_address2 = "";
        private string mstr_address3 = "";
        private string mstr_address4 = "";
        private string mstr_department = "";
        private string mstr_designation = "";
        private string mstr_category = "";
        private string mstr_nicno = "";
        private string mstr_epfno = "";
        private DateTime mstr_date_recruite;
        private decimal mstr_daily_rate;
        private decimal mstr_current_salary;
        private char mstr_active = '0';
        private int mstr_telephone_mo;
        private string mstr_default_shift = "";
        private string mstr_email = "";
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        private string mstr_gender = "M";
        private string mstr_obepf12 = "0";
        private string mstr_obepf8 = "0";
        private string mstr_obetf = "0";
        private string mstr_acc_code = "";
        private string mstr_bank_code = "";
        private string mstr_brnch_name = "";
        private string pymt_mode = "";
        private DateTime modifieddate;
        private string recType;       
        private char mstr_empState = ' ';
        private static DataTable empAuditTable;
        private static DataSet empAuditDataset;
#endregion

        #region Properies
        public string _RecordType
        {
            get { return recType; }
            set { recType = value; }
        }
        public DateTime _ModifiedDate
        {
            get { return modifieddate; }
            set { modifieddate = value; }
        }
        public string _Company
        {
            set { mstr_comp = value; }
            get { return mstr_comp; }
        }
        public string _Address1
        {
            set { mstr_address1 = value; }
            get { return mstr_address1; }
        }
        public string _Address2
        {
            set { mstr_address2 = value; }
            get { return mstr_address2; }
        }
        public string _Address3
        {
            set { mstr_address3 = value; }
            get { return mstr_address3; }
        }
        public string _Address4
        {
            set { mstr_address4 = value; }
            get { return mstr_address4; }
        }
        public string _Department
        {
            set { mstr_department = value; }
            get { return mstr_department; }
        }
        public string _Designation
        {
            set { mstr_designation = value; }
            get { return mstr_designation; }

        }
        public string _Category
        {
            set { mstr_category = value; }
            get { return mstr_category; }
        }
        public string _NicNo
        {
            set { mstr_nicno = value; }
            get { return mstr_nicno; }
        }
        public string _EpfNo
        {
            set { mstr_epfno = value; }
            get { return mstr_epfno; }
        }
        public DateTime _DateRecruited
        {
            set { mstr_date_recruite = value; }
            get { return mstr_date_recruite; }
        }
        public decimal _DailyRate
        {
            set { mstr_daily_rate = value; }
            get { return mstr_daily_rate; }
        }
        public decimal _CurrentSalary
        {
            set { mstr_current_salary = value; }
            get { return mstr_current_salary; }
        }
        public char _Active
        {
            set { mstr_active = value; }
            get { return mstr_active; }
        }
        public int _TelephoneNo
        {
            set { mstr_telephone_mo = value; }
            get { return mstr_telephone_mo; }
        }
        public string _Email
        {
            set { mstr_email = value; }
            get { return mstr_email; }
        }
        public string _Errorcode
        {
            get { return mstr_errorcode; }
        }
        public string _ErrorString
        {
            get { return mstr_errorstring; }
        }
        public string _DefaultShift
        {
            set
            { mstr_default_shift = value; }
            get
            { return mstr_default_shift;}
        }
        public string _Gender
        {
            get { return mstr_gender; }
            set { mstr_gender = value; }
        }
        public string _ObEpf12
        {
            get { return mstr_obepf12; }
            set { mstr_obepf12 = value; }
        }
        public string _ObEpf8
        {
            get { return mstr_obepf8; }
            set { mstr_obepf8 = value; }
        }
        public string _ObEtf
        {
            get { return mstr_obetf; }
            set { mstr_obetf = value; }
        }
        public string _Acc_Code
        {
            get { return mstr_acc_code; }
            set { mstr_acc_code = value; }
        }
        public string _Bank_Code
        {
            get { return mstr_bank_code; }
            set { mstr_bank_code = value; }
        }
        public string _Branch_Name
        {
            get { return mstr_brnch_name; }
            set { mstr_brnch_name = value; }
        }
        public string _PaymentMode
        {
            get { return pymt_mode; }
            set { pymt_mode = value; }
        }
        public string _Code
		{
			set{mstr_code = value;}
			get{return mstr_code;}
		}
		public string _Description
		{
			set{mstr_des = value;}	
            get{return mstr_des;}	
			
		}
        public char _EmpState
        {
           get { return this.mstr_empState; }
           set { this.mstr_empState = value; }
        }

        public static DataTable _EmpAuditTable
        {
            get { return empAuditTable; }
            set { empAuditTable = value; }
        }
        public static DataSet _EmpAuditDataset
        {
            get { return Cls_AuditEmpMstr.empAuditDataset; }
            set { Cls_AuditEmpMstr.empAuditDataset = value; }
        }
        #endregion

        #region Cunstructors
        
       
       public Cls_AuditEmpMstr(string pCode, string pname, string paddress1, string paddress2, string paddress3,
                            string paddress4, string pdepartment, string pdesignation,
                             string pcategory, string pnicno, string pepfno, DateTime pdaterecruited,
                             decimal pdailyrate, char pactive, int ptelephone, string pemail,
                            decimal pcurrentsalary, string pdefault_shift, string pgender, char perm_state
                            , string obepf8, string obepf12, string obetf, string accCode,
                            string bankcode, string branchName, string pymtmode, DateTime modfyddate, string recTyp)
       {
           this._Code = pCode;
           this._Description = pname;
           this._Category = pcategory;
           this._Address1 = paddress1;
           this._Address2 = paddress2;
           this._Address3 = paddress3;
           this._Address4 = paddress4;
           this._Department = pdepartment;
           this._CurrentSalary = pcurrentsalary;
           this._Designation = pdesignation;
           this._Category = pcategory;
           this._NicNo = pnicno;
           this._EpfNo = pepfno;
           this._DateRecruited = pdaterecruited;
           this._DailyRate = pdailyrate;
           this._Active = pactive;
           this._TelephoneNo = ptelephone;
           this._Email = pemail;
           this._DefaultShift = pdefault_shift;
           this._Gender = pgender;
           this._ObEpf12 = obepf12;
           this._ObEpf8 = obepf8;
           this._ObEtf = obetf;
           this._Acc_Code = accCode;
           this._Bank_Code = bankcode;
           this._Branch_Name = branchName;
           this._PaymentMode = pymtmode;
           this._EmpState = perm_state;
           this._ModifiedDate = modfyddate;
           this._RecordType = recTyp;

       }

       public Cls_AuditEmpMstr(DateTime modfyddate)
       {
           this._ModifiedDate = modfyddate;
       }
       public Cls_AuditEmpMstr()
       {

       }
       public Cls_AuditEmpMstr(string _empID)
       {
           this._Code = _empID;
       }
        #endregion

       public static Cls_AuditEmpMstr[] GetEmpHistory( DateTime _from_date, DateTime _to_date, string _rec_type)
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM m01_00employee_history emp_hist " +
                        "WHERE CONVERT(VARCHAR,emp_hist.modified_date,102) >= '" + _from_date.ToShortDateString() + "' " +
                        "AND CONVERT(VARCHAR,emp_hist.modified_date,102) >= '" + _to_date.ToShortDateString() + "' " +
                        "AND emp_hist.rec_type LIKE '" + _rec_type + "' " +
                        "ORDER BY emp_hist.modified_date, emp_hist.emp_id  ASC";
           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               obj_adutEmp[i] = GetEmpHistoryDate(DateTime.Parse(dtb.Rows[i]["Modified Date"].ToString()));
           }
           _EmpAuditTable = dtb;


           return obj_adutEmp;
       }
       public static Cls_AuditEmpMstr[] GetEmpHistory( DateTime _date, string _rec_type)
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM dbo.m01_00employee_history emp_hist " +
                        "WHERE CONVERT(VARCHAR,emp_hist.modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "' " +
                        "AND emp_hist.rec_type LIKE '" + _rec_type + "' " +
                        "ORDER BY emp_hist.modified_date, emp_hist.emp_id  ASC";
           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               obj_adutEmp[i] = GetEmpHistoryDate(DateTime.Parse(dtb.Rows[i]["Modified Date"].ToString()));
           }
           _EmpAuditTable = dtb;
           return obj_adutEmp;
       }
       public static Cls_AuditEmpMstr[] GetEmpHistory(DateTime _date, string _rec_type, string _empId)
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +

                        "FROM dbo.m01_00employee_history emp_hist " +
                        "WHERE CONVERT(VARCHAR,emp_hist.modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "' " +
                        "AND emp_hist.rec_type LIKE '" + _rec_type + "' "+
                        "AND emp_hist.emp_id LIKE '" + _empId + "' " +
                        "ORDER BY emp_hist.modified_date, emp_hist.emp_id  ASC";
           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               obj_adutEmp[i] = GetEmpHistoryDate(DateTime.Parse(dtb.Rows[i]["Modified Date"].ToString()));
           }
           _EmpAuditTable = dtb;
           return obj_adutEmp;
       }
       public static DataTable GetEmpHistory(DateTime _dateFrom, DateTime _dateTo, string _rec_type, string _empId, string _empName)
       {

           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM dbo.m01_00employee_history emp_hist " +

                        "WHERE CONVERT(VARCHAR,emp_hist.modified_date,111) >= '" + _dateFrom.ToString("yyyy/MM/dd") + "' " +
                        "AND CONVERT(VARCHAR,emp_hist.modified_date,111) <= '" + _dateTo.ToString("yyyy/MM/dd") + "' " +
                        "AND emp_hist.rec_type LIKE '" + _rec_type + "' " +
                        "AND emp_hist.emp_id LIKE '" + _empId + "' " +
                        "AND emp_hist.emp_name LIKE '" + _empName + "' " +
                        "ORDER BY emp_hist.modified_date, emp_hist.emp_id  ASC";
           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           return dtb;
       }
       public static Cls_AuditEmpMstr[] GetEmpHistoryDate(string _rec_type)
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT DISTINCT(CONVERT(VARCHAR,modified_date,101))AS modified_date FROM dbo.m01_00employee_history emp_hist " +
                         "WHERE emp_hist.rec_type LIKE '" + _rec_type + "' ";
           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               DataRow dr = dtb.Rows[i]; ;

               if (dr != null)
               {
                   //obj_adutEmp[i] = GetEmpHistoryDate(DateTime.Parse(dtb.Rows[i]["modified_date"].ToString()));
                   obj_adutEmp[i] = new Cls_AuditEmpMstr(DateTime.Parse(dtb.Rows[i]["modified_date"].ToString()));

               }
           }
           _EmpAuditTable = dtb;
           return obj_adutEmp;
       }
       public static Cls_AuditEmpMstr[] GetEmployeeIDsByDate(DateTime _date, string _rec_type)
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT DISTINCT emp_id FROM dbo.m01_00employee_history emp_hist " +
                        "WHERE CONVERT(VARCHAR,emp_hist.modified_date,111) = '" + _date.ToString("yyyy/MM/dd") + "' " +
                        "AND emp_hist.rec_type LIKE '" + _rec_type + "' ";

           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               DataRow dr = dtb.Rows[i];
               obj_adutEmp[i] = new Cls_AuditEmpMstr(dr["emp_id"].ToString());
           }
           return obj_adutEmp;
       }
       public static Cls_AuditEmpMstr[] GetEmpHistory(DateTime _selectedDate)
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM dbo.m01_00employee_history emp_hist " +
                        "INNER JOIN m00_01dept dept ON dept.dept_id = emp_hist.dept_id " +
                        "INNER JOIN m00_00comp comp ON comp.comp_id = dept.comp_id " +
                        "WHERE CONVERT(VARCHAR,emp_hist.modified_date,111)= '" + _selectedDate.ToString("yyyy/MM/dd") + "' " +
                        "ORDER BY emp_hist.modified_date, emp_hist.emp_id  ASC";
           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               DataRow dr = dtb.Rows[i]; ;

               if (dr != null)
               {
                   DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                   if (dr["Date Recruited"].ToString().Trim().Length != 0)
                   { tmp_date = DateTime.Parse(dr["Date Recruited"].ToString()).Date; }

                   char _stte = Convert.ToChar(dr["Permanent"]);
                   if (_stte == '1') { _stte = '1'; }
                   else { _stte = '0'; }

                   obj_adutEmp[i] = new Cls_AuditEmpMstr(dr["EmployeeID"].ToString(), dr["Employee Name"].ToString(),
                       dr["AddressOne"].ToString(), dr["AddressTwo"].ToString(), dr["AddressThree"].ToString(), dr["AddressFour"].ToString(),
                       dr["DepartmentID"].ToString(), dr["DesignationID"].ToString(), dr["Category"].ToString(), dr["Employee NIC"].ToString(),
                       dr["EPFNo"].ToString(), tmp_date, decimal.Round(decimal.Parse("0" + dr["DailyRate"].ToString()), 2),
                       char.Parse(dr["Active"].ToString()), int.Parse("0" + dr["Telephone No"].ToString()), dr["Email"].ToString(),
                       decimal.Round(decimal.Parse("0" + dr["Current Salary"].ToString()), 2), dr["ShiftID"].ToString(),
                       dr["Gender"].ToString(), _stte, dr["EPF8P Openening Balance"].ToString(), dr["EPF12P Openening Balance"].ToString(),
                       dr["ETF Openening Balance"].ToString(), dr["Account Code"].ToString(), dr["Bank Code"].ToString(),
                       dr["Branch Name"].ToString(), dr["Payment Mode"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
               }
           }
           _EmpAuditTable = dtb;
           return obj_adutEmp;
       }
       public static Cls_AuditEmpMstr[] GetEmpHistory(string _rec_type)
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM dbo.m01_00employee_history emp_hist " +
                        "WHERE emp_hist.rec_type LIKE'" + _rec_type + "' " +
                        "ORDER BY emp_hist.modified_date, emp_hist.emp_id  ASC";

           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               DataRow dr = dtb.Rows[i]; ;
               Cls_AuditEmpMstr obj_emp = null;

               if (dr != null)
               {
                   DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                   if (dr["Date Recruited"].ToString().Trim().Length != 0)
                   { tmp_date = DateTime.Parse(dr["Date Recruited"].ToString()).Date; }

                   char _stte = Convert.ToChar(dr["Permanent"]);
                   if (_stte == '1') { _stte = '1'; }
                   else { _stte = '0'; }

                   obj_emp = new Cls_AuditEmpMstr(dr["EmployeeID"].ToString(), dr["Employee Name"].ToString(),
                       dr["AddressOne"].ToString(), dr["AddressTwo"].ToString(), dr["AddressThree"].ToString(), dr["AddressFour"].ToString(),
                       dr["DepartmentID"].ToString(), dr["DesignationID"].ToString(), dr["Category"].ToString(), dr["Employee NIC"].ToString(),
                       dr["EPFNo"].ToString(), tmp_date, decimal.Round(decimal.Parse("0" + dr["DailyRate"].ToString()), 2),
                       char.Parse(dr["Active"].ToString()), int.Parse("0" + dr["Telephone No"].ToString()), dr["Email"].ToString(),
                       decimal.Round(decimal.Parse("0" + dr["Current Salary"].ToString()), 2), dr["ShiftID"].ToString(),
                       dr["Gender"].ToString(), _stte, dr["EPF8P Openening Balance"].ToString(), dr["EPF12P Openening Balance"].ToString(),
                       dr["ETF Openening Balance"].ToString(), dr["Account Code"].ToString(), dr["Bank Code"].ToString(),
                       dr["Branch Name"].ToString(), dr["Payment Mode"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
               }
           }
           _EmpAuditTable = dtb;
           return obj_adutEmp;

       }
       public static Cls_AuditEmpMstr[] GetAllEmpHistory()
       {
           Cls_AuditEmpMstr[] obj_adutEmp = null;
           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM m01_00employee_history " +
                        "ORDER BY modified_date, emp_id  ASC";
                        
           _EmpAuditDataset = LogIn.HR_Connection.GetDataSet(sql);
           DataTable dtb = _EmpAuditDataset.Tables[0];
           obj_adutEmp = new Cls_AuditEmpMstr[dtb.Rows.Count];
           for (int i = 0; i < dtb.Rows.Count; i++)
           {
               DataRow dr = dtb.Rows[i]; ;
               Cls_AuditEmpMstr obj_emp = null;

               if (dr != null)
               {
                   DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                   if (dr["Date Recruited"].ToString().Trim().Length != 0)
                   { tmp_date = DateTime.Parse(dr["Date Recruited"].ToString()).Date; }

                   char _stte = Convert.ToChar(dr["Permanent"]);
                   if (_stte == '1') { _stte = '1'; }
                   else { _stte = '0'; }

                   obj_adutEmp[i] = new Cls_AuditEmpMstr(dr["EmployeeID"].ToString(), dr["Employee Name"].ToString(),
                       dr["AddressOne"].ToString(), dr["AddressTwo"].ToString(), dr["AddressThree"].ToString(), dr["AddressFour"].ToString(),
                       dr["DepartmentID"].ToString(), dr["DesignationID"].ToString(), dr["Category"].ToString(), dr["Employee NIC"].ToString(),
                       dr["EPFNo"].ToString(), tmp_date, decimal.Round(decimal.Parse("0" + dr["DailyRate"].ToString()), 2),
                       char.Parse(dr["Active"].ToString()), int.Parse("0" + dr["Telephone No"].ToString()), dr["Email"].ToString(),
                       decimal.Round(decimal.Parse("0" + dr["Current Salary"].ToString()), 2), dr["ShiftID"].ToString(),
                       dr["Gender"].ToString(), _stte, dr["EPF8P Openening Balance"].ToString(), dr["EPF12P Openening Balance"].ToString(),
                       dr["ETF Openening Balance"].ToString(), dr["Account Code"].ToString(), dr["Bank Code"].ToString(),
                       dr["Branch Name"].ToString(), dr["Payment Mode"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
               }
           }
           _EmpAuditTable = dtb;
           return obj_adutEmp;
       }
       public static Cls_AuditEmpMstr GetEmpHistoryDate(DateTime modDate)
       {
           string sql = "SELECT emp_id AS EmployeeID, emp_name AS 'Employee Name', emp_nic_no AS 'Employee NIC', " +
                        "cat_id AS Category, dept_id AS DepartmentID, desig_id AS DesignationID, " +
                        "epf_no AS EPFNo, emp_add1 AS AddressOne,emp_add2 AS AddressTwo,emp_add3 AS AddressThree, " +
                        "emp_add4 AS AddressFour, hire_date AS 'Date Recruited', current_salary AS 'Current Salary', " +
                        "daily_rate AS DailyRate, active AS Active, telephone AS 'Telephone No', email AS  Email, " +
                        "default_shift AS ShiftID,paye AS Paye, gender AS Gender, prmState AS Permanent, " +
                        "obEPF8P AS 'EPF8P Openening Balance', obEPF12P AS 'EPF12P Openening Balance',obETF AS 'ETF Openening Balance', " +
                        "acc_code AS 'Account Code', bank_code AS 'Bank Code', branch_name AS 'Branch Name', " +
                        "pymt_mode AS 'Payment Mode', modified_date AS 'Modified Date', rec_type AS 'Transaction Type' " +
                        "FROM m01_00employee_history  " +
                        "where CONVERT(VARCHAR,modified_date,111) ='" + modDate.ToString("yyyy/MM/dd") + "' " +
                        "ORDER BY modified_date, emp_id  ASC";
           DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
           Cls_AuditEmpMstr obj_emp = null;

           if (dr != null)
           {
               DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
               if (dr["Date Recruited"].ToString().Trim().Length != 0)
               { tmp_date = DateTime.Parse(dr["Date Recruited"].ToString()).Date; }

               char _stte = Convert.ToChar(dr["Permanent"]);
               if (_stte == '1') { _stte = '1'; }
               else { _stte = '0'; }

               obj_emp = new Cls_AuditEmpMstr(dr["EmployeeID"].ToString(), dr["Employee Name"].ToString(),
                   dr["AddressOne"].ToString(), dr["AddressTwo"].ToString(), dr["AddressThree"].ToString(), dr["AddressFour"].ToString(),
                   dr["DepartmentID"].ToString(), dr["DesignationID"].ToString(), dr["Category"].ToString(), dr["Employee NIC"].ToString(),
                   dr["EPFNo"].ToString(), tmp_date, decimal.Round(decimal.Parse("0" + dr["DailyRate"].ToString()), 2),
                   char.Parse(dr["Active"].ToString()), int.Parse("0" + dr["Telephone No"].ToString()), dr["Email"].ToString(),
                   decimal.Round(decimal.Parse("0" + dr["Current Salary"].ToString()), 2), dr["ShiftID"].ToString(),
                   dr["Gender"].ToString(), _stte, dr["EPF8P Openening Balance"].ToString(), dr["EPF12P Openening Balance"].ToString(),
                   dr["ETF Openening Balance"].ToString(), dr["Account Code"].ToString(), dr["Bank Code"].ToString(),
                   dr["Branch Name"].ToString(), dr["Payment Mode"].ToString(), DateTime.Parse(dr["Modified Date"].ToString()), dr["Transaction Type"].ToString());
           }
           return obj_emp;
       }


    }
}
