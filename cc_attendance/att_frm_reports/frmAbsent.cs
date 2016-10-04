using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using SSLib.Utilities;
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;
using System.IO;
using System.Configuration;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;

namespace cc_attendance.att_frm_reports
{
    public partial class frmAbsent : frm_report_master
    {
        
        private DataSet ds_attndnce = new DataSet();
        private bool _datesprocess = false;

        public frmAbsent()
        {
            InitializeComponent();
            init();
            
        }
        
        protected override void init()
        {
            this.MaximizeBox = false;
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today.AddDays(1);
            LoadEmployee();
        }
        private bool isLeapyear(int _Year)
        {
            bool _isleap;
            if (((_Year % 4) == 0) && ((_Year % 100) != 0) || ((_Year % 400) == 0))
            {
                _isleap = true;
            }
            else
            {
                _isleap = false;
            }
            return _isleap;
        }

        private int returnDaysofMonth(int _month,bool _IsLeapYear)
        {
            int _days=0;

            if (_month < 13)
            {
                if (_IsLeapYear)
                {
                    if (_month == 1 || _month == 3 || _month == 5 || _month == 7 || _month == 8 || _month == 10 || _month == 12)
                    {
                        _days = 31;
                    }
                    else if (_month == 2)
                    {
                        _days = 29;
                    }
                    else
                    {
                        _days = 30;
                    }
                }
                else
                {
                    if (_month == 1 || _month == 3 || _month == 5 || _month == 7 || _month == 8 || _month == 10 || _month == 12)
                    {
                        _days = 31;
                    }
                    else if (_month == 2)
                    {
                        _days = 28;
                    }
                    else
                    {
                        _days = 30;
                    }
                }
            }
            

            return _days;
        }

        private void ClearText()
        {
            txtAbseDys.Text = "";
            txtAttendDys.Text = "";
            txtholidays.Text = "";
            txtmonth.Text = "";
            txtNumDys.Text = "";
            txt_lvdays.Text = "";
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            lstBx_lvdays.Items.Clear();
        }

