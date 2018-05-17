using System;
using System.Collections.Generic;
using System.Text;
using cc_attendance.att_cls_master;
using SSLib;
using SSLib.Classes;

namespace cc_attendance.att_cls_adm_setting
{
    class Cls_EmpIdUpdation
    {
        static DBTransaction Trnxn;   
        private string empIdField = "EIDL";
        private Cls_settings setting;
        private string mstr_error_string = "";
        private string mstr_error_code = "";

        public Cls_EmpIdUpdation()
        {
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            Trnxn.ShowinConsole();
          
        }
       
        #region  Methods

        //method to update key
        public  bool updateSignature(string NewKey)
        {
            string sql = "UPDATE ss_settings SET set_name = '" + NewKey + "' WHERE set_id = 'SIGNATURE'";
            Trnxn.addSqlstmt(sql);
            return  Trnxn.executeTrnxn();

        }
        public static string retriveKey()
        {
            string sql = "Select set_name from ss_settings where set_id ='KEY'";
            return LogIn.HR_Connection.GetSingleValue(sql);

        }

        public void dropConstraints()
        {
            setting=Cls_settings.Get_Setting(empIdField);
            Convert.ToInt32(setting._Setting_Value);

        }

        public void updateEmpId()
        {

        }
        #endregion

    }
}
