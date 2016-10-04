using System;
using System.Collections.Generic;
using System.Text;
using cc_attendance.att_utility;
using System.Data;
using SSLib.Classes;
using SSLib;

namespace cc_attendance.att_cls_master
{
    #region Cls_Wrkrl_dow
    public class Cls_Wrkrl_dow
    {
        public Cls_Wrkrl_dow()
        {
        }
        
        #region Private Variables
        private string mstr_dayofweek = "";
        private string mstr_work_rule = "";
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        private string mstr_shift_id = "";
        #endregion
        #region Public Properties
        public string _DayOfWeek
        {
            set
            { mstr_dayofweek = value; }
            get
            { return mstr_dayofweek; }

        }
        public string _WorkRule
        {
            set
            { mstr_work_rule = value; }
            get
            { return mstr_work_rule; }
        }
        public string _ShiftId
        {
            set
            { mstr_shift_id = value; }
            get
            { return mstr_shift_id; }
        }
        public string _Errorcode
        {
            get { return mstr_errorcode; }
        }
        public string _ErrorString
        {
            get { return mstr_errorstring; }
        }
        #endregion
        #region Public Static Methods
        public static void InsertWorkRules(Cls_Wrkrl_dow[] work_rule, DBTransaction TrnxnName)
        {
            foreach (Cls_Wrkrl_dow rule in work_rule)
            {
                rule.Insert(TrnxnName);
            }
        }
        #endregion
        #region Public Methods
        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            if (ToInsert)
            {
                if (this._DayOfWeek.Length == 0)
                {
                    valid = false; mstr_errorcode = "CCBNV";
                }
                if (this._WorkRule.Length == 0)
                {
                    valid = false; mstr_errorcode = "CCBNV";
                }
                else if (!Cls_attn_utility_methods.ValueFoundInTable("m01_01work_rule", this._WorkRule, "rule_id"))
                {
                    valid = false; mstr_errorcode = "CVNRT";
                }
                else if (this._ShiftId.Trim().Length == 0)
                {
                    valid = false; mstr_errorcode = "CCBNV";
                }
                else if (!Cls_attn_utility_methods.ValueFoundInTable("m01_03shift", this._ShiftId, "shift_id"))
                {
                    valid = false; mstr_errorcode = "CVNRT";
                }
            }
            else
            {
                #region Validate Update
                if (this._DayOfWeek.Length == 0)
                {
                    valid = false; mstr_errorcode = "CCBNV";
                }
                if (this._WorkRule.Length == 0)
                {
                    valid = false; mstr_errorcode = "CCBNV";
                }
                else if (!Cls_attn_utility_methods.ValueFoundInTable("m01_01work_rule", this._WorkRule, "rule_id"))
                {
                    valid = false; mstr_errorcode = "CVNRT";
                }
                else if (this._ShiftId.Trim().Length == 0)
                {
                    valid = false; mstr_errorcode = "CCBNV";
                }
                else if (!Cls_attn_utility_methods.ValueFoundInTable("m01_03shift", this._ShiftId, "shift_id"))
                {
                    valid = false; mstr_errorcode = "CVNRT";
                }
                #endregion
            }
            return valid;
        }
        public void Insert(SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(GetInsertStmt());
            
        }
        
        #endregion

