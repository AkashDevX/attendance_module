using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_process_attendance_records : Form
    {
        public Frm_process_attendance_records()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
            lbl_des.Text = "This operation calculates the late and Early hours \n"
             + "for the downloaded and confirmed records\n";
           //+ "Please note that this could be performed only once for a month.";
            lbl_progress.Text = "";

            //set the time out of sql command object in dbtransaction class 
            this.mstr_trnxn.TrnxnTimeOut = int.Parse(Cls_attn_utility_methods.Get_config_setting("dbtraxn_timeout"));
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += new ProgressChangedEventHandler(backgroundWorker1_ProgressChanged);


        }
        #region Private Variables
        private DBTransaction mstr_trnxn;
        private Cls_Attendance_record mstr_att_rec;
        private Cls_Att_Rec_Transit[] mstr_att_transit;
        private string mstr_start_time = "";
        private decimal mstr_hrs_worked;
        private decimal mdec_early_out = 0;
        private bool mbl_multiclock = false;
        #endregion

        #region Properties

        public DBTransaction _Trnxn
        {
            get
            { return mstr_trnxn; }
        }

        public Cls_Attendance_record _Cls_att_rec
        {
            set
            { mstr_att_rec = value; }
            get
            { return mstr_att_rec; }
        }

        public Cls_Att_Rec_Transit[] _Cls_att_transit
        {
            set
            { mstr_att_transit = value; }
            get
            { return mstr_att_transit; }
        }
        public bool _withMultiClockin
        {
            set
            { mbl_multiclock = value; }
            get
            { return mbl_multiclock; }
        }

        #endregion

        #region Private Methods

        private void InsertProcessedData(Cls_Att_Rec_Transit pc_atr)
        {
            mdec_early_out = 0;
            string sql = "INSERT INTO t03_01_processed_clock_in "
                        + "(emp_id,att_date,in_time,att_date_out,out_time,present, hrs_worked, "
                        + "downl_id,workrule_applied,dept_id,record_seq, ot_hrs, dot_hrs,late_hrs,early_hrs, start_time,calc_done,att_comment,erly_out_hrs ) "
                        + "VALUES('"+pc_atr._RowRecord._EmployeeID+"','"+pc_atr._RowRecord._ClockInDate+"','"
                        + pc_atr._RowRecord._ClockInTime + "','" + pc_atr._RowRecord._ClockOutDate+ "','" + pc_atr._RowRecord._ClockOutTime + "' ,'1',"
                        + mstr_hrs_worked+",'"+pc_atr._RowRecord._DownloadId+"',"
                        + "'"+ pc_atr._Analysed_wkrule+"','"+pc_atr._RowRecord._DepartmentID+"',"
                        + pc_atr._RowRecord._RecordSeq + ",0,0,"
                        + calculate_late_hrs(pc_atr._Analysed_wkrule, pc_atr._RowRecord._ClockInTime,pc_atr)
                        + "," + calculate_early_hrs(pc_atr._Analysed_wkrule, pc_atr._RowRecord._ClockInTime) + ",'" + mstr_start_time + "','0', '" + pc_atr._RowRecord._Comment  
                        + "',"+ mdec_early_out +")";
            Console.WriteLine(sql);
            this._Trnxn.addSqlstmt(sql);
        }
        private bool procsd_rec_exists(Cls_Att_Rec_Transit pc_atr)
        {
            bool lcl_exists = false;
            string sql = "SELECT emp_id FROM t03_01_processed_clock_in "+
                    " WHERE emp_id = '" + pc_atr._RowRecord._EmployeeID + "'" +
                    " AND att_date='" + pc_atr._RowRecord._ClockInDate + "' "+
                    " AND in_time = '" + pc_atr._RowRecord._ClockInTime + "' ";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                lcl_exists = true;
            }
            return lcl_exists;
        }
        private void update_processedData(Cls_Att_Rec_Transit pc_atr)
        {
            mdec_early_out = 0;
            string sql = "UPDATE t03_01_processed_clock_in "
                        + " SET att_date_out  = '"+pc_atr._RowRecord._ClockOutDate+"', "
                        + " out_time ='"+pc_atr._RowRecord._ClockOutTime+"', "
                        + " present = '1',"
                        + " hrs_worked = "+mstr_hrs_worked+", "
                        + " downl_id = '"+pc_atr._RowRecord._DownloadId+"', "
                        + " workrule_applied = '"+pc_atr._Analysed_wkrule+"',"
                        + " dept_id ='"+pc_atr._RowRecord._DepartmentID+"', "
                        + " record_seq = "+pc_atr._RowRecord._RecordSeq+" ,"
                        + " ot_hrs= 0, dot_hrs= 0,"
                        + " late_hrs = "+calculate_late_hrs(pc_atr._Analysed_wkrule, pc_atr._RowRecord._ClockInTime,pc_atr)+","
                        + " early_hrs = "+calculate_early_hrs(pc_atr._Analysed_wkrule, pc_atr._RowRecord._ClockInTime)+","
                        + " start_time = '"+mstr_start_time+"',calc_done ='0', "
                        + " att_comment = '" + pc_atr._RowRecord._Comment + "',"
                        + " erly_out_hrs = "+ mdec_early_out
                        + " WHERE emp_id ='" + pc_atr._RowRecord._EmployeeID + "' "
                        + " AND att_date ='" + pc_atr._RowRecord._ClockInDate + "'"
                        + " AND in_time='"+pc_atr._RowRecord._ClockInTime+"'";
            Console.WriteLine(sql);
            this._Trnxn.addSqlstmt(sql);
        }
        private void CalculateWorkedHours(Cls_Att_Rec_Transit pc_atr)
        {
            if (!_withMultiClockin)
            {
                DateTime indt = pc_atr._RowRecord._ClockInDate.Add(Cls_attn_utility_methods.spanduration(pc_atr._RowRecord._ClockInTime));
                DateTime outdt = pc_atr._RowRecord._ClockOutDate.Add(Cls_attn_utility_methods.spanduration(pc_atr._RowRecord._ClockOutTime));
                TimeSpan tm_hrs = outdt - indt; mstr_hrs_worked = 0;
                if (outdt >= indt)
                {
                    mstr_hrs_worked = decimal.Parse(tm_hrs.TotalHours.ToString());
                    mstr_hrs_worked = decimal.Round(mstr_hrs_worked, 2);
                }
            }
            else
            {
                string sql_hrs = "SELECT hrs_in_shift FROM  t00_01attendance_raw_data  "
                             + " WHERE record_seq = " + pc_atr._RowRecord._RecordSeq.ToString();
                string hrs = LogIn.HR_Connection.GetSingleValue(sql_hrs);
                
                mstr_hrs_worked = decimal.Parse(hrs);
            }
            
        }
        private decimal calculate_late_hrs(string wrkrule, string intime, Cls_Att_Rec_Transit pc_atr)
        {

            DBConnection dbCon = LogIn.HR_Connection;
            decimal late_hrs = 0;
            Cls_WorkRule mcls_wrkrl =  Cls_WorkRule.GetWorkRuleById(wrkrule);

            if (mcls_wrkrl == null)
            {
                MessageBox.Show("Null work rull found");
            }
            TimeSpan m_in = Cls_attn_utility_methods.spanduration(intime);
            TimeSpan duetime = new TimeSpan(mcls_wrkrl._StartTime.Hour, mcls_wrkrl._StartTime.Minute,0);
            mstr_start_time = duetime.Hours.ToString() + ":" + duetime.Minutes.ToString();
            DateTime attendDate = pc_atr._RowRecord._ClockInDate;

            string sql = "select * from dbo.s02_00holiday_calendar where cal_date IN('"+attendDate+"')";
            string function = "SELECT holiday FROM fn_mercantileday('"+attendDate+"')";
            int ismachday =int.Parse( dbCon.GetSingleValue(function));

            DataTable dt = dbCon.GetDataTable(sql);
            if (dt.Rows.Count == 0 && ismachday==0)//attendDate.Date.DayOfWeek != DayOfWeek.Sunday)
            {
                if (duetime < m_in)
                {
                    TimeSpan late = m_in - duetime;
                    late_hrs = decimal.Parse(late.TotalHours.ToString());
                    late_hrs = decimal.Round(late_hrs, 2);
                }

                // now if the employee had left early, add those lost hours into early out
                DateTime exindt = pc_atr._RowRecord._ClockInDate.Add(duetime);
                TimeSpan ts_out = new TimeSpan(0, (int)(mcls_wrkrl._Duration * 60), 0);
                DateTime exp_out = exindt.Add(ts_out);

                //DateTime cl_outdt = pc_atr._RowRecord._ClockOutDate.AddMinutes(pc_atr._RowRecord._ClockOutTime);
                DateTime cl_outdt = pc_atr._RowRecord._ClockOutDate.Add(Cls_attn_utility_methods.spanduration(pc_atr._RowRecord._ClockOutTime));
                TimeSpan early_out = exp_out.Subtract(cl_outdt); // (datetime - datetime) results in time span and vice versa
                if (early_out.Hours > 0) { mdec_early_out = (decimal)early_out.Hours; }
                if (early_out.Minutes > 0) { mdec_early_out += ((decimal)early_out.Minutes) / 60; }
                int lthrs = int.Parse(decimal.Round(late_hrs,0).ToString());
            }
            return late_hrs;
        }
        
        private decimal calculate_early_hrs(string wrkrule, string intime)
        {
            decimal early_hrs = 0;
            Cls_WorkRule mcls_wrkrl = Cls_WorkRule.GetWorkRuleById(wrkrule);
            TimeSpan m_in = Cls_attn_utility_methods.spanduration(intime);
            TimeSpan duetime = new TimeSpan(mcls_wrkrl._StartTime.Hour, mcls_wrkrl._StartTime.Minute, 0);
            mstr_start_time = duetime.Hours.ToString() + ":" + duetime.Minutes.ToString();
            if (duetime > m_in)
            {
                TimeSpan early = duetime - m_in ;
                early_hrs = decimal.Parse(early.TotalHours.ToString());
                early_hrs = decimal.Round(early_hrs, 2);
            }
            return early_hrs;
        }
        #endregion

        private void btn_process_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection dbCon = LogIn.HR_Connection;

                String Important_Abnomilities = dbCon.GetSingleValue("select count(abnormality) from t00_01attendance_transit where (abnormality='NWRKRL' OR abnormality='NOEMP')");



                if (int.Parse(Important_Abnomilities) > 0)
                {
                    MessageBox.Show("You Have " + Important_Abnomilities + " Important Abnormalities(No EMP and No Workrule) to Resolve before Process !","",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            backgroundWorker1.RunWorkerAsync();
            /*
            this._Cls_att_transit = Cls_Att_Rec_Transit.get_records_to_process();
            if (this._Cls_att_transit.Length > 0)
            {
                int totrows = this._Cls_att_transit.Length;
                prg_bar.Maximum = totrows;
                int i = 1;
                foreach (Cls_Att_Rec_Transit c_at in this._Cls_att_transit)
                {
                    Application.DoEvents();
                    if (i == 1098)
                    {
                        Application.DoEvents();
                    }
                    mstr_start_time = ""; mstr_hrs_worked = 0;
                    lbl_progress.Text = "Processing..." + i.ToString() + " of " + totrows.ToString() + " Records";
                    lbl_progress.Refresh();
                    CalculateWorkedHours(c_at);
                    if (procsd_rec_exists(c_at))
                    {
                        update_processedData(c_at);
                    }
                    else
                    {
                        InsertProcessedData(c_at);
                    }
                    
                    c_at._RowRecord._Dbtrnx = this._Trnxn;
                    c_at._RowRecord.Processed();
                    c_at.update_raw_work_rule(this._Trnxn);
                    c_at.deleteTransitRec(this._Trnxn); //Then the attendnace register will have a problem
                    prg_bar.PerformStep();
                    i++;
                }
                string msql = " UPDATE t03_01_processed_clock_in  " +
                              " SET desig_id = emp.desig_id, cat_id = emp.cat_id, dept_id = emp.dept_id," +
                              " prmState = emp.prmState " +
                              " FROM t03_01_processed_clock_in newtb, m01_00employee emp  " +
                              " WHERE emp.emp_id = newtb.emp_id " +
                              " AND calc_done = '0' ";
                this._Trnxn.addSqlstmt(msql);
               bool updated = this._Trnxn.executeTrnxn();  
               if (updated)
                {
                    i--;
                    lbl_progress.Text = "Processed " + i.ToString() + " of " + totrows.ToString() + " Records";
                    lbl_progress.Refresh();
                    cls_Error.ErrorMrssageBox("TRTSS", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                    calculat_OT();
                }
                else
                {
                    cls_Error.ErrorMrssageBox("TRSU", "Unsuccessful",MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, this._Trnxn.TrnxnError);
                }
                btn_exit.Enabled = true;
            }
            else
            { MessageBox.Show("No confirmed records found for processing"); } 
            */
            
        }


        private void calculat_OT()
        {
            string ot_pro = Cls_attn_utility_methods.get_setting_value("OTPROC", LogIn.HR_Connection);
            if (ot_pro != null && ot_pro.Trim().Length > 0)
            {
                lbl_progress.Text = lbl_progress.Text + "\nCalculating OT & DOT hours for the processed records....";
                lbl_progress.Refresh();                
                this._Trnxn.addSqlstmt("exec " + ot_pro);
                bool updated = this._Trnxn.executeTrnxn();
                if (updated)
                {
                    cls_Error.ErrorMrssageBox("TRTSS", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                    lbl_progress.Text = lbl_progress.Text + "Completed Successfully";
                }
                else
                {
                    cls_Error.ErrorMrssageBox("TRSU", "Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, this._Trnxn.TrnxnError);
                }
            }
            else
            {
                //MessageBox.Show("No Procedure Defined", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Frm_process_attendance_records_Load(object sender, EventArgs e)
        {
            btn_exit.Enabled = false;
            CheckForIllegalCrossThreadCalls = false;

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            btn_process.Enabled = false;
            this._Cls_att_transit = Cls_Att_Rec_Transit.get_records_to_process();
            if (this._Cls_att_transit.Length > 0)
            {
                int totrows = this._Cls_att_transit.Length;
                prg_bar.Maximum = totrows;
                int i = 1;
                foreach (Cls_Att_Rec_Transit c_at in this._Cls_att_transit)
                {
                    Application.DoEvents();
                    if (i == 1098)
                    {
                        Application.DoEvents();
                    }
                    mstr_start_time = ""; mstr_hrs_worked = 0;
                    lbl_progress.Text = "Processing..." + i.ToString() + " of " + totrows.ToString() + " Records";
                    lbl_progress.Refresh();
                    CalculateWorkedHours(c_at);
                    if (procsd_rec_exists(c_at))
                    {
                        update_processedData(c_at);
                    }
                    else
                    {
                        InsertProcessedData(c_at);
                    }

                    c_at._RowRecord._Dbtrnx = this._Trnxn;
                    c_at._RowRecord.Processed();
                    c_at.update_raw_work_rule(this._Trnxn);
                    c_at.deleteTransitRec(this._Trnxn); //Then the attendnace register will have a problem
                    prg_bar.PerformStep();
                    i++;
                }
                string msql = " UPDATE t03_01_processed_clock_in  " +
                              " SET desig_id = emp.desig_id, cat_id = emp.cat_id, dept_id = emp.dept_id," +
                              " prmState = emp.prmState " +
                              " FROM t03_01_processed_clock_in newtb, m01_00employee emp  " +
                              " WHERE emp.emp_id = newtb.emp_id " +
                              " AND calc_done = '0' ";
                this._Trnxn.addSqlstmt(msql);
                bool updated = this._Trnxn.executeTrnxn();
                if (updated)
                {
                    i--;
                    lbl_progress.Text = "Processed " + i.ToString() + " of " + totrows.ToString() + " Records";
                    lbl_progress.Refresh();
                    cls_Error.ErrorMrssageBox("TRTSS", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                    calculat_OT();
                }
                else
                {
                    cls_Error.ErrorMrssageBox("TRSU", "Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, this._Trnxn.TrnxnError);
                }
                btn_exit.Enabled = true;
            }
            else
            { MessageBox.Show("No confirmed records found for processing"); }
            btn_process.Enabled = true;

        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            
        }

        private void Frm_process_attendance_records_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (backgroundWorker1.IsBusy)
            {
                e.Cancel = true;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            
        }


    }
}