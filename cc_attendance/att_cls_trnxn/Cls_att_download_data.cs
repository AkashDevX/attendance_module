using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using SSLib;
using SSLib.Forms;
using SSLib.Classes;
using System.IO;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_trnxn
{
    public class Cls_att_download_data
    {
        private bool _withReadMark = true;
        private int mint_eidlen = 10;
        public DateTime Tofix;
        public bool WithReadMark
        {
            get { return _withReadMark; }
            set { _withReadMark = value; }
        }

        public Cls_att_download_data()
        {
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
            this._Path_To_Download = Cls_settings.Get_Setting("DDPFM")._Setting_Value;
            this._Path_To_Archive= Cls_settings.Get_Setting("DAP")._Setting_Value;
            mstr_rec_seq = int.Parse(Cls_settings.Get_Setting("LRSN")._Setting_Value);

            //this._Download_Id = "1_2009112492151";
        }
        #region private properties
        private string mstr_download_id = "";
        private string mstr_text_file_name = "";
        private string mstr_path_to_download = "";
        private string mstr_path_to_archive = "";
        private Cls_Attendance_record mstr_cls_att_rec = null;
        private DBTransaction mstr_trnxn = null;
        private string mstr_error_code = "";
        private string mstr_error_string = "";
        private string mstr_current_line = "";
        private cls_employee mstr_dept_id = null;
        private int mstr_rec_seq;
        private bool mdnld_multiples = false;
        #endregion

        #region Public Properties
        public string _Download_Id
        {
            set
            { mstr_download_id = value; }
            get
            { return mstr_download_id; }
        }
        public string _Text_file_Name
        {
            set
            { mstr_text_file_name = value; }
            get 
            { return mstr_text_file_name; }
        }
        public string _Path_To_Download
        {
            set
            { mstr_path_to_download = value; }
            get
            { return mstr_path_to_download; }
        }
        public string _Path_To_Archive
        {
            set
            { mstr_path_to_archive = value; }
            get
            { return mstr_path_to_archive; }
        }
        public Cls_Attendance_record _Att_rec_in_text
        {
            set
            { mstr_cls_att_rec = value; }
            get
            { return mstr_cls_att_rec; }
        }
        public DBTransaction _Trnxn
        {
            set
            { mstr_trnxn = value; }
            get
            { return mstr_trnxn; }

        }
        public string _ErrorCode
        {
            get
            { return mstr_error_code; }
        }
        public string _ErrorString
        {
            get
            { return mstr_error_string; }
        }

        public bool _DnLoadMultiples
        {
            get
            { return mdnld_multiples; }
            set
            { mdnld_multiples = value; }
        }       

#endregion

        #region Public Methods

        public bool GetDataFromTextFile()
        {
            bool getdata = false;
            int emp_id_length = Cls_settings.GetEmpIDDBLen();
            int next_pos = 0;
            /*2018 NOV KR: Mods to check the inout, 
             * if available in the downloaded file. This is available for
             * 3000TC 0 - IN, 1 - OUT, 4 OT - IN, 5 - OT out
             */
            bool mb_inoutchecked = Cls_settings.Get_Setting("INOUTMKD")._Setting_Value=="1";
            bool m_inmode = false; bool m_outmode = false; bool mbl_ignore = false;
            string[] m_inchars = Cls_settings.Get_Setting("INCHARS")._Setting_Value.Split(',');
            string[] m_outchars = Cls_settings.Get_Setting("OUTCHARS")._Setting_Value.Split(',');
            

            string m_inoutmode = "";

            string emp_id = "", clock_time = "", clock_date = "", temp_clock_time1 = "", temp_clock_time2 = ""; 
            string temp_clock_time3 = "";
            string text_path = this._Path_To_Download + this._Text_file_Name;
            
            if (File.Exists(text_path))
            {
                StreamReader st_rdr = new StreamReader(text_path, Encoding.Default);
                while((mstr_current_line=st_rdr.ReadLine())!=null)
                {
                    mbl_ignore = false;
                    if (mstr_current_line.Trim().Length > 0 && mstr_current_line.Trim().Length >=22)
                    {
                        //
                        emp_id = mstr_current_line.Substring(0, emp_id_length);next_pos = emp_id_length;
                        int tmp_yr = int.Parse("0" + mstr_current_line.Substring(next_pos, 4)); next_pos += 4; //16
                        int tmp_mon = int.Parse("0" + mstr_current_line.Substring(next_pos, 2));next_pos += 2; //18
                        int tmp_day = int.Parse("0" + mstr_current_line.Substring(next_pos, 2)); next_pos += 2; //20 
                        
                     
                        DateTime dt_dnld_date = new DateTime(tmp_yr, tmp_mon, tmp_day);
                        clock_date = dt_dnld_date.ToShortDateString();

                        temp_clock_time1 = mstr_current_line.Substring(next_pos, 2); next_pos += 2;// hr
                        temp_clock_time2 = mstr_current_line.Substring(next_pos, 2); next_pos += 2;// min
                        temp_clock_time3 = mstr_current_line.Substring(next_pos, 2); next_pos += 2;// seconds
                        clock_time = temp_clock_time1 + ":" + temp_clock_time2;
                        // inout mode
                        if (mb_inoutchecked)
                        {
                            m_inmode = false; m_outmode = false;
                            try{
                                m_inoutmode = mstr_current_line.Substring(next_pos, 1); next_pos += 1;
                                foreach (string inc in m_inchars) 
                                {
                                    if (m_inoutmode == inc) { m_inmode = true; break; }
                                }
                                if (!m_inmode)
                                {
                                    foreach (string oc in m_outchars)
                                    { if (m_inoutmode == oc) { m_outmode = true; break; } }
                                }
                            }
                            catch (Exception ex) { Console.WriteLine(ex.Message); m_inoutmode = ""; mb_inoutchecked = false; }
                        }
                        // Read Mark
                        try
                        {
                            string readMark = mstr_current_line.Substring(next_pos, 1); next_pos += 1;
                            WithReadMark = true;
                        }
                        catch (Exception ee) { Console.WriteLine(ee.Message); WithReadMark = false; }

                        // check if to be ignored
                        mbl_ignore = is_duplicate(emp_id, dt_dnld_date, clock_time);
                        if (!mbl_ignore && !mb_inoutchecked)
                        {
                            /* This is the original method
                             * In this way, the record gets inserted to the latest in without out, and its a nuicense
                             * this._Att_rec_in_text = Cls_Attendance_record.GetAttendanceWoClockout(emp_id, this._DnLoadMultiples);
                            if (this._Att_rec_in_text != null) { m_outmode = true; }
                            else { m_inmode = true; }
                             */
                            /* NOV 2018: KR
                             * check if there is an in record which is less than the max duration in this shift for this clockin.
                             * if in rec found, then out = true and update 
                             * if not found, then it is definitely an in record
                             */
                            m_inmode = false; m_outmode = false;
                            int matchingrecseq = getMatchingInrec(emp_id, dt_dnld_date, clock_time);
                            if (matchingrecseq != 0)
                            {
                                m_outmode = true;
                                update_inrecord(clock_time, dt_dnld_date, matchingrecseq);
                            }
                            else 
                            {
                                // takes the day's workruls, 
                                //if the in time for the day-hour diff between shifts > this time, then it is an out without in
                                // else this is an in record
                                if (estimated_in(emp_id, dt_dnld_date, clock_time)) { m_inmode = true; }
                                else 
                                { 
                                    // this is an out without an in
                                    InsertOutRec(emp_id, dt_dnld_date, clock_time, this._DnLoadMultiples);  
                                }
                            } 

                         }
                        if (!mbl_ignore && m_inmode)
                        {
                            //insert the record for the first time to t00_01attendance_raw_data or multi clockins
                            InsertTextData(emp_id, dt_dnld_date, clock_time, this._DnLoadMultiples);
                        }
                        if (!mbl_ignore && m_outmode && mb_inoutchecked) // if inout not checked, its already handled
                        { 
                            // getmatching in. If found, update, else insert the out
                            Console.WriteLine("outmode");
                            int matchingrecseq = getMatchingInrec(emp_id, dt_dnld_date, clock_time);
                            if (matchingrecseq != 0)
                            {
                                update_inrecord(clock_time, dt_dnld_date, matchingrecseq);
                            }
                            else { 
                                // insert outrecord
                                InsertOutRec(emp_id, dt_dnld_date, clock_time, this._DnLoadMultiples);
                                
                            }
                        }
                        #region version upto NOV 2018 - delete after 2019
                        //multiclocking
                        //this._Att_rec_in_text = Cls_Attendance_record.GetAttendanceWoClockout(emp_id, this._DnLoadMultiples);
                        //if (this._Att_rec_in_text != null)
                        //{
                        //    // update the table if the data new time is within the latest end.
                        //    // else insert the record.
                        //    int tmp_clock_mins      = int.Parse(temp_clock_time1) * 60 + int.Parse(temp_clock_time2);
                        //    DateTime tmp_out_date   = dt_dnld_date.AddMinutes((double)tmp_clock_mins);
                        //    string sql = "";
                        //    if (dt_dnld_date == this._Att_rec_in_text._ClockInDate || tmp_out_date <= this._Att_rec_in_text.latest_out_time(emp_id, this._Att_rec_in_text._ClockInDate))
                        //    {  
                        //     /*   //Edited 2018/03/16 Ruvin
                        //        Cls_settings setting=null;
                        //        setting=Cls_settings.Get_Setting("TMESPAN");
                        //        TimeSpan one = Convert.ToDateTime(dt_dnld_date.ToShortDateString() + " " + clock_time) - Tofix;
                        //        TimeSpan two = TimeSpan.Parse(setting._Setting_Value);
                        //        if (two > one)
                        //        {
                        //            clock_time = "00:00";
                        //        }
                                
                        //        //End Edit */
                                
                        //        if (this._DnLoadMultiples)
                        //        {
                        //            sql = " UPDATE t00_01_multi_clockins "
                        //                    + "SET  clock_out_time='" + clock_time + "', clock_out_date=convert(datetime,'" + dt_dnld_date.ToShortDateString() + "',102) "
                        //                    + " confirmed = '0'" // because, the next days out and prev day would have been extracted abnms
                        //                    + "WHERE row_no='" + this._Att_rec_in_text._MultiClockRow + "'";
                        //        }
                        //        else
                        //        {
                        //            sql = " UPDATE t00_01attendance_raw_data "
                        //                    + "SET  clock_out_time='" + clock_time + "', clock_out_date=convert(datetime,'" + dt_dnld_date.ToShortDateString() + "',102) "
                        //                    + ", confirmed = '0'" // because, the next days out and prev day would have been extracted abnms
                        //                   + "  WHERE record_seq='" + this._Att_rec_in_text._RecordSeq + "'";
                        //        }
                        //        Console.WriteLine(sql);
                        //        Cls_Attendance_record.UpdateAttendanceRec(sql, this._Trnxn);
                                
                        //    }
                        //    else
                        //    {

                        //        //Edited 2018/03/16 Ruvin
                        //       // Tofix = Convert.ToDateTime(dt_dnld_date.ToShortDateString() + " " + clock_time);
                        //        //End Edit
                        //        InsertTextData(emp_id, dt_dnld_date, clock_time, this._DnLoadMultiples);
                        //    }
                        //}
                        //else
                        //{
                        //    //insert the record for the first time to t00_01attendance_raw_data or multi clockins
                        //    InsertTextData(emp_id, dt_dnld_date, clock_time, this._DnLoadMultiples);
                        //}
                        //multi clocking
                        #endregion
                        this._Trnxn.executeTrnxn();
                    }
                }
                st_rdr.Close();
                getdata = true;
            }
            
            return getdata;
        }
        private bool is_duplicate(string pemp_id, DateTime ptxtdate, string ptxtouttime)
        {
            bool mdup = false;
            string sql = "DECLARE @vvv int EXEC sp_dnld_DuplicateFPS" +
                         "'" + pemp_id + "'," + "'" + ptxtdate + "'," + "'" + ptxtouttime + "',@vvv OUTPUT";
            Console.WriteLine(sql);
            string x = LogIn.HR_Connection.GetSingleValue(sql);
            if (x != null && x.Length > 0)
            {
                mdup = int.Parse(x) ==1;
            }
            return mdup; 
        }
        private  int getMatchingInrec(string pemp_id, DateTime poutdate, string pouttime)
        {
            int recseq = 0;
            string sql = "DECLARE @vvv int EXEC sp_dnld_GetMatchingIn" +
                         "'" + pemp_id + "'," + "'" + poutdate + "'," + "'" + pouttime + "',@vvv OUTPUT";
            string x = LogIn.HR_Connection.GetSingleValue(sql);
            if (x != null && x.Length > 0)
            {
                recseq = int.Parse(x);
            }
            return recseq;

        }
        private bool estimated_in(string pemp_id, DateTime poutdate, string pouttime)
        {
            bool est_in = false;
            string sql = "DECLARE @vvv int EXEC sp_dnld_VerifyINOUTmode" +
                         "'" + pemp_id + "'," + "'" + poutdate + "'," + "'" + pouttime + "',@vvv OUTPUT "+
                         " SELECT @vvv";
            string x = LogIn.HR_Connection.GetSingleValue(sql);
            if (x != null && x.Length > 0)
            {
                est_in = int.Parse(x) == 0;
            }
            return est_in;
        }

        private void update_inrecord(string pclock_time, DateTime pdt_dnld_date, int precseq)
        {
            string sql = "";
            if (this._DnLoadMultiples)
            {
                sql = " UPDATE t00_01_multi_clockins "
                        + "SET  clock_out_time='" + pclock_time + "', clock_out_date=convert(datetime,'" + pdt_dnld_date.ToShortDateString() + "',102) "
                        + " confirmed = '0'" // because, the next days out and prev day would have been extracted abnms
                        + "WHERE row_no='" + precseq + "'";
            }
            else
            {
                sql = " UPDATE t00_01attendance_raw_data "
                        + "SET  clock_out_time='" + pclock_time + "', clock_out_date=convert(datetime,'" + pdt_dnld_date.ToShortDateString() + "',102) "
                        + ", confirmed = '0'" // because, the next days out and prev day would have been extracted abnms
                       + "  WHERE record_seq='" + precseq + "'";
            }
            Console.WriteLine(sql);
            Cls_Attendance_record.UpdateAttendanceRec(sql, this._Trnxn);

        }

        public void Archive_text_file()
        {
            if (!File.Exists(this._Path_To_Archive + this._Text_file_Name))
            {
                try
                {
                    File.Move(this._Path_To_Download + this._Text_file_Name, this._Path_To_Archive + this._Text_file_Name);
                }
                catch (FileNotFoundException fnfex)
                {
                    throw fnfex;
                }
            }
            else
            {
                
                string[] txtf = this._Text_file_Name.Split('.');
                DateTime dt = DateTime.Now;
                string dt_ext = dt.Year.ToString().Substring(2,2) + dt.Month.ToString().PadLeft(2, '0') + dt.Day.ToString().PadLeft(2, '0');
                dt_ext += dt.Hour.ToString().PadLeft(2,'0') + dt.Minute.ToString().PadLeft(2,'0') + dt.Second.ToString().PadLeft(2,'0');
                
                string bkup_file = this._Path_To_Archive + txtf[0] + "_" +dt_ext+ "." + txtf[1];
                File.Replace(this._Path_To_Download + this._Text_file_Name, this._Path_To_Archive + this._Text_file_Name, bkup_file);
            }
        }
        public void Delete_previous_downloads()
        {
            //multiclocking
            string sql = "";
            if (this._DnLoadMultiples)
            {
                sql = "DELETE FROM t00_01_multi_clockins "
                        + "WHERE downl_id='" + this._Download_Id + "'";
            }
            else
            {
                sql = "DELETE FROM t00_01attendance_raw_data "
                        + "WHERE downl_id='" + this._Download_Id + "'";
            }
            //multiclocking
            this._Trnxn.addSqlstmt(sql);
            sql = "DELETE FROM t00_01attendance_transit WHERE downl_id='" + this._Download_Id + "'";
            this._Trnxn.addSqlstmt(sql);
            this._Trnxn.executeTrnxn();
        }
        public bool downloads_processed()
        {
            string sql = "";
            if (this._DnLoadMultiples)
            {
                sql = "SELECT * FROM t00_01_multi_clockins WHERE confirmed IN ('2','3','1') AND downl_id='" + this._Download_Id + "'";
            }
            else
            {
                sql = "SELECT * FROM t00_01attendance_raw_data WHERE confirmed IN ('3','2','1') AND downl_id='" + this._Download_Id + "'";
            }
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            return dt.Rows.Count > 0;
        }

        public void finalise_multi_clockins()
        {
            //for multiclockings
        }

        
        #endregion

        #region Private Methods
        private void InsertTextData(string pempid, DateTime pclkdate, string pclktime, bool mltClkns)//multiclocking
        {
            //int yy = int.Parse(pclkdate.Substring(0, 4));
            //int mm = int.Parse(pclkdate.Substring(4, 2));
            //int dd = int.Parse(pclkdate.Substring(6, 2));
            this._Att_rec_in_text = null;
            this._Att_rec_in_text = new Cls_Attendance_record();
            this._Att_rec_in_text._ClockInDate = pclkdate;
            this._Att_rec_in_text._ClockInTime = pclktime;
            this._Att_rec_in_text._ClockOutTime = "00:00";
            this._Att_rec_in_text._ConfirmState = '0';
            this._Att_rec_in_text._ClockOutDate = pclkdate;

            mstr_dept_id = cls_employee.Get_EmployeeByID(pempid);
            if (mstr_dept_id!=null)
            {this._Att_rec_in_text._DepartmentID = mstr_dept_id._Department;}
            else
            { this._Att_rec_in_text._DepartmentID = "";}
            this._Att_rec_in_text._DownloadId = this._Download_Id;
            this._Att_rec_in_text._EmployeeID = pempid;
            this._Att_rec_in_text._Dbtrnx = this._Trnxn;
            this._Att_rec_in_text.Insert(true, mltClkns,1);//multiclockins
        }
        private void InsertOutRec(string pempid, DateTime pclkdate, string pclktime, bool mltClkns)
        {
            this._Att_rec_in_text = null;
            this._Att_rec_in_text = new Cls_Attendance_record();
            this._Att_rec_in_text._ClockInDate = pclkdate;
            this._Att_rec_in_text._ClockInTime = "00:00";
            this._Att_rec_in_text._ClockOutTime = pclktime ;
            this._Att_rec_in_text._ConfirmState = '0';
            this._Att_rec_in_text._ClockOutDate = pclkdate;

            mstr_dept_id = cls_employee.Get_EmployeeByID(pempid);
            if (mstr_dept_id != null)
            { this._Att_rec_in_text._DepartmentID = mstr_dept_id._Department; }
            else
            { this._Att_rec_in_text._DepartmentID = ""; }
            this._Att_rec_in_text._DownloadId = this._Download_Id;
            this._Att_rec_in_text._EmployeeID = pempid;
            this._Att_rec_in_text._Dbtrnx = this._Trnxn;
            this._Att_rec_in_text.Insert(true, mltClkns, 1);//multiclockins

        }
        #endregion
    }
}