        #region Private Methods
        string GetInsertStmt()
        {
            string sql = "INSERT INTO m02_01workruleforshifts (shift_id";
            #region SetFields of Insert Statement
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "dayofwk", this._DayOfWeek);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "rule_id", this._WorkRule);
            sql += ")values('" + this._ShiftId + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DayOfWeek, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._WorkRule, true);
            sql += ")";
            #endregion
            return sql;
        }
        
        #endregion
    }
    #endregion 
    #region Cls_Shift

    public class Cls_Shift :ifc_masterobject
    {
        public Cls_Shift()
        {
        }
        public Cls_Shift(string pshift_id,string pschemename)
        {
            this._Code = pshift_id;
            this._Description = pschemename;
        }
        #region Private Variables
        private string mstr_code = "";
        private string mstr_decsription = "";
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        private Cls_Wrkrl_dow[] mwrk_rl;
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
        public Cls_Wrkrl_dow[] _Workrules_inshift
        {
            set
            {
                mwrk_rl = value;
            }
            get
            {
                return mwrk_rl;
            }
        }
        #endregion
        #region Public Static Methods
        public static Cls_Shift GetShiftById(string pshiftid)
        {
            string sql = "SELECT * FROM m01_03shift where shift_id='" + pshiftid + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Shift obj_shift = null;
            if (dr!=null)
            {
                obj_shift = new Cls_Shift(dr["shift_id"].ToString(), dr["scheme_name"].ToString());
                obj_shift.GetWorkruleForShift();
            }
            return obj_shift;
        }
        public static Cls_Shift GetShiftByName(string pshiftname)
        {
            string sql = "SELECT * FROM m01_03shift where scheme_name='" + pshiftname + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Shift obj_shift=null ;
            if (dr != null)
            {
                obj_shift = new Cls_Shift(dr["shift_id"].ToString(), dr["scheme_name"].ToString());
                obj_shift.GetWorkruleForShift();

            }
            return obj_shift;
        }
        public static Cls_Shift[] GetAllShifts()
        {
            string sql = "SELECT * FROM m01_03shift order by scheme_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_Shift[] obj_shift = new Cls_Shift[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_shift[i] = new Cls_Shift(dr["shift_id"].ToString(), dr["scheme_name"].ToString());
                obj_shift[i].GetWorkruleForShift();
            }
            return obj_shift;
        }
        public static Cls_Shift[] GetShiftByJobCategoryId(string pjobcatid)
        {
            string sql = "SELECT shift.shift_id,scheme_name FROM m01_03shift shift,"
                        + " (SELECT shift_id FROM m02_00shift_for_job_cat "
                        +"where cat_id='"+pjobcatid+"')as job "
                        +" where shift.shift_id=job.shift_id order by scheme_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_Shift[] obj_shift = new Cls_Shift[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_shift[i] = new Cls_Shift(dr["shift_id"].ToString(), dr["scheme_name"].ToString());
                obj_shift[i].GetWorkruleForShift();
            }
            return obj_shift;
        }
        public static Cls_Shift[] GetShiftByEmployeeId(string pempid)
        {
            string sql = "SELECT shift.shift_id,shift.scheme_name FROM m01_03shift shift,"
                        +"(SELECT cat.cat_id,cat.shift_id FROM m02_00shift_for_job_cat cat,"
                        +"(select cat_id from m01_00employee where emp_id='"+pempid+"' )as emp "
                        +"where cat.cat_id=emp.cat_id ) as res "
                        +"where shift.shift_id=res.shift_id order by scheme_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_Shift[] obj_shift = new Cls_Shift[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_shift[i] = new Cls_Shift(dr["shift_id"].ToString(), dr["scheme_name"].ToString());
                obj_shift[i].GetWorkruleForShift();
            }
            return obj_shift;
        }
        public static Cls_Shift GetShiftByWrkRuleID(string wrkrlID)
        {
            string sql = "SELECT shift_id FROM m02_01workruleforshifts where rule_id='" + wrkrlID + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Shift obj_shift = null;
            if (dr != null)
            {
                obj_shift = Cls_Shift.GetShiftById(dr["shift_id"].ToString());
                obj_shift.GetWorkruleForShift();
            }
            return obj_shift;
        }
        public static Cls_Shift[] GetShiftsByRuleID(string wrkrlID) 
        {
            string sql = "SELECT shift_id FROM m02_01workruleforshifts where rule_id='" + wrkrlID + "'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_Shift[] obj_shift = new Cls_Shift[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_shift[i] = GetShiftById(dr["shift_id"].ToString());
                obj_shift[i].GetWorkruleForShift();
            }
            return obj_shift;
        }
        #endregion
        #region Public Methods
        public void GetWorkruleForShift()
        {
            string sql = "SELECT TOP 7 * FROM m02_01workruleforshifts where shift_id='" + this._Code + "' order by dayofwk";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            //int no_of_rows = dt.Rows.Count;
            this._Workrules_inshift = new Cls_Wrkrl_dow[7];
            if (dt.Rows.Count == 7)
            {
                for (int i = 0; i < 7; i++)
                {
                    dr = dt.Rows[i];
                    _Workrules_inshift[i] = new Cls_Wrkrl_dow();
                    _Workrules_inshift[i]._DayOfWeek = dr["dayofwk"].ToString();
                    _Workrules_inshift[i]._WorkRule = dr["rule_id"].ToString();
                    _Workrules_inshift[i]._ShiftId = dr["shift_id"].ToString();

                }
            }
        }

        public void DeleteShifts(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }
        public string GetDayDescriptionByDayId(string pdayid)
        {
            string[] day = new string[7] {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            return day[int.Parse(pdayid)];
        }
        
        #endregion
        #region Private Methods
         string GetInsertStmt()
        {
            string sql = "INSERT INTO m01_03shift(shift_id";
            #region SetFields of Insert Statement
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "scheme_name", this._Description);
            sql += ")values('" + this._Code + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql += ")";
            #endregion
            return sql;
        }
        #endregion


        #region ifc_masterobject Members
        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 6 && valid)
            {
                valid = isvalid(ToInsert, i);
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
                    mstr_errorcode = "CCBNV";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m01_03shift", this._Code, "shift_id");
                        mstr_errorcode = "CSBUV";
                    }
                    break;
                case 3:
                    valid = this._Description.Trim().Length != 0;
                    mstr_errorcode = "RDINP";
                    break;
                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m01_03shift", this._Code, "shift_id", this._Description, "scheme_name");
                    mstr_errorcode = "CSBUV";
                    break;
                case 5:
                    foreach (Cls_Wrkrl_dow w in this._Workrules_inshift)
                    {
                        valid = w._WorkRule != "";
                        mstr_errorcode = "SSHSW";
                        if (!valid) { break; }
                    }
                    break;
            }
            return valid;
        }

        public void Insert(SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(GetInsertStmt());
            Cls_Wrkrl_dow.InsertWorkRules(this._Workrules_inshift, TrnxnName);
        }
        public void Delete(SSLib.DBTransaction TrnxnName)
        {
            string sql = " Delete m01_03shift where shift_id = '" + this._Code + "'";
            delete_workrules(TrnxnName);
            TrnxnName.addSqlstmt(sql);
            
        }
        
        public void delete_workrules(SSLib.DBTransaction TrnxnName)
        {
            string sql = " Delete m02_01workruleforshifts where shift_id = '" + this._Code + "'";
            TrnxnName.addSqlstmt(sql);
        }
        public void Update(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }
        public void update_work_rules(SSLib.DBTransaction TrnxnName)
        {
            this.delete_workrules(TrnxnName);
            Cls_Wrkrl_dow.InsertWorkRules(this._Workrules_inshift, TrnxnName);
        }

        
        public override bool Equals(object obj)
        {
            bool eql = true;
            Cls_Shift objdep = (Cls_Shift)obj;
            eql = eql && objdep._Code == this._Code;
            eql = eql && objdep._Description == this._Description;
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
        public bool Has_Trnxn()
        {
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("m02_00shift_for_job_cat", this._Code, "shift_id"))
            {
                has_rec = true;
            }
            return has_rec;
        }

        public string _Code
        {
            get
            {return mstr_code;}
            set
            { mstr_code = value;}   
        }

        public string _Description
        {
            get
            {return mstr_decsription;}
            set
            {  mstr_decsription = value;}  
        }

        #endregion
    }
    #endregion
}
