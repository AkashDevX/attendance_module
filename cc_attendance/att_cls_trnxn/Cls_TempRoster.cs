using System;
using System.Collections.Generic;
using System.Text;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Windows.Forms;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using System.IO;
namespace cc_attendance.att_cls_trnxn
{
    class Cls_TempRoster
    {
        private string errorText;
        public string ErrorText
        {
            get { return errorText; }
            set { errorText = value; }
        }

        private int rowno;
        public int Rowno
        {
            get { return rowno; }
            set { rowno = value; }
        }

        private string file_name;
        public string Filename
        {
            get { return file_name; }
            set { file_name = value; }
        }

        private string error_msg;
        public string Errormsg
        {
            get { return error_msg; }
            set { error_msg = value; }
        }

        private char valid;
        public char ValidStatus
        {
            get { return valid; }
            set { valid = value; }
        }

        private int emp_id_len;
        public int Emp_id_len
        {
            get { return emp_id_len; }
            set { emp_id_len = value; }
        }


        private string emp_id;
        public string EmployeeID
        {
            get 
            {
                if ((0 < emp_id.Length) && (emp_id.Length < Emp_id_len))
                {
                   emp_id = emp_id.PadLeft(Emp_id_len, '0');
                }
                return emp_id; 
            }
            set { emp_id = value; }
        }

        private DateTime ros_date;
        public DateTime RosterDate
        {
            get { return ros_date; }
            set { ros_date = value; }
        }

        private string workRule;
        public string WorkRule
        {
            get { return workRule; }
            set { workRule = value; }
        }

        public Cls_TempRoster()
        {
        }

        public Cls_TempRoster(int rowNo, string file_name, string error_msg, char valid,
            string emp_id, DateTime ros_date, string workRule)
        {
            this.Rowno = rowNo;
            this.Filename = file_name;
            this.Errormsg = error_msg;
            this.ValidStatus = valid;
            this.EmployeeID = emp_id;
            this.RosterDate = ros_date;
            this.WorkRule = workRule;
            this.Emp_id_len = int.Parse(Cls_settings.Get_Setting("EIDL")._Setting_Value);
        }


