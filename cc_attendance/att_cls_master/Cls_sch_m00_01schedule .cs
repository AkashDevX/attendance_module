using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using cc_attendance.att_utility;
using SSLib;
using SSLib.Classes;
using cc_scheduled_payroll.sch_cls_trnxns;

namespace cc_attendance.att_cls_master
{
    public class Cls_sch_m00_01schedule : ifc_masterobject
    {
        #region ifc_masterobject Members

        #region Properties and instance varables
        
        private DBTransaction tranxn;
        public DBTransaction TransAction
        {
            get { return tranxn; }
            set { tranxn = value; }
        }


        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        private string code = "";
        private string description = "";
        private DateTime  start_on;
        private DateTime  end_on = DateTime .Today;
        private decimal run_evry=0;
        private string run_freq= "";
        private decimal error_re_run =0;
        private string error_rern_frq = "";
        private DateTime lst_exec_at =DateTime .Today;
        private string lst_execxn_id = "";
        private string lst_exec_pc="";
        private DateTime nxt_exec;
        private bool lst_exec_sttus;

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
        public DateTime  StartOn
        {
            get{return start_on ;}
            set { start_on = value; }
        }
        public DateTime  EndOn
        {
            get { return end_on ; }
            set { end_on = value; }
            
        }
        public decimal RunEvry
        {
            get { return run_evry; }
            set { run_evry = value; }
        }
        public string RunFreq
        {
            get { return run_freq; }
            set { run_freq = value; }
        }
        public decimal Error_ReRun
        {
            get { return error_re_run; }
            set { error_re_run = value; }
        }
        public string Error_Rerun_Freq
        {
            get { return error_rern_frq; }
            set { error_rern_frq = value; }
        }
        public DateTime  Last_Exection_At
        {
            get { return lst_exec_at; }
        }
        public string Last_Exec_ID
        {
            get { return lst_execxn_id; }
        }
        public string Last_Exec_PC
        {
            get { return lst_exec_pc; }
            set { lst_exec_pc = value; } 
        }
        public DateTime  Next_Exec
        {
            get { return nxt_exec; }
        }
        public bool  Last_Exec_status
        {
            get { return lst_exec_sttus; }
        }

        public string Error_Code
        {
            get { return mstr_errorcode; }
            set { mstr_errorcode = value; }
        }
        public string Error_String
        {
            get { return mstr_errorstring; }
            set { mstr_errorstring = value; }
        }


        #endregion

        #region Constructors
        
        public Cls_sch_m00_01schedule()
        {
        }
        public Cls_sch_m00_01schedule(string pcode, string pdesc, DateTime  pstart_on, DateTime pend_on, decimal prun_evry, string prun_freq,
        decimal perror_re_run, string perror_rern_frq, string plst_exec_pc, DateTime pnxt_exec)
        {
            this._Code =pcode;
            this._Description =pdesc;
            this.StartOn =pstart_on;
            this.EndOn = pend_on;
            this.RunEvry =prun_evry;  
            this.RunFreq =prun_freq;
            this.Error_ReRun = perror_re_run;
            this.Error_Rerun_Freq =perror_rern_frq;
            this.Last_Exec_PC = plst_exec_pc;
            set_last_exec_details();      
        }

        #endregion

        public static Cls_sch_m00_01schedule Get_Activity(string Act_id)
        {
            string sql = "SELECT * FROM  sch_m00_01schedule WHERE  actvt_id = '" +Act_id+ "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow (sql);
            Cls_sch_m00_01schedule obj_schedule = null;
            if (dr != null)
            {
                obj_schedule = new Cls_sch_m00_01schedule

                 (dr["actvt_id"].ToString(),
                  dr["actvt_des"].ToString(),
                  DateTime.Parse(dr["actvt_start_from"].ToString()),
                  DateTime.Parse(dr["actvt_stop_on"].ToString()),
                  decimal.Parse("0" + dr["std_run_interval"].ToString()),
                  dr["std_run_freq"].ToString(),
                  decimal.Parse("0" + dr["error_run_interval"].ToString()),
                  dr["error_run_freq"].ToString(),
                  dr["last_exec_pc"].ToString(),
                  DateTime .Parse(dr["next_exec_at"].ToString()));      
            }
            return obj_schedule;
        }

