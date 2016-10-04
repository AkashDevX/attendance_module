using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using cc_attendance.att_utility;
using SSLib;
using SSLib.Classes;
namespace cc_attendance.att_cls_master
{
    public class Cls_Roster//:ifc_masterobject
    {       

        #region declare private variables

        private string mstr_empId;
        private string mstr_wrkRleId;
        private DateTime mstr_rosDate;
        private string mstr_depCode;
        private string mErrorCode;
        private string mErorstring;
        private DBTransaction tranxn;
        public DBTransaction TransAction
        {
            get { return tranxn; }
            set { tranxn = value; }
        }


        #endregion

        #region Declare Properties

        public string EmployeeID
        {
            get { return this.mstr_empId; }
            set { this.mstr_empId = value; }
        }

        public string WorkRuleId
        {
            get { return this.mstr_wrkRleId; }
            set { this.mstr_wrkRleId = value; }
        }

        public DateTime RosterDate
        {
            get { return this.mstr_rosDate; }
            set { this.mstr_rosDate = value; }
        }

        public string DepCode
        {
            get { return this.mstr_depCode; }
            set { this.mstr_depCode = value; }
        }

        public string _ErrorCode
        {
            get { return this.mErrorCode; }
            set { this.mErrorCode = value; }
        }

        public string _ErrorString
        {
            get { return this.mErorstring; }
            set { this.mErorstring = value; }
        }

        #endregion

        public Cls_Roster()
        {

        }

        public Cls_Roster(string pEmpId, DateTime pRosDate, string pWrkRkID,string pDepId)
        {
            this.EmployeeID = pEmpId;
            this.RosterDate = pRosDate;
            this.WorkRuleId = pWrkRkID;
            this.DepCode = pDepId;
        }

        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 2 && valid)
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
                    if (toInsert)
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("m01_01work_rule", this.WorkRuleId, "rule_id");
                       // mErrorCode = "INCDE"; mErorstring = "Error in workRule";
                    }

                  break;

            }
            return valid;
        }
        public void Delete(SSLib.DBTransaction TrnxnName)
        {
            string sqlstmt = "DELETE FROM t01_02roster WHERE ros_date='" + this.RosterDate + "' and work_rule='" + this.WorkRuleId + "'";
            TrnxnName.addSqlstmt(sqlstmt);
        }

        //public static void Update(SSLib.DBTransaction TrnxnName, string sqlstmt)
        //{
        //    trn.addSqlstmt(sqlstmt);
        //}


        public static void Delete(SSLib.DBTransaction TrnxnName, string sqlstmt)
        {            
            TrnxnName.addSqlstmt(sqlstmt);
            //string sql = "UPDATE t00_01attendance_raw_data SET confirmed = '0' WHERE 
        }

        public static Cls_Roster GetRosterByEmpIDRosterDate(string emp_id, DateTime date)
        {
            string sql = "SELECT * FROM t01_02roster where emp_id = '" + emp_id + "' AND ros_date = '" + date.ToString("yyyy/MM/dd") + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Roster objRoster = null;

            if (dr != null)
            {
                DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                if (dr["ros_date"].ToString().Trim().Length != 0)
                { tmp_date = DateTime.Parse(dr["ros_date"].ToString()).Date; }

                objRoster = new Cls_Roster(dr["emp_id"].ToString(), tmp_date, dr["work_rule"].ToString(), "");
                    
            }

            return objRoster;
        }

        public static Cls_Roster[] GetRosterByEmpDate(DateTime date)
        {
            string sql = "SELECT * FROM t01_02roster where ros_date = '" + date.ToString("yyyy/MM/dd") + "'";
            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);
            
            Cls_Roster[] objRoster = new Cls_Roster[dtb.Rows.Count];

            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                if (dtb.Rows.Count > 0)
                {
                    DataRow dr = dtb.Rows[i];
                    if (dr != null)
                    {
                        DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                        if (dr["ros_date"].ToString().Trim().Length != 0)
                        { tmp_date = DateTime.Parse(dr["ros_date"].ToString()).Date; }

                        objRoster[i] = new Cls_Roster(dr["emp_id"].ToString(), tmp_date, dr["work_rule"].ToString(), "");

                    }
                }
            }
            return objRoster;
        }

        public static Cls_Roster[] GetRosters()
        {
            string sql = "SELECT * FROM t01_02roster";
            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);

            Cls_Roster[] objRoster = new Cls_Roster[dtb.Rows.Count];

            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                if (dtb.Rows.Count > 0)
                {
                    DataRow dr = dtb.Rows[i];
                    if (dr != null)
                    {
                        DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                        if (dr["ros_date"].ToString().Trim().Length != 0)
                        { tmp_date = DateTime.Parse(dr["ros_date"].ToString()).Date; }

                        objRoster[i] = GetRostersByRosterId(int.Parse(dr["row_id"].ToString()));

                    }
                }
            }
            return objRoster;
        }

        public static Cls_Roster GetRostersByRosterId(int id)
        {
            string sql = "SELECT * FROM t01_02roster where row_id = " + id;
            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);

            Cls_Roster objRoster = null; ;

            for (int i = 0; i < dtb.Rows.Count; i++)
            {
                if (dtb.Rows.Count > 0)
                {
                    DataRow dr = dtb.Rows[i];
                    if (dr != null)
                    {
                        DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                        if (dr["ros_date"].ToString().Trim().Length != 0)
                        { tmp_date = DateTime.Parse(dr["ros_date"].ToString()).Date; }

                        objRoster = new Cls_Roster(dr["emp_id"].ToString(), tmp_date, dr["work_rule"].ToString(), "");

                    }
                }
            }
            return objRoster;
        }
    }
}
