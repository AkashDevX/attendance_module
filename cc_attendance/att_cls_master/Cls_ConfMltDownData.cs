using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using SSLib;
using SSLib.Classes;
using System.Windows.Forms;
using System.Configuration;
using cc_attendance.att_utility;
using cc_attendance.att_cls_trnxn;

namespace cc_attendance.att_cls_master
{
    public class Cls_ConfMltDownData
    {
        private DataSet ds = null;
        private DataTable dt = null;
        private SqlDataAdapter dataAdp = null;
        //private SqlCommandBuilder SqlCmdBld = null;
        private DBTransaction Trnxn= null;
        private string ConStr = "";
        //private DBConnection defcnxn;
        public Cls_ConfMltDownData()
        {
            Trnxn = new DBTransaction(LogIn.HR_Connection);
        }

        public DataSet getMultipleClockRec(string empId, string start, string end)
        {
            ds = new DataSet("MultiClocking");

            string sqlSel = "SELECT *,case when clock_out_time=clock_in_time AND clock_out_date = clock_in_date" 
		                    +" then 'No Clock Out'"
                            +" when clock_out_time is null then 'No Clock out' "
		                    +" else ''" 
	                        +" End as Abnormility from t00_01_multi_clockins "
                            + "where emp_id = '" + empId + "'"
                            + " AND clock_in_date >=convert(datetime,'"+start+"',102)"
                            + " AND clock_in_date <=convert(datetime,'" + end + "',102)"
                            + " AND confirmed IN ('1','0')" 
                            + " ORDER BY  emp_id,clock_in_date,clock_in_time,wrkrule_status ";

            Console.WriteLine(sqlSel);
             
            System.Configuration.AppSettingsReader setreader = new System.Configuration.AppSettingsReader();
            ConStr = (string)setreader.GetValue("HRcnxn", typeof(string));
            
            dataAdp = new SqlDataAdapter(sqlSel, ConStr);

            dataAdp.Fill(ds, "UserClockRecords");
            dt = ds.Tables["UserClockRecords"];

            dt.Columns.Add("select", typeof(bool));
            dt.Columns["select"].SetOrdinal(0);
            dt.Columns["Abnormility"].SetOrdinal(6);
            dt.Columns["emp_id"].ColumnName = ("Employee Id");
            dt.Columns["clock_in_date"].ColumnName = ("In Date");
            dt.Columns["clock_in_time"].ColumnName = ("In Time");
            dt.Columns["clock_out_time"].ColumnName = ("Out Time");
            dt.Columns["clock_out_date"].ColumnName = ("Out Date");
            dt.Columns["Abnormility"].ColumnName = ("Abnormility");
            dt.Columns["dept_id"].ColumnName = ("Department");
            dt.Columns["confirmed"].ColumnName = ("Confirmed");
            dt.Columns["downl_id"].ColumnName = ("Download Id");
            dt.Columns["work_rule"].ColumnName = ("Work Rule");
            dt.Columns["record_seq"].ColumnName = ("Record Sequence");
            dt.Columns["row_no"].ColumnName = ("Row Number");
            dt.Columns["wrkrule_status"].ColumnName = ("Work Rule Status");
            dt.Columns["hrs_in_shift"].ColumnName = ("Hours For Shift");
            return ds;
        }

