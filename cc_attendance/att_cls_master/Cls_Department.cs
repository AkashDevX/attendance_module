using System;
using System.Collections.Generic;
using System.Text;
using SSLib;
using SSLib.Classes;
using System.Data;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_master
{
   public class Cls_Department: ifc_masterobject
    {
        #region Private Variables
        private string mstr_code = "";
        private string mstr_description = "";
        private string mstr_comp_id = "";
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        private char mstr_active = '0';
        #endregion
        #region Public Properties
        public string _CompanyId
        {
            set
            { mstr_comp_id = value; }
            get
            { return mstr_comp_id; }
        }
        public string _Errorcode
        {
            get { return mstr_errorcode; }
        }
        public string _ErrorString
        {
            get { return mstr_errorstring; }
        }
       public char _Active
       {
           set { mstr_active = value; }
           get { return mstr_active; }
       }
        #endregion

        #region ifc_masterobject Members

        public bool Valid(bool ToInsert)
        {
        bool valid = true;
        int i = 1;
        while (i < 8 && valid)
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
               mstr_errorcode = "RDINP";
               mstr_errorstring = "Please check Department ID";
               break;
           case 2:
               if (toInsert)
               {
                   valid = !Cls_attn_utility_methods.ValueFoundInTable("m00_01dept", this._Code, "dept_id");
                   mstr_errorcode = "CSBUV"; mstr_errorstring = "Please check Department ID";
               }
               break;
           case 3:
               valid = this._Description.Trim().Length != 0;
               mstr_errorcode = "RDINP"; mstr_errorstring = "Please check Department Name";
               break;
           case 4:
               valid = Cls_attn_utility_methods.IsValueUnique("m00_01dept", this._Code, "dept_id", this._Description, "dept_name");
               mstr_errorcode = "CSBUV"; mstr_errorstring = "Please check Department Name";
               break;
           case 5:
               valid = this._CompanyId.Trim().Length != 0;
               mstr_errorcode = "RDINP"; mstr_errorstring = "Please check Company ID";
               break;
           case 6:
               valid = Cls_attn_utility_methods.ValueFoundInTable("m00_00comp", this._CompanyId, "comp_id");
               mstr_errorcode = "CSBUV"; mstr_errorstring = "Please check Company ID";
               break;
           case 7:
               valid = this._Active.ToString().Trim().Length != 0;
               mstr_errorcode = "CCBNV"; mstr_errorstring = "Please indicate whether active or not";
               break;
        }
        return valid;
        }      

        public void Insert(SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(GetInsertStmt());
        }

        public void Update(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public void Delete( SSLib.DBTransaction TrnxnName)
        {
        string sqlstmt = "DELETE FROM m00_01dept WHERE dept_id ='" + this._Code + "'";
        TrnxnName.addSqlstmt(sqlstmt);
        }

        public bool Has_Trnxn()
        {
        bool has_rec = false;
        if (Cls_attn_utility_methods.ValueFoundInTable("m01_00employee", this._Code, "dept_id"))
        {
            has_rec = true;
        }
        else if (Cls_attn_utility_methods.ValueFoundInTable("t03_02monthly_attendance_details", this._Code, "dept_id"))
        {
            has_rec = true;
        }
        return has_rec;
        }

        public override bool Equals(object obj)
        {
         bool eql = true;
         try
         {
             Cls_Department objdep = (Cls_Department)obj;
             eql = eql && objdep._Code == this._Code;
             eql = eql && objdep._Description == this._Description;
             eql = eql && objdep._CompanyId == this._CompanyId;
         }
         catch (Exception e)
         {
             eql = true;
             Console.WriteLine(e);
         }
        return eql;
        }
      

        public override int GetHashCode()
        {
        return base.GetHashCode();
        }

        public override string ToString()
        {
        return this._Description;
        } 

        public string _Code
        {
        get{return mstr_code; }
        set{mstr_code = value; }
        }

        public string _Description
        {
            get
            { return mstr_description;}
            set
            { mstr_description = value;}  
        }

        #endregion
       public Cls_Department()
       {
       }
       public Cls_Department(string pcode,string pdescription, string pcompcode,char pactive)
       {
           this._Code = pcode;
           this._Description = pdescription;
           this._CompanyId = pcompcode;
           this._Active = pactive;
       }
       #region Public Static Methods
       public static Cls_Department GetDepartmentByDeptId(string pdeptid)
       {
           string sql = "SELECT * FROM m00_01dept where dept_id='" + pdeptid + "'";
           DataRow dr= LogIn.HR_Connection.GetSingleRow(sql);
           Cls_Department obj_dept = null;
           if (dr != null)
           {
               obj_dept = new Cls_Department(dr["dept_id"].ToString(), dr["dept_name"].ToString(),
                                         dr["comp_id"].ToString(), char.Parse(dr["active_dept"].ToString()));
           }
           
           return obj_dept;
       }
       public static Cls_Department[] GetDepartmentByCompId(string pcompid)
       {
           string sql = "SELECT * FROM m00_01dept where comp_id='" + pcompid + "' order by dept_name";
           DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
           DataRow dr = null; 
           int no_of_rows=dt.Rows.Count;
           Cls_Department[] obj_dept = new Cls_Department[no_of_rows];
           if (no_of_rows > 0)
           {
               for (int i = 0; i < no_of_rows; i++)
               {
                   dr = dt.Rows[i];
                   obj_dept[i] = Cls_Department.GetDepartmentByDeptId(dr["dept_id"].ToString());
               }
           }
           return obj_dept;
       }
       public static Cls_Department GetDepartmentByDeptName(string pdeptname)
       {
           string sql = "SELECT * FROM m00_01dept where dept_name='" + pdeptname + "'";
           DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
           Cls_Department obj_dept = null;
           if(dr!=null)
           {
               obj_dept = Cls_Department.GetDepartmentByDeptId(dr["dept_id"].ToString());
           }
           return obj_dept;
       }
       public static Cls_Department[] AllGetDepartments()
       {
           string sql = "SELECT * FROM m00_01dept order by dept_name";
           DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
           DataRow dr = null;
           int no_of_rows = dt.Rows.Count;
           Cls_Department[] obj_dept = new Cls_Department[no_of_rows];
           if (no_of_rows > 0)
           {
               for (int i = 0; i < no_of_rows; i++)
               {
                   dr = dt.Rows[i];
                   obj_dept[i] = Cls_Department.GetDepartmentByDeptId(dr["dept_id"].ToString());
               }
           }
           return obj_dept;
       }
       public static Cls_Department[] GetAllActiveDepartments()
       {
           string sql = "SELECT * FROM m00_01dept where active_dept='1' order by dept_name";
           DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
           DataRow dr = null;
           int no_of_rows = dt.Rows.Count;
           Cls_Department[] obj_dept = new Cls_Department[no_of_rows];
           if (no_of_rows > 0)
           {
               for (int i = 0; i < no_of_rows; i++)
               {
                   dr = dt.Rows[i];
                   obj_dept[i] = Cls_Department.GetDepartmentByDeptId(dr["dept_id"].ToString());
               }
           }
           return obj_dept;
       }
       public static Cls_Department[] GetAllInActiveDepartments()
       {
           string sql = "SELECT * FROM m00_01dept where active_dept='0' order by dept_name";
           DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
           DataRow dr = null;
           int no_of_rows = dt.Rows.Count;
           Cls_Department[] obj_dept = new Cls_Department[no_of_rows];
           if (no_of_rows > 0)
           {
               for (int i = 0; i < no_of_rows; i++)
               {
                   dr = dt.Rows[i];
                   obj_dept[i] = Cls_Department.GetDepartmentByDeptId(dr["dept_id"].ToString());
               }
           }
           return obj_dept;
       }
      #endregion
       #region Private Methods
       string GetInsertStmt()
       {
           string sql = "INSERT INTO m00_01dept(dept_id";
           #region SetFields of Insert Statement
           sql = cls_CreateInsert.InsertFldNameinSQL(sql, "dept_name", this._Description);
           sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_id", this._CompanyId);
           sql = cls_CreateInsert.InsertFldNameinSQL(sql, "active_dept", this._CompanyId);
           sql += ")values('" + this._Code + "'";
           #endregion
           #region Set Values to Fields
           sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
           sql = cls_CreateInsert.InsertValueinSQL(sql, this._CompanyId, true);
           sql = cls_CreateInsert.InsertValueinSQL(sql, this._Active, true);
           sql += ")";
           #endregion
           return sql;
       }
       #endregion
       #region Public Methods
       public void DeleteDepartments(string sqlstmt, SSLib.DBTransaction TrnxnName)
       {
           TrnxnName.addSqlstmt(sqlstmt);
       }
       #endregion
   }
}
