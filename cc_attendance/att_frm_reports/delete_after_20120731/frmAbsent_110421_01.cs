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
        string _lst = "";

        public frmAbsent()
        {
            InitializeComponent();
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
        }

        private void cmdFind_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();

            ClearText();

            if (dateTimePicker1.Value < dateTimePicker2.Value && cmbEmp.SelectedIndex > -1)
            {

                #region Date Manipulation

                DateTime _dt1, _dt2;
                _dt1 = dateTimePicker1.Value;
                _dt2 = dateTimePicker2.Value;
                string _empId = ((cls_employee)cmbEmp.SelectedItem)._Code;
                int _month = _dt1.Month;
                int _daysofmonth = returnDaysofMonth(_month, isLeapyear(_dt1.Year));

                TimeSpan _dtSpan = _dt2.Subtract(_dt1);
                int _dateDiffer = _dtSpan.Days;
                txtNumDys.Text = _dateDiffer.ToString();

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
                int _attCount = 0, _absCount = 0,_holidCount=0;
                int _increment = 0;
                DateTime _chkDates = _dt1.Date;

                #region check If Date Differnce is 0

                if (_dateDiffer >= 0)
                {
                    #region Starting Loop

                    while (_increment <= _dateDiffer)
                    {
                        #region new stand

                        string _spHoliday = "EXEC sp_chk_holiday '" + _chkDates + "'";
                        Console.WriteLine(_spHoliday);
                        int _holiday = int.Parse("0"+LogIn.HR_Connection.GetSingleValue(_spHoliday));

                        string _sqlstmnt = "SELECT * FROM t00_01attendance_raw_data " +
                                           "WHERE clock_in_date=CONVERT(DATETIME,'" + _chkDates + "',102) and emp_id='" + _empId + "'" +
                                           " and clock_in_date between CONVERT(DATETIME,'" + _dt1 + "',102)" +
                                           "and CONVERT(DATETIME,'" + _dt2 + "',102)";

                        Console.WriteLine(_sqlstmnt);
                        DataRow _dr = LogIn.HR_Connection.GetSingleRow(_sqlstmnt);

                        if (_dr != null)
                        {
                            listBox2.Items.Add(_chkDates.ToString("d"));
                            _attCount++;
                        }
                        else if (_dr == null && 0 == _holiday)
                        {
                            listBox1.Items.Add(_chkDates.ToString("d"));
                            _absCount++;
                        }
                        else
                        {
                            listBox3.Items.Add(_chkDates.ToShortDateString());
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
                    #endregion
                }
                else
                {
                    MessageBox.Show("Date Duration is 0");
                }

                #endregion

                #endregion

                #region getHoliday commented
                /*
                string _sqlholi = "SELECT Count(cal_date) FROM s02_00holiday_calendar WHERE cal_date BETWEEN CONVERT(DATETIME,'" + _dt1 + "',102) and " +
                   "CONVERT(DATETIME,'" + _dt2 + "',102)";
                Console.WriteLine(_sqlholi.ToString());
                int _numHoli = int.Parse(LogIn.HR_Connection.GetSingleValue(_sqlholi));
                txtholidays.Text = _numHoli.ToString();
                */
                #endregion

            }
            else
            {
                MessageBox.Show("Selected Date Range 1 is\n"+"Greater than Range 2.", "Date Range Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployee()
        {
            cmbEmp.Items.Clear();
            cmbEmp.Items.AddRange(cls_employee.Get_AllEmployees());
            cmbEmp.DisplayMember = "_Description";
            cmbEmp.ValueMember = "_Code";
            cmbEmp.SelectedIndex = 0;
        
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
            DataTable _dtbl = LogIn.HR_Connection.GetDataTable(_sqlm2);          

            int _count = 0;

            foreach (DataRow _dtr in _dtbl.Rows)
            {               
                DateTime _clockIndate = DateTime.Parse(_dtr["clock_in_date"].ToString());
                Console.WriteLine("the Read Date is " + _clockIndate.ToShortDateString());              
                _count++;         
            }

            return _sqlm2;
        }

        private void frmAbsent_Load(object sender, EventArgs e)
        {
            set_parameters();
        }

        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            _lst = "";
             Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);       
            string _COMiD = ((cls_employee)cmbEmp.SelectedItem)._Code.ToString();
            string _empName = cmbEmp.SelectedItem.ToString();
            int _cn = listBox1.Items.Count;
            int _f=0;
            
            while (_f < _cn)
            {
                _lst = "  "+_lst + listBox1.Items[_f].ToString() + " \n ";
                Console.WriteLine(_lst);
                _f++;
            }

            Report_doc.SetParameterValue("emploeeName", _empName);
            Report_doc.SetParameterValue("timeDurtion","From : " + dateTimePicker1.Value.ToShortDateString() + " - To : " + dateTimePicker2.Value.ToShortDateString());
            Report_doc.SetParameterValue("absenDate", _lst);
            Report_doc.SetParameterValue("NumDysMonth", txtNumDys.Text.ToString ( ));
            Report_doc.SetParameterValue("NumworkDys", txtAttendDys.Text.ToString());
            Report_doc.SetParameterValue("NumAbsDys", txtAbseDys.Text.ToString());
            Report_doc.SetParameterValue("NumHolDys", txtholidays.Text.ToString());
          
        }
     
    }
}