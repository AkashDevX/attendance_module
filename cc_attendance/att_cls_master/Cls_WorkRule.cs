using System;
using System.Collections.Generic;
using System.Text;
using SSLib.Classes;
using System.Data;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_master
{
    public class Cls_WorkRule:ifc_masterobject
    {
        public Cls_WorkRule()
        {
        }
        public Cls_WorkRule(string prule_id, string prule_name, DateTime pstart_time,
                    decimal pduration, decimal pgrace_period, decimal pnormal_hrs,
                    decimal pot_hrs, decimal pdot_hrs, decimal pmax_duration)
        {
            this._Code = prule_id;
            this._Description = prule_name;
            this._StartTime = pstart_time;
            this._Duration = pduration;
            this._GracePeriod = pgrace_period;
            //Editing related to the multiclocking
            this._hrsNormal = pnormal_hrs;
            this._hrsOt = pot_hrs;
            this._hrsDot = pdot_hrs;
            this._MaxDurinWrkrule = pmax_duration;
            //
        }
        #region Private Variables
        private string mstr_code = "";
        private string mstr_description="";
        private DateTime mdt_start_time;
        private decimal mstr_duration;
        private decimal mstr_grace_period;
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        //Multi clocking
        private decimal hrs_normal;
        private decimal hrs_ot;
        private decimal hrs_dot;
        private decimal max_duration = 0;
        //multiclocking
        #endregion
        #region Public Properties
        public DateTime _StartTime
        {
            set { mdt_start_time = value; }
            get { return mdt_start_time; }
        }
        public decimal _Duration
        {
            set{mstr_duration=value;}
            get{return mstr_duration;}
        }
        public decimal _GracePeriod
        {
            set{mstr_grace_period=value;}
            get{return mstr_grace_period;}
        }
        public decimal _MaxDurinWrkrule
        {
            set { max_duration = value; }
            get { return max_duration; }
        }
         public string _Errorcode
        {
            get { return mstr_errorcode; }
        }
        public string _ErrorString
        {
            get { return mstr_errorstring; }
        }
        //multiclocking
        public decimal _hrsNormal
        {
            set { hrs_normal = value; }
            get { return hrs_normal; }
        }
        public decimal _hrsOt
        {
            set { hrs_ot = value; }
            get { return hrs_ot; }
        }
        public decimal _hrsDot
        {
            set { hrs_dot = value; }
            get { return hrs_dot; }
        }
        //multiclocking

        #endregion
        #region ifc_masterobject Members

        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            //max i set to less than 10 for multiclocking
            while (i < 10 && valid)
            {
                valid = isvalid(ToInsert, i);
                i++;
            }
            if (valid)
            {
                mstr_errorcode = "";
                mstr_errorstring = "";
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
                    mstr_errorstring = "Please check the work rule ID";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m01_01work_rule", this._Code, "rule_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "This ID is already assigned to another work rule";
                    }
                    break;
                case 3:
                     valid = this._Description.Trim().Length != 0;
                     mstr_errorcode = "DCBNV";
                     mstr_errorcode = "Please check the description";
                     break;
                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m01_01work_rule", this._Code, "rule_id", this._Description, "rule_name");
                    mstr_errorcode = "CSBUV";
                    mstr_errorcode = "Another rule with the same description is found";
                    break;
                case 5:
                    valid = this._StartTime.ToString().Trim().Length != 0;
                    mstr_errorcode = "RDINP";
                    mstr_errorstring = "Please check the start time";
                    break;
                case 7:
                    valid = this._Duration > 0;
                    mstr_errorcode = "RDINP";
                    mstr_errorstring = "Please check the duration";
                    break;
                case 8:
                    valid = this._GracePeriod.ToString().Trim().Length != 0;
                    mstr_errorcode = "RDINP";
                    mstr_errorstring = "Please check the grace period";
                    break;
                //multiclocking
                case 9:
                    valid = this._Duration >= (_hrsNormal + _hrsOt + _hrsDot);
                    mstr_errorcode = "RDINP";
                    mstr_errorstring = "Please check the Normal,OT,Double OT values.";
                    break;
                //multiclocking
            }
            return valid;
        }
      
        public override bool Equals(object obj)
        {
            bool eql = true;
            if( obj is System.DBNull)
            {
                eql = true;
            }
            else
            {
                Cls_WorkRule objdep = (Cls_WorkRule)obj;
                eql = eql && objdep._Code == this._Code;
                eql = eql && objdep._Description == this._Description;
                eql = eql && objdep._StartTime == this._StartTime;
                eql = eql && objdep._Duration == this._Duration;
                eql = eql && objdep._GracePeriod == this._GracePeriod;
                eql = eql && objdep._MaxDurinWrkrule == this._MaxDurinWrkrule;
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
        }

        public void Update(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public void Delete(SSLib.DBTransaction TrnxnName)
        {
            string sqlstmt = "DELETE FROM m01_01work_rule WHERE rule_id='"+this._Code+"'";
            TrnxnName.addSqlstmt(sqlstmt);
        }
        //public override string ToString()
        //{
        //    return base.ToString();
        //    //return this._Description;
        //}
        public bool Has_Trnxn()
        {
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("m02_01workruleforshifts", this._Code, "rule_id"))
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
            {   mstr_code=value;}  
        }

        public string _Description
        {
            get
            { return mstr_description;}
            set
            { mstr_description=value;} 
        }

        #endregion
        #region Public Static Method

        #endregion
        #region Public Method
        public static Cls_WorkRule GetWorkRuleById(string pruleid)
        {
            string sql = "SELECT * FROM m01_01work_rule where rule_id='" + pruleid + "'";
            DataRow dr= LogIn.HR_Connection.GetSingleRow(sql);
            Cls_WorkRule obj_wr = null;
            if (dr != null)
            {
                obj_wr = new Cls_WorkRule(dr["rule_id"].ToString(), dr["rule_name"].ToString(),
                                         DateTime.Parse(dr["start_time"].ToString()),
                                         decimal.Parse("0" + dr["duration"].ToString()),
                                         decimal.Parse("0" + dr["grace_period"].ToString()),
                                         decimal.Parse("0" + dr["hrs_normal"].ToString()),    //Editing related to the multiclocking
                                         decimal.Parse("0" + dr["hrs_OT"].ToString()),
                                         decimal.Parse("0" + dr["hrs_DOT"].ToString()),
                                         decimal.Parse("0" + dr["max_dur_inrule"].ToString()));    //
            }
           return obj_wr;
        }
        public static Cls_WorkRule GetWorkRuleByNmae(string prulename)
        {
            string sql = "SELECT * FROM m01_01work_rule where rule_name='" + prulename + "'";
           DataRow dr= LogIn.HR_Connection.GetSingleRow(sql);
           Cls_WorkRule obj_wr = Cls_WorkRule.GetWorkRuleById(dr["rule_id"].ToString()); 
           return obj_wr;
        }
        public static Cls_WorkRule[] GetAllWorkRules()
       {
           string sql = "SELECT * FROM m01_01work_rule order by rule_name";
           DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
           DataRow dr = null; 
           int no_of_rows=dt.Rows.Count;
           Cls_WorkRule[] obj_wr = new Cls_WorkRule[no_of_rows];
           for(int i=0;i<no_of_rows;i++)
           {
               dr = dt.Rows[i];
               obj_wr[i] = Cls_WorkRule.GetWorkRuleById(dr["rule_id"].ToString());
           }
           return obj_wr;
       }
        public static Cls_WorkRule[] GetWorkRuleByShiftId(string pshiftid)
        {
            string sql = "SELECT wr.rule_id,wr.rule_name,wr.start_time,wr.end_time,"
                + "wr.duration,wr.grace_period FROM m01_01work_rule wr,"
                + "(SELECT rule_id FROM m02_01WorkRuleForShifts "
                + "where shift_id='" + pshiftid + "' )AS Shift "
                + "where wr.rule_id=shift.rule_id order by rule_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_WorkRule[] obj_wr = new Cls_WorkRule[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_wr[i] = Cls_WorkRule.GetWorkRuleById(dr["rule_id"].ToString());
            }
            return obj_wr;
        }
        public static Cls_WorkRule[] GetWorkRuleByJobCategoryId(string pcattid)
        {
            string sql = "SELECT wr.rule_id,wr.rule_name,wr.start_time,wr.end_time,"
                        +"wr.duration,wr.grace_period FROM m01_01work_rule wr,"
                        + "(SELECT shift.rule_id,shift.shift_id FROM m02_01WorkRuleForShifts  shift ,"
                        + "(SELECT shift_id FROM m02_00shift_for_job_cat where cat_id='" + pcattid + "' )AS cat"
	                    +" where shift.shift_id=cat.shift_id"
                        +" ) as result "
                        +"where wr.rule_id=result.rule_id order by rule_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_WorkRule[] obj_wr = new Cls_WorkRule[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_wr[i] = Cls_WorkRule.GetWorkRuleById(dr["rule_id"].ToString());
            }
            return obj_wr;
        }
        public static Cls_WorkRule[] GetWorkRuleByDayofWeek(string pdayofweek)
        {
            string sql = "SELECT wr.rule_id,wr.rule_name,wr.start_time,wr.end_time,"
                + "wr.duration,wr.grace_period FROM m01_01work_rule wr,"
                + "(SELECT rule_id FROM m02_01WorkRuleForShifts "
                + "where dayofwk='" + pdayofweek + "' )AS Shift "
                + "where wr.rule_id=shift.rule_id order by rule_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_WorkRule[] obj_wr = new Cls_WorkRule[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_wr[i] = Cls_WorkRule.GetWorkRuleById(dr["rule_id"].ToString());
            }
            return obj_wr;
        }
        public static Cls_WorkRule[] GetWorkRuleByDayofTheWeek(string pdayofweek)
        { 
            string sql = "SELECT wr.rule_id,wr.rule_name,wr.start_time,"
                + "wr.duration,wr.grace_period FROM m01_01work_rule wr,"
                + "(SELECT rule_id FROM m02_01WorkRuleForShifts "
                + "where dayofwk='" + pdayofweek + "' )AS Shift "
                + "where wr.rule_id=shift.rule_id order by rule_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_WorkRule[] obj_wr = new Cls_WorkRule[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                obj_wr[i] = Cls_WorkRule.GetWorkRuleById(dr["rule_id"].ToString());
            }
            return obj_wr;
        }
        public DateTime latest_out_time(DateTime indate)
        {
            DateTime endtime = indate;
            double tmptime = double.Parse(this._StartTime.Hour.ToString()) * 60;
            tmptime += double.Parse(this._StartTime.Minute.ToString());
            endtime = indate.AddMinutes(tmptime);
            endtime = endtime.AddHours((double)this.max_duration);

            return endtime;
        }
        
        #endregion
        #region Private Methods
        string GetInsertStmt()
        {
            string sql = "INSERT INTO m01_01work_rule(rule_id";
            #region SetFields of Insert Statement
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "rule_name", this._Description);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "start_time", this._StartTime);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "duration", this._Duration);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "grace_period", this._GracePeriod);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "max_dur_inrule", this._MaxDurinWrkrule);
            //Editng related to the multiclocking
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "hrs_normal", this._hrsNormal);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "hrs_OT", this._hrsOt);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "hrs_DOT", this._hrsDot);
            //sql = cls_CreateInsert.InsertFldNameinSQL(sql, "hrs_DOT", this._hrsDot);
            //
            sql += ")values('" + this._Code + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._StartTime, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Duration, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._GracePeriod, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._MaxDurinWrkrule, false);
            //Editng related to the multiclocking
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._hrsNormal, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._hrsOt, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._hrsDot, false);
            //
            sql += ")";
            #endregion
            return sql;
        }
        #endregion
        #region Public Methods
        public void DeleteWorkrules(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }
        #endregion
    }
}
