using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using SSLib;
using SSLib.Classes;
//using cc_attendance.att_cls_master;
//using cc_attendance.att_cls_trnxn;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_trnxn
{
    class Cls_schema_details : ifc_masterobject
    {
        #region Private Variables
        private string mstr_errorcode;
        private string mstr_errorstring;
        private string tableName;
        private string fieldId;
        private string fieldName;
        private string dataType;
        private bool usedInInstltn;
        private bool isRequired;
        private string[] allowedTables;
        #endregion

        #region Public Properties
        public string _Mstr_errorcode
        {
            get { return mstr_errorcode; }
            set { mstr_errorcode = value; }
        }

        public string _Mstr_errorstring
        {
            get { return mstr_errorstring; }
            set { mstr_errorstring = value; }
        }

        public string _TableName
        {
            get { return tableName; }
            set { tableName = value; }
        }

        public string _FieldId
        {
            get { return fieldId; }
            set { fieldId = value; }
        }

        public string _FieldName
        {
            get { return fieldName; }
            set { fieldName = value; }
        }

        public string _DataType
        {
            get { return dataType; }
            set { dataType = value; }
        }

        public bool _UsedInInstltn
        {
            get { return usedInInstltn; }
            set { usedInInstltn = value; }
        }

        public bool _IsRequired
        {
            get { return isRequired; }
            set { isRequired = value; }
        }
        #endregion

        #region Constructors
        public Cls_schema_details() { }

        public Cls_schema_details(string tblName, string fldId, string fldName, string dtType, 
            bool usdInIns, bool isReq)
        {
            this._TableName = tblName;
            this._FieldId = fldId;
            this._FieldName = fldName;
            this._DataType = dtType;
            this._UsedInInstltn = usdInIns;
            this._IsRequired = isReq;
        }
        #endregion

        #region ifc_masterobject Members

        public string Code
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        public string Description
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }
        
        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 7 && valid)
            {
                valid = IsValid(ToInsert, i);
                i++;
            }
            return valid;
        }

        public bool CheckTableName(string tableName)
        {
            bool found = false;
            string[] allowedTables = AllowedTables();
            foreach (string allowedTable in allowedTables)
            {
                if (allowedTable.Equals(tableName))
                {
                    found = true;
                    break;
                }
            }
            return found;
        }

        public bool IsValid(bool toInsert, int i)
        {
            bool valid = true;
            switch (i)
            {
                case 1:
                    valid = this._TableName.ToString().Trim().Length != 0;
                    _Mstr_errorcode = "CCBNV";
                    _Mstr_errorstring = "Please specify the table name.";
                    break;

                case 2:
                    valid = CheckTableName(this._TableName);
                    _Mstr_errorcode = "CCBNV";
                    _Mstr_errorstring = "Invalid table name or the table is not allowed to modify.";
                    break;

                case 3:
                    valid = this._FieldId.ToString().Trim().Length != 0;
                    _Mstr_errorcode = "CCBNV";
                    _Mstr_errorstring = "Please specify the field ID.";
                    break;

                case 4:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("ss_schema", this._FieldId, "var_fieldID");
                        _Mstr_errorcode = "CSBUV";
                        _Mstr_errorstring = "Field ID already exists.";
                        break;
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("ss_schema", this._FieldId, "var_fieldID");
                        _Mstr_errorcode = "CVNRT";
                        _Mstr_errorstring = "No record found.";
                        break;
                    }

                case 5:
                    valid = this._FieldName.ToString().Trim().Length != 0;
                    _Mstr_errorcode = "CCBNV";
                    _Mstr_errorstring = "Please specify the field name.";
                    break;

                case 6:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("ss_schema", this._FieldName, "var_fld_refname");
                        _Mstr_errorcode = "CCBNV";
                        _Mstr_errorstring = "Field name already exists.";
                        break;
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("ss_schema", this._FieldName, "var_fld_refname");
                        _Mstr_errorcode = "CCBNV";
                        _Mstr_errorstring = "No record found.";
                        break;
                    }
            }
            return valid;
        }

        public void Insert(DBTransaction trnxn)
        {
            trnxn.addSqlstmt(GetInsertSql());
        }

        public void Update(string sqlstmt, DBTransaction trnxn)
        {
            trnxn.addSqlstmt(sqlstmt);
        }

        public void Delete(string sqlstmt, DBTransaction trnxn)
        {
            trnxn.addSqlstmt(DeleteSchemaDetails(this._TableName, this._FieldName));
        }
        #endregion

        #region Public Methods
        public static Cls_schema_details GetFieldAttributes(string tableName, string filedName)
        {
            Cls_schema_details temp = new Cls_schema_details();
            string sql = "SELECT * FROM ss_schema WHERE table_name = '" + tableName + "' AND var_fieldID = '" + filedName + "'";
            DataRow row = LogIn.HR_Connection.GetSingleRow(sql);
            temp._TableName = row["table_name"].ToString();
            temp._FieldId = row["var_fieldID"].ToString();
            temp._FieldName = row["var_fld_refname"].ToString();
            temp._DataType = row["var_data_type"].ToString();
            temp._UsedInInstltn = (row["used_in_installation"]).ToString() == "1" ? true : false;
            temp._IsRequired = (row["is_required"]).ToString() == "1" ? true : false;
            return temp;
        }

        public static DataTable GetAllFieldNames(string tableName)
        {
            string sql = "SELECT var_fieldID FROM ss_schema WHERE table_name = '" + tableName + "'";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            return dataTable;
        }

        public static DataTable GetControlList(string tableName)
        {
            string sql = "SELECT var_fieldID, var_fld_refname, var_data_type FROM ss_schema WHERE table_name = '" + tableName + "'";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            return dataTable;
        }

        public static Cls_schema_details[] GetRequiredFields(string tableName)
        {
            string sql = "SELECT * FROM ss_schema WHERE table_name = '" + tableName + "' AND is_required = '1'";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            int size = dataTable.Rows.Count;
            Cls_schema_details[] schemaDetails = new Cls_schema_details[size];
            int i = 0;
            foreach (DataRow row in dataTable.Rows)
            {
                bool usdinins = row["used_in_installation"].ToString() == "1" ? true : false;
                bool isreq = row["is_required"].ToString().ToString() == "1" ? true : false;
                schemaDetails[i] = new Cls_schema_details();
                schemaDetails[i]._FieldId = row["var_fieldID"].ToString();
                schemaDetails[i]._FieldName = row["var_fld_refname"].ToString();
                schemaDetails[i]._DataType = row["var_data_type"].ToString();
                schemaDetails[i]._UsedInInstltn = usdinins;
                schemaDetails[i]._IsRequired = isreq;

                if (i == size - 1) { break; }
                i++;
            }
            return schemaDetails;
        }

        public string GetInsertSql()
        {
            char usdInIns = this._UsedInInstltn ? '1' : '0';
            char isReq = this._IsRequired ? '1' : '0';
            string sql = "INSERT INTO ss_schema(table_name, var_fieldID, var_fld_refname, var_data_type, used_in_installation, is_required) VALUES('" 
                + this._TableName + "', '" 
                + this._FieldId + "', '" 
                + this._FieldName + "', '" 
                + this._DataType + "', '" 
                + usdInIns + "', '" 
                + isReq + "')";
            return sql;
        }

        public bool FieldHasData(string tableName, string fieldName)
        {
            bool hasData = false;
            string sql = "SELECT CASE WHEN " + fieldName + " IS NULL OR " + fieldName + " = \'\' THEN 'NULL' ELSE " + fieldName + " END AS " + fieldName + " FROM " + tableName + "";
            DataTable dataTable = LogIn.HR_Connection.GetDataTable(sql);
            foreach (DataRow row in dataTable.Rows)
            {
                if (row[0].ToString() != "NULL")
                {
                    hasData = true;
                    Console.WriteLine(row[0].ToString());
                    break;
                }
            }
            return hasData;
        }

        public void AddField(DBTransaction trnxn)
        {
            string datatype = this._DataType == "string" ? "VARCHAR(50)" : "DATETIME";
            string sql = "ALTER TABLE " + this._TableName + " ADD " + this._FieldId + " " + datatype + "";
            trnxn.addSqlstmt(sql);
        }

        public string DeleteSchemaDetails(string tableName, string fieldName)
        {
            string sql = string.Empty;
            if (!FieldHasData(tableName, fieldName))
            {
                sql = "DELETE FROM ss_schema WHERE table_name = '" + tableName + "' AND var_fld_refname = '" + fieldName + "'";
            }
            return sql;
        }

        public string[] AllowedTables()
        {
            allowedTables = new string[]
            { 
                "m01_00employee" 
            };
            return allowedTables;
        }
        #endregion
    }
}
