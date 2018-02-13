using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Forms;
using SSLib.Classes;
using SSLib.UserControls;
using SSLib.Utilities;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using System.IO;
using System.Configuration;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;
using cc_attendance.att_cls_trnxn;
using System.Text.RegularExpressions;


namespace cc_attendance.att_frm_master
{
    public partial class FrmMast_01Employee : SSLib.Forms.FormDBMasterV02
    {
        NIC_Infor NIC = new NIC_Infor();
        private DBTransaction m_bltin;
        DataSet _dsEmp = new DataSet();
        DataSet _dsImage = new DataSet();
        ReportDocument _rptDoc = new ReportDocument();
        Cls_Salary s;
        bool allow_sal_edit = false;
        bool isValiotherInfo = false;
        string otherInfoFname = "";
        //DataSet DsImages;

        #region Assign Dataset path and Report Path
        string _dsPath = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("ds_att");
        string _rptPath = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("reports_att");
        #endregion

        private string mstr_gender = "";
        public DBTransaction bltinTrnxn { get { return m_bltin; } set { m_bltin = value; } }

        public FrmMast_01Employee()
            : base(LogIn.HR_Connection)
        {
            InitializeComponent();
            base.lst_masterlist.Hide();
            SetformObject();
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            s = new Cls_Salary();
            allow_sal_edit = s.allow_sal_edit();


            init();
        }

        #region private variables
        cls_employee obj_frm = null, obj_ref = null;
        DBTransaction Trnxn;
        int empid_len = 0;
        #endregion

        #region protected virtual/override methods

        protected override void init()
        {
            empid_len = Cls_settings.GetEmpIDDBLen();
            Loadcombo();
            base.init();
            CreateOtherControls();
            UnlockFields(false);
            this.MaximizeBox = false;
            lst_masterlist.BringToFront();
        }

        protected virtual void SetformObject()
        {
            obj_frm = null;
            obj_ref = null;
            obj_frm = new cls_employee();
            obj_ref = new cls_employee();
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            empid_len = Cls_settings.GetEmpIDDBLen();
            ClearForm();
            UnlockFields(true);
        }

        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            txt_empid.Enabled = false;
            UnlockFields(true);
        }

        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            txt_empid.Enabled = unLock;
            txt_address1.Enabled = unLock;
            txt_address2.Enabled = unLock;
            txt_address3.Enabled = unLock;
            txt_address4.Enabled = unLock;
            txt_cursal.Enabled = unLock && allow_sal_edit;
            txt_email.Enabled = unLock;
            txt_empname.Enabled = unLock;
            txtInitials.Enabled = unLock;
            txtLname.Enabled = unLock;
            txt_epfno.Enabled = unLock;
            txt_nicno.Enabled = unLock;
            txt_telno.Enabled = unLock;
            dtp_daterecruited.Enabled = unLock;
            cmb_category.Enabled = unLock;
            cmb_department.Enabled = unLock;
            cmb_designation.Enabled = unLock;
            cmb_default_shift.Enabled = unLock;
            chk_active.Enabled = unLock;
            txtFilepath.Enabled = unLock;
            pictureBox1.Enabled = unLock;
            btnBrowse.Enabled = unLock;
            rdo_female.Enabled = unLock;
            rdo_male.Enabled = unLock;
            chkPer.Enabled = unLock;
            chkAllowance.Enabled = unLock;
            txt_obepf12.Enabled = unLock;
            txt_obetf8.Enabled = unLock;
            txt_obetp.Enabled = unLock;

            txt_acc_code.Enabled = unLock;
            txt_bank_code.Enabled = unLock;
            txt_branchName.Enabled = unLock;

            cmb_pymtmode.Enabled = unLock;
            dt_birth.Enabled = unLock;

            foreach (Control control in pnl_other_controls.Controls)
            {
                control.Enabled = unLock;
            }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            cmb_category.Text = "";
            cmb_department.Text = "";
            cmb_designation.Text = "";
            cmb_default_shift.Text = "";
            cmb_pymtmode.Text = "";

            cmb_category.SelectedIndex = -1;
            cmb_department.SelectedIndex = -1;
            cmb_designation.SelectedIndex = -1;
            cmb_default_shift.SelectedIndex = -1;
            cmb_pymtmode.SelectedIndex = -1;