        public void acceptChanges(string empId)
        {
            SqlConnection connection = new SqlConnection(ConStr);
            //Insert Command
            SqlCommand InsCmd = new SqlCommand();
            InsCmd.CommandText = "INSERT INTO t00_01_multi_clockins(emp_id, clock_in_date, clock_in_time, "
                                + "clock_out_time, clock_out_date, dept_id, confirmed, downl_id, "
                                + "work_rule, record_seq, wrkrule_status, hrs_in_shift)"
                                + "VALUES(@emp_id,@clock_in_date,@clock_in_time,@clock_out_time,@clock_out_date,"
                                + " @dept_id,@confirmed,@downl_id,@work_rule,@record_seq,@wrkrule_status,@hrs_in_shift)";
            dataAdp.InsertCommand = InsCmd;
            dataAdp.InsertCommand.Parameters.Add("@emp_id", SqlDbType.VarChar, 10, "Employee Id");
            dataAdp.InsertCommand.Parameters.Add("@clock_in_date", SqlDbType.DateTime, 10, "In Date");
            dataAdp.InsertCommand.Parameters.Add("@clock_in_time", SqlDbType.VarChar, 8, "In Time");
            dataAdp.InsertCommand.Parameters.Add("@clock_out_time", SqlDbType.VarChar, 8, "Out Time");
            dataAdp.InsertCommand.Parameters.Add("@clock_out_date", SqlDbType.DateTime, 10, "Out Date");
            dataAdp.InsertCommand.Parameters.Add("@wrkrule_status", SqlDbType.Char, 1, "Work Rule Status");
            dataAdp.InsertCommand.Parameters.Add("@hrs_in_shift", SqlDbType.Decimal, 8, "Hours For Shift");
            dataAdp.InsertCommand.Parameters.Add("@row_no", SqlDbType.Int, 8, "Row Number");
            dataAdp.InsertCommand.Parameters.Add("@dept_id", SqlDbType.VarChar, 10, "Department");
            dataAdp.InsertCommand.Parameters.Add("@confirmed", SqlDbType.Int, 8, "Confirmed");
            dataAdp.InsertCommand.Parameters.Add("@downl_id", SqlDbType.VarChar, 25, "Download Id");
            dataAdp.InsertCommand.Parameters.Add("@work_rule", SqlDbType.VarChar, 10, "Work Rule");
            dataAdp.InsertCommand.Parameters.Add("@record_seq", SqlDbType.VarChar, 10, "Record Sequence");
            dataAdp.InsertCommand.Connection = connection;
           
            ////Update Command
            SqlCommand updCmd = new SqlCommand();
            updCmd.CommandText = "UPDATE t00_01_multi_clockins SET "
                                + "clock_in_date= @clock_in_date, clock_in_time = @clock_in_time , "
                                + " clock_out_time = @clock_out_time , clock_out_date = @clock_out_date ,"
                                + " wrkrule_status = @wrkrule_status , hrs_in_shift = @hrs_in_shift , confirmed=@confirmed"
                                + " WHERE row_no = @row_no ";
            dataAdp.UpdateCommand = updCmd;
            dataAdp.UpdateCommand.Parameters.Add("@emp_id", SqlDbType.VarChar, 10, "Employee Id");
            dataAdp.UpdateCommand.Parameters.Add("@clock_in_date", SqlDbType.DateTime, 10, "In Date");
            dataAdp.UpdateCommand.Parameters.Add("@clock_in_time", SqlDbType.VarChar, 8, "In Time");
            dataAdp.UpdateCommand.Parameters.Add("@clock_out_time", SqlDbType.VarChar, 8, "Out Time");
            dataAdp.UpdateCommand.Parameters.Add("@clock_out_date", SqlDbType.DateTime, 10, "Out Date");
            dataAdp.UpdateCommand.Parameters.Add("@wrkrule_status", SqlDbType.Int, 8, "Work Rule Status");
            dataAdp.UpdateCommand.Parameters.Add("@hrs_in_shift", SqlDbType.Decimal, 8, "Hours For Shift");
            dataAdp.UpdateCommand.Parameters.Add("@confirmed", SqlDbType.Int, 8, "Confirmed");
            dataAdp.UpdateCommand.Parameters.Add("@row_no", SqlDbType.Int, 8, "Row Number");
            dataAdp.UpdateCommand.Connection=connection;

            dataAdp.Update(ds, "UserClockRecords");
            ds.AcceptChanges();
            int recSeq = Cls_ConfMltDownData.update_multi_downloads(Trnxn,empId);
            Cls_settings.updateRecSeq(recSeq, Trnxn);
            Trnxn.executeTrnxn();
        }

        public void deleteRows(int RowNum,string empId)
        {
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            string del = "DELETE FROM t00_01_multi_clockins WHERE confirmed<>1 AND row_no = " + RowNum;
            Trnxn.addSqlstmt(del);
            Trnxn.executeTrnxn();
            int recSeq = Cls_ConfMltDownData.update_multi_downloads(Trnxn,empId);
            Cls_settings.updateRecSeq(recSeq, Trnxn);
            Trnxn.executeTrnxn();
            ds.AcceptChanges();
        }

        public Boolean confirmRecord(DataRow[] confirmRec)
        {
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            string[] str = new string[confirmRec.Length];
            for (int i = 0; i < confirmRec.Length; i++)
            {
                str[i]="UPDATE t00_01_multi_clockins SET confirmed=1 WHERE row_no='"
                        + confirmRec[i]["Row Number"].ToString() + "' and  confirmed=0";
            }
            Trnxn.addSqlstmts(str);
            Boolean success = Trnxn.executeTrnxn();
            ds.AcceptChanges();
            return success;

        }

        #region multidownloads new

