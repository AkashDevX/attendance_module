using System;
using System.Collections.Generic;
using System.Text;
using SSLib;
using SSLib.Utilities;
using SSLib.Classes;
using System.Data;
namespace DBInitializer
{

    public class DataBaseInitializer
    {
        private string downl_Id;
        public string DownloadId
        {
            get { return downl_Id; }
            set { downl_Id = value; }
        }
        
        private DateTime down_date;
        public DateTime DownloadDate
        {
            get { return down_date; }
            set { down_date = value; }
        }
        
        private string machine_id;
        public string MachineId
        {
            get { return machine_id; }
            set { machine_id = value; }
        }



        public DataBaseInitializer(string downl_Id, DateTime down_date, string machine_id)
        {
            this.DownloadId = downl_Id;
            this.DownloadDate = down_date;
            this.MachineId = machine_id;
        }

        public enum DataStatus
        {
            NOT_ANALYZED = 0, ANALYZED_NOT_CONFIRMED = 1
        }

        public static void GetAllDownloadIDsByStatus(DataStatus dataStatus)
        {
            string sql = "";
            switch (dataStatus)
            {
                case DataStatus.NOT_ANALYZED:
                    
                    sql = "SELECT * FROM t00_00download_hdr WHERE =";
                    break;

                case DataStatus.ANALYZED_NOT_CONFIRMED:

                    break;
            }
        }

        public static DataBaseInitializer[] GetAllDownloadIDs()
        {
            DataBaseInitializer[] objBase = null;
            DataTable dtb = new DataTable();
            string sql = "SELECT downl_id, downl_date, mac_id FROM t00_00download_hdr ORDER BY downl_date";
            dtb = LogIn.Suite_Connection.GetDataTable(sql);
            if (dtb.Rows.Count > 0)
            {
                objBase = new DataBaseInitializer[dtb.Rows.Count];
                for (int i = 0; i < dtb.Rows.Count; i++)
                {
                    DataRow dr = dtb.Rows[i];
                    objBase[i] = new DataBaseInitializer(dr["downl_id"].ToString(), DateTime.Parse(dr["downl_date"].ToString()), dr["mac_id"].ToString());

                }
            }

            return objBase;
        }
        public static DataBaseInitializer[] GetAllDownloadIDs(string sql)
        {
            DataBaseInitializer[] objBase = null;
            DataTable dtb = new DataTable();
            dtb = LogIn.Suite_Connection.GetDataTable(sql);
            if (dtb.Rows.Count > 0)
            {
                objBase = new DataBaseInitializer[dtb.Rows.Count];
                for (int i = 0; i < dtb.Rows.Count; i++)
                {
                    DataRow dr = dtb.Rows[i];
                    objBase[i] = new DataBaseInitializer(dr["downl_id"].ToString(), DateTime.Parse(dr["downl_date"].ToString()), dr["mac_id"].ToString());

                }
            }

            return objBase;
        }
    }
}
