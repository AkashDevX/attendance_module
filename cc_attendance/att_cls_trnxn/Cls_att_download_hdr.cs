using System;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_master
{
    public class Cls_att_download_hdr
    {
        private string mstr_downl_id = "";
        private DateTime mstr_downl_date;
        private string mstr_downl_time = "";
        private string mstr_mac_id = "";
        private string mstr_errcode = "";
        private string mstr_errstring = "";
        private DBTransaction mstr_DBTrnxn;

        public string _Download_id
        {
            get { return mstr_downl_id; }
        }
        public DateTime _Download_date
        {
            get { return mstr_downl_date; }
        }
        public string _Download_time
        {
            get { return mstr_downl_time; }
        }
        public string _Machine_id
        {
            get { return mstr_mac_id; }
            set { mstr_mac_id = value; }
        }
        public DBTransaction _DBTrnxn
        {
            get { return mstr_DBTrnxn; }
        }
        public string _Errorstring
        {
            get { return mstr_errstring; }
        }
        public string _Errorcode
        {
            get { return mstr_errcode; }
        }

        public Cls_att_download_hdr()
        {
            mstr_DBTrnxn = new DBTransaction(LogIn.HR_Connection);
        }

        public bool validDownload(bool toInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 6 && valid)
            {
                valid = isvalid(toInsert, i);
                i++;
            }
            if (valid)
            {
                mstr_errcode = "";
                mstr_errstring = "";
            }
            return valid;
        }

        private bool isvalid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._Download_id.Trim().Length != 0;
                    mstr_errcode = "CCBNV";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("t00_00download_hdr", this._Download_id, "downl_id");
                        mstr_errcode = "CSBUV";
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("t00_00download_hdr", this._Download_id, "downl_id");
                        mstr_errcode = "CVNRT";
                    }
                    break;
                case 3:
                    valid = this._Machine_id.Trim().Length != 0;
                    mstr_errcode = "RDINP";
                    break;
                case 4:
                    valid = this._Download_time.Trim().Length != 0;
                    mstr_errcode = "RDINP";
                    break;
                case 5:
                    valid = this._Download_date.ToString().Trim().Length != 0;
                    mstr_errcode = "RDINP";
                    break;
            }
            return valid;
        }


        public void CreateDownldProperties()
        {

            this.mstr_downl_date = DateTime.Now;
            this.mstr_downl_time = mstr_downl_date.Hour + "" + mstr_downl_date.Minute + "" + mstr_downl_date.Second;
            this.mstr_downl_id = this._Machine_id + "_" +
                mstr_downl_date.Year + "" + mstr_downl_date.Month + "" + mstr_downl_date.Day +
                mstr_downl_time;
        }

        public void insertDownloadHdr()
        {
            mstr_DBTrnxn.addSqlstmt(GetInsertStatement());
            mstr_DBTrnxn.executeTrnxn();
        }

        private string GetInsertStatement()
        {
            string sql = "INSERT INTO t00_00download_hdr(downl_id";
            #region SetFields of Insert Statement

            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "downl_date", this._Download_date);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "downl_time", this._Download_time);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "mac_id", this._Machine_id);
            sql += ")values('" + this._Download_id + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Download_date.ToShortDateString(), true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Download_time, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Machine_id, true);
            sql += ")";
            #endregion
            return sql;
        }
        public string showSQL()
        {
            return GetInsertStatement();
        }
    }
}
