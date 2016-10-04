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
    public partial class frmStateEmp : frm_report_master
    {
        public frmStateEmp()
        {
            InitializeComponent();
            loadCompanies();
            init();
        }
        protected override void init()
        {
            base.init();
            this.MaximizeBox = false;
            cmbCompanies.SelectedIndex = -1;
            txtEmpName.Text = "";
        }

        public void loadCompanies()
        {
            cmbCompanies.Items.Clear();
            cmbCompanies.Items.AddRange(Cls_Company.getAllCompany());
            cmbCompanies.DisplayMember = "_Description";
            cmbCompanies.ValueMember = "_Code";
            cmbCompanies.SelectedIndex = -1;
        }

        protected override string get_sql()
        {
            string _sqlGet = "";
            try
            {
                base.get_sql();
                string empname = "%" + txtEmpName.Text.Trim().ToString() + "%";
                string _sql = "SELECT set_name FROM ss_settings WHERE set_id='" + "PRMNT_DUR" + "'";
                int _countDate = int.Parse(LogIn.HR_Connection.GetSingleValue(_sql));
                Console.WriteLine(_sql);
                Console.WriteLine(_countDate.ToString());
                DateTime _selDate = dateTimePicker1.Value;
                string _COMiD = "";
                if (cmbCompanies.SelectedIndex > -1)
                {
                    _COMiD = ((Cls_Company)cmbCompanies.SelectedItem)._Code.ToString();
                    
                }
                _COMiD = "%" + _COMiD + "%";
                string _parametersList = " '" + _selDate + "','" + _COMiD + "','" + _countDate + "','" + empname + "'";
                _sqlGet = "EXEC " + Procedure_name + _parametersList;               
            }
            catch (Exception _er)
            {
                MessageBox.Show(_er.Message);
            }
            Console.WriteLine(_sqlGet);
            return _sqlGet;
        }

        private void frmStateEmp_Load(object sender, EventArgs e)
        {
            set_parameters();
        }

        protected override void btn_vwreport_Click(object sender, EventArgs e)
        {
            Report_doc = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            base.btn_vwreport_Click(sender, e);
            if (Report_doc.IsLoaded)
            {
                ((TextObject)Report_doc.ReportDefinition.ReportObjects["objTxtState"]).Text = "To Be Permanent";
            }
        }
        protected override void btn_reset_Click(object sender, EventArgs e)
        {
            base.btn_reset_Click(sender, e);
        }
    }
}