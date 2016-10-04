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
        private DateTime mstr_downl_date = DateTime.Today;
        private string mstr_downl_time = "";
        private string mstr_mac_id = "";
        //private int withReadMark = 0;
        private string mstr_errcode = "";
        private string mstr_errstring = "";
        private DBTransaction mstr_DBTrnxn;

        public string _Download_id
        {
            get { return mstr_downl_id; }
            set { mstr_downl_id = value; }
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
        //public int _WithReadMark
        //{
        //    get { return withReadMark; }
        //    set { withReadMark = value; }
        //}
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
            return valid;
        }
        
        private bool isvalid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._Download_id.Length != 0;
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
                    mstr_errcode = "CCBNV";
                    break;
                case 4:
                    valid = this._Download_time.Trim().Length != 0;
                    mstr_errcode = "CCBNV";
                    break;
                case 5:
                    valid = this._Download_date.ToString().Trim().Length != 0;
                    mstr_errcode = "CCBNV";
                    break;
            }
            return valid;
        }
        

        public void CreateDownldProperties()
        {
            
            this.mstr_downl_date = DateTime.Now;
            this.mstr_downl_time = mstr_downl_date.Hour + "" + mstr_downl_date.Minute + "" + mstr_downl_date.Second;
            this.mstr_downl_id = this._Machine_id + "" +
                mstr_downl_date.Year + "" + mstr_downl_date.Month + "" + mstr_downl_date.Day +
                mstr_downl_time;
        }
        public void DeleteDownloadHdr()
        {
            string sql = "DELETE FROM t00_00download_hdr WHERE downl_id='"+this._Download_id+"'";
            mstr_DBTrnxn.addSqlstmt(sql);
            mstr_DBTrnxn.executeTrnxn();
        }

        //added by tharindu on 2013/07/14
        //public void UpdateReadMark(bool readMarkOk)
        //{
        //    int readMark = (readMarkOk ? 1 : 0);
        //    string sql = "UPDATE t00_00download_hdr SET with_readmark = " + readMark + " WHERE downl_id='"+this._Download_id+"'";
        //    mstr_DBTrnxn.addSqlstmt(sql);
        //    mstr_DBTrnxn.executeTrnxn();
        //}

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
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Download_date, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Download_time, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Machine_id, true);
            sql += ")";
            #endregion
            Console.WriteLine(sql);
            return sql;
        }
        public string showSQL()
        {
            return GetInsertStatement();
        }
        public void reset_download_period()
        {
            string sql = "UPDATE t00_00download_hdr SET downl_date ='" + start_date_download() + "' WHERE downl_id ='" + this._Download_id + "'";
            Console.WriteLine(sql);
            this._DBTrnxn.addSqlstmt(sql);
            this._DBTrnxn.executeTrnxn();

        }
        public DateTime start_date_download()
        {
            DateTime dtm = new DateTime();
            string sql = "SELECT min(clock_in_date) FROM t00_01attendance_raw_data WHERE downl_id ='" + this._Download_id + "'";
            string mindate = LogIn.HR_Connection.GetSingleValue(sql);
            if (mindate.Trim().Length != 0)
            { dtm = DateTime.Parse(mindate); }
            return dtm;
        }
    }
}
