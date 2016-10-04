using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using SSLib.Classes;
using SSLib;
using cc_attendance.att_utility;

namespace DBInitializer
{
    public class Cls_AttendanceRaqData
    {
        private string emp_id;
        public string EmployeeID
        {
            get { return emp_id; }
            set { emp_id = value; }
        }
        
        private string downl_id;
        public string DownloadId
        {
            get { return downl_id; }
            set { downl_id = value; }
        }
        
        private char confirmed;
        public char Confirmed
        {
            get { return confirmed; }
            set { confirmed = value; }
        }
        
        private DateTime clock_in_date;
        public DateTime ClockInDate
        {
            get { return clock_in_date; }
            set { clock_in_date = value; }
        }
        
        private string clock_in_time;
        public string ClockInTime
        {
            get { return clock_in_time; }
            set { clock_in_time = value; }
        }
        
        private DateTime clock_out_date;
        public DateTime ClockOutDate
        {
            get { return clock_out_date; }
            set { clock_out_date = value; }
        }
        
        private string clock_out_time;
        public string ClockOutTime
        {
            get { return clock_out_time; }
            set { clock_out_time = value; }
        }

        private int sequenceNo;

        public int SequenceNo
        {
            get { return sequenceNo; }
            set { sequenceNo = value; }
        }

        public Cls_AttendanceRaqData(string emp_id, string downl_id, char confirmed, DateTime clock_in_date,
            string clock_in_time, DateTime clock_out_date, string clock_out_time,int sequenceNo)
        {
            this.EmployeeID = emp_id;
            this.DownloadId = downl_id;
            this.Confirmed = confirmed;
            this.ClockInDate = clock_in_date;
            this.ClockInTime = clock_in_time;
            this.ClockOutDate = clock_out_date;
            this.ClockOutTime = clock_out_time;
            this.SequenceNo = sequenceNo;
        }

        public static int GetRecordCount(string downl_id, char confirmed)
        {
            string sql = "SELECT emp_id, downl_id, confirmed, clock_in_date, clock_in_time, clock_out_date, clock_out_time,record_seq "
                         + " FROM t00_01attendance_raw_data WHERE downl_id = '" + downl_id
                         + "' AND confirmed LIKE '" + confirmed

                         + "' ORDER BY emp_id, clock_in_date, clock_in_time,confirmed ";
            Console.WriteLine(sql);
            Cls_AttendanceRaqData[] objAtt = null;
            DataTable dtb = LogIn.Suite_Connection.GetDataTable(sql);
            return dtb.Rows.Count;
        }

        public static Cls_AttendanceRaqData[] GetAllAttendanceRecByDownID(string downl_id, char confirmed)
        {
            string sql = "SELECT emp_id, downl_id, confirmed, clock_in_date, clock_in_time, clock_out_date, clock_out_time,record_seq "
                         +" FROM t00_01attendance_raw_data WHERE downl_id = '" + downl_id 
                         + "' AND confirmed LIKE '" + confirmed 
                          
                         +"' ORDER BY emp_id, clock_in_date, clock_in_time,confirmed ";
            Console.WriteLine(sql);
            Cls_AttendanceRaqData[] objAtt = null;
            DataTable dtb = LogIn.Suite_Connection.GetDataTable(sql);
            objAtt = new Cls_AttendanceRaqData[dtb.Rows.Count];
            if (dtb.Rows.Count > 0)
            {
                for (int i = 0; i < dtb.Rows.Count; i++)
                {
                    DataRow dr = dtb.Rows[i];
                    DateTime tmp_indate = new create_date(1, 1, 2001).newdate.Date;
                    if (dr["clock_in_date"].ToString().Trim().Length != 0)
                    { tmp_indate = DateTime.Parse(dr["clock_in_date"].ToString()).Date; }

                    DateTime tmp_outdate = new create_date(1, 1, 2001).newdate.Date;
                    if (dr["clock_out_date"].ToString().Trim().Length != 0)
                    { tmp_outdate = DateTime.Parse(dr["clock_out_date"].ToString()).Date; }
                    
                    objAtt[i] = new Cls_AttendanceRaqData(dr["emp_id"].ToString(), dr["downl_id"].ToString(), char.Parse(dr["confirmed"].ToString()),
                      tmp_indate, dr["clock_in_time"].ToString(), tmp_outdate, dr["clock_out_time"].ToString(), int.Parse(dr["record_seq"].ToString()));
                }
            }
            return objAtt;
        }

        public static bool HasConfirmORProcessed(string downl_id)
        {
            string sql = "SELECT downl_id FROM t00_01attendance_raw_data WHERE downl_id = '" + downl_id + "' AND confirmed IN('2','3')";           
            DataTable dtb = LogIn.Suite_Connection.GetDataTable(sql);
            return dtb.Rows.Count > 0;
        }

        public static bool HasConfirmORProcessedByStatus(string status)
        {

            if (status.Equals("2") || status.Equals("3"))
            {
                return true;
            }
            return false;
        }

        public static void DeleteRawDataByUsingDownloadID(DBTransaction TrnxnName,string downl_id)
        {
            string sqlstmt = "DELETE FROM t00_01attendance_raw_data WHERE downl_id ='" + downl_id + "'";
            string sqlstmt2 = "DELETE FROM t00_00download_hdr WHERE downl_id ='" + downl_id + "'";
            TrnxnName.addSqlstmt(sqlstmt);
            TrnxnName.addSqlstmt(sqlstmt2);
        }

        public static void DeleteRawDataByUsingSequenceNo(DBTransaction TrnxnName, string seq_no)
        {
            string sqlstmt = "DELETE FROM t00_01attendance_raw_data WHERE record_seq = " + int.Parse(seq_no) + "";
            TrnxnName.addSqlstmt(sqlstmt);

        }
    }
}
