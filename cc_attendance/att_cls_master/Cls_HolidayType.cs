using System;
using System.Collections.Generic;
using System.Text;
using cc_attendance.att_utility;
using System.Data;
using SSLib;
using SSLib.Classes;

namespace cc_attendance.att_cls_master
{
  public class Cls_HolidayType:ifc_masterobject
    {
        #region Properties
        private string code;
        private string description;
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";

        public string _Errorcode
        {
            get { return mstr_errorcode; }
            set { mstr_errorcode = value; }
        }
        public string _ErrorString
        {
            get { return mstr_errorstring; }
            set { mstr_errorstring = value; }
        }
        public string _Code
        {
            get { return code; }
            set { code = value; }
        }      
        public string _Description
        {
            get { return description; }
            set { description = value; }
        }
            
        #endregion

        #region IFC Method
        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 5 && valid)
            {
                valid = isValid(ToInsert, i);
                i++;
            }
            if (valid)
            {
                mstr_errorstring = "";
                mstr_errorcode = "";
            }
            return valid;
        }
        private bool isValid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._Code.Trim().Length != 0;
                    _Errorcode = "CCBNV";
                    _ErrorString = "Please Check the Code";
                    break;

                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m01_04holiday_type", this._Code, "hol_id");
                        _Errorcode = "CSBUV";
                        _ErrorString = "This code is already assigned to another Holiday Type";
                    }
                    break;

                case 3:
                    valid = this._Description.Trim().Length != 0;
                    _Errorcode = "DCBNV";
                    _ErrorString = "Please check the Holiday Type Description";
                    break;

                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m01_04holiday_type", this._Code, "hol_id", this._Description, "hol_desc");
                    _Errorcode = "CSBUV";
                    _ErrorString = "This description is already assigned to another Holiday Type";
                    break;


            }
            return valid;
        }
        public override  bool Equals(object obj)
        {
            bool eql = true;
            Cls_HolidayType objHol = (Cls_HolidayType)obj;
            eql = eql && objHol._Code == this._Code;
            eql = eql && objHol._Description == this._Description;
            return eql;
        }
        public void Insert(DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(GetInsertStmt());
        }
        public void Update(string sqlstmt, DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }
        public void Delete(DBTransaction TrnxnName)
        {
            string sqlstmt = "DELETE FROM m01_04holiday_type WHERE hol_id ='" + this._Code + "'";
            TrnxnName.addSqlstmt(sqlstmt);
        }
        public override string ToString()
        {
            return _Description;
        }
        public bool Has_Trnxn()
        {
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("s02_00holiday_calendar", this._Code, "hol_des"))
            {
                has_rec = true;
            }
            return has_rec;
        }
        #endregion

        #region Static Method/Shared Method
        public static Cls_HolidayType GetHolidayByHolID(string _holId)
        {
            Cls_HolidayType objHol = null;
            DataRow dr = LogIn.Suite_Connection.GetSingleRow("SELECT * FROM m01_04holiday_type WHERE hol_id = '" + _holId + "'");
            if (dr != null)
            {
                objHol = new Cls_HolidayType(dr["hol_id"].ToString(), dr["hol_desc"].ToString());
            }
            return objHol;
        }

      public static Cls_HolidayType[] GetAllHolidayTypes()
      {
          Cls_HolidayType[] objHol = null;
          DataTable dtb = LogIn.Suite_Connection.GetDataTable("SELECT * FROM m01_04holiday_type ORDER BY hol_desc");
          objHol = new Cls_HolidayType[dtb.Rows.Count];
          for (int i = 0; i < dtb.Rows.Count; i++)
          {
              DataRow dr = dtb.Rows[i];
              objHol[i] = Cls_HolidayType.GetHolidayByHolID(dr["hol_id"].ToString());
          }
          return objHol;
      }
        #endregion

        #region Constructors
      public Cls_HolidayType()
      {
      }
      public Cls_HolidayType(string _code, string _description)
      {
          this._Code = _code;
          this._Description = _description;
      }
        #endregion

        private string GetInsertStmt()
        {
            string sql = "INSERT INTO m01_04holiday_type(hol_id";
            #region SetFields of Insert Statement

            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "hol_desc", this._Description);
           
            sql += ")values('" + this._Code + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);           
            sql += ")";
            #endregion
            return sql;
        }
    }
}