        public static void update_multi_downloads(DBTransaction Trnxn)
        {
            int new_recseq = 0;
            DBConnection defcnxn = LogIn.HR_Connection;
            //empId = empId.Trim();
            string sql = "SELECT DISTINCT mlt.emp_id FROM t00_01_multi_clockins mlt, m01_00employee emp  where confirmed in('0','1') and mlt.emp_id=emp.emp_id";
            Console.WriteLine(sql);
            DataTable dt = defcnxn.GetDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    new_recseq = update_multi_downloads(Trnxn, dr["emp_id"].ToString());
                    Cls_settings.updateRecSeq(new_recseq, Trnxn);
                    Trnxn.executeTrnxn();
                }
            }
        }
        public static int update_multi_downloads(DBTransaction Trnxn, String empId)
        {
            DBConnection defcnxn = LogIn.HR_Connection;
            string sql = "SELECT * FROM t00_01_multi_clockins mlt, m01_00employee emp  where confirmed in('0','1') and mlt.emp_id=emp.emp_id and mlt.emp_id='" + empId + "' order by mlt.emp_id,mlt.clock_in_date,mlt.clock_in_time";
            Console.WriteLine(sql);
            DataTable dt = defcnxn.GetDataTable(sql);
            
            // get all the assigned rec seq for the employee for unconfirmed recs
            string sql_recseq = "SELECT DISTINCT record_seq FROM t00_01_multi_clockins WHERE confirmed ='0'"+
                                " AND emp_id ='" + empId + "' AND record_seq >0 order by record_seq";
            DataTable tbl_recseq = LogIn.HR_Connection.GetDataTable(sql_recseq);
            int rec_seqrow = 0;
            int recordSequence = 0;
            

           // DataRow dr = dt.Rows[0];
            string defShift = defcnxn.GetSingleValue("SELECT default_shift FROM m01_00employee where emp_id = '" + empId + "'");
            Cls_Shift shift = Cls_Shift.GetShiftById(defShift);
            Cls_Wrkrl_dow[] wkrlsForShift = shift._Workrules_inshift;
            Cls_WorkRule wkrl = null;
            DateTime wkrlStartDT = new DateTime();
            DateTime wkrlEndDT = new DateTime();
            DateTime pre_clockout = new DateTime();
            int db_recordSequence = int.Parse(Cls_attn_utility_methods.get_setting_value("LRSN", LogIn.HR_Connection));

            int wkrSts = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                #region tackle first record
                if (i == 0)
                {
                    defShift = defcnxn.GetSingleValue("select default_shift from m01_00employee where emp_id = '"
                        + dt.Rows[i]["emp_id"].ToString() + "'");
                    shift = Cls_Shift.GetShiftById(defShift);
                    wkrlsForShift = shift._Workrules_inshift;
                    wkrlStartDT = DateTime.Parse(dt.Rows[i]["clock_in_date"].ToString());
                    Console.WriteLine(DateTime.Parse(dt.Rows[i]["clock_in_date"].ToString()).DayOfWeek.ToString());
                    for (int j = 0; j < wkrlsForShift.Length; j++)
                    {
                        if (shift.GetDayDescriptionByDayId(wkrlsForShift[j]._DayOfWeek.ToString()) == DateTime.Parse(dt.Rows[i]["clock_in_date"].ToString()).DayOfWeek.ToString())
                        {
                            wkrl = Cls_WorkRule.GetWorkRuleById(wkrlsForShift[j]._WorkRule.ToString());
                        }
                    }
                    string time = wkrl._StartTime.Hour.ToString().PadLeft(2, '0') + ":" + wkrl._StartTime.Minute.ToString();
                    wkrlStartDT = wkrlStartDT.Add(Cls_attn_utility_methods.spanduration(time));
                    wkrSts = 0;

                }
                #endregion first rec
                bool no_clockout = false;
                DateTime start = wkrlStartDT;
                decimal wkrlDur = wkrl._Duration*60;
                Console.WriteLine(wkrlDur.ToString());
                wkrlDur=Math.Round(wkrlDur, 0);
                int dur_min = int.Parse(wkrlDur.ToString());
                wkrlEndDT = start.AddMinutes(double.Parse(dur_min.ToString()));

                if (dt.Rows[i]["clock_out_date"].ToString() == "")
                {
                    no_clockout = true;
                    dt.Rows[i]["clock_out_date"] = dt.Rows[i]["clock_in_date"];
                    dt.Rows[i]["clock_out_time"] = dt.Rows[i]["clock_in_time"];
                    //MessageBox.Show(begin.ToString() + "  " + end.ToString() + "  " + duration.ToString());
                }
                DateTime currentClockin = DateTime.Parse(dt.Rows[i]["clock_in_date"].ToString());
                currentClockin = currentClockin.Add(Cls_attn_utility_methods.spanduration(dt.Rows[i]["clock_in_time"].ToString()));

                DateTime currentClockout = DateTime.Parse(dt.Rows[i]["clock_out_date"].ToString());
                currentClockout = currentClockout.Add(Cls_attn_utility_methods.spanduration(dt.Rows[i]["clock_out_time"].ToString()));

                if (i > 0 && (dt.Rows[i]["emp_id"].ToString() == dt.Rows[i - 1]["emp_id"].ToString()))
                {
                    if ((currentClockout > wkrlEndDT))
                    {
                        TimeSpan timediff_outin = currentClockin.Subtract(pre_clockout);
                        if (decimal.Parse((timediff_outin.TotalMinutes / 60).ToString()) >= decimal.Parse(Cls_attn_utility_methods.get_setting_value("SHFTBRK", LogIn.HR_Connection))) // starts a new shift
                        {
                            wkrlStartDT = DateTime.Parse(dt.Rows[i]["clock_in_date"].ToString());

                            for (int j = 0; j < wkrlsForShift.Length; j++)
                            {
                                if (shift.GetDayDescriptionByDayId(wkrlsForShift[j]._DayOfWeek.ToString()) == wkrlStartDT.DayOfWeek.ToString())
                                {
                                    wkrl = Cls_WorkRule.GetWorkRuleById(wkrlsForShift[j]._WorkRule.ToString());
                                }
                            }
                            string time = wkrl._StartTime.Hour.ToString().PadLeft(2, '0') + ":" + wkrl._StartTime.Minute.ToString();
                            wkrlStartDT = wkrlStartDT.Add(Cls_attn_utility_methods.spanduration(time));
                            wkrSts = 0;
                        }
                        else { wkrSts++; }
                        #region pre work stat assignment - commented
                        /*pre coding delete after 31 dec 2010
                        * if (currentClockin > wkrlEndDT)
                        {
                            TimeSpan timediff_outin = currentClockin.Subtract(pre_clockout);
                            if (decimal.Parse((timediff_outin.TotalMinutes / 60).ToString()) >= decimal.Parse(Cls_attn_utility_methods.get_setting_value("SHFTBRK", LogIn.HR_Connection))) // starts a new shift
                            {
                                wkrlStartDT = DateTime.Parse(dt.Rows[i]["clock_in_date"].ToString());

                                for (int j = 0; j < wkrlsForShift.Length; j++)
                                {
                                    if (shift.GetDayDescriptionByDayId(wkrlsForShift[j]._DayOfWeek.ToString()) == wkrlStartDT.DayOfWeek.ToString())
                                    {
                                        wkrl = Cls_WorkRule.GetWorkRuleById(wkrlsForShift[j]._WorkRule.ToString());
                                    }
                                }
                                string time = wkrl._StartTime.Hour.ToString().PadLeft(2, '0') + ":" + wkrl._StartTime.Minute.ToString();
                                wkrlStartDT = wkrlStartDT.Add(Cls_attn_utility_methods.spanduration(time));
                                wkrSts = 0;
                            }
                            else { wkrSts++; }
                        }
                        else
                        {
                            wkrSts = wkrSts + 1;
                        }*/
                        #endregion
                    }
                    else
                    {
                        wkrSts = wkrSts + 1;
                    } 
                }
                if (wkrSts == 0)
                {
                    if (tbl_recseq.Rows.Count > 0)
                    {
                        if (rec_seqrow < tbl_recseq.Rows.Count)
                        {
                            recordSequence = int.Parse(tbl_recseq.Rows[rec_seqrow]["record_seq"].ToString());
                            rec_seqrow++;
                        }
                        else
                        {
                            db_recordSequence++;
                            recordSequence = db_recordSequence;
                        }
                    }
                    else
                    {
                        db_recordSequence++;
                        recordSequence = db_recordSequence;
                    }
                    
                }
                decimal duration = 0;
                TimeSpan timSpn = currentClockout.Subtract(currentClockin);
                duration = decimal.Parse((timSpn.TotalMinutes / 60).ToString());
               
                string sqlUpdate = "UPDATE [t00_01_multi_clockins] SET [work_rule]='" + wkrl._Code
                    + "',[wrkrule_status]='" + wkrSts + "', [hrs_in_shift]='" + duration
                    + "',[record_seq]= '" + recordSequence + "'";
                if (!no_clockout)
                {
                    sqlUpdate += " ,[clock_out_date]='" + dt.Rows[i]["clock_out_date"].ToString()
                        + "',[clock_out_time]='" + dt.Rows[i]["clock_out_time"].ToString() + "'";
                }
                sqlUpdate += " WHERE [emp_id]='" + dt.Rows[i]["emp_id"].ToString()
                    + "' AND [row_no]= " + dt.Rows[i]["row_no"].ToString();

                Console.WriteLine(sqlUpdate);
                Trnxn.addSqlstmt(sqlUpdate);
                Trnxn.executeTrnxn();
                pre_clockout = currentClockout;
            }
            return db_recordSequence;
        }

        #endregion multidownloads new

        //public void update_rawdata(string empId)
        //{
        //    defcnxn = LogIn.HR_Connection;
        //    Trnxn = new DBTransaction(LogIn.HR_Connection);
        //    // check if there are records that are to be accepted
        //    string sql = "select * from t00_01_multi_clockins where emp_id='" + empId + "' and confirmed='0'";
        //    DataTable dt = this.defcnxn.GetDataTable(sql);
        //    if (dt.Rows.Count == 0)
        //    {
        //        sql = "exec sp_sum_multiclock '" + empId + "'";
        //        dt = this.defcnxn.GetDataTable(sql);
        //        // include record seq as well
        //        //decimal totalHrs = 0;
        //        //string clockinDate = "", clockinTime = "";, recSeq = "", clockoutDate = "", clockoutTime = "";
        //        string sqlDel = "DELETE FROM t00_01attendance_raw_data "
        //                + "WHERE emp_id='" + dt.Rows[0]["emp_id"].ToString()
        //                + "' and downl_id='" + dt.Rows[0]["downl_id"].ToString() + "'";
        //        Trnxn.addSqlstmt(sqlDel);
        //        Trnxn.executeTrnxn();

        //        string[] sqlSum = new string[dt.Rows.Count];
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {                    
        //             string sqlIn = "INSERT INTO [t00_01attendance_raw_data]([emp_id],[clock_in_date], [clock_in_time], "
        //                            + "[clock_out_time], [clock_out_date], [dept_id], [downl_id], [confirmed],"
        //                            + "[record_seq], [work_rule], [wrkrule_status], [hrs_in_shift])"
        //                            + "VALUES('"
        //                            + dt.Rows[i]["emp_id"].ToString() + "','"
        //                            + dt.Rows[i]["clock_in_date"].ToString() + "','"
        //                            + dt.Rows[i]["clock_in_time"].ToString() + "','"
        //                            + dt.Rows[i]["clock_out_time"].ToString() + "','"
        //                            + dt.Rows[i]["clock_out_date"].ToString() + "','"
        //                            + dt.Rows[i]["dept_id"].ToString() + "','"
        //                            + dt.Rows[i]["downl_id"].ToString() + "','"
        //                            + 0 + "','"
        //                            + dt.Rows[i]["record_seq"].ToString() + "','"
        //                            + dt.Rows[i]["work_rule"].ToString() + "','"
        //                            + 0 + "','"
        //                            + dt.Rows[i]["hrs_in_shift"].ToString() + "')";
        //            //Console.WriteLine(sql);
        //            //string sqlUp = "update t00_01_multi_clockins set confirmed=1 where record_seq='" + recSeq + "'";
        //            //trnxn.addSqlstmt(sqlUp);
        //            //trnxn.executeTrnxn();
        //            //}
        //             sqlSum[i] = sqlIn;
        //        }
        //        Trnxn.addSqlstmts(sqlSum);
        //        Boolean success = Trnxn.executeTrnxn();
        //        if (success)
        //        {
        //            MessageBox.Show("Successflly summerized the attendance records.", "Summerize records", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }
        //        else
        //        {
        //            MessageBox.Show("Record summerization fails.", "Summerize records", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Un Confirmed records exists for this employee." + empId 
        //        + "\nPlease confirm before summerizing", "Processing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private int getLastRecordSeq(DBConnection pcon)
        {
            string sql = "SELECT max(record_seq) FROM t00_01_multi_clockins";
            string mstr_last = pcon.GetSingleValue(sql);
            return int.Parse("0" + mstr_last);
        }

        public Boolean unSavedModifications()
        {
         
            Boolean has = false;
            //DataTable dtCh=dt.GetChanges(DataRowState.Modified);dt.GetChanges(DataRowState.Modified).Rows.Count > 0
            if (dt != null)
            {
                if (ds.HasChanges())
                {
                    has = true;
                }
            }
            return has;
        }
     }
}
