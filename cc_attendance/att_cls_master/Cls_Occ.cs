using System;
using System.Collections.Generic;
using System.Text;
using cc_attendance.att_utility;
using SSLib.Classes;
using System.Data;

namespace cc_attendance.att_cls_master
{
    class Cls_Occ
    {
        private string descriptn = "";
        private int code;
        private string parentOC = "";
        private char isParent;
        private string errorCode = "";
        private string errorDescp = "";
        public char _isParent
        {
            get { return isParent; }
            set { this.isParent = value; }
        }
        public string _ErrorDesc
        {
            get { return errorDescp; }
            set { this.errorDescp = value; }
        }
        public string _ErrorCode
        {
            get { return errorCode; }
            set { this.errorCode = value; }
        }
        public string _Desc
        {
            get { return descriptn; }
            set { this.descriptn = value; }
        }
        public int  _Code
        {
            get { return code; }
            set { this.code = value; }
        }
        public string _Parent
        {
            get { return parentOC; }
            set { this.parentOC = value; }
        }
        public Cls_Occ(int code,string desc,string parent,char isparent)
        {
            this._Code = code;
            this._Desc = desc;
            this._Parent = parent;
            this._isParent = isparent;
        }
        public Cls_Occ()
        {
        }
        public static Cls_Occ[] getParentOcc(bool New, string value)
        {
            string sql = "";
            Console.WriteLine(New);
            if(New)
            sql = "SELECT * FROM s08_00occ where isParent='1'";
            else
            sql = "SELECT * FROM s08_00occ where isParent='1' EXCEPT SELECT * FROM s08_00occ WHERE occ='" + value + "'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            Cls_Occ []obj_Collection = new Cls_Occ[dt.Rows.Count];
            //Cls_Occ obj = null;
            int c = 0;
            if(dt!=null){
                foreach (DataRow dr in dt.Rows)
                {   Cls_Occ obj = null;
                   // obj_Collection = new Cls_Occ[dt.Rows.Count];
                obj = new Cls_Occ(Convert.ToInt32(dr["occ"].ToString()), dr["occ_description"].ToString(), dr["parent_occ"].ToString(), Convert.ToChar(dr["isParent"].ToString()));
                    obj_Collection[c] = obj;
                    Console.WriteLine(obj._Code);
                    c++;
                }
            }
            return obj_Collection;
        }
        public static string getDescription(string value)
        {
            string sql = "SELECT occ_description FROM s08_00occ WHERE occ='" + value + "'";
            string retVal=LogIn.HR_Connection.GetSingleValue(sql);
            return retVal;
        }

        public static Cls_Occ getOcByID(string ID)
        {
            string sql = "SELECT * FROM s08_00occ where occ='" + ID + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Occ obj_Oc = null;

            if (dr != null)
            {
                obj_Oc = new Cls_Occ(Convert.ToInt32(dr["occ"].ToString()), dr["occ_description"].ToString(), dr["parent_occ"].ToString(), Convert.ToChar(dr["isParent"].ToString()));
            }
            return obj_Oc;
        }
        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 21 && valid)
            {
                valid = isvalid(ToInsert, i);
                i++;
            }
            return valid;
        }
        public bool Insert(SSLib.DBTransaction TrnxnName)
        {
            bool result;
            TrnxnName.addSqlstmt(GetInsertStmt());
            result=TrnxnName.executeTrnxn();
            return result;
        }
      
        public string GetInsertStmt()
        {
            string sql = "Insert into s08_00occ(occ,occ_description,parent_occ,isParent) values('" + this._Code.ToString() + "','" + this._Desc + "','" + this._Parent + "','"+this.isParent+"')";
            return sql;
        }
        public bool Update(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {   bool result;
            TrnxnName.addSqlstmt(sqlstmt);
            result=TrnxnName.executeTrnxn();
            return result;
        }
        public bool Delete(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            bool result;
            TrnxnName.addSqlstmt(sqlstmt);
            result = TrnxnName.executeTrnxn();
            return result;
        }
        private bool isvalid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._Code.ToString().Trim().Length != 0;
                    this._ErrorCode = "RDINP"; this._ErrorDesc = "Please Enter OCC Code";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("s08_00occ", this._Code, "occ");
                        this._ErrorCode = "INCDE"; this._ErrorDesc = "An OCC Grade with same ID already exists";
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("s08_00occ", this._Code, "occ");
                        this._ErrorCode = "INCDE"; this._ErrorDesc = "An OCC Grade with this ID is not found";

                    }
                    break;
                case 3:
                    valid = this._Desc.Trim().Length != 0;
                    this._ErrorCode = "CNIRQ"; this._ErrorDesc = "Please enter the Description";
                    break;
                /* case 4:
                     valid = Cls_attn_utility_methods.IsValueUnique("m01_00employee", this._Code, "emp_id", this._Description, "emp_name");
                     mstr_errorcode = "CNAEX"; mstr_errorstring = "An employee with this name already exists";
                     break;*/
                case 4:
                    valid = !this._Code.ToString().Equals(this._Parent);
                    this._ErrorCode = "INCDE"; this._ErrorDesc = "OCC And Parent Are Same !";
                    break;
            
                //case 14:
                //    valid = this._EpfNo.Trim().Length != 0;
                //    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check the EPF No";
                //    break;
                //case 15:
                //    valid = Cls_attn_utility_methods.IsValueUnique("m01_00employee", this._Code, "emp_id", this._EpfNo, "epf_no");
                //    mstr_errorcode = "INCDE"; mstr_errorstring = "This EPF No is already assigned to another employee";
                //    break;
              
            }
            return valid;
        }

    }
}
