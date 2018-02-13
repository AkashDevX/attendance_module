using System;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;
using System.IO;
using System.Windows.Forms;

namespace cc_attendance.att_cls_master
{
	/// <summary>
	/// Summary description for cls_employee.
	/// </summary>
    /// 
    
	public class cls_employee: ifc_masterobject
	{
        //SqlCommand SqlCom;

        public enum EmployeStatus
        {
            Active = 0,
            Inactive = 1,
            All = 3
        }

        #region private variables
		private string mstr_code = "";
		private string mstr_des="";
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
        private decimal mstr_daily_rate ;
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
        private string mstr_obetf= "0";
        private string mstr_acc_code = "";
        private string mstr_bank_code = "";
        private string mstr_brnch_name = "";
        private string pymt_mode = "";
        private string mstr_first_name = "";
        private string mstr_last_name = "";
        private string mstr_initial = "";
        private DateTime dateOfBirth;
        

        #region added on 18-02-2011

        private MemoryStream mstr_image;
        private string mstr_imagepath;
        private byte mstrbyte;
        private char mstr_empState;
        private char mstr_stdAllowance;

        public byte _array
        {
            get { return this.mstrbyte; }
            set { this.mstrbyte = value; }
        }

        public char EmpState
        {
            get { return this.mstr_empState; }
            set { this.mstr_empState = value; }
        }

        public char standardAllowance
        {
            get { return this.mstr_stdAllowance; }
            set { this.mstr_stdAllowance = value; }
        }

        #endregion

        #endregion

        public cls_employee()
        {
        }

        #region constructor
        public cls_employee(string pCode, string pname,string paddress1,string paddress2,string paddress3,
                            string paddress4,string pdepartment,string pdesignation,
                             string pcategory,string pnicno,string pepfno,DateTime pdaterecruited,
                             decimal pdailyrate,char pactive,int ptelephone,string pemail,
                            decimal pcurrentsalary,string pdefault_shift, string pgender
                            , string obepf8, string obepf12, string obetf, string accCode, 
                            string bankcode, string branchName,string pymtmode,MemoryStream emp_image,
                            DateTime dateOfBirth)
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
            this._EmpImage = emp_image;
            this._DateOfBirth = dateOfBirth;
        }
        #endregion

