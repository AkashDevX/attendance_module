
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
using System.IO;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using cc_attendance.att_cls_trnxn;
using System.Configuration;
using System.Diagnostics;


namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_dwnld_textfile : Form
    {
        private int _emp_id_start = 0;
        private int _emp_length = 0;
        private string currdate = "";
        private string machid = "";
        private string filepath = "";
        private string mstr_current_line = "";
        private Cls_att_download_data obj_downloaddata;
        private Cls_AttendanceMachine obj_machine;
        private bool dnload_success = false;
        List<string> mstr_rtn_Str_val = new List<string>();
        string new_mstr_current_line = "";
        bool wrtn_intxt = false;
        int prvs_arryLeght = 0;
        char[] split_chars;

        public enum Date_Formats
        {
            YYYYMMDD = 0,
            MMDDYYYY = 1,
            DDMMYYYY = 2         

        }
        public string path
        {
            get { return filepath; }
            set { filepath = value; }

        }

        public frm_dwnld_textfile()
        {
            InitializeComponent();
            obj_downloaddata = new Cls_att_download_data();
            obj_machine = new Cls_AttendanceMachine();
            load_machine();
            LoadSettings();
            dtp.Value = DateTime.Today;
            dtp.CustomFormat = "yyyyMMdd";
            cmb_machid.SelectedIndex = -1;
            this.MaximizeBox = false;
           
            
        }

        private void LoadSettings()
        {
            cmb_settings.Items.Clear();
            cmb_settings.Items.AddRange(Cls_TxtDwonSett.AllGetSettings());
            cmb_settings.DisplayMember = "_Code";
            cmb_settings.SelectedValue = "_Description";

        }

        private void load_machine()
        {
            cmb_machid.Items.Clear();
            cmb_machid.Items.AddRange(Cls_AttendanceMachine.getAllMachine());
            cmb_machid.DisplayMember = "_Description";
            cmb_machid.ValueMember = "_Code";
        }
        
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btn_browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog _opg = new OpenFileDialog();
            _opg.Filter = "Text Files|*.txt|DAT Files|*.dat";
            if (DialogResult.OK == _opg.ShowDialog())
            {
                txt_filepath.Text = _opg.FileName;
            }
            else
            {
                MessageBox.Show("Click Browse Button for Select file", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_filepath.Text = "";
            btn_exit.Enabled = true;
            txt_filepath.Enabled = true;
            cmb_machid.Text = "";
            cmb_machid.SelectedIndex = -1;
            cmb_settings.Text = "";
            cmb_settings.SelectedIndex = -1;

        }

        private void btn_download_Click(object sender, EventArgs e)
        {
            setVariables();
            
            if (txt_filepath.Text != "")
            {
                this.filepath = txt_filepath.Text;
                if (!File.Exists(this.filepath))
                {
                    MessageBox.Show("The file " + this.filepath + "\nNot found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                    return;
                }
                else
                {
                    btn_exit.Enabled = false;
                    txt_filepath.Enabled = false;
                    
                    //GetDataFromBrowseTextFile(this.filepath);
                    GetDataFromBrowseTextFileAny(this.path);
                }
            }
            else
            {
                MessageBox.Show("Please Select file", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (dnload_success)
            {
                if (MessageBox.Show("Downloading completed successfully, Do you want to edit the downloaded file?", "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Hide();
                    LogData_Extractor.FrmMain logExtractor = new LogData_Extractor.FrmMain();//wehen \\
                    logExtractor.MdiParent = this.MdiParent;
                    logExtractor.Show();
                }
            }
        }

        private void setVariables()
        {
            currdate = dtp.Value.ToString("yyyyMMdd");
           
            if (cmb_machid.SelectedIndex > -1)
            {
                //if (cmb_machid.SelectedIndex != -1)
                //{
                //    machid = ((Cls_AttendanceMachine)cmb_machid.SelectedItem)._Code.Trim().ToString();
                machid = ((Cls_AttendanceMachine)cmb_machid.SelectedItem)._Code;
            }
            else
            {
                MessageBox.Show("Please select the setting","Error",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }
            //}
            Console.WriteLine(currdate);
            Console.Write(machid);
        }

        #region oldTextDownMeth
        public void GetDataFromBrowseTextFile(string path)
        {
            string wrt_file="",emp_id = "",temp_hh="",temp_ss="",temp_tt="", clock_time = "", clock_date = "", tempyy = "", tempmm = "", tempdd = "";
            string text_path = path;
            if (File.Exists(text_path))
            {
               try
                {
                    StreamReader st_rdr = new StreamReader(text_path);
                    string fileName = obj_downloaddata._Path_To_Download + machid + currdate + ".txt";
                    if (!File.Exists(fileName))
                    {
                        StreamWriter objWriter;
                        objWriter = new StreamWriter(fileName);
                        while ((mstr_current_line = st_rdr.ReadLine()) != null)
                        {
                            mstr_current_line = mstr_current_line.Trim();
                            mstr_current_line = mstr_current_line.Replace(" ","");
                            mstr_current_line = mstr_current_line.Replace("\t", "");
                            Console.WriteLine(mstr_current_line);
                            if (mstr_current_line.Length > 0 && mstr_current_line.Length == 35)
                            {
                                emp_id = mstr_current_line.Substring(6, 8).PadLeft(10, '0');
                                tempyy = mstr_current_line.Substring(17, 4);
                                tempmm = mstr_current_line.Substring(22, 2);
                                tempdd = mstr_current_line.Substring(25, 2);
                                clock_date = tempyy + tempmm + tempdd;
                                temp_hh = mstr_current_line.Substring(27, 2);
                                temp_ss = mstr_current_line.Substring(30, 2);
                                temp_tt = mstr_current_line.Substring(33, 2);
                                clock_time = temp_hh + temp_ss + temp_tt;
                                wrt_file = emp_id + clock_date + clock_time;
                                objWriter.WriteLine(wrt_file);

                            }
                        }
                        objWriter.Close();
                        dnload_success = true;
                        btn_exit.Enabled = true;
                        txt_filepath.Enabled = true;
                    }
                    else
                    {
                        dnload_success = false;
                        DialogResult result;
                        result = MessageBox.Show("File exists \n Do you want to delete existing data?", "Stop", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.No)
                        {
                            this.Dispose();
                            
                        }
                        if (result == DialogResult.Yes)
                        {
                            if (File.Exists(fileName))
                            {
                                File.Delete(fileName);
                                MessageBox.Show("Exists file deleted", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            { MessageBox.Show("File not exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                        }
                    }
                
                }
                catch (Exception e)
                {
                    Console.Write("Exception:" + e.Message);

                }
                finally 
                {
                    Console.Write("Excecuted");
                
                }
            }

        }
        #endregion 

        public void GetDataFromBrowseTextFileAny(string path)                                         
        {
            //wait cursor for notify that somthing is happening
            this.Cursor = Cursors.WaitCursor;

            //declare variable for getting the start pos and text length
            int tmp_start, tmp_length;
            
            //declare variable for getting empid, date, time
            string wrt_file = "", emp_id = "", clock_time = "", clock_date = "";

            //declare and assign text path
            string text_path = path;

            //checking whether the file exist or not
            if (File.Exists(text_path))
            {

                try
                {
                    //declare streamreader object for reading text file
                    StreamReader st_rdr = new StreamReader(text_path);

                    //make the path for downloading data
                    string fileName = obj_downloaddata._Path_To_Download + machid + currdate + ".txt";

                    //checking file has been successfully created or not
                    if (!File.Exists(fileName))
                    {
                        //creating streamwriter object for writing text file
                        StreamWriter objWriter;
                        objWriter = new StreamWriter(fileName);

                        //reading text file untile the end
                        while ((mstr_current_line = st_rdr.ReadLine()) != null )//while start
                        {
                            //for readuce the cpu usage
                            Application.DoEvents();
                            
                            //checking the data positions are stable
                            bool isnotStable = (((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Is_Stable == 1);

                   
                                if (!isnotStable)//if statment 02 start
                                {
                                    //
                                    wrt_file = get_data(mstr_current_line, split_chars);
                                    objWriter.WriteLine(wrt_file);

                                }//if statment 02 end
                                else //if statment 02 eles start
                                {
                                    //if (split_chars.Length > 0)
                                    //{
                                    //    mstr_current_line = get_data(mstr_current_line, split_chars);
                                    //}

                                    mstr_current_line = mstr_current_line.Trim();
                                    mstr_current_line = mstr_current_line.Replace(" ", "");
                                    mstr_current_line = mstr_current_line.Replace("\t", "");
                                    Console.WriteLine(mstr_current_line);

                                   // mstr_current_line = GetOnlyNumbers(mstr_current_line, isnotStable);

                                    if (mstr_current_line != "")//if statment 03 start
                                    {

                                        tmp_start = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._EmpID_StartPos;
                                        tmp_length = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._EmpID_Legnth;

                                        emp_id = mstr_current_line.Substring(tmp_start, tmp_length);
                                        if (emp_id.Length < 10)
                                        {
                                            emp_id = emp_id.PadLeft(10, '0');//des
                                        }

                                        tmp_start  = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Date_StartPos;
                                        tmp_length = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Date_Legnth;
                                        clock_date = mstr_current_line.Substring(tmp_start, tmp_length);


                                        tmp_start = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Time_StartPos;
                                        tmp_length = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Time_Legnth;
                                 
                                        clock_time = mstr_current_line.Substring(tmp_start, tmp_length);
                                      
                                        wrt_file = emp_id + GetCorrectDate(clock_date,((Cls_TxtDwonSett)cmb_settings.SelectedItem).ExistingDateFormat) + clock_time;

                                        objWriter.WriteLine(wrt_file);

                                    }//if statment 03 end


                                }//if statment 02 eles end

                           
                        }//while end
                        
                        dnload_success = true;
                        btn_exit.Enabled = true;
                        txt_filepath.Enabled = true;
                        objWriter.Close();

                        LogData_Extractor.GlobalVariables.FileName = fileName;                        
                    }
                    else
                    {
                        dnload_success = false;
                        DialogResult result;
                        result = MessageBox.Show("File exists \n Do you want to delete existing data?", "Stop", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.No)
                        {
                            this.Dispose();

                        }
                        if (result == DialogResult.Yes)
                        {
                            if (File.Exists(fileName))
                            {
                                File.Delete(fileName);
                                MessageBox.Show("Exists file deleted", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            { MessageBox.Show("File not exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }


                        }
                    }

                }
                catch (Exception e)
                {
                    Console.Write("Exception:" + e.Message);
                    MessageBox.Show(e.Message);
                }
                finally
                {
                    Console.Write("Excecuted");

                }
            }
            this.Cursor = Cursors.Default;
        }
        
        private bool isNotNumberSet(string mstr_current_line)
        {
            bool rtn_val = false;
            try
            {
                String str_alphbt = "abcdefghijklmnopqrstuvwxyz";
                //string str_mstr = mstr_current_line.ToLower();
                Char[] chr_alphebat = str_alphbt.ToCharArray();
               // char[] chr_mstr = str_mstr.ToCharArray();
                Application.DoEvents();
                for (int j = 0; j < chr_alphebat.Length; j++)
                {
                    int index_no = mstr_current_line.IndexOf(chr_alphebat[j]);
                    rtn_val = (index_no > -1);
                    return rtn_val;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return rtn_val;
        }

        private string GetOnlyNumbers(string mstr_current_line, bool idis_NotStable)
        {
            char[] num_chars = "0123456789".ToCharArray();
            mstr_rtn_Str_val.Clear();
            new_mstr_current_line = "";
            string[] mstr_splt_str= null;
            //int end_pos = 0;
            if (!idis_NotStable && !isNotNumberSet(mstr_current_line))
            {
               
                string full_String = mstr_current_line;
                char[] full_str_chars = full_String.ToCharArray();

             
                for (int i = 0; i < full_str_chars.Length; i++)
                {
                    for (int j = 0; j < num_chars.Length; j++)
                    {
                        if (full_str_chars[i] == num_chars[j])
                        {
                            Application.DoEvents();
                            mstr_rtn_Str_val.Add(full_str_chars[i].ToString());
                            mstr_splt_str = mstr_rtn_Str_val.ToArray();
                            new_mstr_current_line = string.Join("", mstr_splt_str);
                          
                        }
                    }
                }

            }

            Console.WriteLine(new_mstr_current_line);
            return (new_mstr_current_line );

        }

        private void WritePositionText(string text_path)
        {
            try
            {

                StreamReader st_rdr = new StreamReader(text_path);
                string fileName = obj_downloaddata._Path_To_Download + machid + currdate + ".txt";
                if (File.Exists(text_path))
                {
                    while ((mstr_current_line = st_rdr.ReadLine()) != null)//while start
                    {

                        string[] sp_empdata;

                        mstr_current_line = mstr_current_line.Trim();
                        sp_empdata = mstr_current_line.Split(new char[] { '\t' });

                        if (!wrtn_intxt)
                        {
                            if ((((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Write_Pos_text) == 1)
                            {
                                StreamWriter st_wrter = new StreamWriter(((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Pos_TextPath);
                                st_wrter.WriteLine("postions".PadRight(10, ' ') + "values");
                                for (int i = 0; i < sp_empdata.Length; i++)
                                {
                                    st_wrter.WriteLine(i.ToString().PadRight(10, ' ') + sp_empdata[i]);
                                    wrtn_intxt = true;
                                }
                                st_wrter.Close();
                            }
                        }
                   
                    }


                }
                else
                {
                    MessageBox.Show("Text path not found, Please check text path", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }


                MessageBox.Show("Text file was successfully created, Pleas Check the positon text file(that you have given at the beginig for the settings as text path)\n then you will be able to determine the ID,Date and Time positions correctly, \n"
          + "after finding the positions please update the settings correctly and try to download again", "Successfull..", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }catch(Exception ex){
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private string get_data(string mstr_current_line, char[] str_split)
        {  
            string rtn_val = "";
            string[] sp_empdata;
            int mint_empidlen = Cls_settings.GetEmpIDDBLen();
            
            mstr_current_line = mstr_current_line.Trim();
            sp_empdata = mstr_current_line.Split(new char[] { '\t'});
            if (mstr_current_line.Trim().Length > 0)   // updated at 02 july 2018 by ruvin... if need lesss remove if condition and else part
            {
                try
                {
                    if (!isNotNumberSet(mstr_current_line))
                    {

                        int id_pos = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._EmpID_Pos;
                        int date_pos = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Date_Pos;
                        int time_pos = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Time_Pos;


                        if (date_pos == time_pos)
                        {//des
                            rtn_val = string.Join("", new string[] { sp_empdata[id_pos].PadLeft(mint_empidlen, '0') + string.Join("", sp_empdata[date_pos].Split(str_split)) });
                            Console.WriteLine(rtn_val);
                            return string.Join("", rtn_val.Split(split_chars));
                        }
                        rtn_val = string.Join("", new string[] { sp_empdata[id_pos].PadLeft(mint_empidlen, '0') + string.Join("", sp_empdata[date_pos].Split(str_split)) + string.Join("", sp_empdata[time_pos].Split(str_split)) });
                        Console.WriteLine(rtn_val);
                        return rtn_val;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);


                    if ((((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Write_Pos_text) == 1)
                    {
                        StreamWriter st_wrter = new StreamWriter(((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Pos_TextPath);
                        st_wrter.WriteLine("postions".PadRight(10, ' ') + "values");
                        for (int i = 0; i < sp_empdata.Length; i++)
                        {
                            st_wrter.WriteLine(i.ToString().PadRight(10, ' ') + sp_empdata[i]);
                            wrtn_intxt = true;
                        }
                        st_wrter.Close();
                    }



                    return "";
                }
            }
            else
            {
                if ((((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Write_Pos_text) == 1)
                {
                    StreamWriter st_wrter = new StreamWriter(((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Pos_TextPath);
                    st_wrter.WriteLine("postions".PadRight(10, ' ') + "values");
                    for (int i = 0; i < sp_empdata.Length; i++)
                    {
                        st_wrter.WriteLine(i.ToString().PadRight(10, ' ') + sp_empdata[i]);
                        wrtn_intxt = true;
                    }
                    st_wrter.Close();
                }

                return "";
            }
            return rtn_val;
        }

        private void cmb_settings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_settings.SelectedIndex > -1)
            {
                split_chars = ((Cls_TxtDwonSett)cmb_settings.SelectedItem)._Replace_CharList.ToCharArray();
            }
            
        }


        private void EnableControls(bool unlock)
        {
            dtp.Enabled = unlock;
            txt_filepath.Enabled = unlock;
            btn_browse.Enabled = unlock;

            btn_help.Enabled = unlock;
            btn_download.Enabled = unlock;
         
        }

        private void btn_help_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("If you can't find the positions of your data click yes", "Can't find data postions?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                WritePositionText(txt_filepath.Text);
              
            }
            
        }

        private string GetCorrectDate(string _curDateString,char _curDateFromat)
        {
            string retnStr = "";
            switch (_curDateFromat)
            {
                    
                    
                    
                case '0': //YYYYMMDD
                    retnStr = _curDateString;
                    break;

                case '1': //MMDDYYYY
                    retnStr = _curDateString.Substring(4, 4) + _curDateString.Substring(0, 2) + _curDateString.Substring(2, 2);
                    break;

                case '2': //DDMMYYYY

                    retnStr = _curDateString.Substring(4, 4) + _curDateString.Substring(2, 2) + _curDateString.Substring(0, 2);
                    break;
            }
            return retnStr;
        }

        private void cmb_machid_SelectedIndexChanged(object sender, EventArgs e)
        {
            int sItem = 0;
            if (cmb_machid.SelectedIndex > -1)
            {
                //controls will enable when a setting item is selected
                EnableControls(true);

                //getting split chars from db
             

                //clear the machine combo text
                cmb_settings.Text = "";

                //for finding and select the correct machine id
                foreach (Cls_TxtDwonSett atm in cmb_settings.Items)
                {
                    if (atm._mac_ID == ((Cls_AttendanceMachine)cmb_machid.SelectedItem)._Code)
                    {
                        cmb_settings.SelectedText = atm._Description;
                        cmb_settings.SelectedValue = atm._Code;
                        machid = ((Cls_AttendanceMachine)cmb_machid.SelectedItem)._Code;
                        cmb_settings.SelectedIndex = sItem;
                        
                        return;
                    }
                    sItem++;
                }
            }
            else
            {
                EnableControls(false);
            }
        }

        
        
    }
}