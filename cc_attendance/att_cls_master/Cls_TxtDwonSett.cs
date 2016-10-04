using System;
using System.Collections.Generic;
using System.Text;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;
using System.IO;
using System.Windows.Forms;

namespace cc_attendance.att_cls_master
{
    public class Cls_TxtDwonSett: ifc_masterobject
    {
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";

        #region private variables
        private string mstr_code = "";
        private string mstr_description = "";
        private string sett_id = "";
        private string sett_desc = "";
        private string mac_id = "";
        private string replace_charlist = "";
        private string pos_textPath = "";

        private int write_pos_text = 0;

        private int is_stable = 0;

        private int emp_id_startpos = 0;
        private int emp_id_length = 0;
        private int emp_id_pos = 0;
        private int date_startpos = 0;
        private int date_pos = 0;
        private int date_length = 0;
        private int time_startpos = 0;
        private int time_length = 0;
        private int time_pos = 0;
        private int is_standerd = 0;

        private char dateFormat = '0';


        #endregion
        public Cls_TxtDwonSett()
        {
        }

        public Cls_TxtDwonSett(string sSett_id, string sSett_desc,
            string sMac_id, string sReplace_charlist, string sPos_textPath, int iWrite_pos_text, int iEmp_id_startpos
            , int iEmp_id_length, int iEmp_id_pos, int iDate_startpos, int iDate_pos, int iDate_length,
            int iTime_startpos, int iTime_length, int iTime_pos,int Iis_stable, int iIs_standerd, char _dateFormat)
        {
            this._Code = sSett_id;
            this._Description = sSett_desc;
            this._mac_ID = sMac_id;
            this._Replace_CharList = sReplace_charlist;
            this._Pos_TextPath = sPos_textPath;
            this._Write_Pos_text = iWrite_pos_text;
            this._EmpID_StartPos = iEmp_id_startpos;
            this._EmpID_Legnth = iEmp_id_length;
            this._EmpID_Pos = iEmp_id_pos;
            this._Date_StartPos = iDate_startpos;
            this._Date_Pos = iDate_pos;
            this._Date_Legnth = iDate_length;
            this._Time_StartPos = iTime_startpos;
            this._Time_Legnth = iTime_length;
            this._Time_Pos = iTime_pos;
            this._Is_Stable = Iis_stable;
            this._Is_Standerd = iIs_standerd;
            this.ExistingDateFormat = _dateFormat;

        }
    



        #region All Public Properties

        public char ExistingDateFormat
        {
            get { return dateFormat; }
            set { dateFormat = value; }
        }

        public string _Errorcode
        {
            get { return mstr_errorcode; }
        }
        public string _ErrorString
        {
            get { return mstr_errorstring; }
        }
        public string _Sett_ID
        {
            get { return sett_id; }
            set { sett_id = value; }
        }
        public string _Sett_desc
        {
            get { return sett_desc; }
            set { sett_desc = value; }
        }
        public string _mac_ID
        {
            get { return mac_id; }
            set { mac_id = value; }
        }
        public string _Replace_CharList
        {
            get { return replace_charlist; }
            set {replace_charlist =  value;}
        }
        public string _Pos_TextPath
        {
            get { return pos_textPath; }
            set { pos_textPath = value; }
        }

        public int _Write_Pos_text
        {
            get { return write_pos_text; }
            set { write_pos_text = value; }
        }

        public int _Is_Stable
        {
            get { return is_stable; }
            set { is_stable = value; }
        }

        public int _EmpID_StartPos
        {
            get { return emp_id_startpos; }
            set { emp_id_startpos = value; }
        }
        public int _EmpID_Legnth
        {
            get { return emp_id_length; }
            set { emp_id_length = value; }
        }
        public int _EmpID_Pos
        {
            get { return emp_id_pos; }
            set { emp_id_pos = value; }
        }

        public int _Date_StartPos
        {
            get { return date_startpos; }
            set { date_startpos = value; }
        }
        public int _Date_Pos
        {
            get { return date_pos; }
            set { date_pos = value; }
        }
        public int _Date_Legnth
        {
            get { return date_length; }
            set { date_length = value; }
        }

        public int _Time_StartPos
        {
            get { return time_startpos; }
            set { time_startpos = value; }
        }
        public int _Time_Pos
        {
            get { return time_pos; }
            set { time_pos = value; }
        }
        public int _Time_Legnth
        {
            get { return time_length; }
            set { time_length = value; }
        }

        public int _Is_Standerd
        {
            get { return is_standerd; }
            set { is_standerd = value; }
        }
        #endregion

