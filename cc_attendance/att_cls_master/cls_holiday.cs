using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;
using SSLib;
using SSLib.Classes;
using System.Windows.Forms;

namespace cc_attendance.att_cls_master
{
    public class Holiday
    {
        //public string month;
        public string date;
        public string duration;
        public string discription;
        public string holCategory;
	
        
    }

    public class cls_holiday
    {
        private DBTransaction dbTrnxn;
        private string mstr_code = "";

        public string _Code
        {
            set { mstr_code = value; }
            get { return mstr_code; }
        }

        public DBTransaction _dbTrnxn
        {
            set{dbTrnxn = value;}
            get { return dbTrnxn;}
        }

        public static Holiday[] GetHolidaysByMonts(string month)
        {
            string sql = "SELECT hc.cal_yymm,hc.cal_date,hc.hol_duration,ht.hol_desc AS hol_des,row_id,holiday_cat FROM s02_00holiday_calendar AS hc INNER JOIN dbo.m01_04holiday_type AS ht ON hc.hol_des = ht.hol_id WHERE hc.cal_yymm ='" + month + "'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int rowCount = dt.Rows.Count;
            Holiday[] hl = new Holiday[rowCount];
            for (int i = 0; i < rowCount; i++)
            {
                dr = dt.Rows[i];
                Holiday h = new Holiday();
                //h.month = dr["cal_yymm"].ToString();
                string day = dr["cal_date"].ToString();
                h.date = day.Remove(day.IndexOf(' '));
                h.duration = dr["hol_duration"].ToString();
                h.discription = dr["hol_des"].ToString();
                h.holCategory = dr["holiday_cat"].ToString();
                hl[i] = h;
            }
            return hl;
        }

        public static bool IsPoyaDay(DateTime date)
        {
            string sql = "SELECT cal_yymm,cal_date,hol_duration,hol_des,row_id FROM s02_00holiday_calendar WHERE cal_date ='" + date.ToString("yyyy/MM/dd") + "' AND hol_des = 'poya day'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            bool isPoya = false;
            if (dr != null)
            {
                isPoya = true;
            }
          
            return isPoya;
        }
    } 
}
