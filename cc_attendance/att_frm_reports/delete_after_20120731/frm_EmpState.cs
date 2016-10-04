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
    public partial class frm_EmpState : Form
    {
        public frm_EmpState()
        {
            InitializeComponent();
            loadCompanies();
            this.MaximizeBox = false;
        }

        private DateTime _selDate;
         ReportDocument _rpCj = new ReportDocument();

        public DateTime Seldate
        {
            get { return this._selDate; }
            set { this._selDate = value; }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {

        }

        public void passVariable()
        {
            this._selDate = dateTimePicker1.Value.Date;
        }        

        private void btnview_Click(object sender, EventArgs e)
        {
            passVariable();
            string _comId;
            if (cmbCompanies.SelectedIndex != -1)
            {
                _comId = ((Cls_Company)cmbCompanies.SelectedItem)._Code;
            }
            else
            {
                _comId = "";
            }
            viewreport(dateTimePicker1.Value, _comId);
        }

        public void viewreport(DateTime _selDate,string _comID)
        {
            string _COMiD = ((Cls_Company)cmbCompanies.SelectedItem)._Code.ToString();
            string _sql = "EXEC sp_Employee_permanent '" + _selDate + "','"+ _COMiD.ToString() +"'";
            Console.WriteLine(_sql);
            DataSet _ds=LogIn.HR_Connection.GetDataSet(_sql);           

            string _dataSetPath = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("ds_att");
            string _reportPath=Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("reports_att");

            try
            {
                string _datasetName = _dataSetPath + "dsPermanentEmp.xsd";
                if(!File.Exists(_datasetName))
                {
                    _ds.WriteXml(_datasetName);
                }
                _rpCj.Load(_reportPath + "rpt_Emppermanent.rpt");
                _rpCj.Database.Tables[0].SetDataSource(_ds);
                if(!File.Exists(_reportPath + "rpt_Emppermanent.rpt"))
                {
                    MessageBox.Show("Report Not Exist !!");
                }                
                DirLocation.ViewREPORT(_rpCj, "To Be Permanent Employee List");
            }
            catch (Exception _es)
            {
                MessageBox.Show(_es.ToString());
            }
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void loadCompanies()
        {
            cmbCompanies.Items.Clear();
            cmbCompanies.Items.AddRange(Cls_Company.getAllCompany());
            cmbCompanies.DisplayMember = "_Description";
            cmbCompanies.ValueMember = "_Code";
            cmbCompanies.SelectedIndex = 0;
        }

        private void frm_EmpState_Load(object sender, EventArgs e)
        {
           
        }
    }
}