        public static Cls_sch_m00_01schedule[] Get_schedule_Activity()
        {
            string sql = "SELECT * FROM sch_m00_01schedule WHERE actvt_stop_on > '" + DateTime.Now.ToString() + "' AND actvt_start_from <= '" + DateTime.Now.ToString() + "' AND next_exec_at <= '" + DateTime.Now.ToString() + "' ORDER BY actvt_id";
            DataTable dt = LogIn .HR_Connection .GetDataTable (sql);
            DataRow dr = null;
            int row_count = dt.Rows.Count;
            List<Cls_sch_m00_01schedule> lstActvts = new List<Cls_sch_m00_01schedule>();
            lstActvts.Clear();
            //Cls_sch_m00_01schedule[] objschedul = new Cls_sch_m00_01schedule[row_count];
            for (int i = 0; i < row_count; i++)
            {
                dr = dt.Rows[i];
                DateTime tempExecAt = DateTime.Parse(dr["next_exec_at"].ToString());
                if (DateTime.Now.TimeOfDay >= tempExecAt.TimeOfDay)
                {
                    lstActvts.Add(Cls_sch_m00_01schedule.Get_Activity(dr["actvt_id"].ToString())); //for change 
                }
            }
            return lstActvts.ToArray();
        }
        public static Cls_sch_m00_01schedule[] Get_AllscheduleActivity()
        {
            string sql = "SELECT * FROM sch_m00_01schedule ORDER BY actvt_id";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int row_count = dt.Rows.Count;
            Cls_sch_m00_01schedule[] objschedul = new Cls_sch_m00_01schedule[row_count];
            for (int i = 0; i < row_count; i++)
            {
                dr = dt.Rows[i];
                objschedul[i] = Cls_sch_m00_01schedule.Get_Activity(dr["actvt_id"].ToString()); //for change 
            }
            return objschedul;
        }

        public static DateTime Get_time_toStart_next_run()
        {
            DateTime tempMinStartAt = DateTime.Today;
            string sql = "SELECT MIN(next_exec_at) AS next_exec_at FROM sch_m00_01schedule WHERE actvt_stop_on > '" + DateTime.Now.ToString() + "' AND actvt_start_from <= '" + DateTime.Now.ToString() + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            tempMinStartAt = DateTime.Parse(dr[0].ToString());

            return tempMinStartAt;
        }

        public void set_last_exec_details()
        {
            DateTime tempMaxExecAt = DateTime.Today;

            string sql = "SELECT MAX(exec_at) AS exec_at FROM sch_t00_00exec_log";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            if (dr["exec_at"] != null)
            {
                tempMaxExecAt = DateTime.Parse(dr[0].ToString());
                nxt_exec = tempMaxExecAt;
                Cls_sch_exec_log obj_log = Cls_sch_exec_log.Get_log_rec(tempMaxExecAt);
                lst_exec_sttus = obj_log.Execution_Result;
                lst_execxn_id = obj_log.Exec_Id;
                lst_exec_at = tempMaxExecAt;
            }
            else
            {
                //if null
            }

     

        }

        public void Set_next_run_for_success()
        {
            Cls_sch_exec_log objLog = Cls_sch_exec_log.Get_log_rec(this.Last_Exec_ID);
            Cls_sch_m00_01schedule objSchdl = Get_Activity(objLog.Actvt_Id);
            DateTime temp_date = DateTime.Parse(Last_Exection_At.ToString("yyyy/MM/dd ") + objSchdl.StartOn.ToString("HH:mm:ss"));
            temp_date = temp_date.AddMinutes((double)objSchdl.RunEvry);
            nxt_exec = temp_date;         
        }
        public void Set_next_run_for_success(string activityID)
        {
            Cls_sch_exec_log objLog = Cls_sch_exec_log.Get_log_rec(this.Last_Exec_ID);
            Cls_sch_m00_01schedule objSchdl = Get_Activity(activityID);
            DateTime temp_date = DateTime.Parse(Last_Exection_At.ToString("yyyy/MM/dd ") + objSchdl.StartOn.ToString("HH:mm:ss"));
            temp_date = temp_date.AddMinutes((double)objSchdl.RunEvry);
            nxt_exec = temp_date;
        }

