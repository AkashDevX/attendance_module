using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
//using cc_attendance.att_frm_reports;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using cc_attendance.att_cls_trnxn;
using SSLib.Utilities;
using SSLib;
using SSLib.Classes;


namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_analyse_dnlds : frm_report_master
    {
        private Cls_Att_Rec_Transit obj_attrec_tran;
        string sql = "";
        private DBTransaction mdb_tr = new DBTransaction(LogIn.HR_Connection);
        public frm_analyse_dnlds()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            obj_attrec_tran = new Cls_Att_Rec_Transit();
            obj_attrec_tran._DBTrnxn = new SSLib.DBTransaction(LogIn.HR_Connection);
            lbl_des.Text = "This operation analyses the downloaded data from the machine\n"
                      + "and generates a report which indicates any abnormalities\n"
                       + "encountered";
            lbl_progress.Text = "";
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += new ProgressChangedEventHandler(backgroundWorker1_ProgressChanged);
        }
        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            //set_parameters();
            btn_exit.Enabled = false;
            sql = "select record_seq from t00_01attendance_raw_data where confirmed='0'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            LogIn.HR_Connection.MyConnection.Close();
            int totrows = dt.Rows.Count;
            prg_bar.Maximum = totrows;
            prg_bar.Step = 1;
            prg_bar.Value = 0;
            if (dt.Rows.Count > 0)
            {

                Console.WriteLine(prg_bar.Maximum);
              /*  int i = 1;
                foreach (DataRow dr in dt.Rows)
                {
                    lbl_progress.Text = "Processing..." + i.ToString() + " of " + totrows.ToString() + " Records";
                    lbl_progress.Refresh();
                    int rec_seq = int.Parse(dr["record_seq"].ToString());
                    obj_attrec_tran._RowRecord = Cls_Attendance_record.GetAttendanceRec(rec_seq);
                    obj_attrec_tran._RowRecord._Dbtrnx = mdb_tr;
                    obj_attrec_tran.Analyse();
                    obj_attrec_tran.deleteTransitRec(obj_attrec_tran._DBTrnxn);
                    obj_attrec_tran._DBTrnxn.executeTrnxn();
                    obj_attrec_tran.insert();
                    obj_attrec_tran._DBTrnxn.executeTrnxn();
                    obj_attrec_tran._RowRecord.SetTopending();
                    obj_attrec_tran._RowRecord._Dbtrnx.executeTrnxn();
                    prg_bar.PerformStep();
                    i++;
                }
                i--;
                lbl_progress.Text = "Processed " + i.ToString() + " of " + totrows.ToString() + " Records";
                lbl_progress.Refresh();*/
                
                backgroundWorker1.RunWorkerAsync();
                //threadSleep();
                

            }
            else { MessageBox.Show("No new records found for analysing\nClick to view report");
            btn_exit.Enabled = true;
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            }

            btn_vwreport.Enabled = true;
            
        }
       
        protected override string get_sql()
        {
            string sql = "SELECT transit.emp_id, transit.clock_in_date, transit.clock_in_time," +
                      " transit.clock_out_date, transit.clock_out_time, transit.abnormality," +
                      " transit.work_rule, transit.dept_id, emp.emp_name," +
                      " abn.ab_description, abn.ab_resolvord" +
                      " FROM t00_01attendance_transit transit INNER JOIN m01_00employee emp ON transit.emp_id = emp.emp_id " +
                      " INNER JOIN s03_abnormalities abn ON abn.ab_code= transit.abnormality" +
                      " ORDER BY emp.emp_id, transit.clock_in_date";
                      //" ORDER by abn.ab_resolvord, transit.abnormality, emp.emp_id, transit.clock_in_date";
            Console.WriteLine(sql);
            return sql;
        }

        private void frm_analyse_dnlds_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            set_parameters();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            btn_vwreport.Enabled = false;
            btn_reset.Enabled = false;
            sql = "select record_seq from t00_01attendance_raw_data where confirmed='0'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int totrows = dt.Rows.Count;
            prg_bar.Value = 0;
            prg_bar.Step = 1;
            prg_bar.Maximum = totrows;
           
            int i = 1;
            foreach (DataRow dr in dt.Rows)
            {
                lbl_progress.Text = "Processing..." + i.ToString() + " of " + totrows.ToString() + " Records";
               // lbl_progress.Refresh();
                int rec_seq = int.Parse(dr["record_seq"].ToString());
                obj_attrec_tran._RowRecord = Cls_Attendance_record.GetAttendanceRec(rec_seq);
                obj_attrec_tran._RowRecord._Dbtrnx = mdb_tr;
                obj_attrec_tran.Analyse();
                obj_attrec_tran.deleteTransitRec(obj_attrec_tran._DBTrnxn);
                obj_attrec_tran._DBTrnxn.executeTrnxn();
                obj_attrec_tran.insert();
                obj_attrec_tran._DBTrnxn.executeTrnxn();
                obj_attrec_tran._RowRecord.SetTopending();
                obj_attrec_tran._RowRecord._Dbtrnx.executeTrnxn();
                //prg_bar.PerformStep();
                this.backgroundWorker1.ReportProgress(1);
                i++;
            }
            i--;
            lbl_progress.Text = "Processed " + i.ToString() + " of " + totrows.ToString() + " Records";
            lbl_progress.Refresh();
            btn_vwreport.Enabled = false;

            /*
            btn_exit.Enabled = true;
            btn_reset.Enabled = true;
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
             */

        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            prg_bar.PerformStep();
        }

        private void frm_analyse_dnlds_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (backgroundWorker1.IsBusy)
            {
                e.Cancel = true;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btn_exit.Enabled = true;
            btn_reset.Enabled = true;
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
        }

       

     

       
    }
}