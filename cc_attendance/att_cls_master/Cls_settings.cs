using System;
using System.Collections.Generic;
using System.Text;
using SSLib;
using System.Data;
using SSLib.Classes;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_master
{
    public class Cls_settings
    {
        public Cls_settings()
        {
        }
        #region Private Variables
        private string mstr_setting_id="";
        private string mstr_setting_value="";
        private string mstr_setting_description = "";
        private DBTransaction mstr_trnxn = null;
        private string mstr_error_string = "";
        private string mstr_error_code = "";

        #endregion

        #region Public Properties
        public string _SettingId
        {
            set
            {mstr_setting_id = value;}
            get
            { return mstr_setting_id; }
        }
        public string _Setting_Value
        {
            set
            { mstr_setting_value = value; }
            get
            { return mstr_setting_value; }
        }
        public string _Setting_Description
        {
            set
            { mstr_setting_description = value; }
            get
            { return mstr_setting_description; }
        }
        public DBTransaction _Trnxn
        {
            set
            { mstr_trnxn = value; }
            get
            { return mstr_trnxn; }
        }
        public string _Error_Code
        {
            get
            { return mstr_error_code; }
        }
        public string _Error_String
        {
            get
            { return mstr_error_string; }
        }
        #endregion

        #region  Methods
        
        public static Cls_settings Get_Setting(string psettingid)
        {
            string sql =" SELECT * FROM ss_settings "
                         +"where set_id='"+ psettingid +"'";
            DataRow  row=LogIn.HR_Connection.GetSingleRow(sql);
            Cls_settings ss = new Cls_settings();
            if(row!=null)
            {
                ss._SettingId = row["set_id"].ToString();
                ss._Setting_Value = row["set_name"].ToString();
                ss._Setting_Description = row["set_description"].ToString();
            }
            return ss;
        }

        public void UpdateSettingValue(DBTransaction ptrnxn)
        {
            string sql="UPDATE ss_settings SET "
                        +"set_name='"+this._Setting_Value+"',set_description='"+this._Setting_Description+"' "
                        +"WHERE set_id='"+this._SettingId+"'";
            Console.WriteLine(sql);
            ptrnxn.addSqlstmt(sql);
        }

        public static void updateRecSeq(int seq, DBTransaction dbtrnx)
        {
            dbtrnx.addSqlstmt("UPDATE ss_settings SET set_name='" + seq + "' WHERE set_id='LRSN'");
        }

        public static string[] getAbnormilities()
        {
            string abnoms = Cls_settings.Get_Setting("ABN")._Setting_Value;
            string[] arrabnm = abnoms.Split(new char[] { ',' });
            return arrabnm;
        }
        public static int GetEmpIDDBLen()
        {
            int empid_len = 10;
            Cls_settings ss = Cls_settings.Get_Setting("EIDL");
            if (ss._Setting_Value != "") { empid_len = int.Parse(ss._Setting_Value); }
            return empid_len;
        }

        #endregion
}
    }
    
