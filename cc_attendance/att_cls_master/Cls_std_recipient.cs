using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using cc_attendance.att_utility;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_master;
using cc_scheduled_payroll.sch_cls_trnxns;

namespace cc_attendance.att_cls_master
{
    public class Cls_std_recipient : ifc_masterobject
    {

        #region ifc_masterobject Members

        private DBTransaction trnxn;
        public DBTransaction Trnsaction
        {
            get { return trnxn; }
            set { trnxn = value; }
        }

        private string recpnt_id ;
        private string name = "";
        private string mail = "";
        private string phn_no = "";
        private string error_code = "";
        private string error_string = "";

        public string _Code
        {
            get { return recpnt_id; }
            set { recpnt_id = value; } 
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Mail
        {
            get { return mail; }
            set { mail = value; } 
        }
        public string Phone_No
        {
            get { return phn_no; }
            set { phn_no = value; }
        }
        public string Error_Code
        {
            get { return error_code; }
            set { error_string = value; }
        }
        public string Error_String
        {
            get { return error_string; }
            set { error_string = value; }
        }


        public Cls_std_recipient()
        {
        }
        public Cls_std_recipient(string precpnt_id, string pname, string pmail, string pphn_no)
        {
            this._Code = precpnt_id;
            this.Name = pname;
            this.Mail = pmail;
            this.Phone_No = pphn_no;
        }


        public static Cls_std_recipient[] Get_std_recipient()
        {
            string sql = "SELECT * FROM sch_m01_00recipients ORDER BY recipient_id";
            DataTable dt = LogIn.HR_Connection.GetDataTable (sql);
            DataRow dr = null;
            int count = dt.Rows.Count;
            Cls_std_recipient[] obj_attact = new Cls_std_recipient[count];
            for (int i = 0; i < count; i++)
            {
                dr = dt.Rows[i];
                obj_attact[i] = Cls_std_recipient.Getrecipnt_activity(dr["recipient_id"].ToString());
            }
            return obj_attact;
        }
        public static Cls_std_recipient Getrecipnt_activity(String pcode)
        {
            string sql = "SELECT * FROM sch_m01_00recipients where recipient_id='" + pcode + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_std_recipient obj_attact = null;
            if (dr != null)
            {
                 obj_attact = new Cls_std_recipient(dr["recipient_id"].ToString(),
                    dr["recipient_name"].ToString(),
                    dr["email"].ToString(),
                    dr["std_phone_nos"].ToString());
            }
            return obj_attact;
        }

             
        public void Insert(DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(Getinsertsql());
        }
        public void Update(string sqlstmt, DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }
        public void Update(string sqlstmt)
        {
            Trnsaction.addSqlstmt(sqlstmt);
        }

        public void Delete(DBTransaction TrnxnName)
        {
            string sql = "DELETE FROM sch_m01_00recipients WHERE recipient_id = '" + this._Code + "'";
            TrnxnName.addSqlstmt(sql);
        }

        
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
                error_code = "";
                error_string = "";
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
                    error_code = "CCBNV";
                    error_code = "Please Enter Recipient ID";
                    break;

                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("sch_m01_00recipients", this._Code, "recipient_id");
                        error_code = "CSBUV";
                        error_string = "Please Enter Different Recipient ID this id is already exists";

                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("sch_m01_00recipients", this._Code, "recipient_id");
                        error_code = "CVNRT";
                        error_string = "No Record Found";
                    }
                    break;

                case 3:
                    valid = this.Name.Trim().Length != 0;
                    error_code = "CCBNV";
                    error_string = "Please Enter Recipient Name";
                    break;

                case 4:

                    valid = this.Phone_No.Trim().Length != 0;
                    error_code = "CCBNV";
                    error_string = "Please Enter Telephone Number";
                    break;

                case 5:

                    valid = this.Mail.Trim().Length != 0;
                    error_code = "CCBNV";
                    error_string = "Please Enter E-Mal Address";
                    break;
            }
            return valid;
        }

        string Getinsertsql()
        {
            string sql = "INSERT INTO sch_m01_00recipients (recipient_id";

            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "recipient_name", this.Name);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "std_phone_nos", this.Phone_No);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "email", this.Mail);

            sql += ")VALUES ('" + this._Code + "'";

            sql = cls_CreateInsert.InsertValueinSQL(sql, this.Name, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.Phone_No, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.Mail, true);

            sql += ")";

            return sql;
        }

        public bool Has_Trnxn() 
        {
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("sch_m01_01actvtmsgrcpnts", this._Code, "recipient_id"))
            {
                has_rec = true;
            }
            return has_rec;
        }


        public string _Description
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        #endregion
    }
}
