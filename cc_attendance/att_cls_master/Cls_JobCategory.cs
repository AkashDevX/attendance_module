using System;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_master
{
    public class Cls_shiftinajob_category
    {
        private string mstr_jobcat_id = "";
        private string mstr_shift_in_catgegory = "";

        public string _JobcategoryId
        {
            get { return this.mstr_jobcat_id; }
            set { this.mstr_jobcat_id = value; }
        }
        public string _ShiftInJobCategory
        {
            get { return this.mstr_shift_in_catgegory; }
            set { this.mstr_shift_in_catgegory = value; }
        }

        public Cls_shiftinajob_category()
        {
            //
        }

        public Cls_shiftinajob_category(string pjobcat_id, string pshift_in_cat)
        {
            this._JobcategoryId = pjobcat_id;
            this._ShiftInJobCategory = pshift_in_cat;
        }

        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 4 && valid)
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
                    valid = this._JobcategoryId.Trim().Length != 0;
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m01_03shift", this._ShiftInJobCategory, "shift_id");
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("m01_03shift", this._ShiftInJobCategory, "shift_id");
                    }
                    break;
                case 3:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m00_03category", this._JobcategoryId, "cat_id");
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("m00_03category", this._JobcategoryId, "cat_id");
                    }
                    break;
            }
            return valid;
        }

        public bool validShiftCategories(Cls_shiftinajob_category[] pjob)
        {
            bool valid = true;
            for (int i = 0; i < pjob.Length; i++)
            {
                valid = valid && pjob[i].Valid(false);
            }
            return valid;
        }

        public void insertShiftForJob(DBTransaction dbtrnxn)
        {
            dbtrnxn.addSqlstmt(GetInsertStatement());
        }

        private String GetInsertStatement()
        {
            string sql = "INSERT INTO m02_00shift_for_job_cat(cat_id";
            #region SetFields of Insert Statement

            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "shift_id", this._ShiftInJobCategory);
            sql += ")values('" + this._JobcategoryId + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ShiftInJobCategory, true);
            sql += ")";
            #endregion
            return sql;
        }

        public static void insertShiftsForJob(Cls_shiftinajob_category[] arr, DBTransaction dbtrnxn)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i].insertShiftForJob(dbtrnxn);
            }
        }

        public static Cls_shiftinajob_category GetShiftByJobCatID(string jCatID)
        {
            string sql = "SELECT cat_id, shift_id FROM m02_00shift_for_job_cat WHERE cat_id = '" + jCatID + "'";
            DataRow dr = LogIn.Suite_Connection.GetSingleRow(sql);
            if (dr == null)
            {
                return null;
            }
            return new Cls_shiftinajob_category(dr["cat_id"].ToString(),dr["shift_id"].ToString());
        }
    }


    public class Cls_JobCategory : ifc_masterobject
    {
        #region private variables
        private string mstr_code = "";
        private string mstr_name = "";
        private string mstr_des = "";
        private char mstr_active = '0';
        private Cls_shiftinajob_category[] mstr_shift_codesfor_job;
        private string mstr_errorstring = "";
        private string mstr_errorcode = "";

        #endregion

        public Cls_JobCategory()
        {
        }

        public Cls_JobCategory(string pcode, string pname,string pdes,char pactive)
        {
            this._Code = pcode;
            this._Name=pname;
            this._Description = pdes;
            this.getShiftsForJob();
            this._Active = pactive;
        }

        #region Properties in class

        public string _Name
        {
            set { mstr_name = value; }
            get { return mstr_name; }
        }

        public char _Active
        {
            set { mstr_active = value; }
            get { return mstr_active; }
        }

        public Cls_shiftinajob_category[] _shift_codesfor_job
        {
            get { return mstr_shift_codesfor_job; }
            set { mstr_shift_codesfor_job = value; }
        }

        public string _Errorstring
        {
            get { return mstr_errorstring; }
        }

        public string _Errorcode
        {
            get { return mstr_errorcode; }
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
                    mstr_errorstring = "Please Enter Category ID";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m00_03category", this._Code, "cat_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "This ID is already used for another category";
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("m00_03category", this._Code, "cat_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "No Record Found for this ID";
                    }
                    break;
                case 3:
                    valid = this._Name.Trim().Length != 0;
                    mstr_errorcode = "DCBNV";
                    mstr_errorstring = "Please Enter Category name";
                    break;
                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m00_03category", this._Code, "cat_id", this._Description, "cat_name");
                    mstr_errorcode = "DSBUV";
                    mstr_errorstring = "This category description is already used for a different code";
                    break;
                case 5:
                    valid = this._Description.Trim().Length != 0;
                    mstr_errorcode = "DCBNV";
                    mstr_errorstring = "Please check the category description";
                    break;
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
                Cls_JobCategory objcomp = (Cls_JobCategory)obj;
                eql = eql && objcomp._Code == this._Code;
                eql = eql && objcomp._Description == this._Description;
                eql = eql && objcomp._Name == this._Name;
                eql = eql && objcomp._Active == this._Active;
            }

            return eql;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public void Insert(SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(GetInsertStatement());
        }

        public void Update(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public void Delete(SSLib.DBTransaction TrnxnName)
        {
            string sql = "delete from m00_03category where cat_id='" + this._Code + "'";
            TrnxnName.addSqlstmt(sql);
            DeleteJobCategories(TrnxnName);
        }

        public void DeleteJobCategories(SSLib.DBTransaction TrnxnName)
        {
            string sqlstmt = "delete from m02_00shift_for_job_cat where cat_id='" + this._Code + "'";
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public void UpdateJobCategories(SSLib.DBTransaction TrnxnName)
        {
            DeleteJobCategories(TrnxnName);
            if(this.mstr_shift_codesfor_job.Length!=0)
            {
                Cls_shiftinajob_category.insertShiftsForJob(this.mstr_shift_codesfor_job, TrnxnName);
            }
        }

        public bool Has_Trnxn()
        {
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("m01_00employee", this._Code, "cat_id"))
            {
                has_rec = true;
            }
            return has_rec;
        }

        public string _Code
        {
            get
            {
                return mstr_code;
            }
            set
            {
                mstr_code = value;
            }
        }

        public string _Description
        {
            get
            {
                return mstr_des;
            }
            set
            {
                mstr_des = value;
            }
        }

        #endregion

        #region static methods

        public static Cls_JobCategory getCategoryById(string pcode)
        {
            string sql = "SELECT * FROM m00_03category where cat_id='" + pcode + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_JobCategory objcat = new Cls_JobCategory(dr["cat_id"].ToString(),
                dr["cat_name"].ToString(),
                dr["cat_desc"].ToString(),
                char.Parse(dr["active_cat"].ToString()));
            return objcat;
        }

        public static Cls_JobCategory getCategoryByName(string pname)
        {
            string sql = "SELECT * FROM m00_03category where cat_name='" + pname + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_JobCategory objcat = new Cls_JobCategory(dr["cat_id"].ToString(),
                dr["cat_name"].ToString(),
                dr["cat_desc"].ToString(),
                char.Parse(dr["active_cat"].ToString()));
            return objcat;
        }

        public static Cls_JobCategory[] getCategoryByShiftId(string pcode)
        {
            string sql = "SELECT * FROM m02_00shift_for_job_cat where shift_id='" + pcode + "'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_JobCategory[] objcomp = new Cls_JobCategory[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                objcomp[i] = getCategoryById(dr["cat_id"].ToString());
            }
            return objcomp;
        }

        public static Cls_JobCategory[] Get_AllActiveCategory()
        {
            string sql = "SELECT * FROM m00_03category where active_cat='" + 1 + "'" + "order by cat_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_JobCategory[] objcat = new Cls_JobCategory[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                objcat[i] = new Cls_JobCategory(dr["cat_id"].ToString(),
                    dr["cat_name"].ToString(),
                    dr["cat_desc"].ToString(),
                char.Parse(dr["active_cat"].ToString()));
            }
            return objcat;
        }

        public static Cls_JobCategory[] Get_All_InActiveActiveCategory()
        {
            string sql = "SELECT * FROM m00_03category where active='" + 0 + "'" + "order by emp_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_JobCategory[] objcat = new Cls_JobCategory[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                objcat[i] = new Cls_JobCategory(dr["cat_id"].ToString(),
                    dr["cat_name"].ToString(),
                    dr["cat_desc"].ToString(),
                    char.Parse(dr["active_cat"].ToString()));
            }
            return objcat;
        }

        public static Cls_JobCategory[] Get_All_Category()
        {
            string sql = "SELECT * FROM m00_03category order by cat_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_JobCategory[] objcat = new Cls_JobCategory[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i]; 
                objcat[i] = new Cls_JobCategory(dr["cat_id"].ToString(),
                    dr["cat_name"].ToString(),
                    dr["cat_desc"].ToString(),
                    char.Parse(dr["active_cat"].ToString()));
            }
            return objcat;
        }

        #endregion

        private void getShiftsForJob()
        {
            string sql = "select * from m02_00shift_for_job_cat where cat_id='" + this._Code + "'";
            DataTable dtable = LogIn.HR_Connection.GetDataTable(sql);
            int i = dtable.Rows.Count;
            mstr_shift_codesfor_job = new Cls_shiftinajob_category[i];
            i= 0;
            foreach (DataRow dr in dtable.Rows)
            {
                mstr_shift_codesfor_job[i] = new Cls_shiftinajob_category();
                mstr_shift_codesfor_job[i]._JobcategoryId = dr["cat_id"].ToString();
                mstr_shift_codesfor_job[i++]._ShiftInJobCategory = dr["shift_id"].ToString();
            }
        }

        private String GetInsertStatement()
        {
            string sql = "INSERT INTO m00_03category(cat_id";
            #region SetFields of Insert Statement

            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "cat_name", this._Name);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "cat_desc", this._Description);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "active_cat", this._Active);
            sql += ")values('" + this._Code + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Name, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Active, true);
            sql += ")";
            #endregion
            return sql;
        }
    }
}
