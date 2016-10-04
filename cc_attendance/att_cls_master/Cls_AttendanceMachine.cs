using System;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;
using cc_scheduled_payroll.sch_cls_trnxns;
using System.Collections.Generic;

namespace cc_attendance.att_cls_master
{
    public class Cls_AttendanceMachine : ifc_masterobject
    {
        #region private variables
        //for collecting pndng machines 
        private static List<Cls_AttendanceMachine> rtnAttMacs = new List<Cls_AttendanceMachine>();


        private string mstr_code = "";
        private string mstr_name = "";
        private string mstr_location = "";
        private string mstr_errorstring = "";
        private string mstr_errorcode = ""; 

        //============== Addded On 2011-03-21

        private string mstr_machineNUm;
        private string mstr_licenNum;
        private string mstr_baudRate;

        private string isUsb;
        private string isnetwork;
        private string isComport;
        private string isProtocol;

        private string nComport;
        private string ntime;
        private string nTpNum;

        private string nTcPip;
        private string nPortNum;
        private string nPassword;
        private string nWaitTime;

        private string deviceModel;//2014-01-02  

        #endregion

        public Cls_AttendanceMachine()
        {
            //
        }

        public Cls_AttendanceMachine(string pcode, string pname, string plocation)
        {
            this._Code = pcode;
            this._Description = pname;
            this._Location = plocation;
        }
        
        #region Properties

        public string _Location
        {
            set { mstr_location = value; }
            get { return mstr_location; }
        }
        public string _Errorstring
        {
            get { return mstr_errorstring; }
        }
        public string _Errorcode
        {
            get { return mstr_errorcode; }
        }  

        #region added for New Data Communication

        private string isModem;
        public string ISModem
        {
            get { return this.isModem; }
            set { this.isModem = value; }
        }


        public string MachineNum
        {
            get { return this.mstr_machineNUm; }
            set { this.mstr_machineNUm = value; }
        }
        public string LlicenNum
        {
            get { return this.mstr_licenNum; }
            set { this.mstr_licenNum = value; }
        }
        public string BaudRate
        {
            get { return this.mstr_baudRate; }
            set { this.mstr_baudRate = value; }
        }
        public string IsUsb
        {
            get { return this.isUsb; }
            set { this.isUsb = value; }
        }
        public string Isnetwork
        {
            get { return this.isnetwork; }
            set { this.isnetwork = value; }
        }
        public string IsComport
        {
            get { return this.isComport; }
            set { this.isComport = value; }
        }
        public string IsProtocol
        {
            get { return this.isProtocol; }
            set { this.isProtocol = value; }
        }
        public string ComportNum 
        {
            get { return this.nComport; }
            set { this.nComport = value; }
        }
        public string WaitTime
        {
            get { return this.ntime; }
            set { this.ntime = value; }
        }
        public string TelephoneNum
        {
            get { return this.nTpNum; }
            set { this.nTpNum = value; }
        }
        public string TCPIPN 
        {
            get { return this.nTcPip; }
            set { this.nTcPip = value; }
        }
        public string PortNUmber
        {
            get { return this.nPortNum; }
            set { this.nPortNum = value; }
        }
        public string PasswordN 
        {
            get { return this.nPassword; }
            set { this.nPassword = value; }
        }
        public string TimeResponse 
        {
            get { return this.nWaitTime; }
            set { this.nWaitTime = value; }
        }

        public string DeviceModel
        {
            get { return deviceModel; }
            set { deviceModel = value; }
        }


        public Cls_AttendanceMachine(string pcode, string pname, string plocation, string PmacName, string pLinNum, string pbaud, string _usb, string _com, string _network, string _protocol, string pComNUm, string pWt, string pTel, string pIP, string pPort, string pPass, string pTime, string _Modem, string deviceModel)
        {            
            this._Code = pcode;         
            this._Description = pname; 
            this._Location = plocation;  
            this.MachineNum = PmacName; 
            this.LlicenNum = pLinNum;  
            this.BaudRate = pbaud;     
            this.IsUsb = _usb;          
            this.Isnetwork = _network;  
            this.IsComport = _com;      
            this.IsProtocol = _protocol; 
            this.ComportNum = pComNUm;     
            this.WaitTime = pWt;        
            this.TelephoneNum = pTel;   
            this.TCPIPN = pIP;         
            this.PortNUmber = pPort;     
            this.PasswordN = pPass;     
            this.TimeResponse = pTime;  
            this.ISModem = _Modem;
            this.DeviceModel = deviceModel;
        }
       
#endregion

        #endregion

        #region ifc_masterobject Members