        #region ifc_masterobject Members

        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 8 && valid)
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
                    mstr_errorcode = "RDINP";
                    mstr_errorstring = "Please check Settings ID";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m05_txt_downSettings", this._Code, "sett_id");
                        mstr_errorcode = "CSBUV"; mstr_errorstring = "Please check Settings ID";
                    }
                    break;
                case 3:
                    valid = this._Description.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check Settings Description";
                    break;
                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m05_txt_downSettings", this._Code, "sett_id", this._Description, "sett_desc");
                    mstr_errorcode = "CSBUV"; mstr_errorstring = "Please check Settings Description";
                    break;
                case 5:
                    valid = this._mac_ID.Trim().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check machine ID";
                    break;
                case 6:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m05_txt_downSettings", this._mac_ID, "mac_id");
                        mstr_errorcode = "RDINP"; mstr_errorstring = "Please check machine ID, \n settings for this machine alredy exists";
                        
                    }
                break;

                case 7:
                    valid = this.ExistingDateFormat.ToString().Length != 0;
                    mstr_errorcode = "RDINP"; mstr_errorstring = "Please check the existing date format";
                    break;
            }
            return valid;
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
            string sqlstmt = "DELETE FROM m05_txt_downSettings WHERE sett_id ='" + this._Code + "'";
            TrnxnName.addSqlstmt(sqlstmt);
        }
        public bool Has_Trnxn()
        {
            return false;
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
                    Cls_TxtDwonSett objtxtdwn = (Cls_TxtDwonSett)obj;
                    eql = eql && objtxtdwn._Code == this._Code;
                    eql = eql && objtxtdwn._Description == this._Description;

                    eql = eql && objtxtdwn._Sett_ID == this._Sett_ID;
                    eql = eql && objtxtdwn._Sett_desc == this._Sett_desc;
                    eql = eql && objtxtdwn._mac_ID == this._mac_ID;
                    eql = eql && objtxtdwn._Replace_CharList == this._Replace_CharList;
                    eql = eql && objtxtdwn._Pos_TextPath == this._Pos_TextPath;

                    eql = eql && objtxtdwn._Write_Pos_text == this._Write_Pos_text;

                    eql = eql && objtxtdwn._Is_Stable == this._Is_Stable;

                    eql = eql && objtxtdwn._EmpID_StartPos == this._EmpID_StartPos;
                    eql = eql && objtxtdwn._EmpID_Pos == this._EmpID_Pos;
                    eql = eql && objtxtdwn._EmpID_Legnth == this._EmpID_Legnth;

                    eql = eql && objtxtdwn._Date_StartPos == this._Date_StartPos;
                    eql = eql && objtxtdwn._Date_Pos == this._Date_Pos;
                    eql = eql && objtxtdwn._Date_Legnth == this._Date_Legnth;

                    eql = eql && objtxtdwn._Time_StartPos == this._Time_StartPos;
                    eql = eql && objtxtdwn._Time_Pos == this._Time_Pos;
                    eql = eql && objtxtdwn._Time_Legnth == this._Time_Legnth;

                    eql = eql && objtxtdwn.ExistingDateFormat == this.ExistingDateFormat;
                }
            
     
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
        public string _Code
        {
            get { return mstr_code; }
            set { mstr_code = value; }
        }
        public string _Description
        {
            get
            { return mstr_description; }
            set
            { mstr_description = value; }
        }
        #endregion

        #region Insert Method
       string GetInsertStmt()
        {
            string sql = "INSERT INTO m05_txt_downSettings(sett_id";
            #region SetFields of Insert Statement
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "sett_desc", this._Description);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "mac_id", this._mac_ID);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "is_stable", this._Is_Stable);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_id_pos", this._EmpID_Pos);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "date_pos", this._Date_Pos);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "time_pos", this._Time_Pos);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_id_startpos", this._EmpID_StartPos);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "emp_id_length", this._EmpID_Legnth);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "date_startpos", this._Date_StartPos);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "date_length", this._Date_Legnth);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "time_startpos", this._Time_StartPos);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "time_length", this._Time_Legnth);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "replace_charlist", this._Replace_CharList);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "write_pos_text", this._Write_Pos_text);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "pos_textPath", this._Pos_TextPath);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "is_standerd", this._Is_Standerd);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "cur_dateformat", this.ExistingDateFormat);

            sql += ")values('" + this._Code + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._mac_ID, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Is_Stable,false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._EmpID_Pos, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Date_Pos, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Time_Pos, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._EmpID_StartPos, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._EmpID_Legnth, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Date_StartPos, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Date_Legnth, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Time_StartPos, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Time_Legnth, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Replace_CharList,true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Write_Pos_text, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Pos_TextPath,true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Is_Standerd, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.ExistingDateFormat, true);
            sql += ")";
            #endregion
            Console.WriteLine(sql);
            return (sql);
        }
        #endregion

        #region Public Static Methods
        public static Cls_TxtDwonSett GetSettingsBySettID(string settId)
        {
            string sql = "SELECT * FROM m05_txt_downSettings where sett_id='" + settId + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_TxtDwonSett obj_sett = null;
            if (dr != null)
            {
                obj_sett = new Cls_TxtDwonSett(dr["sett_id"].ToString(), dr["sett_desc"].ToString(), dr["mac_id"].ToString(), dr["replace_charlist"].ToString(),
                    dr["pos_textPath"].ToString(), (int)dr["write_pos_text"], (int)dr["emp_id_startpos"], (int)dr["emp_id_length"], (int)dr["emp_id_pos"], (int)dr["date_startpos"],
                    (int)dr["date_pos"], (int)dr["date_length"], (int)dr["time_startpos"], (int)dr["time_length"], (int)dr["time_pos"], (int)dr["is_stable"], (int)dr["is_standerd"], char.Parse(dr["cur_dateformat"].ToString()));
            }

            return obj_sett;
        }
        public static Cls_TxtDwonSett[] GetSettingsByMacID(string pMacId)
        {
            string sql = "SELECT * FROM m05_txt_downSettings where mac_id ='" + pMacId + "' order by sett_desc";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_TxtDwonSett[] obj_sett = new Cls_TxtDwonSett[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    dr = dt.Rows[i];
                    obj_sett[i] = new Cls_TxtDwonSett(dr["sett_id"].ToString(), dr["sett_desc"].ToString(), dr["mac_id"].ToString(), dr["replace_charlist"].ToString(),
                    dr["pos_textPath"].ToString(), (int)dr["write_pos_text"], (int)dr["emp_id_startpos"], (int)dr["emp_id_length"], (int)dr["emp_id_pos"], (int)dr["date_startpos"],
                    (int)dr["date_pos"], (int)dr["date_length"], (int)dr["time_startpos"], (int)dr["time_length"], (int)dr["time_pos"], (int)dr["is_stable"], (int)dr["is_standerd"], char.Parse(dr["cur_dateformat"].ToString()));
                }
            }
            return obj_sett;
        }
        public static Cls_TxtDwonSett GetSettingsBySettDesc(string settDesc)
        {
            string sql = "SELECT * FROM m05_txt_downSettings where sett_desc='" + settDesc + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_TxtDwonSett obj_sett = null;
            if (dr != null)
            {
                obj_sett = new Cls_TxtDwonSett(dr["sett_id"].ToString(), dr["sett_desc"].ToString(), dr["mac_id"].ToString(), dr["replace_charlist"].ToString(),
                    dr["pos_textPath"].ToString(), (int)dr["write_pos_text"], (int)dr["emp_id_startpos"], (int)dr["emp_id_length"], (int)dr["emp_id_pos"], (int)dr["date_startpos"],
                    (int)dr["date_pos"], (int)dr["date_length"], (int)dr["time_startpos"], (int)dr["time_length"], (int)dr["time_pos"], (int)dr["is_stable"], (int)dr["is_standerd"], char.Parse(dr["cur_dateformat"].ToString()));
            }
            return obj_sett;
        }
        public static Cls_TxtDwonSett[] AllGetSettings()
        {
            string sql = "SELECT * FROM m05_txt_downSettings order by sett_desc";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_TxtDwonSett[] obj_sett = new Cls_TxtDwonSett[no_of_rows];
            if (no_of_rows > 0)
            {
                for (int i = 0; i < no_of_rows; i++)
                {
                    dr = dt.Rows[i];
                    obj_sett[i] = new Cls_TxtDwonSett(dr["sett_id"].ToString(), dr["sett_desc"].ToString(), dr["mac_id"].ToString(), dr["replace_charlist"].ToString(),
                    dr["pos_textPath"].ToString(), (int)dr["write_pos_text"], (int)dr["emp_id_startpos"], (int)dr["emp_id_length"], (int)dr["emp_id_pos"], (int)dr["date_startpos"],
                    (int)dr["date_pos"], (int)dr["date_length"], (int)dr["time_startpos"], (int)dr["time_length"], (int)dr["time_pos"], (int)dr["is_stable"], (int)dr["is_standerd"], char.Parse(dr["cur_dateformat"].ToString()));
                }
            }
            return obj_sett;
        }
        #endregion
    }
}
