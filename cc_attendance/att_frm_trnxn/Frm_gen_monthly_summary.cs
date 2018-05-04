using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using cc_attendance;
using SSLib.Classes;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_gen_monthly_summary : Form
    {
        public Frm_gen_monthly_summary()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
            lbl_des.Text = "This operation summarises the monthly\n"
           + "attendance data including OT & DOT hours of employees \nfor the month selected";
            lbl_progress.Text = "";
           // backgroundWorker1.WorkerReportsProgress = true;
           // backgroundWorker1.ProgressChanged += new ProgressChangedEventHandler(backgroundWorker1_ProgressChanged);
            
        }

        #region Private Variables
        private DBTransaction mstr_trnxn;
        private string sql = "";
        string yymm;
        #endregion

        #region Properties
        private DBTransaction _Trnxn
        {
            get
            { return mstr_trnxn; }
        }
        #endregion

        private void btn_generate_Click(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();

            /*
            UnlockControls(false); bool  success= false;
            int month_no = DateTime.Parse(dtp_month.Text).Month;
            yymm =   dtp_month.Value.Year.ToString()+dtp_month.Value.Month.ToString().PadLeft(2,'0');
            try
            {
                sql = "SELECT pro.emp_id, count(pro.present)AS no_of_days_worked,"
                    + " SUM(pro.hrs_worked)AS hrs_worked_mon, "
                    + " SUM(pro.ot_hrs) as ot_hrs_mon, "
                    + " SUM(pro.dot_hrs) as dot_hrs_mon, "
                    + " SUM(pro.late_hrs) as late_hrs_mon, "
                    + " SUM(pro.remb_hrs) as reimb_hrs_mon, "
                    + " SUM(pro.nopay_hrs) as nopay_hrs_mon, "
                  //  + " pro.dept_id,"
                    + " isnull(emp.paye,0) AS paye,isnull(emp.current_salary,0) AS basic_salary, isnull(emp.daily_rate,0) as daily_rate "
                    + " FROM t03_01_processed_clock_in as pro join dbo.m01_00employee emp on  pro.emp_id=emp.emp_id"
                    + " WHERE  MONTH(att_date)='" + dtp_month.Value.Month + "' "
                    + " AND YEAR(att_date)='" + dtp_month.Value.Year + "' "
                  //  + " GROUP BY pro.emp_id,pro.dept_id,emp.paye,emp.current_salary,emp.daily_rate"
                     + " GROUP BY pro.emp_id,emp.paye,emp.current_salary,emp.daily_rate"
                   + " ORDER BY pro.emp_id";
                Console.WriteLine(sql);
                DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    int totrows = dt.Rows.Count;
                    prg_bar.Maximum = totrows;
                    int i = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        lbl_progress.Text = "Processing..." + i.ToString() + " of " + totrows.ToString() + " Records";
                        lbl_progress.Refresh();
                        InsertToSummary(row);
                        update_as_processed(row["emp_id"].ToString()); // so that the processed clockins will not be allowed to modify
                        prg_bar.PerformStep();
                        i++;
                    }
                    string msql = "UPDATE t03_02monthly_attendance_details   " +
                                  " SET desig_id = emp.desig_id, cat_id = emp.cat_id, " +
                                  " prmState = emp.prmState, dept_id = emp.dept_id " +
                                  " FROM t03_02monthly_attendance_details newtb, m01_00employee emp  " +
                                  " WHERE emp.emp_id = newtb.emp_id " +
                                  " AND  newtb.yymm = '" + yymm + "'";
                    this._Trnxn.addSqlstmt(msql);
                    success = this._Trnxn.executeTrnxn();
                    if (success)
                    {
                        i--;
                        lbl_progress.Text = "Processed " + i.ToString() + " of " + totrows.ToString() + " Records";
                        lbl_progress.Refresh();
                        cls_Error.ErrorMrssageBox("PRSU", "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                    }
                    else
                    {
                        cls_Error.ErrorMrssageBox("PRUS", "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, _Trnxn.TrnxnError);

                    }
                }
            }
            catch (Exception ex)
            {
                cls_Error.ErrorMrssageBox("TRSU", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, ex.Message); 

            }

            UnlockControls(true);  */
        
        }

        #region Methods

        private void InsertToSummary(DataRow row)
        {
            sql = "SELECT * FROM t03_02monthly_attendance_details WHERE emp_id='"+row["emp_id"].ToString()
                + "' AND yymm='" + yymm + "'  ";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            if (dt.Rows.Count == 0)
            {
                sql = "INSERT INTO t03_02monthly_attendance_details(emp_id,yymm,hrs_worked_mon,"
                    + " no_of_days_worked,nopay_hrs_mon,ot_hrs_mon,dot_hrs_mon, late_hrs_mon, "
                   // + "  dept_id,paye,basic_salary,daily_rate,total_allowances, total_deductions) "
                    + "  paye,basic_salary,daily_rate,total_allowances, total_deductions) "
                    + " VALUES('" + row["emp_id"].ToString() + "','" + yymm + "',"
                    + Decimal.Parse("0" + row["hrs_worked_mon"].ToString()) + ","
                    + Decimal.Parse("0" + row["no_of_days_worked"].ToString()) + ","
                    + Decimal.Parse("0" + row["nopay_hrs_mon"].ToString()) + ","
                    + Decimal.Parse("0" + row["ot_hrs_mon"].ToString()) + ","
                    + Decimal.Parse("0" + row["dot_hrs_mon"].ToString()) + ","
                     + Decimal.Parse("0" + row["late_hrs_mon"].ToString()) + ","
                   //+ Decimal.Parse("0" + row["late_hrs_mon"].ToString()) + ",'"
                   // + row["dept_id"].ToString() + "',"
                    + Decimal.Parse("0" + row["paye"].ToString()) + ","
                    + Decimal.Parse("0" + row["basic_salary"].ToString()) + ","
                    + Decimal.Parse("0" + row["daily_rate"].ToString()) + ", "
                    +get_total_allowances(row["emp_id"].ToString(), yymm)+ ", "
                    +get_total_deductions(row["emp_id"].ToString(), yymm) + ") ";
            }
            else //
            {
               sql="UPDATE t03_02monthly_attendance_details SET"
                   + " hrs_worked_mon =" + Decimal.Parse("0" + row["hrs_worked_mon"].ToString()) + ","
                   + " no_of_days_worked=" + Decimal.Parse("0" + row["no_of_days_worked"].ToString()) + ","
                   + " nopay_hrs_mon=" + Decimal.Parse("0" + row["nopay_hrs_mon"].ToString()) + "," //0,
                   + " ot_hrs_mon=" + Decimal.Parse("0" + row["ot_hrs_mon"].ToString()) + ","
                   + " dot_hrs_mon=" + Decimal.Parse("0" + row["dot_hrs_mon"].ToString()) + ","
                   + " late_hrs_mon=" + Decimal.Parse("0" + row["late_hrs_mon"].ToString()) + ","
                   //+ " dept_id='" + row["dept_id"].ToString() + "',"
                   + " paye=" + Decimal.Parse("0" + row["paye"].ToString()) + ","
                   + " basic_salary=" + Decimal.Parse("0" + row["basic_salary"].ToString()) + ","
                   + " daily_rate="+ Decimal.Parse("0" + row["daily_rate"].ToString()) +","
                   + " total_allowances="+get_total_allowances(row["emp_id"].ToString(), yymm) + ", "
                   + " total_deductions=" + get_total_deductions(row["emp_id"].ToString(), yymm) + ""

                   +" WHERE emp_id='" + row["emp_id"].ToString()+ "' AND yymm='" + yymm + "'  ";
           }
           Console.WriteLine(sql);
           this._Trnxn.addSqlstmt(sql);
       }
        private void update_as_processed(string emp_id)
        {
            string sql = "UPDATE t03_01_processed_clock_in SET calc_done='1' WHERE " +
                        " YEAR(att_date)='" + dtp_month.Value.Year + "' " +
                        " AND MONTH(att_date)='" + dtp_month.Value.Month + "' AND emp_id='" + emp_id + "'";
            this._Trnxn.addSqlstmt(sql);
            string yymm = dtp_month.Value.Year.ToString().PadLeft(4,'0')+dtp_month.Value.Month.ToString().PadLeft(2,'0');
            sql = "UPDATE t04_01monthly_pyrl SET confirmed = '0' WHERE yymm ='" + yymm + "' AND emp_id = '"+emp_id+"'";
            this._Trnxn.addSqlstmt(sql);
        }
        private decimal get_total_allowances(string empid, string yymm)
        {
            return 0;
        }
        private decimal get_total_deductions(string empid, string yymm)
        {
            return 0;
        }
        private void UnlockControls(bool unlock)
        {
            btn_exit.Enabled = unlock;
        }
        #endregion

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            UnlockControls(true);
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            UnlockControls(false); bool success = false;
            int month_no = DateTime.Parse(dtp_month.Text).Month;
            yymm = dtp_month.Value.Year.ToString() + dtp_month.Value.Month.ToString().PadLeft(2, '0');
            try
            {
                sql = "SELECT pro.emp_id, count(pro.present)AS no_of_days_worked,"
                    + " SUM(pro.hrs_worked)AS hrs_worked_mon, "
                    + " SUM(pro.ot_hrs) as ot_hrs_mon, "
                    + " SUM(pro.dot_hrs) as dot_hrs_mon, "
                    + " SUM(pro.late_hrs) as late_hrs_mon, "
                    + " SUM(pro.remb_hrs) as reimb_hrs_mon, "
                    + " SUM(pro.nopay_hrs) as nopay_hrs_mon, "
                    //  + " pro.dept_id,"
                    + " isnull(emp.paye,0) AS paye,isnull(emp.current_salary,0) AS basic_salary, isnull(emp.daily_rate,0) as daily_rate "
                    + " FROM t03_01_processed_clock_in as pro join dbo.m01_00employee emp on  pro.emp_id=emp.emp_id"
                    + " WHERE  MONTH(att_date)='" + dtp_month.Value.Month + "' "
                    + " AND YEAR(att_date)='" + dtp_month.Value.Year + "' "
                    //  + " GROUP BY pro.emp_id,pro.dept_id,emp.paye,emp.current_salary,emp.daily_rate"
                     + " GROUP BY pro.emp_id,emp.paye,emp.current_salary,emp.daily_rate"
                   + " ORDER BY pro.emp_id";
                Console.WriteLine(sql);
                DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    int totrows = dt.Rows.Count;
                    prg_bar.Maximum = totrows;
                    int i = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        lbl_progress.Text = "Processing..." + i.ToString() + " of " + totrows.ToString() + " Records";
                        lbl_progress.Refresh();
                        InsertToSummary(row);
                        update_as_processed(row["emp_id"].ToString()); // so that the processed clockins will not be allowed to modify
                        prg_bar.PerformStep();
                        i++;
                    }
                    string msql = "UPDATE t03_02monthly_attendance_details   " +
                                  " SET desig_id = emp.desig_id, cat_id = emp.cat_id, " +
                                  " prmState = emp.prmState, dept_id = emp.dept_id " +
                                  " FROM t03_02monthly_attendance_details newtb, m01_00employee emp  " +
                                  " WHERE emp.emp_id = newtb.emp_id " +
                                  " AND  newtb.yymm = '" + yymm + "'";
                    this._Trnxn.addSqlstmt(msql);
                    success = this._Trnxn.executeTrnxn();
                    if (success)
                    {
                        i--;
                        lbl_progress.Text = "Processed " + i.ToString() + " of " + totrows.ToString() + " Records";
                        lbl_progress.Refresh();
                        cls_Error.ErrorMrssageBox("PRSU", "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                    }
                    else
                    {
                        cls_Error.ErrorMrssageBox("PRUS", "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, _Trnxn.TrnxnError);

                    }
                }
            }
            catch (Exception ex)
            {
                cls_Error.ErrorMrssageBox("TRSU", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, ex.Message);

            }

            UnlockControls(true);
        }

        private void Frm_gen_monthly_summary_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
        }
    }
}