        #region added _ modified Constructor in 2011-02-18  
              
        
        public cls_employee(string pCode, string pname, string paddress1, string paddress2, string paddress3,
                            string paddress4, string pdepartment, string pdesignation,
                             string pcategory, string pnicno, string pepfno, DateTime pdaterecruited,
                             decimal pdailyrate, char pactive, int ptelephone, string pemail,
                            decimal pcurrentsalary, string pdefault_shift, string pgender, string pImgPath, char pState
            , string obepf8, string obepf12, string obetf, string accCode, string bankcode, string branchName, string pymtmode
            ,MemoryStream emp_image, DateTime dateOfBirth,string fname,string lname,string initials)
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
            this._iamegPath = pImgPath;
            this.EmpState = pState;
            this._ObEpf12 = obepf12;
            this._ObEpf8 = obepf8;
            this._ObEtf = obetf;
            this._Acc_Code = accCode;
            this._Bank_Code = bankcode;
            this._Branch_Name = branchName;
            this._PaymentMode = pymtmode;
            this._EmpImage = emp_image;
            this._DateOfBirth = dateOfBirth;
            this._Initials = initials;
            this._Fname = fname;
            this._Lname = lname;
        }
     
        #endregion

        #region Properties in class
        public string _Company
        {
            set { mstr_comp = value; }
            get { return mstr_comp; }
        }
        public string _Fname
        {
            set { mstr_first_name = value; }
            get { return mstr_first_name; }
        }
        public string _Lname
        {
            set { mstr_last_name = value; }
            get { return mstr_last_name; }
        }
        public string _Initials
        {
            set { mstr_initial = value; }
            get { return mstr_initial; }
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

        //added by tharindu on 20130807 
        public DateTime _DateOfBirth
        {
            get { return dateOfBirth; }
            set { dateOfBirth = value; }
        }

        #region added on 18-02-2011

        public MemoryStream _EmpImage 
        {
            get 
            {
                return mstr_image; 
            } 
            set 
            {
                mstr_image = value; 
            }
        }
        public string _iamegPath
        {
            get { return this.mstr_imagepath; }
            set { this.mstr_imagepath = value; }
        }

        #endregion

        #endregion       
     
        #region properties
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
        
		#endregion 
        
        #region ifc_masterobject Members
       
        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while(i<21 && valid)
            {
                valid=isvalid(ToInsert, i);
                i++;
            }
            return valid;
        }
    
        private bool isvalid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._Code.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please Enter the Employee ID";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m01_00employee", this._Code, "emp_id");
                        mstr_errorcode = "INCDE"; mstr_errorstring = "An employee with same ID already exists";
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("m01_00employee", this._Code, "emp_id");
                        mstr_errorcode = "INCDE"; mstr_errorstring = "An employee with this ID is not found";

                    }
                    break;
                case 3:
                     valid = this._Description.Trim().Length != 0;
                     mstr_errorcode = "CNIRQ"; mstr_errorstring = "Please enter the Employee Name";
                    break;
               /* case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m01_00employee", this._Code, "emp_id", this._Description, "emp_name");
                    mstr_errorcode = "CNAEX"; mstr_errorstring = "An employee with this name already exists";
                    break;*/
                case 4:
                    valid = this._Initials.Trim().Length != 0;
                    mstr_errorcode = "INCDE"; mstr_errorstring = "Please enter the initials";
                    break;
                case 5:
                    valid = this._NicNo.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please enter the NIC No";
                    break;
                case 6:
                    valid = Cls_attn_utility_methods.IsValueUnique("m01_00employee", this._Code, "emp_id", this._NicNo, "emp_nic_no");
                    mstr_errorcode = "INCDE"; mstr_errorstring = "An employee with this ID already exists";
                    break;
                case 7:
                    valid = (this._Gender.Trim().Length != 0 && (_Gender == "M" || _Gender == "F"));
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please indicate Male of Female";
                    break;    
                case 8:
                    valid = this._Department.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please select the Department";
                    break;
                case 9:
                    valid = Cls_attn_utility_methods.ValueFoundInTable("m00_01dept", this._Department, "dept_id");
                    mstr_errorcode = "INCDE"; mstr_errorstring = "This Department does not exist";
                    break;
                case 10:
                    valid = this._Designation.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please select the Designation";
                    break;
                case 11:
                    valid = Cls_attn_utility_methods.ValueFoundInTable("m00_02designation", this._Designation, "desig_id");
                    mstr_errorcode = "INCDE"; mstr_errorstring = "This designation does not exist";
                    break;
                case 12:
                    valid = this._Category.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please select the Category";
                    break;
                case 13:
                    valid = Cls_attn_utility_methods.ValueFoundInTable("m00_03category", this._Category, "cat_id");
                    mstr_errorcode = "INCDE"; mstr_errorstring = "Invalid category selected";
                    break;
                
                
                //case 14:
                //    valid = this._EpfNo.Trim().Length != 0;
                //    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check the EPF No";
                //    break;
                //case 15:
                //    valid = Cls_attn_utility_methods.IsValueUnique("m01_00employee", this._Code, "emp_id", this._EpfNo, "epf_no");
                //    mstr_errorcode = "INCDE"; mstr_errorstring = "This EPF No is already assigned to another employee";
                //    break;
                case 16:
                    valid = this._DateRecruited.ToString().Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check the Date Recruited";
                    break;
                case 17:
                    valid = this._CurrentSalary.ToString().Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check the Current Salary";
                    break;
                //case 18:
                //    valid = this._CurrentSalary!= 0;
                //    mstr_errorcode = "INAM"; mstr_errorstring = "Please enter a value greater than zero as salary";
                //    break;
                case 19:
                    valid = this._DefaultShift.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check the Default Shift";
                    break;
               
                
               // case 20:
               //     valid = this._PaymentMode.Length != 0;
               //     mstr_errorcode = "RDINP"; mstr_errorstring = "Please select the payment mode";
               //     break;

               
            }
            return valid;
        }

        
		public override bool Equals(object obj)
		{
            bool eql = true;
            if (obj is System.DBNull)
            {
                eql = true;
            }
            else
            {
                cls_employee objemp = (cls_employee)obj;
                eql = eql && objemp._Active == this._Active;
                eql = eql && objemp._Address1 == this._Address1;
                eql = eql && objemp._Address2 == this._Address2;
                eql = eql && objemp._Address3 == this._Address3;
                eql = eql && objemp._Address4 == this._Address4;
                eql = eql && objemp._Category == this._Category;
                eql = eql && objemp._Code == this._Code;
                eql = eql && objemp._CurrentSalary == this._CurrentSalary;
                eql = eql && objemp._DailyRate == this._DailyRate;
                eql = eql && objemp._Department == this._Department;
                eql = eql && objemp._Description == this._Description;
                eql = eql && objemp._Designation == this._Designation;
                eql = eql && objemp._Email == this._Email;
                eql = eql && objemp._EpfNo == this._EpfNo;
                eql = eql && objemp._NicNo == this._NicNo;
                eql = eql && objemp._TelephoneNo == this._TelephoneNo;
                eql = eql && objemp._ObEpf8 == this._ObEpf8;
                eql = eql && objemp._ObEpf12 == this._ObEpf12;
                eql = eql && objemp._ObEtf == this._ObEtf;
                eql = eql && objemp._Acc_Code == this._Acc_Code;
                eql = eql && objemp._Bank_Code == this._Bank_Code;
                eql = eql && objemp._Branch_Name == this._Branch_Name;
                eql = eql && objemp._PaymentMode == this._PaymentMode;

            }

            return eql;
		}
      
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }		
        
        public void Insert(SSLib.DBTransaction TrnxnName)
		{
            TrnxnName.addSqlstmt(GetInsertStmt());
            insertallowances(TrnxnName);

        }
        public void insertallowances(SSLib.DBTransaction TrnxnName)
        {
            string _sqlStdAlwnce = "SELECT allownace_code ,std_amount  FROM s00_00stdallowances WHERE isStdAlwn='1'";
            Console.WriteLine(_sqlStdAlwnce);
            DataTable _dt = new DataTable();
            _dt = LogIn.HR_Connection.GetDataTable(_sqlStdAlwnce);
            //int _cnt = 0;

            string _startdate = DateTime.Today.Year.ToString() + DateTime.Today.Month.ToString().PadLeft(2, '0');
            string _enddate = "209912";

            foreach (DataRow _dr in _dt.Rows)
            {
                string _sqlUpdate = "INSERT INTO m04_01allowance_emp(emp_id,allownace_code,amount_applied,start_from,endby)VALUES" +
                                    "('" + this._Code + "','" + _dr["allownace_code"].ToString() + "','" + decimal.Parse("0" + _dr["std_amount"].ToString()) + "'," +
                                    "'" + _startdate + "','" + _enddate + "')";
                Console.WriteLine(_sqlUpdate.ToString());
                TrnxnName.addSqlstmt(_sqlUpdate);
               // _cnt++;
            }
        }
		public void Update(string sqlstmt, SSLib.DBTransaction TrnxnName)
		{
            TrnxnName.addSqlstmt(sqlstmt);

		}

		public void Delete( SSLib.DBTransaction TrnxnName)
		{
            string sqlstmt = "DELETE FROM m04_01allowance_emp WHERE emp_id='" + this._Code + "'";
            TrnxnName.addSqlstmt(sqlstmt);
            sqlstmt = "DELETE FROM m01_00employee where emp_id='" + this._Code + "'";
            TrnxnName.addSqlstmt(sqlstmt);
		}

		public override string ToString()
		{
			return this._Description;
		}

		public bool Has_Trnxn()
		{
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("t03_02monthly_attendance_details", this._Code, "emp_id"))
            {
                has_rec = true;
            }
            else if (Cls_attn_utility_methods.ValueFoundInTable("t01_02roster", this._Code, "emp_id"))
            {
                has_rec = true;
            }
            else if (Cls_attn_utility_methods.ValueFoundInTable("t00_01attendance_raw_data", this._Code, "emp_id"))
            {
                has_rec = true;
            }
            else if (Cls_attn_utility_methods.ValueFoundInTable("t03_01_processed_clock_in", this._Code, "emp_id"))
            {
                has_rec = true;
            }
            return has_rec;
		}

		#endregion
		
        #region static methods

        #region modification

        public static cls_employee getempBYID(string pcode)
        {
            string sql = "SELECT * FROM m01_00employee where emp_id='"+pcode+"'";
            Console.Write(sql);
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);

            cls_employee clsEmp = new cls_employee();

                DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                if (dr["hire_date"].ToString().Trim().Length != 0)
                {tmp_date = DateTime.Parse(dr["hire_date"].ToString()).Date; }

            clsEmp._Code = dr["emp_id"].ToString();
            clsEmp._Company = dr["emp_name"].ToString();
            clsEmp._Address1 = dr["emp_add1"].ToString();
            clsEmp._Address2 = dr["emp_add2"].ToString();
            clsEmp._Address3 = dr["emp_add3"].ToString();
            clsEmp._Address4 = dr["emp_add4"].ToString();
            clsEmp._Department=dr["dept_id"].ToString();
            clsEmp._Designation= dr["desig_id"].ToString();
            clsEmp._Category=dr["cat_id"].ToString();
            clsEmp._NicNo=dr["emp_nic_no"].ToString();
            clsEmp._EpfNo=dr["epf_no"].ToString();
            clsEmp._DateRecruited=tmp_date;
            clsEmp._DailyRate=decimal.Round( decimal.Parse("0" + dr["daily_rate"].ToString()),2);
            clsEmp._Active=char.Parse(dr["active"].ToString());
            clsEmp._TelephoneNo=int.Parse("0"+dr["telephone"].ToString());
            clsEmp._Email =dr["email"].ToString();
            clsEmp._CurrentSalary=decimal.Round (decimal.Parse("0"+dr["current_salary"].ToString()),2);
            clsEmp._DefaultShift=dr["default_shift"].ToString();
            clsEmp._Gender=dr["gender"].ToString();
            clsEmp._iamegPath= dr["imagePath"].ToString();
            clsEmp._ObEpf8 = dr["obEPF8P"].ToString();
            clsEmp._ObEpf12 = dr["obEPF12P"].ToString();
            clsEmp._ObEpf12 = dr["obETF"].ToString();
            clsEmp._Acc_Code = dr["acc_code"].ToString();
            clsEmp._Bank_Code = dr["bank_code"].ToString();
            clsEmp._Branch_Name = dr["branch_name"].ToString();
            clsEmp._PaymentMode = dr["pymt_mode"].ToString();

            return clsEmp;
        }

        #endregion
        
        public static cls_employee Get_EmployeeByID(string pCode)
        {
            string sql = "SELECT * FROM m01_00employee where emp_id='"+pCode+"'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            cls_employee obj_emp = null;            
           
            if (dr != null)
            {
                DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                if (dr["hire_date"].ToString().Trim().Length != 0)
                {tmp_date = DateTime.Parse(dr["hire_date"].ToString()).Date; }

                char _stte = Convert.ToChar( dr["prmState"]);
                if (_stte == '1'){_stte = '1';}
                else { _stte = '0'; }
                MemoryStream ms = null;
                if (dr["empImage"]!=DBNull.Value)
                {
                    byte[] byA = (byte[])dr["empImage"];
                  
                    ms = new MemoryStream(byA);
                }
                obj_emp = new cls_employee(dr["emp_id"].ToString(), dr["emp_name"].ToString(),
                    dr["emp_add1"].ToString(), dr["emp_add2"].ToString(), dr["emp_add3"].ToString(),dr["emp_add4"].ToString(),
                    dr["dept_id"].ToString(), dr["desig_id"].ToString(), dr["cat_id"].ToString(), dr["emp_nic_no"].ToString(),
                    dr["epf_no"].ToString(), tmp_date,decimal.Round( decimal.Parse("0" + dr["daily_rate"].ToString()),2),
                    char.Parse(dr["active"].ToString()), int.Parse("0"+dr["telephone"].ToString()), dr["email"].ToString(),
                    decimal.Round (decimal.Parse("0"+dr["current_salary"].ToString()),2), dr["default_shift"].ToString(),
                    dr["gender"].ToString(), dr["imagePath"].ToString(), _stte, dr["obEPF8P"].ToString(), dr["obEPF12P"].ToString(),
                    dr["obETF"].ToString(), dr["acc_code"].ToString(), dr["bank_code"].ToString(), dr["branch_name"].ToString(),
                    dr["pymt_mode"].ToString(), ms, DateTime.Parse(dr["dateof_birth"].ToString()).Date, dr["first_name"].ToString(), dr["last_name"].ToString(), dr["initials"].ToString());// char.Parse(dr["prmState"].ToString()));
            }
            return obj_emp;
        }

        

        public static cls_employee[] Get_EmployeeByComp_Dept_Catgry(string compid, string deptid, string catid)
        {
            string sql = "SELECT emp.emp_id  FROM m01_00employee emp " +
                        "INNER JOIN m00_01dept det ON det.dept_id= emp.dept_id " +
                        "INNER JOIN m00_00comp com ON com.comp_id= det.comp_id " +
                        "WHERE emp.dept_id ='" + deptid + "' and emp.cat_id = '"+ catid +"' AND det.comp_id='" + compid + "' " +
                        "ORDER BY emp.emp_id";
                
 
            DataTable dt = null;
            dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] GetEmployeesByCompDepartmentCategory(string compid, string deptid, string catid)
        {
            string sql = "SELECT emp.emp_id  FROM m01_00employee emp " +
                        "INNER JOIN m00_01dept det ON det.dept_id= emp.dept_id " +
                        "INNER JOIN m00_00comp com ON com.comp_id= det.comp_id " +
                        "WHERE emp.dept_id LIKE '%" + deptid + "%' AND emp.cat_id LIKE '%" + catid + "%' AND det.comp_id LIKE '%" + compid + "%' " +
                        "ORDER BY emp.emp_id";


            DataTable dt = null;
            dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_EmployeesByShiftID(string pShiftid)
        {
            string sql = "SELECT emp_id FROM m01_00employee where default_shift='" + pShiftid + "' ORDER BY emp_id";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        /// <summary>
        /// get all employess for the given shift id
        /// </summary>
        /// <param name="pShiftid">default shift</param>
        /// <param name="_empStatus">Employee status passing this value false will return the all employess including incative employees</param>
        /// <returns>cls_employee[]</returns>
        public static cls_employee[] Get_EmployeesByShiftID(string pShiftid,bool _empStatus)
        {
            string sql = "SELECT emp_id FROM m01_00employee where default_shift='" + pShiftid + "' ORDER BY emp_id";

            if (_empStatus == true) { sql = "SELECT emp_id FROM m01_00employee where default_shift='" + pShiftid + "' AND active = '1'  ORDER BY emp_id"; }
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_EmployeesByDept(string pdeptid)
        {
            string sql = "SELECT * FROM m01_00employee where dept_id='" + pdeptid + "'";
            DataTable dt= LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows=dt.Rows.Count;
            cls_employee[] obj_emp=new cls_employee[no_of_rows];
            if (no_of_rows>0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }
        public static cls_employee[] Get_EmployeesByDeptEx(string pdeptid, EmployeStatus empStatus)
        {
            string sql = "SELECT * FROM m01_00employee where dept_id='" + pdeptid + "'";
            switch (empStatus)
            {
                case EmployeStatus.Active:
                    sql = "SELECT * FROM m01_00employee where dept_id='" + pdeptid + "' AND active = '1'";
                    break;
                case EmployeStatus.Inactive:
                    sql = "SELECT * FROM m01_00employee where dept_id='" + pdeptid + "' AND active = '0'";
                    break;
            }
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_EmployeesByJobCategory(string pcatid)
        {
            string sql = "SELECT * FROM m01_00employee where cat_id='" + pcatid + "'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }
        public static cls_employee[] Get_EmployeesByJobCategoryEx(string pcatid, EmployeStatus empStatus)
        {
            string sql = "SELECT * FROM m01_00employee where cat_id='" + pcatid + "'";
            switch (empStatus)
            {
                case EmployeStatus.Active:
                    sql = "SELECT * FROM m01_00employee where cat_id='" + pcatid + "' AND active = '1'";
                    break;
                case EmployeStatus.Inactive:
                    sql = "SELECT * FROM m01_00employee where cat_id='" + pcatid + "' AND active = '0'";
                    break;
            }
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_EmployeesByName(string pname)
        {
            string sql = "SELECT * FROM m01_00employee where emp_name='" + pname+ "'"+" order by emp_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows>0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_AllEmployees()
        {
            string sql = "SELECT * FROM m01_00employee ORDER by emp_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_AllEmployees(int option)
        {
            string sql = "SELECT * FROM m01_00employee ORDER by emp_name";

            if (option == 1)
            {
                sql = "SELECT * FROM m01_00employee WHERE [active] = 1 ORDER by emp_name";
            }
            else if(option == 2)
            {
                sql = "SELECT * FROM m01_00employee WHERE [active] = 0 ORDER by emp_name";
            }
            
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_AllEmployeesEx(EmployeStatus empStatus)
        {
            string sql = "SELECT * FROM m01_00employee ORDER by emp_name";
            switch (empStatus)
            {
                case EmployeStatus.Active:
                    sql = "SELECT * FROM m01_00employee where active = '1' ORDER by emp_name";
                    break;
                case EmployeStatus.Inactive:
                    sql = "SELECT * FROM m01_00employee where active = '0' ORDER by emp_name";
                    break;
            }

            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_EmployeesInComp(string pcompid)
        {
            string sql = "SELECT * FROM m01_00employee emp,(select * from m00_01dept)as dep "
                        + "where emp.dept_id=dep.dept_id and dep.comp_id='" + pcompid       
                        +"' order by emp_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }
        public static cls_employee[] Get_EmployeesInCompEx(string pcompid, EmployeStatus empStatus)
        {
            string sql = "SELECT * FROM m01_00employee emp,(select * from m00_01dept)as dep "
                        + "where emp.dept_id=dep.dept_id and dep.comp_id='" + pcompid
                        + "' order by emp_name";

            switch (empStatus)
            {
                case EmployeStatus.Active:
                    sql = "SELECT * FROM m01_00employee emp,(select * from m00_01dept)as dep "
                        + "where emp.dept_id=dep.dept_id and dep.comp_id='" + pcompid
                        + "' AND active = '1' order by emp_name";
                    break;
                case EmployeStatus.Inactive:
                    sql = "SELECT * FROM m01_00employee emp,(select * from m00_01dept)as dep "
                        + "where emp.dept_id=dep.dept_id and dep.comp_id='" + pcompid
                        + "' AND active = '0' order by emp_name";
                    break;
            }

            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }

        public static cls_employee[] Get_AllActiveEmployees()
        {
            string sql = "SELECT * FROM m01_00employee where active='" + 1 + "'" + " order by emp_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }
        public static cls_employee[] Get_All_InActiveEmployees()
        {
            string sql = "SELECT * FROM m01_00employee where active='" + 0 + "'" + " order by emp_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int no_of_rows = dt.Rows.Count;
            cls_employee[] obj_emp = new cls_employee[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    obj_emp[i] = cls_employee.Get_EmployeeByID(dt.Rows[i]["emp_id"].ToString());
                }
            }
            return obj_emp;
        }
        
        private String GetInsertStmt()
        {
            string sql = "INSERT INTO m01_00employee(emp_id";
            #region SetFields of Insert Statement
            
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "dept_id", this._Department);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "desig_id", this._Designation);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "cat_id", this._Category);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_name", this._Description);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_nic_no", this._NicNo);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "epf_no", this._EpfNo);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_add1", this._Address1);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_add2", this._Address2);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_add3", this._Address3);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_add4", this._Address4);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "hire_date", this._DateRecruited);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "current_salary", this._CurrentSalary);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "daily_rate", this._DailyRate);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "active", this._Active);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "telephone", this._TelephoneNo);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "email", this._Email);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "default_shift", this._DefaultShift);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "gender", this._Gender);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "obEPF8P", this._ObEpf8);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "obEPF12P", this._ObEpf12);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "obETF", this._ObEtf);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "acc_code", this._Acc_Code);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "bank_code", this._Bank_Code);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "branch_name", this._Branch_Name);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "pymt_mode", this._PaymentMode);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "initials", this._Initials);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "first_name", this._Fname);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "last_name", this._Lname);
            #region added on 2011-03-29
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "prmState", this.EmpState);
            
            #endregion
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "dateof_birth", this._DateOfBirth);

            sql += ")values('" + this._Code+"'";
            #endregion
            #region Set Values to Fields
          
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Department,true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Designation, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Category, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._NicNo, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._EpfNo, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address1, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address2, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address3, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address4, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DateRecruited, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._CurrentSalary, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DailyRate, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Active, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._TelephoneNo, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Email, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DefaultShift, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Gender, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ObEpf8, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ObEpf12, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ObEtf, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Acc_Code, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Bank_Code, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Branch_Name, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._PaymentMode, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Initials, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Fname, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Lname, true);
            #region added on 2011-03-39

            sql = cls_CreateInsert.InsertValueinSQL(sql, this.EmpState, true);
            #endregion
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DateOfBirth, true);

            sql += ")";
            Console.WriteLine(sql);
            #endregion
            return sql;
        }
        public void DeleteEmployees(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }
        
        #endregion
        
    }
}
