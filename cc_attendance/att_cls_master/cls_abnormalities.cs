using System;
using System.Collections.Generic;
using System.Text;
using SSLib;
using SSLib.Classes;
using System.Data;
using System.Data.SqlClient;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_master
{
    public class cls_abnormalities
    {
        private DBTransaction dbtrn = new DBTransaction(LogIn.HR_Connection);
        private string ab_code = "";
        private string ab_des = "";
        private int mint_order = 0;
        public string _Code { get { return ab_code; } set { ab_code = value; } }
        public string _Description { get { return ab_des; } set { ab_des = value; } }
        public int _ResolveOrder { get { return mint_order; } set { mint_order = value; } }
        
        public cls_abnormalities()
        {
        }
        public cls_abnormalities(string pcode, string pdes, int porder)
        {
            ab_code = pcode;
            ab_des = pdes;
            mint_order = porder;
        }
        public static cls_abnormalities[] get_all_abnormalities()
        {
            cls_abnormalities[] m_ab = null;
            string sql = "SELECT * FROM s03_abnormalities ORDER BY ab_resolvord, ab_description";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                m_ab = new cls_abnormalities[dt.Rows.Count];
                foreach (DataRow dr in dt.Rows)
                {
                    m_ab[i++] = new cls_abnormalities(dr["ab_code"].ToString(), dr["ab_description"].ToString(),
                                                    int.Parse(dr["ab_resolvord"].ToString()));
                }
            }
            return m_ab;
        }
        public static cls_abnormalities[] get_analysed_abnormalities()
        {
            cls_abnormalities[] m_ab = null;
            string sql = "SELECT * FROM s03_abnormalities WHERE ab_code "
                        + " IN (SELECT DISTINCT abnormality FROM t00_01attendance_transit) "
                        + " ORDER BY ab_resolvord, ab_description";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                m_ab = new cls_abnormalities[dt.Rows.Count];
                foreach (DataRow dr in dt.Rows)
                {
                    m_ab[i++] = new cls_abnormalities(dr["ab_code"].ToString(), dr["ab_description"].ToString(),
                                                    int.Parse(dr["ab_resolvord"].ToString()));
                }
            }
            return m_ab;

        }
        public static cls_abnormalities[] getSelectedAbnorrmilities(string [] pAbs)
        {
            string _abs = "";
            foreach (string x in pAbs)
            {
              _abs+="'"+x+"',";  
            }
            _abs = _abs.Trim();
            _abs = _abs.Substring(0, _abs.Length - 1);
            if (_abs.Length > 0)
            {
                _abs = " WHERE ab_code IN (" + _abs + ") ";
            }
            Console.WriteLine(_abs);



            cls_abnormalities[] m_ab = null;
            string sql = "SELECT * FROM s03_abnormalities "   + _abs
                        + " ORDER BY ab_resolvord, ab_description";
            Console.WriteLine(sql);
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                m_ab = new cls_abnormalities[dt.Rows.Count];
                foreach (DataRow dr in dt.Rows)
                {
                    m_ab[i++] = new cls_abnormalities(dr["ab_code"].ToString(), dr["ab_description"].ToString(),
                                                    int.Parse(dr["ab_resolvord"].ToString()));
                }
            }
            return m_ab;
        }
        
    }
}
