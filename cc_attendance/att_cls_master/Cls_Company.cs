using System;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;
using System.Text.RegularExpressions;

namespace cc_attendance.att_cls_master
{
    public class Cls_Company : ifc_masterobject
    {
        #region private variables
        private string mstr_code = "";
        private string mstr_des = "";
        private string mstr_add1 = "";
        private string mstr_add2 = "";
        private string mstr_add3 = "";
        private string mstr_add4 = "";
        private string mstr_errorcode = "";
        private string mstr_errorstring = "";
        
        private string mstr_comp_bankcode = "";
        private string mstr_comp_branch = "";
        private string mstr_comp_accno = "";
        private string mstr_comp_reg_no = ""; //   
        private string mstr_tel_no = "";
        private string mstr_fax_no = "";
        private string mstr_email_addr = "";
        private int mstr_processDate;
        private string mstr_DOC = "";
        
        #endregion

        public Cls_Company()
        {
        }

        public Cls_Company(string pcode, string pname, string padd1,
            string padd2, string padd3, string padd4, string comp_bankcode, string comp_branch,
            string comp_accno, string comp_reg_no, string tel_no, string fax_no, string email_addr,string procDate,string doc)
        {
            this._Code = pcode;
            this._Description = pname;
            this._Address1 = padd1;
            this._Address2 = padd2;
            this._Address3 = padd3;
            this._Address4 = padd4;
            this._CompnayBankCode = comp_bankcode;
            this._CompanyBankBranch = comp_branch;
            this._CompnayAccountNo = comp_accno;
            this._CompanyRegNo = comp_reg_no;
            this._TelephoneNo = tel_no;
            this._FaxNo = fax_no;
            this._EmailAddress = email_addr;
            this._DOC = doc;
            if(procDate.ToString().Trim().Length>0)
            this._ProcessDate = Convert.ToInt32(procDate);

        }

        #region Properties in class
        public string _DOC
        {
            get { return mstr_DOC; }
            set { mstr_DOC = value; }
        }
        public int _ProcessDate
        {
            get { return mstr_processDate; }
            set { mstr_processDate = value; }
        }
        public string _CompanyBankBranch
        {
            get { return mstr_comp_branch; }
            set { mstr_comp_branch = value; }
        }
        public string _CompnayBankCode
        {
            get { return mstr_comp_bankcode; }
            set { mstr_comp_bankcode = value; }
        }
        public string _CompnayAccountNo
        {
            get { return mstr_comp_accno; }
            set { mstr_comp_accno = value; }
        }
        public string _TelephoneNo
        {
            get { return mstr_tel_no; }
            set { mstr_tel_no = value; }
        }
        public string _CompanyRegNo
        {
            get { return mstr_comp_reg_no; }
            set { mstr_comp_reg_no = value; }
        }
        public string _FaxNo
        {
            get { return mstr_fax_no; }
            set { mstr_fax_no = value; }
        }
        public string _EmailAddress
        {
            get { return mstr_email_addr; }
            set { mstr_email_addr = value; }
        }
        public string _Address1
        {
            set { mstr_add1 = value; }
            get { return mstr_add1; }
        }
        public string _Address2
        {
            set { mstr_add2 = value; }
            get { return mstr_add2; }
        }
        public string _Address3
        {
            set { mstr_add3 = value; }
            get { return mstr_add3; }
        }
        public string _Address4
        {
            set { mstr_add4 = value; }
            get { return mstr_add4; }
        }
        public string _Errorstring
        {
            get { return mstr_errorstring; }
        }
        public string _Errorcode
        {
            get { return mstr_errorcode; }
        }
        #endregion

        #region ifc_masterobject Members

        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 15 && valid)
            {
                valid = isvalid(ToInsert, i);
                i++;
            }
            
