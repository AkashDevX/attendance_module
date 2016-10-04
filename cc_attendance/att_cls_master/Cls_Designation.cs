using System;
using System.Collections.Generic;
using System.Text;
using cc_attendance.att_utility;
using System.Data;
using SSLib.Classes;

namespace cc_attendance.att_cls_master
{
    public class Cls_Designation : ifc_masterobject
    {
        #region Private Variables
        private string mstr_desig_id = "";
        private string mstr_description="";
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        private char mstr_active = '0';
        #endregion
        #region Public Properties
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
            int i = 0;
            while(i<5 && valid)
            {
                valid=isValid(ToInsert,i);
                i++;
            }
            if (valid)
            {
                mstr_errorstring = "";
                mstr_errorcode = "";
            }
            return valid;
        }
        private bool isValid(bool toInsert, int i)
        {
            bool valid = true;
            switch(i)
            {
                case 1:
                    valid = this._Code.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Check the Code";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m00_02designation", this._Code, "desig_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "This code is already assigned to another designation";
                    }
                    break;
                case 3:
                    valid = this._Description.Trim().Length != 0;
                    mstr_errorcode = "DCBNV";
                    mstr_errorstring = "Please check the Designation Description";
                    break;
                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m00_02designation", this._Code, "desig_id" ,this._Description, "desig_name");
                    mstr_errorcode = "CSBUV";
                    mstr_errorstring = "This description is already assigned to another designation";
                    break;
                case 5:
                    valid = this._Active.ToString().Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please check the Active status";
                    break;
            }
            return valid;
        }
       
        public override bool Equals(object obj)
        {
           bool eql = true;
           Cls_Designation objdesig = (Cls_Designation)obj;
           eql = eql && objdesig._Code == this._Code;
           eql = eql && objdesig._Description == this._Description;
           eql = eql && objdesig._Active == this._Active;
           return eql;
        }
        public override int GetHashCode()
        {
           return base.GetHashCode();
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
            string sqlstmt="DELETE FROM m00_02designation WHERE desig_id='"+this._Code+"'";
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public bool Has_Trnxn()
        {
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("m01_00employee", this._Code, "desig_id"))
            {
                has_rec = true;
            }
            return has_rec;
        }

        public string _Code
        {
            get
            {return mstr_desig_id;}
            set
            {mstr_desig_id=value;}
        }

        public string _Description
        {
            get
            { return mstr_description;}
             set
            { mstr_description=value;}
        }

        #endregion

        public Cls_Designation()
        {
        }

        public Cls_Designation(string pcode, string pdescription, char pactive)
        {
            this._Code=pcode;
            this._Description=pdescription;
            this._Active = pactive;
        }
        #region Public Static Method
        public static Cls_Designation GetDesignationByDesigId(string pdesigid)
       {
           string sql = "SELECT * FROM m00_02designation where desig_id='" + pdesigid + "'";
           DataRow dr= LogIn.HR_Connection.GetSingleRow(sql);
           Cls_Designation obj_desig = null;
           if (dr != null)
           {
                obj_desig = new Cls_Designation(dr["desig_id"].ToString(), dr["desig_name"].ToString(),
                   char.Parse(dr["active_desig"].ToString()));
           }
           return obj_desig;
       }
        public static Cls_Designation GetDesignationByDesigName(string pdesigname)
       {
           string sql = "SELECT * FROM m00_02designation where desig_name='" + pdesigname + "'";
           DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
           Cls_Designation obj_desig = null;
           if (dr != null)
           {
               obj_desig = Cls_Designation.GetDesignationByDesigId(dr["desig_id"].ToString());
           }
               return obj_desig;
       }
         public static Cls_Designation[] GetAllDesignations()
       {
           string sql = "SELECT * FROM m00_02designation order by desig_name";
           DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
           DataRow dr = null; 
           int no_of_rows=dt.Rows.Count;
           Cls_Designation[] obj_desig = new Cls_Designation[no_of_rows];
           if (no_of_rows > 0)
           {
               for (int i = 0; i < no_of_rows; i++)
               {
                   dr = dt.Rows[i];
                   obj_desig[i] = Cls_Designation.GetDesignationByDesigId(dr["desig_id"].ToString());
               }
           }
           return obj_desig;
       }
        public static Cls_Designation[] GetAllActiveDesignations()
        {
            string sql = "SELECT * FROM m00_02designation where active_desig='1' order by desig_name ";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_Designation[] obj_desig = new Cls_Designation[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_desig[i] = Cls_Designation.GetDesignationByDesigId(dr["desig_id"].ToString());

            }
            return obj_desig;
        }
        public static Cls_Designation[] GetAllInActiveDesignations()
        {
            string sql = "SELECT * FROM m00_02designation where active_desig='0' order by desig_name ";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_Designation[] obj_desig = new Cls_Designation[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    dr = dt.Rows[i];
                    obj_desig[i] = Cls_Designation.GetDesignationByDesigId(dr["desig_id"].ToString());

                }
            }
            return obj_desig;
        }
        #endregion
        #region Public Methods

        #endregion
        #region Private Methods
        string GetInsertStmt()
       {
           string sql = "INSERT INTO m00_02designation(desig_id";
           #region SetFields of Insert Statement

           sql = cls_CreateInsert.InsertFldNameinSQL(sql, "desig_name", this._Description);
           sql = cls_CreateInsert.InsertFldNameinSQL(sql, "active_desig", this._Active);
           sql += ")values('" + this._Code + "'";
           #endregion
           #region Set Values to Fields
           sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
           sql = cls_CreateInsert.InsertValueinSQL(sql, this._Active, true);
           sql += ")";
           #endregion
           return sql;
       }
        #endregion
    }
}
