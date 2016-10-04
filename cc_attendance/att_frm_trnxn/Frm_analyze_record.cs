using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib.Classes;
using cc_attendance.att_cls_trnxn;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using SSLib.Utilities;
using SSLib;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_analyze_record : Form
    {
        private Cls_Att_Rec_Transit obj_attrec_tran;
        string sql = "";
        private DBTransaction mdb_tr = new DBTransaction(LogIn.HR_Connection);
        public Frm_analyze_record()
        {
            InitializeComponent();
            obj_attrec_tran = new Cls_Att_Rec_Transit();
            obj_attrec_tran._DBTrnxn = new SSLib.DBTransaction(LogIn.HR_Connection);
            lbl_des.Text = "This operation analyses the downloaded data from the machine\n"
                      + "and generates a report which indicates any abnormalities\n"
                       +"encountered";
            lbl_progress.Text = "";
        }
        private void btn_analize_Click(object sender, EventArgs e)
        {
            btn_exit.Enabled = false;
            sql = "select record_seq from t00_01attendance_raw_data where confirmed='0'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int totrows = dt.Rows.Count;
            prg_bar.Maximum = totrows;
            if (dt.Rows.Count > 0)
            {
                int i = 1;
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
                lbl_progress.Refresh();

            }
            else { MessageBox.Show("No new records found for analysing\nClick to view report"); }
            btn_exit.Enabled = true;
            sql="SELECT dbo.t00_01attendance_transit.emp_id, dbo.t00_01attendance_transit.clock_in_date, dbo.t00_01attendance_transit.clock_in_time,"+ 
                      "dbo.t00_01attendance_transit.clock_out_date, dbo.t00_01attendance_transit.clock_out_time, dbo.t00_01attendance_transit.abnormality,"+ 
                      "dbo.t00_01attendance_transit.work_rule, dbo.t00_01attendance_transit.dept_id, dbo.m01_00employee.emp_name"+
                      " FROM dbo.t00_01attendance_transit INNER JOIN dbo.m01_00employee ON dbo.t00_01attendance_transit.emp_id = dbo.m01_00employee.emp_id";
            DataSet ds = LogIn.HR_Connection.GetDataSet(sql);            
            //ds.WriteXmlSchema("AnalizeRpt.xsd");
           // ViewReport(ds);
        }
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private void ViewReport(DataSet ds)
        {
            ReportDocument rpt = new ReportDocument();
            //rpt.Load("rpt_Analize.rpt");
            //rpt.SetDataSource(ds);
            //DirLocation.ViewREPORT(rpt, "Analized Data Report");
        }
    }
}