            if (valid)
            {
                mstr_errorcode = "";
                mstr_errorstring = "";
            }
            return valid;
        }

        private bool isvalid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._Code.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company ID";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m00_00comp", this._Code, "comp_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "Please Enter Different Company ID this id is already exists";
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("m00_00comp", this._Code, "comp_id");
                        mstr_errorcode = "CVNRT";
                        mstr_errorstring = "No Record Found";
                    }

                    break;
                case 3:
                    valid = this._Description.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company name";
                    break;
                    
                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m00_00comp", this._Code,
                        "comp_id", this._Description, "comp_name");
                    mstr_errorcode = "DSBUV";
                    mstr_errorstring = "this Company name already exists";
                    break;
                case 5:
                    valid = this._CompanyRegNo.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company Register Number";
                    break;
               /* case 6:
                    valid = Regex.Match( this._CompanyRegNo.Trim(),"[A-Za-z]{2}[0-9]{2}" , RegexOptions.IgnoreCase ).Success;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Valid Company Register Number";
                    break;
                //case 6:
                //    valid = Cls_attn_utility_methods.IsValueUnique("m00_00comp", this._Code,
                //        "comp_id", this._CompanyRegNo, "comp_reg_no");
                //    mstr_errorcode = "DSBUV";
                //    mstr_errorstring = "this Company Register Number already exists";
                //    break;*/
                case 6:
                    valid = this._CompnayBankCode.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company Bank Code";
                    break;
                //case 8:
                //    valid = Cls_attn_utility_methods.IsValueUnique("m00_00comp", this._Code,
                //        "comp_id", this._CompnayBankCode, "comp_bankcode");
                //    mstr_errorcode = "DSBUV";
                //    mstr_errorstring = "this Company Bank Code exists";
                //    break;
                
                case 7:
                    valid = this._CompanyBankBranch.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company Branch";
                    break;
                case 8:
                    valid = this._CompnayAccountNo.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company Account Number";
                    break;
                case 9:
                    valid = this._TelephoneNo.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company Telephone Number";
                    break;
                case 10:
                    valid = this._FaxNo.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company Fax Number";
                    break;
                case 11:
                    valid = this._EmailAddress.Trim().Length != 0;
                    mstr_errorcode = "CCBNV";
                    mstr_errorstring = "Please Enter Company E-Mail Address";
                    break;
                case 12:
                    if (Cls_attn_utility_methods.ValueEquals("ss_settings", "ERETURNS", "set_id", "1", "set_name"))
                    {
                        valid = this._ProcessDate>0 && this._ProcessDate<32;
                        mstr_errorcode = "CCBNV";
                        mstr_errorstring = "Please Enter Valid Date";
                    }
                    break;
                case 13:
                    if (this._ProcessDate.ToString().Trim().Length > 0)
                    {
                        valid = this._ProcessDate > 0 && this._ProcessDate < 32;
                        mstr_errorcode = "CCBNV";
                        mstr_errorstring = "Please Enter Valid Date";
                    }
                    break;
                case 14:
                    if (Cls_attn_utility_methods.ValueEquals("ss_settings", "ERETURNS", "set_id", "1", "set_name"))
                    {
                        valid = this._DOC.Trim().Length != 0;
                        mstr_errorcode = "CCBNV";
                        mstr_errorstring = "Please Enter DOC Code";
                    }
                    break;
            }
            return valid;
        }
      
        public override bool Equals(object obj)
        {
            bool eql = true;
            Cls_Company objcomp = (Cls_Company)obj;
            eql = eql && objcomp._Code == this._Code;
            eql = eql && objcomp._Description == this._Description;
            eql = eql && objcomp._Address1 == this._Address1;
            eql = eql && objcomp._Address2 == this._Address2;
            eql = eql && objcomp._Address3 == this._Address3;
            eql = eql && objcomp._Address4 == this._Address4;
            
            return eql;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public void Insert(SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(GetInsertStatement());
        }

        public void Update(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public void Delete(SSLib.DBTransaction TrnxnName)
        {
            string sql = "delete from m00_00comp where comp_id='"+this._Code+"'";
            TrnxnName.addSqlstmt(sql);
        }

        public void DeleteCompany(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public bool Has_Trnxn()
        {
            bool has_rec = false;
            if (Cls_attn_utility_methods.ValueFoundInTable("m00_01dept", this._Code, "comp_id"))
            {
                has_rec = true;
            }            
            return has_rec;
        }

        public string _Code
        {
            get
            {
                return mstr_code;
            }
            set
            {
                mstr_code=value;
            }
        }

        public string _Description
        {
            get
            {
                return mstr_des;
            }
            set
            {
                mstr_des = value;
            }
        }
     
#endregion

        #region static methods

        public static Cls_Company getCompanyById(string pcode)
        {
            string sql = "SELECT * FROM m00_00comp where comp_id='" + pcode + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Company objcomp = null;
            if (dr != null)
            {
                 objcomp = new Cls_Company(dr["comp_id"].ToString(),
                    dr["comp_name"].ToString(),
                    dr["comp_address1"].ToString(),
                    dr["comp_address2"].ToString(),
                    dr["comp_address3"].ToString(),
                    dr["comp_address4"].ToString(),
                    dr["comp_bankcode"].ToString(),
                    dr["comp_branch"].ToString(),
                    dr["comp_accno"].ToString(),
                    dr["comp_reg_no"].ToString(),
                    dr["tel_no"].ToString(),
                    dr["fax_no"].ToString(),
                    dr["email_addr"].ToString(),
                    dr["process_date"].ToString(),
                    dr["doc"].ToString());

            }
            return objcomp;
        }

        public static Cls_Company getCompanyByName(string pdes)
        {
            string sql = "SELECT * FROM m00_00comp where comp_name='" +pdes+ "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_Company objcomp = null;
            if (dr != null)
            {
                objcomp = Cls_Company.getCompanyById(dr["comp_id"].ToString());
            }
            return objcomp;
        }

        public static Cls_Company[] getAllCompany()
        {
            string sql = "SELECT * FROM m00_00comp Order by comp_name";
            DataTable dt= LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null; 
            int no_of_rows=dt.Rows.Count;
            Cls_Company[] objcomp=new Cls_Company[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                objcomp[i] =  Cls_Company.getCompanyById(dr["comp_id"].ToString());

            }
            return objcomp;
        }

        private String GetInsertStatement()
        {
            string sql = "INSERT INTO m00_00comp(comp_id";
            #region SetFields of Insert Statement

            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_name", this._Description);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_address1", this._Address1);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_address2", this._Address2);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_address3", this._Address3);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_address4", this._Address4);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_reg_no", this._CompanyRegNo );
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_bankcode", this._CompnayBankCode);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_branch", this._CompanyBankBranch );
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "comp_accno", this._CompnayAccountNo);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "tel_no", this._TelephoneNo);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "fax_no", this._FaxNo);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "email_addr", this._EmailAddress);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "process_date", this._ProcessDate);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "doc", this._DOC);
            sql += ")values('" + this._Code + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address1, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address2, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address3, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Address4, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._CompanyRegNo ,true );
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._CompnayBankCode , true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._CompanyBankBranch , true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._CompnayAccountNo , true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._TelephoneNo , true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._FaxNo , true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._EmailAddress , true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._ProcessDate, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._DOC, true);
            sql += ")";
            #endregion
            return sql;
        }
        #endregion
    }
}