        public bool Valid(bool ToInsert)
        {
            bool valid = true;
            int i = 1;
            while (i < 8 && valid)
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
                    mstr_errorstring = "Please Enter Machine ID ";
                    break;
                case 2:
                    if (toInsert)
                    {
                        valid = !Cls_attn_utility_methods.ValueFoundInTable("m03_00attendance_machine", this._Code, "mac_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "Please Enter Different Machine Id ";
                    }
                    else
                    {
                        valid = Cls_attn_utility_methods.ValueFoundInTable("m03_00attendance_machine", this._Code, "mac_id");
                        mstr_errorcode = "CSBUV";
                        mstr_errorstring = "Please Enter Different Machine Id ";
                    }
                    break;
                case 3:
                    valid = this._Description.Trim().Length != 0;
                    mstr_errorcode = "DCBNV";
                    mstr_errorstring = "Please Enter Machine Name";
                    break;
                case 4:
                    valid = Cls_attn_utility_methods.IsValueUnique("m03_00attendance_machine", this._Code, "mac_id", this._Description, "mac_name");
                    mstr_errorcode = "DSBUV";
                    mstr_errorstring = "Please Enter Different Name this name is exists";
                    break;
                case 5:
                    valid = this._Location.Trim().Length != 0;
                    mstr_errorstring = "Please Enter Location";
                    mstr_errorcode = "LCBNV";
                    break;

                case 6:
                    if (this.ISModem == "1")
                    {
                        if ((this.TelephoneNum.Trim().Length == 0) || (this.WaitTime.Trim().Length ==0))
                        {
                            valid = false;
                            mstr_errorstring = "Invalid Data...!";
                            mstr_errorcode = "INDET";
                        }
                    }
                    break;

                case 7:
                    if (this.Isnetwork == "1")
                    {
                        if ((this.PortNUmber.Trim().Length == 0) || (this.TCPIPN.Trim().Length == 0 )|| (this.PasswordN.Trim().Length == 0) || (this.TimeResponse.Trim().Length == 0))
                        {
                            valid = false;
                            mstr_errorstring = "Invalid Data...!";
                            mstr_errorcode = "INDET";
                        }
                    }
                    break;

            }
            return valid;
        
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
            string sqlstmt = "delete from m03_00attendance_machine where mac_id='" + this._Code + "'"; 
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public override bool Equals(object obj)
        {
            bool state = true;
            Cls_AttendanceMachine comobj = (Cls_AttendanceMachine)obj;
            state = this._Location == comobj._Location;
            state = state && this._Code == comobj._Code;
            state = state && this._Description == comobj._Description;

            return state;
        }

        public void DeleteMachine(string sqlstmt, SSLib.DBTransaction TrnxnName)
        {
            TrnxnName.addSqlstmt(sqlstmt);
        }

        public bool Has_Trnxn()
        {
            bool has_rec = false;
            if(Cls_attn_utility_methods.ValueFoundInTable("t00_00download_hdr", this._Code, "mac_id"))
            {
                has_rec = true;
            }
            return has_rec;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public string _Code
        {
            get{return mstr_code;}
            set{mstr_code=value;}
        }

        public string _Description
        {
            get{return mstr_name;}
            set{mstr_name=value;} 
        }

        #endregion

        private String GetInsertStatement()
        {
            //string sql = "INSERT INTO m03_00attendance_machine(mac_id";
            //#region SetFields of Insert Statement

            //sql = cls_CreateInsert.InsertFldNameinSQL(sql, "mac_name", this._Description);
            //sql = cls_CreateInsert.InsertFldNameinSQL(sql, "location", this._Location);
            //sql += ")values('" + this._Code + "'";
            //#endregion
            //#region Set Values to Fields
            //sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            //sql = cls_CreateInsert.InsertValueinSQL(sql, this._Location, true);
            //sql += ")";
            //#endregion
            //return sql;

            string sql = "INSERT INTO m03_00attendance_machine(mac_id";
            #region SetFields of Insert Statement

            //MachineNum,LlicenNum,BaudRate,ComportNum,WaitTime,TelephoneNum,TCPIPN,PortNUmber,PasswordN,TimeResponse
            //IsUsb,Isnetwork,IsComport,IsProtocol,ISModem


            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "mac_name", this._Description);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "location", this._Location);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nLicenNum", this.LlicenNum);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nBaudRate", this.BaudRate);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nMachineNum", this.MachineNum);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nCompNum", this.ComportNum);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nTeleNum", this.TelephoneNum);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nWaitdTime", this.WaitTime);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "IsUsb", this.IsUsb);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "IsCom", this.IsComport);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "IsNetwork", this.Isnetwork);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "isModem", this.ISModem);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "isProtocol", this.IsProtocol);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "IpAddress", this.TCPIPN);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "netPortNum", this.PortNUmber);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nPasword", this.PasswordN);
            sql = cls_CreateInsert.InsertFldNameinSQL(sql, "nTimeOut", this.TimeResponse);

            sql += ")values('" + this._Code + "'";
            #endregion
            #region Set Values to Fields
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Description, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this._Location, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.LlicenNum, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.BaudRate, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.MachineNum, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.ComportNum, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.TelephoneNum, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.WaitTime, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.IsUsb, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.IsComport, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.Isnetwork, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.ISModem, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.IsProtocol, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.TCPIPN, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.PortNUmber, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.PasswordN, true);
            sql = cls_CreateInsert.InsertValueinSQL(sql, this.TimeResponse, true);

            sql += ")";
            #endregion
            Console.Write(sql.ToString());
            return sql;
        }

        public static Cls_AttendanceMachine getMachineById(string pcode)
        {
           
            string sql = "SELECT * FROM m03_00attendance_machine where mac_id='" + pcode + "'";
            Console.Write(sql);
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_AttendanceMachine objmac = new Cls_AttendanceMachine(dr["mac_id"].ToString(),
                dr["mac_name"].ToString(),
                dr["location"].ToString(),
                dr["nMachineNum"].ToString(),
                dr["nLicenNum"].ToString(),
                dr["nBaudRate"].ToString(),
                dr["IsUsb"].ToString(),
                dr["IsCom"].ToString(),
                dr["IsNetwork"].ToString(),
                dr["isProtocol"].ToString(),
                dr["nCompNum"].ToString(),
                dr["nWaitdTime"].ToString(),
                dr["nTeleNum"].ToString(),
                dr["IpAddress"].ToString(),
                dr["netPortNum"].ToString(),
                dr["nPasword"].ToString(),
                dr["nTimeOut"].ToString(),
                dr["isModem"].ToString(),
                dr["dev_model"].ToString());
               
            return objmac;
        }

        public static Cls_AttendanceMachine getMachinByName(string pname)
        {
            string sql = "SELECT * FROM m03_00attendance_machine where mac_name='" + pname + "'";
            DataRow dr = LogIn.HR_Connection.GetSingleRow(sql);
            Cls_AttendanceMachine objmac = new Cls_AttendanceMachine(dr["mac_id"].ToString(),
                dr["mac_name"].ToString(),
                dr["location"].ToString(),
                dr["nMachineNum"].ToString(),
                dr["nLicenNum"].ToString(),
                dr["nBaudRate"].ToString(),
                dr["IsUsb"].ToString(),
                dr["IsCom"].ToString(),
                dr["IsNetwork"].ToString(),
                dr["isProtocol"].ToString(),
                dr["nCompNum"].ToString(),
                dr["nWaitdTime"].ToString(),
                dr["nTeleNum"].ToString(),
                dr["IpAddress"].ToString(),
                dr["netPortNum"].ToString(),
                dr["nPasword"].ToString(),
                dr["nTimeOut"].ToString(),
                dr["isModem"].ToString(),
                dr["dev_model"].ToString());
            return objmac;
        }
        public static Cls_AttendanceMachine[] Get_pending_bms_to_download( Cls_sch_exec_log[] objLogs)
        {
            //get all attendance machines in the database
            Cls_AttendanceMachine[] objMchns = Cls_AttendanceMachine.getAllMachine();
            
            foreach (Cls_AttendanceMachine objMac in objMchns)
            {
                if (objLogs.Length > 0)
                {
                    foreach (Cls_sch_exec_log objLog in objLogs)
                    {

                        if (Download_status(objLog.Exec_Id, objMac._Code).Equals('N'))
                        {
                            AddNewAttMac(objMac);
                        }
                        else if (Download_status(objLog.Exec_Id, objMac._Code).Equals('F'))
                        {
                            AddNewAttMac(objMac);
                        }
                    }
                }
                else
                {
                    AddNewAttMac(objMac);
                }
            }

            return rtnAttMacs.ToArray();
        }

        public static char Download_status(string _execId, string _macId)
        {
            char rtnChar = 'N';
            Cls_accessed_machine objAccMch = Cls_accessed_machine.GetFailedAccessedMachine(_execId, _macId);
            if (objAccMch != null)
            {
                if(!objAccMch.Execution_Result)
                {                  
                        rtnChar = 'F';
                }
            }
            else
            {
                rtnChar = 'N';
            }
            return rtnChar;
        }

        private static void AddNewAttMac(Cls_AttendanceMachine objMachn)
        {
            if (!rtnAttMacs.Contains(objMachn))
            {
                if(!rtnAttMacs.Contains(objMachn))
                rtnAttMacs.Add(objMachn);
            }
        }

        public static Cls_AttendanceMachine[] getAllMachine()
        {
            string sql = "SELECT * FROM m03_00attendance_machine Order by mac_name";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            DataRow dr = null;
            int no_of_rows = dt.Rows.Count;
            Cls_AttendanceMachine[] objmac = new Cls_AttendanceMachine[no_of_rows];
            for (int i = 0; i < no_of_rows; i++)
            {
                dr = dt.Rows[i];
                objmac[i] = new Cls_AttendanceMachine(dr["mac_id"].ToString(),
                dr["mac_name"].ToString(),
                dr["location"].ToString(),
                dr["nMachineNum"].ToString(),
                dr["nLicenNum"].ToString(),
                dr["nBaudRate"].ToString(),
                dr["IsUsb"].ToString(),
                dr["IsCom"].ToString(),
                dr["IsNetwork"].ToString(),
                dr["isProtocol"].ToString(),
                dr["nCompNum"].ToString(),
                dr["nWaitdTime"].ToString(),
                dr["nTeleNum"].ToString(),
                dr["IpAddress"].ToString(),
                dr["netPortNum"].ToString(),
                dr["nPasword"].ToString(),
                dr["nTimeOut"].ToString(),
                dr["isModem"].ToString(),
                dr["dev_model"].ToString());
            }
            return objmac;
        }
    }
}
