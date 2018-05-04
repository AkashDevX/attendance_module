using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using SSLib.Classes;
using SSLib;
using cc_attendance.att_cls_master;

namespace cc_attendance.att_utility
{
    public class Cls_attn_utility_methods
    {
        public Cls_attn_utility_methods()
        {
        }
        public static bool ValueFoundInTable(string ptblname, string pvalue, string pfield)
        {
            string sql = "SELECT *  FROM " + ptblname + " WHERE " + pfield + "='" + pvalue + "'"; 
            DataSet ds = LogIn.HR_Connection.GetDataSet(sql);
            return ds.Tables[0].Rows.Count > 0 ;
        }
        public static bool IsValueUnique(string ptblname,string primarykey,string primaryfield,
            string pvalue,string pfield)
        {
            string sql = "SELECT *  FROM " + ptblname + " WHERE " + primaryfield + "!=" + "'" 
                        + primarykey +"' AND "+ pfield + "='" + pvalue + "'";
            DataSet ds = LogIn.HR_Connection.GetDataSet(sql);
            
            return ds.Tables[0].Rows.Count == 0;
        }
        //For Integer Values
        public static bool ValueFoundInTable(string ptblname, int pvalue, string pfield)
        {
            string sql = "SELECT *  FROM " + ptblname + " WHERE " + pfield + "=" + pvalue ;
            DataSet ds = LogIn.HR_Connection.GetDataSet(sql);
            return ds.Tables[0].Rows.Count > 0;
        }
        public static string Get_config_setting(string setting)
        {
            System.Configuration.AppSettingsReader setreader = new System.Configuration.AppSettingsReader();
            string set_val = (string)setreader.GetValue(setting, typeof(string));
            return set_val;
        }
        public static string get_setting_value(string code, DBConnection con)
        {
            string val = "";
            string sql = "SELECT set_name FROM ss_settings WHERE set_id='"+code+"'";
            val = LogIn.HR_Connection.GetSingleValue(sql);
            return val;
        }
        public static bool valid_time_format(string time, out string error_code, out string error_string)
        {
            bool valid = true; ;
            error_code = "INDET"; error_string = "Time is not in a valid format - Please stick to hh:mm";
            string[] tmptime = time.Split(':'); 
            valid = tmptime.Length > 0;
            
            
                if (valid && tmptime.Length > 1)
                {
                    try
                    {
                        int t = int.Parse(tmptime[1]);
                        valid = true;
                        valid = t < 60;
                        error_string = "Please enter a value less than 60 as minutes";
                    }
                    catch (Exception e)
                    {
                        valid = false; error_string += "\n" + e.Message;
                    }
                }
                if (valid && tmptime.Length > 2)
                {
                    try
                    {
                        int t = int.Parse(tmptime[2]);
                        valid = true;
                        valid = t < 60;
                        error_string = "Please enter a value <60 as seconds";
                    }
                    catch (Exception esec)
                    {
                        valid = false; error_string += "\n" + esec.Message;
                    }
                }
      

            if (valid)
            {
                try
                {
                    int t = int.Parse(tmptime[0]);
                    valid = true;
                    valid = t <= 24;
                    error_string = "Please enter a value less than or equal to 24 as hours";
                }
                catch (Exception ehr)
                {
                    valid = false; error_string += "\n" + ehr.Message;
                }
            }
            return valid;
        }
        public static string re_format_time(string time)
        {
            string code = ""; 
            TimeSpan ts = spanduration(time);
            return ts.Hours.ToString().PadLeft(2, '0') + ":" + ts.Minutes.ToString().PadLeft(2, '0');
        }
        public static TimeSpan spanduration(string time)
        {
            string code = ""; string des = ""; int Hours = 0; int Minutes = 0; int Seconds = 0;
            if (Cls_attn_utility_methods.valid_time_format(time, out code, out des))
            {
                string[] tmptime = time.Split(':');
                Hours = int.Parse(tmptime[0]);
                if (tmptime.Length > 1) {Minutes = int.Parse(tmptime[1]); }
                if (tmptime.Length > 2) { Seconds = int.Parse(tmptime[2]); }
            }
            return new TimeSpan(Hours, Minutes, Seconds);
        }
        public static int Get_Last_recseq(DBConnection pcon )
        {
            string sql = "SELECT max(record_seq) FROM t00_01attendance_raw_data";
            string mstr_last = pcon.GetSingleValue(sql);
            return int.Parse("0" + mstr_last);
        }
        public static int getLastRecordSeq_multiclock(DBConnection pcon)
        {
            string sql = "SELECT max(record_seq) FROM t00_01_multi_clockins";
            string mstr_last = pcon.GetSingleValue(sql);
            return int.Parse("0" + mstr_last);
        }
        /*
         * Some machines have empid as 10 and sonme with 12 chars. In such situations, the database will store with 12 chars
         * But when downloaded data and the database is updated the 10 chars needs to be converted to 12 
         * */
        public static string convert_empid_format(string pemp_id)
        {
            string s_empid = pemp_id;
            int emp_id_len = Cls_settings.GetEmpIDDBLen();
            s_empid = pemp_id.Trim().PadLeft(emp_id_len, '0');
            return s_empid;
        }
        ////
        public  static bool ValueEquals(string ptblname, string pvalue1, string pfield1, string pvalue2, string pfield2)
        {
            string sql = "SELECT *  FROM " + ptblname + " WHERE " + pfield1 + "='" + pvalue1 + "' AND " + pfield2 +" ='"+pvalue2+"'";
            Console.WriteLine(sql);
            DataSet ds = LogIn.HR_Connection.GetDataSet(sql);
            return ds.Tables[0].Rows.Count > 0;
        }
    }
}