            txt_address1.Clear();
            txt_address2.Clear();
            txt_address3.Clear();
            txt_address4.Clear();
            txt_cursal.Clear();
            txt_dailyrate.Clear();
            txt_email.Clear();
            txt_empid.Clear();
            txt_empname.Clear();
            txtLname.Clear();
            txtInitials.Clear();
            txt_epfno.Clear();
            txt_nicno.Clear();
            txt_telno.Clear();
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            mstr_gender = "";
            txtSrchDesc.Clear();
            txtSrchCode.Clear();
            rdo_male.Checked = false;
            rdo_female.Checked = false;
            txtFilepath.Text = "";
            pictureBox1.Image = null;
            rdo_male.Checked = false;
            rdo_female.Checked = false;
            chk_active.Checked = false;
            chkPer.Checked = false;
            txt_obepf12.Clear();
            txt_obetf8.Clear();
            txt_obetp.Clear();
            txt_acc_code.Clear();
            txt_bank_code.Clear();
            txt_branchName.Clear();
            dt_birth.Value = DateTime.Parse(DateTime.Now.ToShortDateString());

            foreach (Control control in pnl_other_controls.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                if (control is DateTimePicker)
                {
                    ((DateTimePicker)control).Value = DateTime.Now;
                }

            }
        }

        protected override string GetListsqlstmt()
        {
            string sqlstmt = "SELECT emp_id AS Code, emp_name AS Description "
                                + "FROM m01_00employee ORDER BY active DESC, emp_id";
            return sqlstmt;
        }

        protected override string SearchString()
        {
            string sqlstmt = "SELECT emp_id AS Code, emp_name AS Description "
                + "FROM m01_00employee WHERE emp_id LIKE '%" + this.txtSrchCode.Text + "%' AND "
                + "emp_name LIKE '%" + this.txtSrchDesc.Text + "%' ORDER BY emp_id";
            return sqlstmt;
        }


        protected virtual void Passvariables()
        {
            if (chk_active.Checked)
            { obj_frm._Active = '1'; }
            else
            { obj_frm._Active = '0'; }

            obj_frm._Address1 = txt_address1.Text;
            obj_frm._Address2 = txt_address2.Text;
            obj_frm._Address3 = txt_address3.Text;
            obj_frm._Address4 = txt_address4.Text;
            if (cmb_category.SelectedIndex != -1)
            { obj_frm._Category = ((Cls_JobCategory)cmb_category.SelectedItem)._Code.Trim(); }
            obj_frm._Code = txt_empid.Text.Trim();
           // obj_frm._Company = textBox2.Text+" "+txt_empname.Text + " " + textBox1.Text;
            obj_frm._Lname = txtLname.Text;
            obj_frm._Fname = txt_empname.Text;
            obj_frm._Initials = txtInitials.Text;
            obj_frm._CurrentSalary = decimal.Parse("0" + txt_cursal.Text);
            obj_frm._DailyRate = decimal.Parse("0" + txt_dailyrate.Text);
            obj_frm._DateRecruited = dtp_daterecruited.Value;
            if (cmb_department.SelectedIndex != -1)
            { obj_frm._Department = ((Cls_Department)cmb_department.SelectedItem)._Code.Trim(); }
            obj_frm._Description = txtInitials.Text + " " + txt_empname.Text + " " + txtLname.Text;
            if (cmb_designation.SelectedIndex != -1)
            { obj_frm._Designation = ((Cls_Designation)cmb_designation.SelectedItem)._Code.Trim(); }
            if (cmb_default_shift.SelectedIndex != -1)
            { obj_frm._DefaultShift = ((Cls_Shift)cmb_default_shift.SelectedItem)._Code.Trim(); }
            obj_frm._Email = txt_email.Text;
            obj_frm._EpfNo = txt_epfno.Text;

            #region OBepf_etf
            if (txt_obepf12.Text.Trim().Length == 0)
            {
                obj_frm._ObEpf12 = "0";
            }
            else
            {
                obj_frm._ObEpf12 = txt_obepf12.Text;
            }

            if (txt_obetf8.Text.Trim().Length == 0)
            {
                obj_frm._ObEpf8 = "0";
            }
            else
            {
                obj_frm._ObEpf8 = txt_obetf8.Text;
            }

            if (txt_obetf8.Text.Trim().Length == 0)
            {
                obj_frm._ObEtf = "0";
            }
            else
            {
                obj_frm._ObEtf = txt_obetp.Text;
            }
            #endregion

            obj_frm._NicNo = txt_nicno.Text;
            try
            {
                obj_frm._TelephoneNo = int.Parse("0" + txt_telno.Text);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            obj_frm._Gender = mstr_gender;
            // add on 18-03-2011
            obj_frm._iamegPath = txtFilepath.Text.ToString();

            if (pictureBox1.Image != null)
            {
                MemoryStream mstr = new MemoryStream();
                pictureBox1.Image.Save(mstr, pictureBox1.Image.RawFormat);
                obj_frm._EmpImage = mstr;
            }

            if (chkPer.Checked)
            {
                obj_frm.EmpState = '1';
            }
            else
            {
                obj_frm.EmpState = '0';
            }

            #region bank_details
            obj_frm._Acc_Code = txt_acc_code.Text.ToString();
            obj_frm._Bank_Code = txt_bank_code.Text.ToString();
            obj_frm._Branch_Name = txt_branchName.Text.ToString();

            #endregion


            if (cmb_pymtmode.Text.Equals("CASH"))
            {
                obj_frm._PaymentMode = "CSH";
            }
            else if (cmb_pymtmode.Text.Equals("BANK"))
            {
                obj_frm._PaymentMode = "BNK";
            }
            else
            {
                obj_frm._PaymentMode = "";
            }

            obj_frm._DateOfBirth = DateTime.Parse(dt_birth.Value.ToString("yyyy/MM/dd"));

        }

        protected virtual bool IsBlank()
        {
            return
             txt_address1.Text.Trim().Length == 0 &&
             txt_address2.Text.Trim().Length == 0 &&
             txt_address3.Text.Trim().Length == 0 &&
             txt_address4.Text.Trim().Length == 0 &&
             txt_cursal.Text.Trim().Length == 0 &&
             txt_dailyrate.Text.Trim().Length == 0 &&
             txt_email.Text.Trim().Length == 0 &&
             txt_empid.Text.Trim().Length == 0 &&
             txt_empname.Text.Trim().Length == 0 &&
             txt_epfno.Text.Trim().Length == 0 &&
             txt_nicno.Text.Trim().Length == 0 &&
             cmb_category.SelectedIndex == -1 &&
             cmb_department.SelectedIndex == -1 &&
             cmb_designation.SelectedIndex == -1 &&
             cmb_default_shift.SelectedIndex == -1 &&
             txt_telno.Text.Trim().Length == 0 &&
             txt_obetf8.Text.Trim().Length == 0 &&
             txt_obepf12.Text.Trim().Length == 0 &&
             txt_obetp.Text.Trim().Length == 0 &&
            cmb_pymtmode.SelectedText.Trim().Length == 0;
        }

        protected override bool ischanged()
        {
            bool equal = false;
            if (!IsBlank())
            {
                Passvariables();
                equal = !obj_frm.Equals(obj_ref);
            }
            return equal;
        }

        protected override void Save(object sender, EventArgs e)
        {
            Passvariables();
            bool trn_type = FormMode == "NEW"; isValiotherInfo = true;
            int otherControlCount = OtherControlCount();
            if (obj_frm.Valid(trn_type) && valid_userfields())
            {
                if (trn_type)
                {
                    obj_frm.Insert(Trnxn);
                    if (otherControlCount > 0)    //updated
                    { UpdateUserDefinedData(); }
                }
                else
                {
                    string sql = "UPDATE m01_00employee "
                        + "SET  dept_id='" + obj_frm._Department
                        + "', desig_id='" + obj_frm._Designation
                        + "', cat_id='" + obj_frm._Category + "', "
                        + "emp_name='" + obj_frm._Description + "', emp_nic_no='" + obj_frm._NicNo
                        + "', epf_no='" + obj_frm._EpfNo + "', emp_add1='" + obj_frm._Address1 + "',"
                        + "emp_add2='" + obj_frm._Address2 + "', emp_add3='" + obj_frm._Address3 + "',"
                        + "emp_add4='" + obj_frm._Address4 + "', hire_date='" + obj_frm._DateRecruited + "',"
                        + "current_salary=" + obj_frm._CurrentSalary + ", daily_rate=" + obj_frm._DailyRate + ","
                        + "active='" + obj_frm._Active + "', telephone=" + obj_frm._TelephoneNo
                        + ", email='" + obj_frm._Email + "' ,default_shift='" + obj_frm._DefaultShift + "' "
                        + ", gender='" + obj_frm._Gender + "'"
                        + ", imagePath='" + obj_frm._iamegPath + "',prmState='" + obj_frm.EmpState + "', obEPF8P ='"
                        + obj_frm._ObEpf8 + "', obEPF12P ='" + obj_frm._ObEpf12 + "', obETF ='" + obj_frm._ObEtf + "', acc_code = '"
                        + obj_frm._Acc_Code + "', bank_code ='" + obj_frm._Bank_Code + "', branch_name ='" + obj_frm._Branch_Name + "', pymt_mode ='" + obj_frm._PaymentMode + "',initials='"+obj_frm._Initials+"',first_name='"+obj_frm._Fname+"',last_name='"+obj_frm._Lname+"'"
                        + "WHERE emp_id='" + obj_frm._Code + "'";
                    Console.WriteLine(sql);
                    obj_frm.Update(sql, Trnxn);
                    if (otherControlCount > 0) //updated
                    { UpdateUserDefinedData(); }
                }


                ExecuteTrnxn("TRTSS", "TRSU");

                #region Save Image Modification.(update image field for empId)
                imgSave();
                #endregion

            }
            else if (!isValiotherInfo)
            {
                MessageBox.Show(otherInfoFname, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                cls_Error.ErrorMrssageBox(obj_frm._Errorcode, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, obj_frm._ErrorString);
            }
        }

        private bool valid_userfields()
        {
            // ss_schema all fields for empmaster table where used_in_installation = 1 and required=1 - method in clss
            // foreach,check if the respective
             isValiotherInfo = true; otherInfoFname = "";
            Cls_schema_details[] temp = Cls_schema_details.GetRequiredFields("m01_00employee");

            foreach (Control control in pnl_other_controls.Controls)
            {
                foreach (Cls_schema_details detail in temp)
                {
                    if (control.Name.Equals(detail._FieldId))
                    {
                        if (control is TextBox)
                        {
                            if (((TextBox)control).Text.Trim() == string.Empty)
                            {
                              isValiotherInfo = false;
                              otherInfoFname = "Please fill "+detail._FieldName+" in other info tab";
                                break;
                            }
                        }
                    }
                }
            }
            return isValiotherInfo;
        }

        private void UpdateUserDefinedData()
        {
            int i = 0;
            int controlCount = 0;

            foreach (Control control in pnl_other_controls.Controls)
            {
                if (control is TextBox || control is DateTimePicker)
                {
                    controlCount++;
                }
            }

            string sql = "UPDATE m01_00employee SET ";
            foreach (Control control in pnl_other_controls.Controls)
            {
                if (control is TextBox)
                {
                    sql += control.Name + " = " + "'" + control.Text + "'";
                    if (i != controlCount - 1)
                    {
                        sql += ", ";
                    }
                    i++;
                }

                if (control is DateTimePicker)
                {
                    DateTime dateValue = ((DateTimePicker)control).Value;
                    sql += control.Name + " = " + "'" + dateValue + "'";
                    if (i != controlCount - 1)
                    {
                        sql += ", ";
                    }
                    i++;
                }
            }
            sql += " WHERE emp_id = '" + obj_frm._Code + "'";
            Console.WriteLine(sql);
            obj_frm.Update(sql, Trnxn);
        }

        private void GetUserDefinedFieldData()
        {
            try
            {
                string empId = obj_frm._Code;
                DataTable dataTable = Cls_schema_details.GetAllFieldNames("m01_00employee");
                string sql = "SELECT ";

                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    sql += dataTable.Rows[i][0].ToString();
                    if (i != dataTable.Rows.Count - 1)
                    {
                        sql += ", ";
                    }
                }
                sql += " FROM m01_00employee WHERE emp_id = '" + empId + "'";
                Console.WriteLine(sql);

                DataTable tbl_data = LogIn.HR_Connection.GetDataTable(sql);

                int index = 0;
                foreach (Control control in pnl_other_controls.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = tbl_data.Rows[0][index].ToString();
                        index++;
                    }

                    if (control is DateTimePicker)
                    {
                        try
                        {
                            string date = tbl_data.Rows[0][index].ToString();
                            DateTime dateValue = Convert.ToDateTime(date);
                            control.Text = dateValue.ToLongDateString();
                            index++;
                        }
                        catch (Exception) { }
                    }
                }
            }
            catch (Exception) { }
        }

        private int OtherControlCount()
        {
            int controlCount = 0;
            foreach (Control control in pnl_other_controls.Controls)
            {
                if (control is TextBox || control is DateTimePicker)
                {
                    controlCount++;
                }
            }
            return controlCount;
        }

        private void CreateOtherControls()
        {
            pnl_other_controls.Controls.Clear();
            DataTable controlList = Cls_schema_details.GetControlList("m01_00employee");
            if (controlList.Rows.Count != 0)
            {
                int size = controlList.Rows.Count;
                int locationX_label = 10;
                int locationX_control = 110;
                int locationY = 10;

                for (int i = 0; i < size; i++)
                {
                    if (controlList.Rows[i]["var_data_type"].ToString().Equals("string"))
                    {
                        string labelText = controlList.Rows[i]["var_fld_refname"].ToString();
                        string controlName = controlList.Rows[i]["var_fieldID"].ToString();

                        Label label = new Label();
                        TextBox textBox = new TextBox();

                        label.Text = labelText + ":";
                        textBox.Name = controlName;

                        label.Location = new Point(locationX_label, locationY);
                        textBox.Location = new Point(locationX_control, locationY);

                        pnl_other_controls.Controls.Add(label);
                        pnl_other_controls.Controls.Add(textBox);
                        pnl_other_controls.Show();
                    }

                    if (controlList.Rows[i]["var_data_type"].ToString().Equals("DateTime"))
                    {
                        string labelText = controlList.Rows[i]["var_fld_refname"].ToString();
                        string controlName = controlList.Rows[i]["var_fieldID"].ToString();

                        Label label = new Label();
                        DateTimePicker datetimepicker = new DateTimePicker();

                        label.Text = labelText + ":";
                        datetimepicker.Name = controlName;

                        label.Location = new Point(locationX_label, locationY);
                        datetimepicker.Location = new Point(locationX_control, locationY);

                        pnl_other_controls.Controls.Add(label);
                        pnl_other_controls.Controls.Add(datetimepicker);
                        pnl_other_controls.Show();
                    }

                    locationY += 30;
                }
            }
        }

        protected override void FillData()
        {
            #region Originals
            base.FillData();
            if (lst_masterlist.Items.Count != 0 && lst_masterlist.SelectedItem != null)
            {
                this.obj_frm = cls_employee.Get_EmployeeByID(((MasterList)lst_masterlist.SelectedItem).ListCode);
                this.obj_ref = cls_employee.Get_EmployeeByID(((MasterList)lst_masterlist.SelectedItem).ListCode);

                chk_active.Checked = obj_frm._Active == '1' ? true : false;
                txt_address1.Text = obj_frm._Address1;
                txt_address2.Text = obj_frm._Address2;
                txt_address3.Text = obj_frm._Address3;
                txt_address4.Text = obj_frm._Address4;
                foreach (Cls_JobCategory j in cmb_category.Items)
                {
                    if (j._Code == obj_frm._Category)
                    {
                        cmb_category.SelectedText = j._Description;
                        cmb_category.SelectedValue = obj_frm._Category;
                    }
                }
                txt_empid.Text = obj_frm._Code;
                txt_empname.Text = obj_frm._Fname;
                txtLname.Text = obj_frm._Lname;
                txtInitials.Text = obj_frm._Initials;
                txt_cursal.Text = obj_frm._CurrentSalary.ToString();
                txt_dailyrate.Text = obj_frm._DailyRate.ToString();
                dtp_daterecruited.Text = obj_frm._DateRecruited.ToString();
                txtFilepath.Text = obj_frm._iamegPath.ToString();

                foreach (Cls_Department d in cmb_department.Items)
                {
                    if (d._Code == obj_frm._Department)
                    {
                        cmb_department.SelectedText = d._Description;
                        cmb_department.SelectedValue = obj_frm._Department;
                    }
                }
               // txt_empname.Text = obj_frm._Description;
                txt_empname.Text = obj_frm._Fname;
                foreach (Cls_Designation de in cmb_designation.Items)
                {
                    if (de._Code == obj_frm._Designation)
                    {
                        cmb_designation.SelectedText = de._Description;
                        cmb_designation.SelectedValue = obj_frm._Designation;
                    }
                }
                foreach (Cls_Shift sh in cmb_default_shift.Items)
                {
                    if (sh._Code == obj_frm._DefaultShift)
                    {
                        cmb_default_shift.SelectedText = sh._Description;
                        cmb_default_shift.SelectedValue = obj_frm._DefaultShift;
                    }
                }
                txt_email.Text = obj_frm._Email;
                txt_epfno.Text = obj_frm._EpfNo;
                txt_nicno.Text = obj_frm._NicNo;
                txt_telno.Text = obj_frm._TelephoneNo.ToString();
                btnDelete.Enabled = !obj_frm.Has_Trnxn();
                rdo_female.Checked = obj_frm._Gender == "F";
                rdo_male.Checked = obj_frm._Gender == "M";
                chkPer.Checked = obj_frm.EmpState == '1' ? true : false;
                txt_obepf12.Text = obj_frm._ObEpf12;
                txt_obetf8.Text = obj_frm._ObEpf8;
                txt_obetp.Text = obj_frm._ObEtf;
                txt_acc_code.Text = obj_frm._Acc_Code;
                txt_bank_code.Text = obj_frm._Bank_Code;
                txt_branchName.Text = obj_frm._Branch_Name;

                if (obj_frm._PaymentMode.Equals("CSH"))
                {
                    cmb_pymtmode.SelectedText = "CASH";
                }
                else if (obj_frm._PaymentMode.Equals("BNK"))
                {
                    cmb_pymtmode.SelectedText = "BANK";
                }
                chkAllowance.Checked = false;
                chkAllowance.Enabled = false;

            #endregion

                #region Modified on 2011-02-21 - for bersion 4.1

                #region set image from path/folder
                /*
                if (!File.Exists(obj_frm._iamegPath.ToString()))
                {
                    MessageBox.Show("File is not Exist");
                }
                else
                {
                    pictureBox1.Image = new Bitmap(obj_frm._iamegPath.ToString());
                }
                */
                #endregion

                #region read Image from DataBase
                if (obj_frm._EmpImage != null)
                {
                    pictureBox1.Image = Image.FromStream(obj_frm._EmpImage);
                }
                #endregion

                #endregion

                dt_birth.Value = obj_frm._DateOfBirth;

                GetUserDefinedFieldData();
            }
        }

        #region  new Method added on 2011-02-25 image read,store n convert them to byte array and retiriew image

        byte[] ReadImageToBytes(string sPath)
        {
            byte[] _imgData = null;
            FileInfo imgInfo = new FileInfo(sPath);
            long numBytes = imgInfo.Length;
            FileStream fStream = new FileStream(sPath, FileMode.Open,
                                                    FileAccess.Read);
            BinaryReader br = new BinaryReader(fStream);
            _imgData = br.ReadBytes((int)numBytes);
            fStream.Close();
            br.Close();
            return _imgData;
        }

        private void imgSave()
        {
            try
            {
                if (obj_frm._iamegPath != "")
                {
                    byte[] _img = ReadImageToBytes(obj_frm._iamegPath);
                    SqlConnection con = new SqlConnection(LogIn.Suite_Connection.MyConnection.ConnectionString);
                    string query = " UPDATE m01_00employee SET empImage=@imageEmp WHERE emp_id=@empId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.Add(new SqlParameter("@empId", obj_frm._Code));
                    cmd.Parameters.Add(new SqlParameter("@imageEmp", _img));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception _ed)
            {
                MessageBox.Show("Data Saved. But Image is not save", "Image Error");
            }
        }

        private void rr()
        {
            #region _f

            DataTable dt = new DataTable();
            DataRow drow;
            FileStream _fs;
            dt.Columns.Add("Image", System.Type.GetType("System.Byte[]"));
            drow = dt.NewRow();
            BinaryReader br;
            //string str = Convert.ToString(DateTime.Now.ToFileTime());
            _fs = new FileStream(obj_frm._iamegPath, FileMode.Open);
            br = new BinaryReader(_fs);
            byte[] imgbyte = new byte[_fs.Length + 1];
            imgbyte = br.ReadBytes(Convert.ToInt32((_fs.Length)));
            drow[0] = imgbyte;
            dt.Rows.Add(drow);
            br.Close();
            DataSet _dd = new DataSet();
            _dd.Tables.Add(dt);
            _dd.WriteXml(_dsPath + "dsg.xsd");
            _rptDoc.Load(_rptPath + "CrystalReport1.rpt");
            _rptDoc.Database.Tables[0].SetDataSource(dt);
            DirLocation.ViewREPORT(_rptDoc, "Employee Details");



            #endregion
        }

        #endregion

        protected override void Delete()
        {
            obj_frm.Delete(this.Trnxn);
            string sql = "DELETE Employee WHERE emp_id='" + obj_frm._Code + "'";
            bltinTrnxn.addSqlstmt(sql);
            ExecuteTrnxn("TRTDS", "TRDU");
        }

        private bool createDataSet(string _path, string _DataSetname)
        {
            bool _dataSetExt = false;
            string _dsName = _path + _DataSetname;
            if (File.Exists(_dsName))
            {
                _dataSetExt = true;
            }
            return _dataSetExt;
        }

        private bool findReportPath(string _path, string _rptName)
        {
            bool _reportExist = false;
            string _rp = _path + _rptName;
            if (File.Exists(_rp))
            {
                _reportExist = true;
            }
            return _reportExist;
        }


        #endregion

        #region Private Methods

        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.Trnxn.executeTrnxn();
            if (sucess)
            {
                bltinTrnxn.executeTrnxn();
                cls_Error.ErrorMrssageBox(Sucess, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                this.ClearForm();
            }
            else
            {
                cls_Error.ErrorMrssageBox(Failuer, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, Trnxn.TrnxnError);
            }
        }

        void Loadcombo()
        {
            cmb_category.Items.Clear();
            cmb_department.Items.Clear();
            cmb_designation.Items.Clear();
            cmb_default_shift.Items.Clear();
            cmb_category.Items.AddRange(Cls_JobCategory.Get_All_Category());
            cmb_category.DisplayMember = "_Description";
            cmb_category.ValueMember = "_Code";
            cmb_department.Items.AddRange(Cls_Department.AllGetDepartments());
            cmb_department.DisplayMember = "_Description";
            cmb_department.ValueMember = "_Code";
            cmb_designation.Items.AddRange(Cls_Designation.GetAllDesignations());
            cmb_designation.DisplayMember = "_Description";
            cmb_designation.ValueMember = "_Code";
            cmb_default_shift.Items.AddRange(Cls_Shift.GetAllShifts());
            cmb_default_shift.DisplayMember = "_Description";
            cmb_default_shift.ValueMember = "_Code";
            this.dtp_daterecruited.Value = DateTime.Today;
        }

        #endregion

        void txt_cursal_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }

        void txt_telno_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }

        void txt_dailyrate_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ".") { cls_Events.AllowNumbers(e); }
        }

        private void txt_cursal_TextChanged(object sender, EventArgs e)
        {
            decimal bgtalw = decimal.Parse(LogIn.Suite_Connection.GetSingleRow("EXEC sp_bgtalw")["std_amount"].ToString());
            int dlyfct = int.Parse("0" + att_utility.Cls_attn_utility_methods.get_setting_value("DLYFCTR", LogIn.HR_Connection));
            txt_dailyrate.Text = decimal.Round((decimal.Parse("0" + txt_cursal.Text) + bgtalw) / dlyfct, 2).ToString();
        }

        private void txt_empid_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        private void txt_empid_Leave(object sender, EventArgs e)
        {
            if (txt_empid.Text.Trim().Length != 0 && FormMode == "NEW")
            {
                txt_empid.Text = txt_empid.Text.Trim().PadLeft(empid_len, '0');
            }
        }

        private void rdo_male_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_male.Checked) { mstr_gender = "M"; init_others(sender); }
        }

        private void rdo_female_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_female.Checked) { mstr_gender = "F"; init_others(sender); }
        }

        private void init_others(object sender)
        {
            rdo_female.Checked = rdo_female == (RadioButton)sender;
            rdo_male.Checked = rdo_male == (RadioButton)sender;
        }

        #region 2011-02-15 - code added for picture uploading employee picture

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Clicked");
            OpenFileDialog _opg = new OpenFileDialog();
            _opg.Filter = "JPG|*.jpg|GIF|*.gif|PNG|*.png|BMP|*.bmp";
            if (DialogResult.OK == _opg.ShowDialog())
            {
                txtFilepath.Text = _opg.FileName;
                btnBrowse.Enabled = true;
                pictureBox1.Image = new Bitmap(_opg.FileName);
            }
            else
            {
                MessageBox.Show("Click Browse Button for Select Image");
            }
        }

        #endregion



        protected override void Print(object sender, EventArgs e)
        {
            base.Print(sender, e);

            #region Image
            DataTable dt = new DataTable();
            DataRow drow;
            FileStream _fs;
            dt.Columns.Add("Image", typeof(byte[]));
            drow = dt.NewRow();
            BinaryReader br;
            //string str = Convert.ToString(DateTime.Now.ToFileTime());

            if (pictureBox1.Image != null)
            {
                MemoryStream mstr = new MemoryStream();
                pictureBox1.Image.Save(mstr, pictureBox1.Image.RawFormat);
                byte[] imgbyte = mstr.ToArray();
                drow[0] = imgbyte;
                dt.Rows.Add(drow);

                DataSet _dd = new DataSet();
                _dd.Tables.Add(dt);
                _dd.WriteXml(_dsPath + "dsg.xsd");
                mstr.Close();
            }

            //if (File.Exists(obj_frm._iamegPath))
            //{
            //    _fs = new FileStream(obj_frm._iamegPath, FileMode.Open);
            //    br = new BinaryReader(_fs);
            //    byte[] imgbyte = new byte[_fs.Length + 1];
            //    imgbyte = br.ReadBytes(Convert.ToInt32((_fs.Length)));
            //    drow[0] = imgbyte;
            //    dt.Rows.Add(drow);
            //    br.Close();
            //    DataSet _dd = new DataSet();
            //    _dd.Tables.Add(dt);
            //    _dd.WriteXml(_dsPath + "dsg.xsd");
            //}

            #endregion

            #region View Report Allowances

            DataSet _dsAllownc = new DataSet();
            string _sql = "select alwEmp.emp_id,emp.emp_name,alwEmp.allownace_code,std.allowance_desc,alwEmp.amount_applied,alwEmp.start_from," +
                          "alwEmp.endby from m04_01allowance_emp alwEmp " +
                          "inner join m01_00employee emp on emp.emp_id=alwEmp.emp_id " +
                          "inner join s00_00stdallowances std on std.allownace_code=alwEmp.allownace_code " +
                          "Where alwEmp.emp_id='" + ((MasterList)lst_masterlist.SelectedItem).ListCode + "'" +
                          " AND std.isStdAlwn='1'";

            _dsAllownc = LogIn.HR_Connection.GetDataSet(_sql);

            #endregion

            #region View Employee Report  "EXEC sp_getEmployeeData"

            string _sqlDataNew = "EXEC sp_getEmployeeData '" + obj_frm._Code + "'";
            Console.WriteLine(_sqlDataNew.ToString());


            _dsEmp = LogIn.HR_Connection.GetDataSet(_sqlDataNew);

            if (!createDataSet(_dsPath, "ds_Emp.xsd"))
            {
                _dsEmp.WriteXml(_dsPath + "ds_Emp.xsd");
            }

            if (findReportPath(_rptPath, "rpt_employee.rpt"))
            {
                _rptDoc.Load(_rptPath + "rpt_employee.rpt");

                _rptDoc.Database.Tables[0].SetDataSource(_dsEmp);
                _rptDoc.Subreports[1].SetDataSource(_dsAllownc);
                _rptDoc.Subreports[0].SetDataSource(dt);
                DirLocation.ViewREPORT(_rptDoc, "Employee Details");
            }
            else
            {
                MessageBox.Show("rpt_employee.rpt " + " Report Does Not Exist");
            }

            #endregion

        }

        private void cmb_category_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_category.SelectedIndex > -1)
                {
                    Cls_shiftinajob_category objShiftForJ = Cls_shiftinajob_category.GetShiftByJobCatID(((Cls_JobCategory)cmb_category.SelectedItem)._Code);
                    if (objShiftForJ != null)
                        cmb_default_shift.SelectedItem = (Cls_Shift)Cls_Shift.GetShiftById(objShiftForJ._ShiftInJobCategory);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void txt_nicno_TextChanged(object sender, EventArgs e)
        {
            #region Old
            //try
            //{
            //    if (txt_nicno.Text.Length == 10)
            //    {
            //        String[] rs = NIC.Check_NIC(txt_nicno.Text);
            //        DateTime birth = DateTime.Parse(rs[0]);
            //        dt_birth.Value = birth;

            //        if (rs[1].ToString() == "Male")
            //        {
            //            rdo_male.Checked = true;
            //        }
            //        else
            //        {
            //            rdo_female.Checked = true;
            //        }
            //    }
            //    else
            //    {
            //        DateTime birth = DateTime.Parse("1/1/1999");
            //        rdo_male.Checked = false;
            //        rdo_female.Checked = false;
            //        dt_birth.Value = birth;
            //    }
            //}
            //catch (Exception)
            //{
            //}
            #endregion

            if (txt_nicno.Text.Length == 10 && Char.IsLetter(txt_nicno.Text[9]))
            {
                string[] nicInfo = NIC.Check_NIC_10(txt_nicno.Text);
                if (nicInfo != null)
                {
                    dt_birth.Value = DateTime.Parse(nicInfo[0].ToString());
                    if (nicInfo[1].ToString().Equals("Male"))
                        rdo_male.Checked = true;
                    else
                        rdo_female.Checked = true;
                }
                else
                    MessageBox.Show("Invalid NIC number.", "NIC Number", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (txt_nicno.Text.Length == 12 && Char.IsLetter(txt_nicno.Text[11]))
            {
                string[] nicInfo = NIC.Check_NIC_12(txt_nicno.Text);
                if (nicInfo != null)
                {
                    dt_birth.Value = DateTime.Parse(nicInfo[0].ToString());
                    if (nicInfo[1].ToString().Equals("Male"))
                        rdo_male.Checked = true;
                    else
                        rdo_female.Checked = true;
                }
                else
                    MessageBox.Show("Invalid NIC number.", "NIC Number", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                dt_birth.Value = DateTime.Now;
                rdo_female.Checked = false; rdo_male.Checked = false;
            }
        }

        private void toolBar1_ButtonClick_1(object sender, ToolBarButtonClickEventArgs e)
        {

        }

        private void pnl_other_controls_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }


    }
}