        private void set_absentDays()
        {
             #region whole Method           

            ClearText();
            _datesprocess = false;
            DateTime pRange1=dateTimePicker1.Value;
            DateTime pRange2 =dateTimePicker2.Value;
             
            if (pRange1 < pRange2 && cmbEmp.SelectedIndex > -1)//if (dateTimePicker1.Value < dateTimePicker2.Value && cmbEmp.SelectedIndex > -1)
            {
                string pEmpId = ((cls_employee)cmbEmp.SelectedItem)._Code;
                if ("" == pEmpId)
                {
                    MessageBox.Show("Employee ID is empty");
                }
                else
                {

                    _datesprocess = true;
                    ds_attndnce.Tables.Clear();
                    ds_attndnce.Tables.Add("dt_atn");
                    ds_attndnce.Tables["dt_atn"].Columns.Add("day", typeof(string));
                   

                    #region Date Manipulation

                    DateTime _dt1, _dt2;
                    _dt1 = pRange1;
                    _dt2 = pRange2;
                    int _month = _dt1.Month;
                    int _daysofmonth = returnDaysofMonth(_month, isLeapyear(_dt1.Year));

                    TimeSpan _dtSpan = _dt2.Subtract(_dt1);
                    int _dateDiffer = _dtSpan.Days;
                    txtNumDys.Text = (_dateDiffer + 1).ToString();

                    #endregion

                    #region Set Month
                    switch (_month)
                    {
                        case 1:
                            txtmonth.Text = "January";
                            break;
                        case 2:
                            txtmonth.Text = "February";
                            break;
                        case 3:
                            txtmonth.Text = "March";
                            break;
                        case 4:
                            txtmonth.Text = "April";
                            break;

                        case 5:
                            txtmonth.Text = "May";
                            break;
                        case 6:
                            txtmonth.Text = "June";
                            break;
                        case 7:
                            txtmonth.Text = "July";
                            break;
                        case 8:
                            txtmonth.Text = "August";
                            break;
                        case 9:
                            txtmonth.Text = "September";
                            break;
                        case 10:
                            txtmonth.Text = "Octomber";
                            break;
                        case 11:
                            txtmonth.Text = "November";
                            break;
                        case 12:
                            txtmonth.Text = "December";
                            break;
                    }

                    #endregion

                    #region getAbsentDate - Main

                    int _countStartDate = _dt1.Day;
                    int _attCount = 0, _absCount = 0, _holidCount = 0, _lveCount = 0;
                    int _increment = 0;
                    DateTime _chkDates = _dt1.Date;

                    #region check If Date Differnce is Less than

                    if (_dateDiffer >= 0)
                    {
                        #region Starting Loop
                        int ds_row = 0;
                        int ds_r = 0;
                        while (_increment <= _dateDiffer)
                        {
                            #region new stand

                            string _spHoliday = "EXEC sp_chk_holiday '" + _chkDates + "'";
                            Console.WriteLine(_spHoliday);
                            int _holiday = int.Parse("0" + LogIn.HR_Connection.GetSingleValue(_spHoliday));

                            string _sqlstmnt = "SELECT * FROM t00_01attendance_raw_data " +
                                               "WHERE clock_in_date=CONVERT(DATETIME,'" + _chkDates + "',102) and emp_id='" + pEmpId + "'" +
                                               " and clock_in_date between CONVERT(DATETIME,'" + _dt1 + "',102)" +
                                               "and CONVERT(DATETIME,'" + _dt2 + "',102)";

                            Console.WriteLine(_sqlstmnt);
                            DataRow _dr = LogIn.HR_Connection.GetSingleRow(_sqlstmnt);

                            if (_dr != null) //add Clock in dates to list Box2 - clockin days
                            {
                                listBox2.Items.Add(_chkDates.ToLongDateString());
                                _attCount++;
                            }
                            else if (_dr == null && 0 == _holiday)//add Absent Days(Clock in dates) to list Box1
                            {
                                // check if employee had gone on leave, if a record not found, add to abset ndays, else to holiday list box
                                string sql = "SELECT * FROM t05_leaveTaken WHERE lvDate='" + _chkDates + "'";
                                DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
                                if (dr != null)
                                {
                                    lstBx_lvdays.Items.Add(_chkDates.ToLongDateString());
                                    _lveCount++;
                                }
                                if (dr == null)
                                {
                                    ds_attndnce.Tables["dt_atn"].Rows.Add(ds_attndnce.Tables["dt_atn"].NewRow());
                                    ds_attndnce.Tables["dt_atn"].Rows[ds_row]["day"] = _chkDates.ToLongDateString();
                                    ds_row++;
                                    listBox1.Items.Add(_chkDates.ToLongDateString());
                                    _absCount++;

                                }
                            }
                            else //add holidays to list Box3
                            {
                                listBox3.Items.Add(_chkDates.ToLongDateString());
                                _holidCount++;
                            }

                            #endregion
                            _chkDates = _chkDates.AddDays(1);
                            _increment++;
                            _countStartDate++;

                        }

                        txtAttendDys.Text = _attCount.ToString();
                        txtAbseDys.Text = _absCount.ToString();
                        txtholidays.Text = _holidCount.ToString();
                        txt_lvdays.Text = _lveCount.ToString();
                        #endregion
                    }
                    else
                    {
                        MessageBox.Show("Date Duration is minus");
                    }

                    #endregion

                    #endregion 

                }

            }
            else
            {
                MessageBox.Show("Date Duration is invalid.\nData Selection Error", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
             
            }
            #endregion
         
        }

       

        private void LoadEmployee()
        {
            cmbEmp.Items.Clear();
            cmbEmp.Items.AddRange(cls_employee.Get_AllEmployees());
            cmbEmp.DisplayMember = "_Description";
            cmbEmp.ValueMember = "_Code";
            cmbEmp.SelectedIndex = -1;
        
        }
        protected override void btn_reset_Click(object sender, EventArgs e)
        {
            base.btn_reset_Click(sender, e);
            ClearText();
            cmbEmp.SelectedIndex = -1;
        }
        protected override string get_sql()
        {
            base.get_sql();
            DateTime _dt1, _dt2;
            _dt1 = dateTimePicker1.Value;
            _dt2 = dateTimePicker2.Value;                       
            int _daysofmonth = returnDaysofMonth(_dt1.Month, isLeapyear(_dt1.Year));

            string _sqlm2 = "SELECT distinct * from t00_01attendance_raw_data WHERE emp_id='" + ((cls_employee)cmbEmp.SelectedItem)._Code + "' " +
                       "and clock_in_date between CONVERT(DATETIME,'" + dateTimePicker1.Value + "',102)and CONVERT(DATETIME,'" + dateTimePicker2.Value + "',102)";
            Console.WriteLine(_sqlm2);
            DataTable _dtbl = LogIn.HR_Connection.GetDataTable(_sqlm2);          

            int _count = 0;

            foreach (DataRow _dtr in _dtbl.Rows)
            {               
                DateTime _clockIndate = DateTime.Parse(_dtr["clock_in_date"].ToString());
                Console.WriteLine("the Read Date is " + _clockIndate.ToShortDateString());              
                _count++;         
            }

            return _sqlm2;
        } //this method is nt calling

        private void frmAbsent_Load(object sender, EventArgs e)
        {
            ClearText();
            set_parameters();
            _datesprocess = false;
        }
        
        private void set_report_paras()
        {
            Report_doc.SetParameterValue("emploeeName", ((cls_employee)cmbEmp.SelectedItem)._Description);
            Report_doc.SetParameterValue("NumDysMonth", txtNumDys.Text.ToString());
            Report_doc.SetParameterValue("NumworkDys", txtAttendDys.Text.ToString());
            Report_doc.SetParameterValue("NumAbsDys", txtAbseDys.Text.ToString());
            Report_doc.SetParameterValue("NumLveDys", txt_lvdays.Text.ToString());
            Report_doc.SetParameterValue("NumHolDys", txtholidays.Text.ToString());
            Report_doc.SetParameterValue("empId", ((cls_employee)cmbEmp.SelectedItem)._Code);
            Report_doc.SetParameterValue("timeDurrangeOne", dateTimePicker1.Value.ToLongDateString());
            Report_doc.SetParameterValue("timeDurrangetwo", dateTimePicker2.Value.ToLongDateString());
        }

        protected override bool Valid_selection(out string error_code, out string error_string)
        {
            error_code = "";
            error_string = "";
            if (!_datesprocess)
            {
                error_code = "";
                error_string = "Invalid Selection.";
            }
            else
            { }
            return _datesprocess;

        }

        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
           string error_code = ""; string error_string = "";

            if (Valid_selection(out error_code, out error_string))
            { 
                Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();

                btn_vwreport.Enabled = false;
                if (Valid_selection(out error_code, out error_string))
                {
                    create_xml(ds_attndnce);
                    try
                    {
                        Report_doc.Load(Report_name);
                        Report_doc.SetDataSource(ds_attndnce);
                        DirLocation.ViewREPORT(Report_doc, this.Text);
                        if (Report_doc.IsLoaded)
                        {
                            set_report_paras();
                        }
                    }
                    catch (Exception exc) { MessageBox.Show(exc.Message, "Report Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    btn_vwreport.Enabled = true;
                }
                else
                {
                    cls_Error.ErrorMrssageBox(error_code, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, error_string);
                }
            }
            else
            {
                cls_Error.ErrorMrssageBox(error_code, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, error_string);
            }
        }     

       

        private void dateTimePicker2_Leave(object sender, EventArgs e)
        {
            if (cmbEmp.SelectedIndex != -1)
            { set_absentDays(); }
        }

        private void dateTimePicker1_Leave(object sender, EventArgs e)
        {
            dateTimePicker2.Value = dateTimePicker1.Value.AddMonths(1);
            dateTimePicker2.Value = dateTimePicker2.Value.AddDays(-1);// this will give the exact month end
            if (cmbEmp.SelectedIndex != -1)
            { set_absentDays(); }
        }

        private void cmbEmp_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbEmp.SelectedIndex != -1)
            { set_absentDays(); }
        }   
       
    }
}