        public void sett_next_run_for_failure()
        {
            Cls_sch_exec_log objLog = Cls_sch_exec_log.Get_log_rec(this.Last_Exec_ID);
            Cls_sch_m00_01schedule objSchdl = Get_Activity(objLog.Actvt_Id);
            DateTime temp_date = Last_Exection_At;                            
            temp_date = temp_date.AddMinutes((double)objSchdl.Error_ReRun);
            nxt_exec = temp_date;
        }
        public void sett_next_run_for_failure(string activityID)
        {

            Cls_sch_exec_log objLog = Cls_sch_exec_log.Get_log_rec(this.Last_Exec_ID);
            Cls_sch_m00_01schedule objSchdl = Get_Activity(activityID);
            //int errorFreq = int.Parse(objSchdl.Error_Rerun_Freq);
            //if (errorFreq > 0)
            //{
            DateTime temp_date = Last_Exection_At;
            temp_date = temp_date.AddMinutes((double)objSchdl.Error_ReRun);
            nxt_exec = temp_date;
            //    errorFreq--;
            //    this.Error_Rerun_Freq = errorFreq.ToString();
            //}
            //else
            //{
            //    Set_next_run_for_success(activityID);
            //}
        }
       
        public void re_schedule_activity()
        {
            set_last_exec_details();
            
            if (Last_Exec_status == true)
            {
                Set_next_run_for_success();
            }
            else
            {
                sett_next_run_for_failure();    
            }

            Update(update_next_exe(), TransAction);
        }
        public void re_schedule_activity(string activityID)
        {
            set_last_exec_details();

            if (Last_Exec_status == true)
            {
                Set_next_run_for_success(activityID);
            }
            else
            {
                sett_next_run_for_failure(activityID);
            }

            Update(update_next_exe(), TransAction);
        }

        public string update_next_exe()
        {

            string sql = "UPDATE sch_m00_01schedule SET next_exec_at = '" + this.Next_Exec + "' WHERE actvt_id = '" + this._Code + "'";
            return sql ;
  
        }

        private String GetInsertsql()
        {
            string sql = "INSERT INTO sch_m00_01schedule (actvt_id";

            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "actvt_des", this._Description);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "actvt_start_from", this.StartOn);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "actvt_stop_on", this.EndOn);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "std_run_interval", this.RunEvry);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "std_run_freq", this.RunFreq);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "error_run_interval", this.Error_ReRun);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "error_run_freq", this.Error_Rerun_Freq);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "last_exec_pc", this.Last_Exec_PC);
            //sql = cls_CreateInsert.InsertFldNameinSQL(sql, "next_exec_at", this.Next_Exec);

            sql += ")VALUES ('" + this._Code + "'";

            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.StartOn, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.EndOn, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.RunEvry, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.RunFreq, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.Error_ReRun, false);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.Error_Rerun_Freq, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.Last_Exec_PC, true);
            //sql = cls_CreateInsert.InsertValueinSQL(sql, this.Next_Exec, true);

            sql += ")";
            return sql;
        }


        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 5 && valid)
            {
                valid = isvalid(ToInsert, i);
                i++;
            }
            if (valid)
            {
                mstr_errorcode = "";
                mstr_errorstring = "";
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
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Activity ID";
                    break;

                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("sch_m00_01schedule", this._Code, "actvt_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "Please Enter Different Activity ID this id is already exists";

                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("sch_m00_01schedule", this._Code, "actvt_id");
                        mstr_errorcode = "CVNRT";
                        mstr_errorstring = "No Record Found";
                    }
                    break;

                case 3:
                    valid = this._Description.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Description";
                    break;

                case 4:

                    valid = this.run_evry != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Standart Run Interval";
                    break;
            }
            return valid;
        }

        public void Insert(DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(GetInsertsql());
            
        }
        public void Insert()
        {
            TransAction.addSqlstmt(GetInsertsql());

        }

        public void Update(string sqlstmt, DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
                       
        }
        public void Update(string sqlstmt)
        {
            TransAction.addSqlstmt(sqlstmt);
        }

        public void Delete(DBTransaction TrnxnName)
        {
            string sql = "delete from sch_m00_01schedule where actvt_id='" + this.code + "'";
            TrnxnName.addSqlstmt(sql);
        }

        public bool Has_Trnxn()
        {
            
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("sch_t00_00exec_log", this._Code, "actvt_id"))
            {
                has_rec = true;
            }
            return has_rec;
        }

        #endregion
    }

}
    




    