        public ClsValid GetErrorS(Cls_TempRoster objRost)
        {
            bool validRec = false;
            ClsValid errorMessage = null;


            if ((objRost.WorkRule == "") || (objRost.EmployeeID == "") || (DateTime.Parse(objRost.RosterDate.ToString("yyyy/MM/dd")) == DateTime.Parse("1999/1/1")))
            {
                errorMessage = new ClsValid(ERRORS.EMPTY_VALUE_FOUND.ToString(), '0');
                return errorMessage;
            }
            else
            {

                validRec = (cls_employee.Get_EmployeeByID(objRost.EmployeeID)) != null;
                if (validRec == false)
                {

                    errorMessage = new ClsValid(ERRORS.EMPLOYEE_NOT_FOUND.ToString(), '0');
                    return errorMessage;
                }
                else
                {
                    validRec = (cls_employee.Get_EmployeeByID(objRost.EmployeeID)._Active != '0');
                    if (validRec == false)
                    {
                        errorMessage = new ClsValid(ERRORS.EMPLOYEE_NOT_ACTIVE.ToString(), '0');
                        return errorMessage;
                    }
                    else
                    {
                        //validRec = (Cls_Roster.GetRosterByEmpIDRosterDate(objRost.EmployeeID, objRost.RosterDate)) == null;
                        //if (validRec == false)
                        //{
                        //    errorMessage = new ClsValid(ERRORS.ALREADY_ASSIGNED_A_ROSTER_FOR_THIS_EMPLOYEE.ToString(), '0');
                        //    return errorMessage;
                        //}

                        //do not check the std roster table- when inserting record, it will delete the record and update with the latest
                        validRec = (GetRostersByEmpIDDate(objRost.EmployeeID, objRost.RosterDate,objRost.Rowno)) == null;
                        if (validRec == false)
                        {
                            errorMessage = new ClsValid(ERRORS.ALREADY_ASSIGNED_A_ROSTER_FOR_THIS_EMPLOYEE.ToString(), '0');
                            return errorMessage;
                        }

                    }
                }
             
                validRec = (Cls_WorkRule.GetWorkRuleById(objRost.WorkRule)) != null;
                if (validRec == false)
                {
                    errorMessage = new ClsValid(ERRORS.INVALID_WORKRULE_FOUND.ToString(), '0');
                    return errorMessage;
                }

              

            }

            return new ClsValid("", '1');
            
        }

        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 2 && valid)
            {
                valid = isvalid(ToInsert, i);
                i++;
            }
            return valid;
        }

        private bool isvalid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = !Cls_attn_utility_methods.ValueFoundInTable("tmp_t01_02roster", this.Filename, "file_name");
                    ErrorText = "This file(" + this.Filename +") has already been downloded, Do you want to delete all previous data and \n " +
                        "Insert new data again?";
                    break;

            }
            return valid;
        }      

        public void Insert(SSLib.DBTransaction TrnxnName,DataTable dtb)
        {
            TrnxnName.addSqlstmts(GetInsertStmts(dtb));
        }

        public void Update(SSLib.DBTransaction TrnxnName, string sql)
        {
            TrnxnName.addSqlstmt(sql);
        }

        public void Delete(SSLib.DBTransaction TrnxnName, string sql)
        {
            TrnxnName.addSqlstmt(sql);
        }

        public enum ERRORS
        {
            EMPLOYEE_NOT_FOUND = 0,
            EMPLOYEE_NOT_ACTIVE = 1,
            HAVE_ANOTHER_RECORD_FOR_THE_SAME_DATE = 2,
            EMPTY_VALUE_FOUND = 3,
            INVALID_VALUES_FOUND = 4,
            INVALID_WORKRULE_FOUND= 5,
            INVALID_DATE_FOUND = 6,
            ALREADY_ASSIGNED_A_ROSTER_FOR_THIS_EMPLOYEE = 7

        }

        private string[] GetInsertStmts(DataTable dtb)
        {
            
            List<string> lstSql = new List<string>();
            try
            {
                for (int i = 0; i < dtb.Rows.Count; i++)
                {

                    DataRow dr = dtb.Rows[i];
                    this.Filename = this.Filename;
                    this.Errormsg = "";
                    this.ValidStatus = 'p';
                    this.EmployeeID = dr["emp_id"].ToString();

                    DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                    if (dr["roster_date"].ToString().Trim().Length != 0)
                    { tmp_date = DateTime.Parse(dr["roster_date"].ToString()).Date; }

                    this.RosterDate = tmp_date;
                    this.WorkRule = dr["work_rule"].ToString();

                    lstSql.Add("INSERT INTO tmp_t01_02roster(file_name,error_msg,valid,emp_id,ros_date,work_rule)"
                    + " VALUES('" + this.Filename + "','" + this.Errormsg + "','" + ValidStatus + "','" + this.EmployeeID + "','" + this.RosterDate + "','" + this.WorkRule + "')");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return lstSql.ToArray();
        }

        public static Cls_TempRoster GetRosterByRowNo(int rowNo)
        {
            string sql = "SELECT * FROM tmp_t01_02roster where rowno = " + rowNo + "";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_TempRoster objRoster =null;

            if (dr != null)
            {
                DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                if (dr["ros_date"].ToString().Trim().Length != 0)
                { tmp_date = DateTime.Parse(dr["ros_date"].ToString()).Date; }

                objRoster = new Cls_TempRoster(int.Parse("0" + dr["rowno"].ToString()), dr["file_name"].ToString(), dr["error_msg"].ToString(),
                    char.Parse(dr["valid"].ToString()), dr["emp_id"].ToString(), tmp_date, dr["work_rule"].ToString());
            }

            return objRoster;
        }

        public static Cls_TempRoster[] GetAllRosters()
        {
            string sql = "SELECT * FROM tmp_t01_02roster";
            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int rowCount = dtb.Rows.Count;
            Cls_TempRoster[] objRost = new Cls_TempRoster[rowCount];

            if (rowCount > 0)
            {
                for (int i = 0; i < rowCount; i++)
                {
                    dr = dtb.Rows[i];
                    objRost[i] = Cls_TempRoster.GetRosterByRowNo(int.Parse( dr["rowno"].ToString()));
                }
                
            }
            return objRost;
        }

        public static Cls_TempRoster[] GetAllRosters(string fileName)
        {
            string sql = "SELECT * FROM tmp_t01_02roster WHERE file_name = '"+ fileName.Trim() +"'";
            DataTable dtb = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int rowCount = dtb.Rows.Count;
            Cls_TempRoster[] objRost = new Cls_TempRoster[rowCount];

            if (rowCount > 0)
            {
                for (int i = 0; i < rowCount; i++)
                {
                    dr = dtb.Rows[i];
                    objRost[i] = Cls_TempRoster.GetRosterByRowNo(int.Parse(dr["rowno"].ToString()));
                }

            }
            return objRost;
        }

        public static Cls_TempRoster GetRostersByEmpIDDate(string emp_id, DateTime date, int rowNo)
        {
            string sql = "SELECT * FROM tmp_t01_02roster WHERE emp_id = '" + emp_id.Trim() + "' AND ros_date = '" + date.ToString("yyyy/MM/dd") + "' AND rowno != " + rowNo;
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_TempRoster objRoster = null;

            if (dr != null)
            {
                DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                if (dr["ros_date"].ToString().Trim().Length != 0)
                { tmp_date = DateTime.Parse(dr["ros_date"].ToString()).Date; }

                objRoster = new Cls_TempRoster(int.Parse("0" + dr["rowno"].ToString()), dr["file_name"].ToString(), dr["error_msg"].ToString(),
                    char.Parse(dr["valid"].ToString()), dr["emp_id"].ToString(), tmp_date, dr["work_rule"].ToString());

            }
            return objRoster;
        }

        public static bool HasInvalidData()
        {
            return LogIn.HR_Connection.GetDataTable("SELECT * FROM tmp_t01_02roster WHERE valid = '0' AND valid = 'P'").Rows.Count > 0;
        }

        public static bool RemoveDuplicatesOrgnRost(Cls_TempRoster objRost,DBTransaction trnxan)
        {
            string sql = "SELECT * FROM t01_02roster where emp_id = '" + objRost.EmployeeID + "' AND ros_date = '" + objRost.RosterDate.ToString("yyyy/MM/dd") + "'";
            if (LogIn.Suite_Connection.GetDataTable(sql).Rows.Count > 0)
            {
                trnxan.addSqlstmt("DELETE t01_02roster where emp_id = '" + objRost.EmployeeID + "' AND ros_date = '" + objRost.RosterDate.ToString("yyyy/MM/dd") + "'");
                return trnxan.executeTrnxn();
            }
            else
            {
                return false;
            }
        }
    }

    public class ClsValid
    {
        private string errorText;
        public string ErrorText
        {
            get { return errorText; }
            set { errorText = value; }
        }

        private char validStatus;
        public char ValidStatus
        {
            get { return validStatus; }
            set { validStatus = value; }
        }

        public ClsValid(string errorText, char validStatus)
        {
            this.ErrorText = errorText;
            this.ValidStatus = validStatus;
        }
    }
}
