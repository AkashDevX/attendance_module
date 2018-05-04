using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_master;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_utility;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_download_data : Form
    {
        private static bool checkboxstate = false;
        private Cls_att_download_hdr obj_downloadhdr;
        private Cls_att_download_data obj_downloaddata;
        private DBConnection mdbcon;
        private DBTransaction trnxn;
        private bool multiple_clokins_allowed = false;
        public DBConnection defcnxn
        {
            get { return mdbcon; }
            set { mdbcon = value; }
        }
        //multiclocking
        public Boolean allowMulticlocking
        {
            get { return multiple_clokins_allowed; }
            set { multiple_clokins_allowed = value; }
        }
        //multiclocking

        public Frm_download_data()
        {
            InitializeComponent();
            obj_downloaddata = new Cls_att_download_data();
            obj_downloadhdr = new Cls_att_download_hdr();
            trnxn = new DBTransaction(LogIn.HR_Connection);
            //defcnxn = LogIn.HR_Connection;
            
        }
        private void Frm_download_data_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            this.dgv_downdata.DataSource = LogIn.HR_Connection.GetDataTable("select mac_id as 'Machin ID',mac_name as 'Machine Name' from m03_00attendance_machine");
            dgv_downdata.Columns[0].Width = 25;
            dgv_downdata.Columns[1].Width = 50; // download id
            dgv_downdata.Columns[2].Width = 25; // MAchine ID
            dgv_downdata.Columns[2].ReadOnly = true;
            dgv_downdata.Columns[3].ReadOnly = true;
            dgv_downdata.Columns[3].Width = 200;
            dgv_downdata.Columns.Add("dgvclm", "Comments");
            dgv_downdata.Columns[4].Width = 200;
            dgv_downdata.Columns[4].ReadOnly = true;
            for (int i = 0; i < dgv_downdata.Rows.Count; i++)
            {
                dgv_downdata.Rows[i].Cells[0].Value = false;
            }

        }
       
        private void btn_download_Click(object sender, EventArgs e)
        {
                    Application.DoEvents();
                    
                    //bool dnload_success = false;
                   if (!dbs_synchronised())
                    {
                        DialogResult dg = MessageBox.Show("Un registered employee data encountered\nContinue downloading anyway?", "Warning!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (dg == DialogResult.No) { return; }
                    }
                    if (!Directory.Exists(obj_downloaddata._Path_To_Download))
                    {
                        MessageBox.Show("The folder " + obj_downloaddata._Path_To_Download + "\nnot found", "Error Downloading Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    #region Continue Down loading
                    btn_exit.Enabled = false;
                    
                    backgroundWorker1.RunWorkerAsync();
                
            /*   assign the task to background worker    
            for (int i = 0; i < dgv_downdata.Rows.Count; i++)
                    {
                        #region download each row
                        //try
                        //{
                        dgv_downdata.EndEdit();
                        if (dgv_downdata.Rows[i].Cells[0].Value != null && dgv_downdata.Rows[i].Cells[0].Value.ToString() == "true")
                        {
                            // select the file with the name
                            string dsk_file = dgv_downdata.Rows[i].Cells[3].Value.ToString() + "*.txt";
                            string[] arr = Directory.GetFiles(obj_downloaddata._Path_To_Download, dsk_file);

                            bool is_new_download = arr == null;
                            obj_downloaddata._DnLoadMultiples = this.allowMulticlocking;

                            if (!is_new_download)
                            {
                                #region down load from existing files
                                int comp_files = 0;
                                dgv_downdata.Rows[i].Cells[2].Value = "Downloading from " + arr.Length.ToString() + " previous file(s) ";
                                for (int j = 0; j < arr.Length; j++) // you need to go through all the files 
                                {
                                    arr[j] = arr[j].Substring(arr[j].LastIndexOf('\\') + 1);
                                    obj_downloadhdr._Download_id = arr[j].Remove(arr[j].LastIndexOf('.'));
                                    obj_downloadhdr._Machine_id = dgv_downdata.Rows[i].Cells[3].Value.ToString();

                                    obj_downloaddata._Download_Id = obj_downloadhdr._Download_id;
                                    obj_downloaddata._Text_file_Name = arr[j];

                                    dgv_downdata.Rows[i].Cells[1].Value = obj_downloadhdr._Download_id;
                                    dgv_downdata.Refresh();
                                    if (!obj_downloaddata.downloads_processed())
                                    {
                                        obj_downloadhdr.DeleteDownloadHdr();
                                        obj_downloadhdr.insertDownloadHdr();
                                        obj_downloaddata.Delete_previous_downloads();//multiClocking
                                        if (obj_downloaddata.GetDataFromTextFile())
                                        {
                                            comp_files++;
                                           //obj_downloadhdr.UpdateReadMark(obj_downloaddata.WithReadMark);//added by tharindu 2013/07/14
                                            obj_downloaddata.Archive_text_file();
                                        }
                                    }
                                    else 
                                    {
                                        obj_downloaddata.Archive_text_file();
                                        MessageBox.Show("Data from " + obj_downloaddata._Text_file_Name + " has already been downloaded \n File was archived for ref", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                                    }
                                    dgv_downdata.Rows[i].Cells[2].Value = "Completed with " + comp_files.ToString() + " of " + arr.Length.ToString() + " downloaded file(s) ";
                                }
                                #endregion
                            }
                            else
                            {
                                #region download from the machine
                                bool mdnerr = true;
                                obj_downloadhdr._Machine_id = dgv_downdata.Rows[i].Cells[3].Value.ToString();
                                obj_downloadhdr.CreateDownldProperties();
                                obj_downloaddata._Download_Id = obj_downloadhdr._Download_id;
                                obj_downloaddata._Text_file_Name = obj_downloadhdr._Download_id + ".txt";

                                if (donwloadDataNow(dgv_downdata.Rows[i].Cells[3].Value.ToString())) // this method should be completed
                                {
                                    mdnerr = !obj_downloadhdr.validDownload(true);
                                    if (!mdnerr)
                                    {
                                        if (!obj_downloaddata.downloads_processed())
                                        {
                                            obj_downloadhdr.insertDownloadHdr();
                                            obj_downloaddata.Delete_previous_downloads();
                                            if (obj_downloaddata.GetDataFromTextFile())
                                            {
                                                obj_downloaddata.Archive_text_file();
                                                dgv_downdata.Rows[i].Cells[1].Value = obj_downloadhdr._Download_id;
                                                dgv_downdata.Rows[i].Cells[2].Value = "Completed sucsessfuly";
                                            }
                                        }
                                        else { mdnerr = true; }
                                    }
                                }
                                if (mdnerr)
                                {
                                    dgv_downdata.Rows[i].Cells[2].Value = "Download Erorr";
                                    MessageBox.Show("Download Error", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                #endregion
                            }
                            // modify the download date in the table.
                            obj_downloadhdr.reset_download_period();
                            if (this.allowMulticlocking)
                            {
                                Cls_ConfMltDownData.update_multi_downloads(this.trnxn);
                            }
                            dnload_success = true;
                        }
                        
                        #endregion

                    }   
                    if (dnload_success)
                    {
                        MessageBox.Show("Downloading completed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Please select at least one Attendance Machine to download data", "Attendance Machine", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    btn_exit.Enabled = true;     */
                    #endregion
                
            
        }
        private bool donwloadDataNow(string p_id)
        {
            //this method for include code for downloading data from machine
            //replace this code from that this is testing code only
            string id = obj_downloaddata._Download_Id;
            string name = obj_downloaddata._Text_file_Name;
            File.Create(obj_downloaddata._Path_To_Download+name).Close();
            File.WriteAllLines(obj_downloaddata._Path_To_Download + name, new string[] { "0000000031200909190803591", "0000000032200909190803591" });            
            return true;
            //return false;
        }
        private void btn_selectall_Click(object sender, EventArgs e)
        {
            checkboxstate = !checkboxstate;
            for (int i = 0; i < dgv_downdata.RowCount; i++)
            {
                dgv_downdata.Rows[i].Cells[0].Value = checkboxstate;
            }
        }
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private bool dbs_synchronised()
        {
            bool sync = true;
            try
            {
                string sql = "SELECT * FROM Employee WHERE synchd ='0' OR synchd is null";
                DataTable dt = this.defcnxn.GetDataTable(sql);
                sync = dt.Rows.Count == 0;
            }
            catch (Exception e) { sync = true; }
            return sync;
        }
        public void makeTextFormat()
        {
            int EidLength = 0;
            Cls_settings setting = Cls_settings.Get_Setting("DDPFM");
            Cls_settings setting2 = Cls_settings.Get_Setting("EIDL");
            //EIDL
            EidLength = Convert.ToInt32(setting2._Setting_Value);
                DirectoryInfo dinfo = new DirectoryInfo(@""+setting._Setting_Value+"");
                FileInfo[] Files = dinfo.GetFiles("*.txt");
                foreach (FileInfo file in Files)
                {   bool formatTXT=true;
                    Console.WriteLine(file.FullName);
                    string[] lines = File.ReadAllLines(file.FullName);
                    Console.WriteLine(lines.ToString());
                    foreach (string str in lines)
                    {
                        if (str.Length - 14 == EidLength || str.Length - 14 > EidLength)
                        {
                            formatTXT = false;
                        }
                    }
                    if (formatTXT)
                    {
                        using (StreamWriter writer = new StreamWriter(file.FullName))
                        {

                            foreach (string str in lines)
                            {
                                  writer.WriteLine(str.PadLeft(EidLength + 14, '0'));
                                    writer.Flush();
                            }
                              writer.Close();
                        }
                    }
                }
       
        }
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            makeTextFormat();
            bool dnload_success = false;
            for (int i = 0; i < dgv_downdata.Rows.Count; i++)
            {
                #region download each row
                prg_bar.Value = 0;
                //try
                //{
                dgv_downdata.EndEdit();
                if (dgv_downdata.Rows[i].Cells[0].Value != null && dgv_downdata.Rows[i].Cells[0].Value.ToString() == "true")
                {
                    // select the file with the name
                    string dsk_file = dgv_downdata.Rows[i].Cells[3].Value.ToString() + "*.txt";
                    string[] arr = Directory.GetFiles(obj_downloaddata._Path_To_Download, dsk_file);
                    bool is_new_download = arr == null;
                    obj_downloaddata._DnLoadMultiples = this.allowMulticlocking;

                    if (!is_new_download)
                    {
                        #region down load from existing files
                        int comp_files = 0;
                        dgv_downdata.Rows[i].Cells[2].Value = "Downloading from " + arr.Length.ToString() + " previous file(s) ";
                        for (int j = 0; j < arr.Length; j++) // you need to go through all the files 
                        {
                            

                            arr[j] = arr[j].Substring(arr[j].LastIndexOf('\\') + 1);
                            obj_downloadhdr._Download_id = arr[j].Remove(arr[j].LastIndexOf('.'));
                            obj_downloadhdr._Machine_id = dgv_downdata.Rows[i].Cells[3].Value.ToString();

                            obj_downloaddata._Download_Id = obj_downloadhdr._Download_id;
                            obj_downloaddata._Text_file_Name = arr[j];

                            dgv_downdata.Rows[i].Cells[1].Value = obj_downloadhdr._Download_id;
                            dgv_downdata.Refresh();
                            if (!obj_downloaddata.downloads_processed())
                            {
                                obj_downloadhdr.DeleteDownloadHdr();
                                obj_downloadhdr.insertDownloadHdr();
                                obj_downloaddata.Delete_previous_downloads();//multiClocking
                                if (obj_downloaddata.GetDataFromTextFile())
                                {
                                    comp_files++;
                                    //obj_downloadhdr.UpdateReadMark(obj_downloaddata.WithReadMark);//added by tharindu 2013/07/14
                                    obj_downloaddata.Archive_text_file();
                                }
                            }
                            else
                            {
                                obj_downloaddata.Archive_text_file();
                                MessageBox.Show("Data from " + obj_downloaddata._Text_file_Name + " has already been downloaded \n File was archived for ref", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            dgv_downdata.Rows[i].Cells[2].Value = "Completed with " + comp_files.ToString() + " of " + arr.Length.ToString() + " downloaded file(s) ";
                            decimal prec = (Convert.ToDecimal(j + 1) / Convert.ToDecimal(arr.Length)) * 100;
                            backgroundWorker1.ReportProgress(Convert.ToInt32(prec));
                        }
                        #endregion
                    }
                    else
                    {
                        #region download from the machine
                        bool mdnerr = true;
                        obj_downloadhdr._Machine_id = dgv_downdata.Rows[i].Cells[3].Value.ToString();
                        obj_downloadhdr.CreateDownldProperties();
                        obj_downloaddata._Download_Id = obj_downloadhdr._Download_id;
                        obj_downloaddata._Text_file_Name = obj_downloadhdr._Download_id + ".txt";

                        if (donwloadDataNow(dgv_downdata.Rows[i].Cells[3].Value.ToString())) // this method should be completed
                        {
                            mdnerr = !obj_downloadhdr.validDownload(true);
                            if (!mdnerr)
                            {
                                if (!obj_downloaddata.downloads_processed())
                                {
                                    obj_downloadhdr.insertDownloadHdr();
                                    obj_downloaddata.Delete_previous_downloads();
                                    if (obj_downloaddata.GetDataFromTextFile())
                                    {
                                        obj_downloaddata.Archive_text_file();
                                        dgv_downdata.Rows[i].Cells[1].Value = obj_downloadhdr._Download_id;
                                        dgv_downdata.Rows[i].Cells[2].Value = "Completed sucsessfuly";
                                    }
                                }
                                else { mdnerr = true; }
                            }
                        }
                        if (mdnerr)
                        {
                            dgv_downdata.Rows[i].Cells[2].Value = "Download Erorr";
                            MessageBox.Show("Download Error", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        #endregion
                    }
                    // modify the download date in the table.
                    obj_downloadhdr.reset_download_period();
                    if (this.allowMulticlocking)
                    {
                        Cls_ConfMltDownData.update_multi_downloads(this.trnxn);
                    }
                    dnload_success = true;
                }

                #endregion
            }
            if (dnload_success)
            {
                MessageBox.Show("Downloading completed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select at least one Attendance Machine to download data", "Attendance Machine", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            btn_exit.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           // makeTextFormat();
        }

        private void bgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            makeTextFormat();
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            prg_bar.Value=e.ProgressPercentage;
        }



    }
}



