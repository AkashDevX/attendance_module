using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using SSLib;
using SSLib.Classes;
using System.Windows.Forms;
namespace cc_attendance.att_cls_trnxn
{
    public class Cls_Summerize_Data
    {
        public Cls_Summerize_Data()
        {
           
        }
        public DataTable getEmployees(DateTime startDate, DateTime endDate, string category)
        {
            DataTable dt = null;
            string sql = "sp_select_emp_for_sum '" + startDate.ToShortDateString() + "','" + endDate.ToShortDateString() + "','"+category+"'";
            dt = LogIn.HR_Connection.GetDataTable(sql);
           // dt.Columns.Add("select", typeof(bool));
            dt.Columns.Add("Status Discription", typeof(string));
            dt.Columns.Add("Unconfirmed", typeof(int));
            dt.Columns.Add("Summarised", typeof(int));
            dt.Columns["select"].SetOrdinal(0);
            dt.Columns["Status Discription"].SetOrdinal(3);
            dt.Columns["emp_id"].ColumnName = "Employee Id";
            dt.Columns["emp_name"].ColumnName = "Employee Name";
            dt.Columns["conf_recs"].ColumnName = "Num of Conf Records"; // should be updated as not rcvd from sp
            dt.Columns["total_recs"].ColumnName = "Num of All Records";
            dt.Columns["total_sumlines"].ColumnName = "Total Attendance";
            dt.Columns["status"].ColumnName = "Status";
            //dt.Columns["downl_id"].ColumnName = "Download Id";


            return dt;
        }


        public Boolean update_rawdata(string empId, out string message, string startDate, string endDate)
        {
            DBConnection defcnxn = LogIn.HR_Connection;
            DBTransaction Trnxn = new DBTransaction(LogIn.HR_Connection);
            // obtain the records with the work rule status = 0 - 
            /*in time, in date,  rec seq  wrk rule status, dept id, down load id
             * 
             out time, out date for the max status of the rec seq
             * hrs in shift - for the rec seq?
             */

            String sql = "exec sp_sum_multiclock '" + empId + "','" + startDate + "','" + endDate + "'";
            DataTable dt = defcnxn.GetDataTable(sql);
            dt.Columns.Add("clock_out_time",typeof(string));
            string sqlDel = "DELETE FROM t00_01attendance_raw_data "
                    + "WHERE emp_id='" + dt.Rows[0]["emp_id"].ToString()
                    + "' and clock_in_date>=convert(datetime,'" + startDate + "',102)"
                    + "  and clock_in_date<=convert(datetime,'" + endDate + "',102)";
                    
            Trnxn.addSqlstmt(sqlDel);
            Trnxn.executeTrnxn();

            string[] sqlSum = new string[dt.Rows.Count];
            string[] sqlSumTr = new string[dt.Rows.Count];
            string[] sqlSumUpd = new string[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string sql_det = "EXEC sp_max_rule_det '" + empId + "','" + dt.Rows[i]["record_seq"].ToString()+ "'";
                DataRow detrow = LogIn.HR_Connection.GetSingleRow(sql_det);
                DateTime outdate = DateTime.Parse(detrow["clock_out_date"].ToString());
                string outtime = detrow["clock_out_time"].ToString();
                decimal hrs = decimal.Parse(detrow["hrs_in_shift"].ToString());
                

                string sqlIn = "INSERT INTO [t00_01attendance_raw_data]([emp_id],[clock_in_date], [clock_in_time], "
                               + "[clock_out_time], [clock_out_date], [dept_id], [downl_id], [confirmed],"
                               + "[record_seq], [work_rule], [wrkrule_status], [hrs_in_shift])"
                               + "VALUES('"
                               + dt.Rows[i]["emp_id"].ToString() + "','"
                               + dt.Rows[i]["clock_in_date"].ToString() + "','"
                               + dt.Rows[i]["clock_in_time"].ToString() + "','"
                               + outtime + "','"
                               + outdate.ToShortDateString() + "','"
                               + dt.Rows[i]["dept_id"].ToString() + "','"
                               + dt.Rows[i]["downl_id"].ToString() + "','"
                               + 2 + "','" 
                               + dt.Rows[i]["record_seq"].ToString() + "','"
                               + dt.Rows[i]["work_rule"].ToString() + "','"
                               + 0 + "','"
                               + hrs.ToString() + "')";

                string sqlTrIn = "INSERT INTO [t00_01attendance_transit]([emp_id],[clock_in_date], [clock_in_time], "
                               + "[clock_out_date],[clock_out_time],  [dept_id], [downl_id], "
                               + "[record_seq], [work_rule])"
                               + "VALUES('"
                               + dt.Rows[i]["emp_id"].ToString() + "','"
                               + dt.Rows[i]["clock_in_date"].ToString() + "','"
                               + dt.Rows[i]["clock_in_time"].ToString() + "','"
                               + outdate.ToShortDateString() + "','"
                               + outtime + "','"
                               + dt.Rows[i]["dept_id"].ToString() + "','"
                               + dt.Rows[i]["downl_id"].ToString() + "',"
                               + dt.Rows[i]["record_seq"].ToString() + ",'"
                               + dt.Rows[i]["work_rule"].ToString() + "')";
                Console.WriteLine(sqlTrIn);

                string sqlUpd = "UPDATE [t00_01_multi_clockins] "
                                    +"SET confirmed=2 "
                                    + "WHERE emp_id='" + dt.Rows[i]["emp_id"].ToString()
                                    + "'and record_seq=" + dt.Rows[i]["record_seq"].ToString() + " and confirmed='1'";
                sqlSum[i] = sqlIn;
                sqlSumTr[i] = sqlTrIn;
                sqlSumUpd[i] = sqlUpd;
            }

            Trnxn.addSqlstmts(sqlSum);
            Trnxn.addSqlstmts(sqlSumTr);
            Trnxn.addSqlstmts(sqlSumUpd);
            Boolean success = Trnxn.executeTrnxn();
            if (success)
            {
                
                message = "Successflly summarized.";
                
            }
            else
            {
                message = "Record summerization fails.";
            }
            return success;
        }
        
    }
}
