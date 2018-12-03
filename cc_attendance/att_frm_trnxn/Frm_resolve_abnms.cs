using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using cc_attendance.att_cls_master;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_utility;
using SSLib.Classes;
using SSLib;

namespace cc_attendance.att_frm_trnxn
{
    public partial class Frm_resolve_abnms : Form
    {
        string _dept_id = "%";
        public Frm_resolve_abnms()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
            LoadDepartments();
        }

        #region Private Variables
        DataSet ds = new DataSet();
        private DBTransaction mstr_trnxn;
        private string mstr_abnm = "";
        private int mstr_current_row;
        private string mstr_active_button = "";
        private string mstr_error_code = "";
        private bool recs_selected = false;
        #endregion

        #region Properties
        public DBTransaction _Trnxn
        {
            set
            { mstr_trnxn = value; }
            get
            { return mstr_trnxn; }
        }
        public string _ErrorCode
        {
            set
            { mstr_error_code = value; }
            get
            { return mstr_error_code; }
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods

        void SetDataSet()
        {
            ds.Tables.Clear();
            ds.Tables.Add("tbl_abm");
            ds.Tables["tbl_abm"].Columns.Add("select", typeof(bool));
            ds.Tables["tbl_abm"].Columns.Add("sequence", typeof(int));
            ds.Tables["tbl_abm"].Columns.Add("emp_id", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("name", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("in_date", typeof(DateTime));
            ds.Tables["tbl_abm"].Columns.Add("in_time", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("out_date", typeof(DateTime));
            ds.Tables["tbl_abm"].Columns.Add("out_time", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("wrk_rule", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("abnormality", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("wrk_ruleid", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("downloadid", typeof(string));
            ds.Tables["tbl_abm"].Columns.Add("att_comment", typeof(string));
        }

        void InitializeGrid()
        {
            SetDataSet();
            int seq = 0;
            //select
            DataGridViewCheckBoxColumn dg_chk = new DataGridViewCheckBoxColumn();
            dg_chk.HeaderText = "Sel";
            dg_chk.DataPropertyName = "select";
            dg_chk.DisplayIndex = seq;
            dg_chk.Width = 30;
            dg_abnmgrid.Columns.Add(dg_chk);
            seq++;

            //Sequence
            DataGridViewTextBoxColumn dg_text = null;
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Seq ";
            dg_text.DataPropertyName = "sequence";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_text.Width = 40;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //employee id
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Employee Id";
            dg_text.DataPropertyName = "emp_id";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //employee name
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Name";
            dg_text.DataPropertyName = "name";
            dg_text.DisplayIndex = seq;
            dg_text.Width = 220;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //in date
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "In Date";
            dg_text.DataPropertyName = "in_date";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //in time
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "In Time";
            dg_text.DataPropertyName = "in_time";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_text.Width = 55;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //out date
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Out Date";
            dg_text.DataPropertyName = "out_date";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //out time
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Out Time";
            dg_text.DataPropertyName = "out_time";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_text.Width = 55;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //work abnormality
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Abnormality";
            dg_text.DataPropertyName = "abnormality";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //work rule
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Work rule";
            dg_text.DataPropertyName = "wrk_rule";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //work rule id
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Work rule id";
            dg_text.DataPropertyName = "wrk_ruleid";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //Download ID
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Download Id";
            dg_text.DataPropertyName = "downloadid";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;

            //Comments
            dg_text = new DataGridViewTextBoxColumn();
            dg_text.HeaderText = "Comment";
            dg_text.DataPropertyName = "att_comment";
            dg_text.DisplayIndex = seq;
            dg_text.ReadOnly = true;
            dg_abnmgrid.Columns.Add(dg_text);
            seq++;


            ds.Tables["tbl_abm"].Clear();
            dg_abnmgrid.DataSource = ds.Tables["tbl_abm"];
        }

        void LoadDataToGrid(bool is_no_abm)
        {

            UnlockActionControls(false);
            Cls_Att_Rec_Transit[] c_at = null;
            if (cmb_department.SelectedIndex > -1)
            {
                _dept_id = ((Cls_Department)cmb_department.SelectedItem)._Code;
            }

            if (!is_no_abm)
            {
                c_at = Cls_Att_Rec_Transit.getAllRecords(mstr_abnm, _dept_id);
            }
            else
            {
                // c_at =Cls_Att_Rec_Transit.getAllRecordsByEmpId(((cls_employee)cmb_empname.SelectedItem)._Code,mstr_abnm);

                #region 2011-04-06


                if (((cls_abnormalities)cmb_abtype.SelectedItem)._Code == "ALL")
                {
                    c_at = Cls_Att_Rec_Transit.getAllAbnmByEmployee(((cls_employee)cmb_empname.SelectedItem)._Code);
                }
                else
                {
                    c_at = Cls_Att_Rec_Transit.getAllRecordsByEmpId(((cls_employee)cmb_empname.SelectedItem)._Code, mstr_abnm);
                }


                #endregion 2011-04-06
            }
            int row_no = 0; ds.Tables["tbl_abm"].Clear();
            if (c_at.Length > 0)
            {
                foreach (Cls_Att_Rec_Transit att_rec in c_at)
                {
                    if (att_rec._RowRecord != null)
                    {
                        ds.Tables["tbl_abm"].Rows.Add(ds.Tables["tbl_abm"].NewRow());
                        ds.Tables["tbl_abm"].Rows[row_no]["select"] = false;
                        ds.Tables["tbl_abm"].Rows[row_no]["sequence"] = att_rec._RowRecord._RecordSeq;
                        ds.Tables["tbl_abm"].Rows[row_no]["emp_id"] = att_rec._RowRecord._EmployeeID;
                        ds.Tables["tbl_abm"].Rows[row_no]["name"] = cls_employee.Get_EmployeeByID(att_rec._RowRecord._EmployeeID);
                        ds.Tables["tbl_abm"].Rows[row_no]["in_date"] = att_rec._RowRecord._ClockInDate;
                        ds.Tables["tbl_abm"].Rows[row_no]["in_time"] = att_rec._RowRecord._ClockInTime;
                        ds.Tables["tbl_abm"].Rows[row_no]["out_date"] = att_rec._RowRecord._ClockOutDate;
                        ds.Tables["tbl_abm"].Rows[row_no]["out_time"] = att_rec._RowRecord._ClockOutTime;
                        ds.Tables["tbl_abm"].Rows[row_no]["abnormality"] = att_rec._Abnormality;
                        ds.Tables["tbl_abm"].Rows[row_no]["wrk_ruleid"] = att_rec._Analysed_wkrule;
                        ds.Tables["tbl_abm"].Rows[row_no]["downloadid"] = att_rec._RowRecord._DownloadId;
                        ds.Tables["tbl_abm"].Rows[row_no]["att_comment"] = att_rec._RowRecord._Comment;
                        if (att_rec._Analysed_wkrule != "")
                        {
                            ds.Tables["tbl_abm"].Rows[row_no]["wrk_rule"] = Cls_WorkRule.GetWorkRuleById(att_rec._Analysed_wkrule)._Description;
                        }
                        row_no++;
                    }
                }
                set_control_access();
            }
            else
            {
                if (is_no_abm) { MessageBox.Show("No more records found for this employee"); }
                else
                {
                    MessageBox.Show("No more records found for this abnormality");
                    if (mstr_abnm == "NOEMP")
                    {
                        LoadWorkRules();   ///updated
                        UnlockActionControls(true);
                    }

                }
            }
        }

        void ClearControls()
        {
            cmb_abtype.Text = "";
            cmb_empname.Text = "";
            txt_emp_ids.Clear();
            cmb_wrkrule.Text = "";
            cmb_department.Text = "";

            cmb_abtype.SelectedIndex = -1;
            cmb_empname.SelectedIndex = -1;
            cmb_wrkrule.SelectedIndex = -1;
            cmb_department.SelectedIndex = -1;
            btn_save.Text = "Save";
        }

        void ClearTextboxes()
        {
            txt_emp_name.Clear();
            txt_indate.Clear();
            txt_intime.Clear();
            txt_outdate.Clear();
            txt_comments.Clear();

            dtp_indate.Value = DateTime.Today;
            dtp_out.Value = DateTime.Today;

            txt_outtime.Clear();
            txt_seq.Clear();
            cmb_wrkrule.SelectedIndex = -1;
            recs_selected = false;
            btn_selall.Text = "Select All";
        }

        void LoadDepartments()
        {
            cmb_department.Items.Clear();
            Cls_Department[] my_depts = Cls_Department.AllGetDepartments();
            if (my_depts.Length > -1)
            {
                cmb_department.Items.AddRange(my_depts);
                cmb_department.ValueMember = "_Code";
                cmb_department.DisplayMember = "_Description";
            }
            cmb_department.SelectedIndex = -1;
        }

        void LoadCombos()
        {
            cmb_empname.Items.Clear();
            cmb_abtype.Items.Clear();
            string[] abs_type = new string[3] { "ALL", "NOEMP", "NWRKRL" };
            cls_abnormalities[] abs = cls_abnormalities.getSelectedAbnorrmilities(abs_type);
            //cls_abnormalities[] abs = cls_abnormalities.get_analysed_abnormalities();
            if (abs != null)
            {
                cmb_abtype.Items.AddRange(abs);
                cmb_abtype.ValueMember = "_Code";
                cmb_abtype.DisplayMember = "_Description";
            }

            LoadWorkRules();

        }

        void LoadWorkRules()
        {
            cmb_wrkrule.Items.Clear();
            cmb_wrkrule.Items.AddRange(Cls_WorkRule.GetAllWorkRules());
            cmb_wrkrule.DisplayMember = "_Description";
            cmb_wrkrule.ValueMember = "_Code";
        }

        void LoadShifts()
        {
            cmb_wrkrule.Items.Clear();
            cmb_wrkrule.Items.AddRange(Cls_Shift.GetAllShifts());
            cmb_wrkrule.DisplayMember = "_Description";
            cmb_wrkrule.ValueMember = "_Code";

        }

        void UnlockControls(bool unlock)
        {
            txt_seq.ReadOnly = !unlock;
            txt_emp_name.ReadOnly = !unlock;
            dtp_indate.Enabled = unlock;

            txt_intime.ReadOnly = !unlock;
            dtp_out.Enabled = unlock;

            txt_outtime.ReadOnly = !unlock;
            cmb_wrkrule.Enabled = unlock;
            btn_save.Enabled = unlock;
            btn_clear.Enabled = true;
            cmb_abtype.Enabled = !unlock;
        }

        void UnlockActionControls(bool unlock)
        {
            btn_clear.Enabled = true;
            btn_ch_out.Enabled = unlock;
            btn_ch_in.Enabled = unlock;
            btn_ch_rule.Enabled = unlock;
            btn_ins_out.Enabled = unlock;
            btn_ins_in.Enabled = unlock;
            btn_remove.Enabled = unlock;
            btn_repro.Enabled = unlock;
            btn_quikad.Enabled = unlock;
            btn_acpt.Enabled = unlock && !grid_has_nullseq();
            btn_selall.Enabled = unlock;
            //////edited
            btn_Chn_InOut.Enabled = unlock;
        }

        private bool grid_has_nullseq()
        {
            bool mbl_hasnull = false;
            int mint_rowcount = ds.Tables["tbl_abm"].Rows.Count;
            if (mint_rowcount > 0)
            {
                mbl_hasnull = ds.Tables["tbl_abm"].Rows[mint_rowcount - 1]["sequence"].ToString().Trim().Length < 1;
            }
            return mbl_hasnull;
        }

        private bool GetCurrentRow()
        {
            mstr_current_row = 0;
            int row_seq = 0; int sel_rows = 0;
            bool is_selected = false;
            foreach (DataRow row in ds.Tables["tbl_abm"].Rows)
            {
                if (bool.Parse(row["select"].ToString()) == true && row["select"].ToString().Trim().Length > 0)
                {
                    sel_rows++;
                    if (sel_rows > 1)
                    {
                        MessageBox.Show("Please select only one record for this operation", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error); break;
                    }
                    mstr_current_row = row_seq;
                }
                row_seq++;
            }
            if (sel_rows == 1 && mstr_active_button != "remove") { SetDataToTextBoxes(); is_selected = true; }
            else if (sel_rows == 0) { MessageBox.Show("Please select a record for transaction", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            return is_selected;
        }

        void SetDataToTextBoxes()
        {
            txt_seq.Text = ds.Tables["tbl_abm"].Rows[mstr_current_row]["sequence"].ToString();
            txt_emp_name.Text = ds.Tables["tbl_abm"].Rows[mstr_current_row]["name"].ToString();
            txt_comments.Text = ds.Tables["tbl_abm"].Rows[mstr_current_row]["att_comment"].ToString();

            /*txt_indate.Text = DateTime.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_date"].ToString() +" "+ ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_time"].ToString()).Date.ToLongDateString();
            txt_outdate.Text = DateTime.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_date"].ToString()).Date.ToLongDateString();
            */

            dtp_indate.Value = DateTime.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_date"].ToString()).Date;
            txt_intime.Text = ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_time"].ToString();
            txt_indate.Text = dtp_indate.Value.Add(Cls_attn_utility_methods.spanduration(txt_intime.Text)).ToString();

            Console.WriteLine(ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_date"].ToString());
            DateTime tmp_date = DateTime.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_date"].ToString()).Date;
            if (tmp_date.Year < dtp_out.MinDate.Year)
            {
                tmp_date = dtp_indate.Value;
            }
            dtp_out.Value = tmp_date.Date;
            txt_outtime.Text = ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_time"].ToString();
            
            if (mstr_active_button == "ch_out" && dtp_out.Value.Year < DateTime.Today.Year - 1)
            { dtp_out.Value = DateTime.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_date"].ToString()); }
            txt_outdate.Text = dtp_out.Value.Add(Cls_attn_utility_methods.spanduration(txt_outtime.Text)).ToString();

            if (mstr_active_button == "ins_in")
            {
                dtp_out.Value = DateTime.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_date"].ToString());
                txt_outtime.Text = ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_time"].ToString();
            }
            if (mstr_active_button != "quick_add") { select_workrule(); }

            UnlockActionControls(false);
            btn_save.Enabled = true;
        }

        void select_workrule()
        {
            int i = 0; cmb_wrkrule.SelectedIndex = -1;
            foreach (Cls_WorkRule wrk in cmb_wrkrule.Items)
            {
                if (wrk._Code == ds.Tables["tbl_abm"].Rows[mstr_current_row]["wrk_ruleid"].ToString())
                {
                    cmb_wrkrule.SelectedIndex = i;
                    return;
                }
                else { i++; }
            }

        }

        private bool ExecuteTransaction(Cls_Attendance_record c_rec, string success, string failure)
        {
            bool updated = c_rec._Dbtrnx.executeTrnxn();
            if (updated)
            {
                cls_Error.ErrorMrssageBox(success, "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                ds.Tables["tbl_abm"].Clear();
                if (cmb_empname.SelectedIndex == -1)
                { LoadDataToGrid(false); }
                else { LoadDataToGrid(true); }
                ClearTextboxes();
                UnlockControls(false);
            }
            else
            {
                cls_Error.ErrorMrssageBox(failure, "Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, c_rec._Dbtrnx.TrnxnError);
            }
            return updated;
        }

        #endregion

        private void Frm_resolve_abnms_Load(object sender, EventArgs e)
        {
            InitializeGrid();
            LoadCombos();
            UnlockActionControls(false);
        }

        private void cmb_abtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool reset = true;
            if (ds.Tables["tbl_abm"].Rows.Count > 0 && mstr_active_button != "" && cmb_abtype.SelectedIndex != -1)
            {
                DialogResult dres = MessageBox.Show("Your modifications to the data are not yet saved\nDo you want to save?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dres == DialogResult.Yes)
                {
                    reset = update_data();
                }
            }
            if (reset)
            {
                ds.Tables["tbl_abm"].Clear();
                cmb_empname.Enabled = false;
                txt_emp_ids.Enabled = false;
                UnlockActionControls(false);
                if (cmb_abtype.SelectedIndex != -1)
                {
                    mstr_abnm = ((cls_abnormalities)cmb_abtype.SelectedItem)._Code;
                    if (mstr_abnm == "NOEMP")
                    {
                        LoadShifts();
                    }
                    if (mstr_abnm != "NWRKRL" && mstr_abnm != "NOEMP")
                    {
                        cmb_empname.Enabled = true;
                        txt_emp_ids.Enabled = true;
                        load_emp_forab();
                        cmb_empname.Focus();
                    }
                    else
                    {
                        cmb_empname.Items.Clear();
                        cmb_empname.Text = "";
                        cmb_empname.Enabled = false;
                        txt_emp_ids.Enabled = false;
                        LoadDataToGrid(false);
                        ClearTextboxes();
                    }
                    //if (mstr_abnm == "ABNINFO" || mstr_abnm == "DURMSM")//Time in and out are queer
                    //{
                    //    cmb_empname.Enabled = true;
                    //    load_emp_forab();
                    //    cmb_empname.Focus();
                    //}
                    //else
                    //{
                    //    cmb_empname.Items.Clear();
                    //    cmb_empname.Text = "";
                    //    cmb_empname.Enabled = false;
                    //    LoadDataToGrid(false);
                    //    ClearTextboxes();
                    //}
                    btn_cancel.Enabled = true;
                }
                mstr_active_button = "";
            }
            txt_emp_ids.Focus();
        }

        private void load_emp_forab()
        {
            cmb_empname.Items.Clear();
            cmb_empname.SelectedIndex = -1;
            cmb_empname.Text = "";
            if (cmb_department.SelectedIndex > -1)
            {
                _dept_id = ((Cls_Department)cmb_department.SelectedItem)._Code;
            }
            cls_employee[] emps = Cls_Att_Rec_Transit.getAllEmployeesAbm(((cls_abnormalities)cmb_abtype.SelectedItem)._Code, _dept_id);
            if (emps != null)
            {
                LoadEmpsToTextBox(emps);
                cmb_empname.Items.AddRange(emps);
                cmb_empname.DisplayMember = "_Description";
                cmb_empname.ValueMember = "_Code";
            }
            else
            {
                MessageBox.Show("No more employees identified for this abnormality");
                cmb_empname.Enabled = false;
            }
        }

        private void cmb_empname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_empname.SelectedIndex != -1)
            {
                ClearTextboxes();
                LoadDataToGrid(true);
            }

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            ClearTextboxes();
            UnlockControls(false);
            UnlockActionControls(true);
            set_control_access();
        }

        private void btn_ch_rule_Click(object sender, EventArgs e)
        {
            mstr_active_button = "ch_rule";
            if (GetCurrentRow())
            {
                cmb_wrkrule.Enabled = true;
            }
        }

        private void btn_ch_out_Click(object sender, EventArgs e)
        {
            mstr_active_button = "ch_out";
            if (GetCurrentRow())
            {
                //txt_outdate.ReadOnly = false;
                txt_outtime.ReadOnly = false;
                dtp_out.Enabled = true;
            }
        }

        private void btn_ins_out_Click(object sender, EventArgs e)
        {
            mstr_active_button = "ins_out";
            if (GetCurrentRow())
            {
                if (mstr_current_row != dg_abnmgrid.Rows.Count - 1)
                {
                    dtp_out.Enabled = true;
                    //txt_outdate.ReadOnly = false;
                    txt_outtime.ReadOnly = false;
                }
                else
                {
                    MessageBox.Show("This operation is not valid for last row.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    set_control_access();
                }
            }
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            #region remove
            mstr_active_button = "remove";
            DialogResult res = MessageBox.Show("You are about to permenantly delete the selected attendance record(s) from the database.\n"
            + "Are you sure? ", "Cofirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res.Equals(DialogResult.Yes))
            {
                Cls_Attendance_record c_rec = new Cls_Attendance_record();
                c_rec._Dbtrnx = this._Trnxn;
                mstr_current_row = 0;

                // update_data();
                addtotransaction(false, 0, ds.Tables["tbl_abm"].Rows.Count);//do not change position.db should be updated before deleting.otherwise row not found.           

                foreach (DataRow row in ds.Tables["tbl_abm"].Rows)
                {
                    if (row["select"].ToString().Trim().Length > 0 && bool.Parse(row["select"].ToString()) == true)
                    {
                        if (ds.Tables["tbl_abm"].Rows[mstr_current_row]["sequence"].ToString().Trim().Length > 0)
                        {
                            c_rec._RecordSeq = int.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["sequence"].ToString());
                            c_rec.DeleteAttendanceRec();
                            row["select"] = false;
                        }

                    }
                    mstr_current_row++;
                }
                ExecuteTransaction(c_rec, "TRTDS", "TRDU");
            }
            btn_cancel.Enabled = true;
            btn_exit.Enabled = true;
            #endregion
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            string error_code = ""; string error_string = "";
            if (valid_settings(out error_string, out error_code))
            {
                #region Save Button Methods
                string sql = "";
                UnlockActionControls(false);
                btn_cancel.Enabled = false;
                btn_exit.Enabled = false;
                btn_clear.Enabled = false;

                Cls_Attendance_record c_rec = new Cls_Attendance_record();
                c_rec._Dbtrnx = this._Trnxn;

                if (mstr_active_button == "ch_rule")
                {
                    #region ch_rule
                    cmb_wrkrule.Enabled = true;

                    //insert the work rule to the grid and update the roster. 
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["wrk_rule"] = ((Cls_WorkRule)cmb_wrkrule.SelectedItem)._Description;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["wrk_ruleid"] = ((Cls_WorkRule)cmb_wrkrule.SelectedItem)._Code;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["select"] = false;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["att_comment"] = txt_comments.Text;

                    ds.AcceptChanges();

                    sql = "SELECT * FROM t01_02roster WHERE emp_id ='" + ds.Tables["tbl_abm"].Rows[mstr_current_row]["emp_id"].ToString() + "'";
                    sql += " AND ros_date ='" + dtp_indate.Value + "'";
                    DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
                    if (dt.Rows.Count == 0)
                    {
                        sql = "INSERT INTO t01_02roster(emp_id, ros_date,work_rule) "
                              + "VALUES('" + ds.Tables["tbl_abm"].Rows[mstr_current_row]["emp_id"].ToString()
                              + "', '" + dtp_indate.Value + "','" + ((Cls_WorkRule)cmb_wrkrule.SelectedItem)._Code + "')";
                        c_rec._Dbtrnx.addSqlstmt(sql);
                        //ExecuteTransaction(c_rec, "TRTSS", "TRSU");
                    }
                    addtotransaction(false, mstr_current_row, 1);
                    ExecuteTransaction(c_rec, "TRTSS", "TRSU");

                    #endregion
                }
                else if (mstr_active_button == "ch_out")
                {
                    #region ch_out

                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_date"] = dtp_out.Value;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_time"] = txt_outtime.Text;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_date"] = dtp_indate.Value;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_time"] = txt_intime.Text;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["select"] = false;
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["att_comment"] = txt_comments.Text;
                    ds.AcceptChanges();
                    addtotransaction(false, mstr_current_row, 1);
                    ExecuteTransaction(c_rec, "TRTSS", "TRSU");
                    #endregion
                }

                else if (mstr_active_button == "quick_add")
                {
                    #region     quick add employee
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["select"] = false;
                    string temp_empid = ds.Tables["tbl_abm"].Rows[mstr_current_row]["emp_id"].ToString();
                    
                    temp_empid = Cls_attn_utility_methods.convert_empid_format(temp_empid);
                    // insert the record to the attendance db
                    sql = "INSERT INTO m01_00employee (emp_id,emp_name,default_shift,dept_id,active,prmState) VALUES ('" + temp_empid + "'" + ",'" + txt_emp_name.Text + "','" + ((Cls_Shift)cmb_wrkrule.SelectedItem)._Code + "','DEFDEP','1','0')";
                    c_rec._Dbtrnx.addSqlstmt(sql);
                    c_rec.setToDownload();

                    // insert standard allowances
                    cls_employee tmp_emp = new cls_employee();
                    tmp_emp._Code = temp_empid;
                    tmp_emp.insertallowances(c_rec._Dbtrnx);

                    //****updated query                                
                    // update all the records with that employee as unconfirmed and delete from transit table
                    sql = "UPDATE t00_01attendance_raw_data set confirmed='0',dept_id='DEFDEP', att_comment='" + txt_comments.Text + "'  WHERE emp_id='" + ds.Tables["tbl_abm"].Rows[mstr_current_row]["emp_id"].ToString() + "'";
                    c_rec._Dbtrnx.addSqlstmt(sql);

                    sql = "DELETE t00_01attendance_transit WHERE emp_id='" + ds.Tables["tbl_abm"].Rows[mstr_current_row]["emp_id"].ToString() + "'";
                    c_rec._Dbtrnx.addSqlstmt(sql);
                    ExecuteTransaction(c_rec, "TRTSS", "TRSU");
                    LoadWorkRules();
                    #endregion

                }
                else if (mstr_active_button == "ins_out" || mstr_active_button == "ins_in")
                {
                    #region Insert log out details

                    // start shifting from the last row to the selected row.
                    int cur_row = ds.Tables["tbl_abm"].Rows.Count - 1;
                    if (ds.Tables["tbl_abm"].Rows[cur_row]["out_date"].ToString() != "")
                    {
                        // then add a row to the data table and move the contents of the last row to the new one
                        ds.Tables["tbl_abm"].Rows.Add(ds.Tables["tbl_abm"].NewRow());

                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["in_date"] = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["out_date"].ToString());
                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["in_time"] = ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString();

                        // the out date should also be filled to avoid any null values which will cause the program to break
                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["out_date"] = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["out_date"].ToString());
                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["out_time"] = ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString();


                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["select"] = false;
                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["emp_id"] = ds.Tables["tbl_abm"].Rows[cur_row]["emp_id"].ToString();
                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["name"] = ds.Tables["tbl_abm"].Rows[cur_row]["name"].ToString();

                        // need to get the right work rule for that day based on the default shift
                        string mstr_wrkruleid = Cls_Att_Rec_Transit.get_work_ruleid(ds.Tables["tbl_abm"].Rows[cur_row + 1]["emp_id"].ToString(),
                            DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row + 1]["in_date"].ToString()));

                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["wrk_ruleid"] = mstr_wrkruleid;
                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["wrk_rule"] = Cls_WorkRule.GetWorkRuleById(mstr_wrkruleid)._Description;
                        ds.Tables["tbl_abm"].Rows[cur_row + 1]["downloadid"] = ds.Tables["tbl_abm"].Rows[cur_row]["downloadid"].ToString();
                        ds.Tables["tbl_abm"].Rows[mstr_current_row]["att_comment"] = txt_comments.Text;

                        ds.Tables["tbl_abm"].AcceptChanges();
                    }
                    // now move in of current  to out of current, and out of pre to in of current
                    while (cur_row > mstr_current_row)
                    {
                        ds.Tables["tbl_abm"].Rows[cur_row]["out_date"] = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["in_date"].ToString());
                        ds.Tables["tbl_abm"].Rows[cur_row]["out_time"] = ds.Tables["tbl_abm"].Rows[cur_row]["in_time"].ToString();

                        ds.Tables["tbl_abm"].Rows[cur_row]["in_date"] = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row - 1]["out_date"].ToString());
                        ds.Tables["tbl_abm"].Rows[cur_row]["in_time"] = ds.Tables["tbl_abm"].Rows[cur_row - 1]["out_time"].ToString();

                        ds.Tables["tbl_abm"].AcceptChanges();
                        cur_row--;
                    }
                    // now insert the new clock out time into the current row
                    if (cur_row == mstr_current_row)
                    {
                        if (mstr_active_button == "ins_out")
                        {
                            ds.Tables["tbl_abm"].Rows[cur_row]["out_date"] = dtp_out.Value;
                            ds.Tables["tbl_abm"].Rows[cur_row]["out_time"] = txt_outtime.Text;
                            // ds.Tables["tbl_abm"].AcceptChanges();
                        }
                        else
                        {
                            ds.Tables["tbl_abm"].Rows[cur_row]["out_date"] = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["in_date"].ToString());
                            ds.Tables["tbl_abm"].Rows[cur_row]["out_time"] = ds.Tables["tbl_abm"].Rows[cur_row]["in_time"].ToString();

                            ds.Tables["tbl_abm"].Rows[cur_row]["in_date"] = dtp_indate.Value;
                            ds.Tables["tbl_abm"].Rows[cur_row]["in_time"] = txt_intime.Text;
                            ds.Tables["tbl_abm"].AcceptChanges();

                        }
                    }
                    addtotransaction(false, mstr_current_row, ds.Tables["tbl_abm"].Rows.Count - mstr_current_row);
                    ExecuteTransaction(c_rec, "TRTSS", "TRSU");
                    ds.Tables["tbl_abm"].Rows[mstr_current_row]["select"] = false;

                    #endregion
                }

                #endregion
                ClearTextboxes();
                UnlockControls(false);
            }
            else
            {
                cls_Error.ErrorMrssageBox(error_code, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, error_string);
            }
            btn_cancel.Enabled = true;
            btn_exit.Enabled = true;
            btn_clear.Enabled = true;
            set_control_access();


        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool valid_settings(out string error_string, out string error_code)
        {
            error_code = "INDET"; error_string = "";
            bool valid = true;

            for (int i = 0; i < 5; i++)
            {
                switch (i)
                {
                    case 0:
                        valid = txt_emp_name.Text != "";
                        error_string = "Please enter the employee name";
                        break;
                    case 1:
                        valid = (cmb_wrkrule.SelectedIndex != -1);
                        error_string = mstr_active_button == "quick_add" ? "Please select the default shift" : "Please select a work rule";
                        break;
                    case 2:
                        if (mstr_active_button != "quick_add")
                        {
                            valid = Cls_attn_utility_methods.valid_time_format(txt_intime.Text, out error_code, out error_string);
                            error_string += "\nPlease check the in time";
                            if (valid)
                            {
                                txt_intime.Text = Cls_attn_utility_methods.re_format_time(txt_intime.Text);
                            }
                        }
                        break;
                    case 3:
                        if (mstr_active_button != "quick_add")
                        {
                            valid = Cls_attn_utility_methods.valid_time_format(txt_outtime.Text, out error_code, out error_string);
                            error_string += "\nPlease check the out time";
                            if (valid)
                            {
                                txt_outtime.Text = Cls_attn_utility_methods.re_format_time(txt_outtime.Text);

                            }
                        }
                        break;
                    case 4:
                        if (mstr_active_button != "quick_add")
                        {
                            DateTime indt = dtp_indate.Value.Add(Cls_attn_utility_methods.spanduration(txt_intime.Text));
                            DateTime outdt = dtp_out.Value.Add(Cls_attn_utility_methods.spanduration(txt_outtime.Text));
                            valid = indt < outdt;
                            error_string = "Clock out details are equql to or earlier than the clock in details";
                        }
                        break;
                }// switch
                if (!valid) { break; }
            }

            return valid;
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            bool reset = true;
            if (ds.Tables["tbl_abm"].Rows.Count > 0 && mstr_active_button != "")
            {
                DialogResult dres = MessageBox.Show("Your modifications to the data are not yet saved\nDo you want to save?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dres == DialogResult.Yes)
                {
                    reset = update_data();
                }
            }
            if (reset)
            {
                ClearTextboxes();
                UnlockControls(false);
                UnlockActionControls(true);
                ClearControls();
                LoadCombos();
                ds.Tables["tbl_abm"].Clear();
                mstr_active_button = "";
            }
            set_control_access();
        }

        private void txt_outtime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ":") { cls_Events.AllowNumbers(e); }

        }

        private void txt_intime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() != ":") { cls_Events.AllowNumbers(e); }
        }

        private void btn_ins_in_Click(object sender, EventArgs e)
        {
            mstr_active_button = "ins_in";
            if (GetCurrentRow())
            {
                if (mstr_current_row != dg_abnmgrid.Rows.Count - 1)
                {
                    dtp_indate.Enabled = true;
                    txt_intime.ReadOnly = false;
                }
                else
                {
                    MessageBox.Show("This operation is not valid for last row.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    set_control_access();
                }
            }
        }

        private void btn_repro_Click(object sender, EventArgs e)
        {
            #region reprocess
            mstr_active_button = "re_pro";
            DialogResult res = MessageBox.Show("The displayed record(s) will be set for reprocessng.\nDo you want to continue?"
            , "Cofirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res.Equals(DialogResult.Yes))
            {
                update_data();
            }
            btn_cancel.Enabled = true;
            btn_exit.Enabled = true;
            #endregion
        }

        private bool update_data()
        {
            Cls_Attendance_record c_rec = addtotransaction(true, 0, ds.Tables["tbl_abm"].Rows.Count);
            return ExecuteTransaction(c_rec, "TRTSS", "TRSU");
        }

        private Cls_Attendance_record addtotransaction(bool pChangeStatus, int start_row, int num_rows)
        {

            Cls_Attendance_record c_rec = new Cls_Attendance_record();
            Cls_Att_Rec_Transit c_trnrec = new Cls_Att_Rec_Transit();

            c_rec._Dbtrnx = this._Trnxn; string sql = ""; c_trnrec._DBTrnxn = this._Trnxn;
            int cur_row = start_row; int lastrecseq = 1; int inv_row_count = 0;

            Console.WriteLine("Rows in the table " + ds.Tables["tbl_abm"].Rows.Count.ToString());
            //while (cur_row < ds.Tables["tbl_abm"].Rows.Count)
            while (cur_row < start_row + num_rows)
            {
                if (ds.Tables["tbl_abm"].Rows[cur_row]["sequence"].ToString() != "" && ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString() != "00:00")
                {
                    // update transaction
                    c_rec._EmployeeID = ds.Tables["tbl_abm"].Rows[cur_row]["emp_id"].ToString();
                    c_rec._RecordSeq = int.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["sequence"].ToString());
                    c_rec._ClockInDate = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["in_date"].ToString());
                    c_rec._ClockInTime = ds.Tables["tbl_abm"].Rows[cur_row]["in_time"].ToString();
                    c_rec._ClockOutDate = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["out_date"].ToString());
                    c_rec._ClockOutTime = ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString();
                    c_rec._Comment = ds.Tables["tbl_abm"].Rows[cur_row]["att_comment"].ToString();

                    sql = "UPDATE t00_01attendance_raw_data "
                       + "SET clock_out_date='" + DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["out_date"].ToString())
                       + "', clock_out_time='" + ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString()
                       + "', clock_in_time='" + ds.Tables["tbl_abm"].Rows[cur_row]["in_time"].ToString()
                       + "' ,clock_in_date='" + DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["in_date"].ToString())
                       + "' ,att_comment='" + ds.Tables["tbl_abm"].Rows[cur_row]["att_comment"].ToString() + "'"
                       + " WHERE record_seq=" + c_rec._RecordSeq;
                    c_rec.Update(sql);

                    c_trnrec._RowRecord = new Cls_Attendance_record();
                    c_trnrec._RowRecord = c_rec;
                    c_trnrec._DBTrnxn = this._Trnxn;
                    //c_trnrec._Abnormality = ""; NO. Otherwise accepting has a problem.
                    //c_trnrec.Analyse(); DO NOT analyse, otherwise the abnormalities show and the user gets depressed

                    sql = "UPDATE t00_01attendance_transit "
                       + "SET clock_out_date='" + DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["out_date"].ToString())
                       + "', clock_out_time='" + ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString()
                       + "', clock_in_time='" + ds.Tables["tbl_abm"].Rows[cur_row]["in_time"].ToString()
                       + "' ,clock_in_date='" + DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["in_date"].ToString()) + "' "

                       + " WHERE record_seq=" + c_rec._RecordSeq;
                    this._Trnxn.addSqlstmt(sql);
                    //ds.Tables["tbl_abm"].Rows[cur_row]["abnormality"] = "";
                }
                else if (ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString() == "00:00")
                {
                    inv_row_count++;
                }
                else
                {
                    #region else
                    insert_new_rec(lastrecseq, c_rec, cur_row);
                    c_trnrec._RowRecord = new Cls_Attendance_record();
                    c_trnrec._RowRecord = c_rec;
                    c_trnrec._DBTrnxn = this._Trnxn;
                    c_trnrec.Analyse(); // need to analyse as its a new record.
                    c_trnrec.insert();
                    c_trnrec.update_raw_work_rule(this._Trnxn);
                    lastrecseq++;
                    #endregion
                }
                // show the current analysis now

                // delete the transactions from the transit record
                // update the transactons with 0 in the raw data
                if (pChangeStatus)
                {
                    c_rec.setToDownload();
                }
                cur_row++;
            }
            Console.WriteLine("Invalid out time record count: " + inv_row_count.ToString());
            return c_rec;
        }



        private void insert_new_rec(int lastrecseq, Cls_Attendance_record c_rec, int cur_row)
        {
            c_rec._ClockInDate = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["in_date"].ToString());
            c_rec._ClockInTime = ds.Tables["tbl_abm"].Rows[cur_row]["in_time"].ToString();
            c_rec._ClockOutDate = DateTime.Parse(ds.Tables["tbl_abm"].Rows[cur_row]["out_date"].ToString());
            c_rec._ClockOutTime = ds.Tables["tbl_abm"].Rows[cur_row]["out_time"].ToString();
            c_rec._ConfirmState = '0';
            c_rec._DepartmentID = cls_employee.Get_EmployeeByID(ds.Tables["tbl_abm"].Rows[cur_row]["emp_id"].ToString())._Department;
            c_rec._DownloadId = ds.Tables["tbl_abm"].Rows[cur_row]["downloadid"].ToString();
            c_rec._EmployeeID = ds.Tables["tbl_abm"].Rows[cur_row]["emp_id"].ToString();
            c_rec._RecordSeq = Cls_attn_utility_methods.Get_Last_recseq(LogIn.HR_Connection) + lastrecseq;
            c_rec.Insert(false, false, lastrecseq); // because the abnormalitiees will always be resolved in the raw data
            Cls_settings.updateRecSeq(c_rec._RecordSeq, c_rec._Dbtrnx);
        }

        private void set_control_access()
        {
            UnlockActionControls(false);
            switch (mstr_abnm)
            {
                case "NWRKRL":  // no work rule
                    btn_ch_rule.Enabled = true;
                    break;
                case "NCLKREC": // No clockout record
                    btn_ch_out.Enabled = true;
                    //btn_ins_out.Enabled = true;
                    btn_selall.Enabled = true;
                    btn_remove.Enabled = !grid_has_nullseq();
                    btn_repro.Enabled = true;
                    break;
                case "ABNINFO": // Abnormal clock in info 
                    //btn_ch_rule.Enabled = true;
                    btn_ch_in.Enabled = true;
                    btn_ch_out.Enabled = true;
                    btn_ins_in.Enabled = true;
                    btn_ins_out.Enabled = true;
                    btn_remove.Enabled = !grid_has_nullseq();
                    btn_repro.Enabled = true;
                    btn_selall.Enabled = !grid_has_nullseq();
                    btn_acpt.Enabled = !grid_has_nullseq();
                    // edited
                    btn_Chn_InOut.Enabled = true;
                    break;
                case "ALL": // Abnormal clock in info 
                    //btn_ch_rule.Enabled = true;
                    btn_ch_in.Enabled = true;
                    btn_ch_out.Enabled = true;
                    btn_ins_in.Enabled = true;
                    btn_ins_out.Enabled = true;
                    btn_remove.Enabled = !grid_has_nullseq();
                    btn_repro.Enabled = true;
                    btn_selall.Enabled = !grid_has_nullseq();
                    btn_acpt.Enabled = !grid_has_nullseq();
                    //edited
                    btn_Chn_InOut.Enabled = true;
                    break;
                case "DURMSM":  // Work duration mismatch 
                    btn_repro.Enabled = true;
                    btn_ch_out.Enabled = true;
                    btn_ins_out.Enabled = true;
                    btn_remove.Enabled = !grid_has_nullseq();
                    btn_selall.Enabled = !grid_has_nullseq();
                    btn_acpt.Enabled = !grid_has_nullseq();
                    break;
                case "CNFLVE": // Conflicts with leave Record 
                    btn_remove.Enabled = true;
                    btn_repro.Enabled = true;
                    btn_selall.Enabled = !grid_has_nullseq();
                    btn_acpt.Enabled = !grid_has_nullseq();
                    break;
                case "NOEMP": // Employee Not Found 
                    btn_remove.Enabled = !grid_has_nullseq();
                    btn_quikad.Enabled = true;
                    break;
            }
        }

        private void LoadEmpsToTextBox(cls_employee[] emps)
        {
            txt_emp_ids.AutoCompleteCustomSource.Clear();
            foreach (cls_employee emp in emps)
            {
                txt_emp_ids.AutoCompleteCustomSource.Add(emp._Code);
            }

        }

        private void btn_quikad_Click(object sender, EventArgs e)
        {
            mstr_active_button = "quick_add";
            if (GetCurrentRow())
            {
                LoadShifts();
                txt_emp_name.ReadOnly = false;
                cmb_wrkrule.Enabled = true;
            }
        }
        // updated 2018/05/16
        public bool acceptNCLKREC()
        {
            bool NCLKREC;
            string sql = "Select set_name from ss_settings where set_id='NCLKREC'";
            if (LogIn.HR_Connection.GetSingleValue(sql).Equals("1"))
            {
                NCLKREC = true;
            }
            else
            {
                NCLKREC = false;
            }
            return NCLKREC;
        }
        //
        private void btn_ch_in_Click(object sender, EventArgs e)
        {
            if (GetCurrentRow())
            {
                mstr_active_button = "ch_in";
                dtp_indate.Enabled = true;
                txt_intime.ReadOnly = false;
            }
        }

        private void btn_acpt_Click(object sender, EventArgs e)
        {
            #region accept
            bool naviEdit = true;
            mstr_active_button = "accept";
            /////edited
            mstr_current_row = 0;
            foreach (DataRow row in ds.Tables["tbl_abm"].Rows)
            {
                // String abnom_type = ds.Tables["tbl_abm"].Rows[mstr_current_row]["abnormality"].ToString();
                if (ds.Tables["tbl_abm"].Rows[mstr_current_row]["sequence"].ToString() != "")
                {
                    String abnom_type = ds.Tables["tbl_abm"].Rows[mstr_current_row]["abnormality"].ToString();
                    if (row["select"].ToString().Trim().Length > 0 && bool.Parse(row["select"].ToString()) == true)
                    {
                        //abnom_type.Equals("NCLKREC") removed replace with setting value check
                        if (abnom_type.Equals("NOEMP") || abnom_type.Equals("NWRKRL") || acceptNCLKREC()==false)
                        {
                            if (abnom_type.Equals("NCLKREC"))
                            {
                                if (ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_time"].ToString().Equals("00:00") || ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_time"].ToString().Equals("00:00") || ds.Tables["tbl_abm"].Rows[mstr_current_row]["out_time"].ToString().Trim().Length==0 || ds.Tables["tbl_abm"].Rows[mstr_current_row]["in_time"].ToString().Trim().Length==0)
                                {
                                    naviEdit = false;
                                }

                            }
                            //////edited 1/2
                            if (abnom_type.Equals("NOEMP"))
                            {
                                if (ds.Tables["tbl_abm"].Rows[mstr_current_row]["name"].ToString().Equals(""))
                                {
                                    naviEdit = false;
                                }

                            }
                            //////edited
                        }
                    }
                }
                mstr_current_row++;
            }
            if (naviEdit == true)
            {
                /////edited
                DialogResult res = MessageBox.Show("All selected records will be considered as confirmed.\n"
               + "Do you want to continue? ", "Cofirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res.Equals(DialogResult.Yes))
                {
                    Cls_Attendance_record c_rec = new Cls_Attendance_record();
                    c_rec._Dbtrnx = this.mstr_trnxn;
                    mstr_current_row = 0;
                    int lastrecseq = 1;

                    addtotransaction(false, 0, ds.Tables["tbl_abm"].Rows.Count);//do not change position.db should be updated before accepting.

                    foreach (DataRow row in ds.Tables["tbl_abm"].Rows)
                    {
                        if (ds.Tables["tbl_abm"].Rows[mstr_current_row]["sequence"].ToString() != "")
                        {
                            if (row["select"].ToString().Trim().Length > 0 && bool.Parse(row["select"].ToString()) == true)
                            {
                                c_rec._RecordSeq = int.Parse(ds.Tables["tbl_abm"].Rows[mstr_current_row]["sequence"].ToString());
                                c_rec.AcceptAbnormality(); // the raw data is taken as confirmed
                                row["select"] = false;
                            }
                        }
                        mstr_current_row++;
                    }

                    ExecuteTransaction(c_rec, "TRTSS", "TRSU");
                }
                btn_cancel.Enabled = true;
                btn_exit.Enabled = true;
            }
            else
            {
                cls_Error.ErrorMrssageBox("ABNREC", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection);

            }
            //edited
            #endregion
        }

        private void btn_selall_Click(object sender, EventArgs e)
        {
            foreach (DataRow row in ds.Tables["tbl_abm"].Rows)
            {
                row["select"] = !recs_selected;
            }
            if (recs_selected) { recs_selected = false; btn_selall.Text = "Select all"; }
            else { recs_selected = true; btn_selall.Text = "Unselect all"; }
        }

        private void cmb_department_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_department.SelectedIndex > -1)
            {
                cmb_abtype.SelectedIndex = -1;
                cmb_empname.SelectedIndex = -1;
            }
        }

        private void txt_emp_ids_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                for (int i = 0; i < cmb_empname.Items.Count; i++)
                {
                    if (((cls_employee)cmb_empname.Items[i])._Code == txt_emp_ids.Text.Trim())
                        cmb_empname.SelectedIndex = i;
                }
            }
        }
        /// <summary>

        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// 
        private void button1_Click(object sender, EventArgs e) ////edited
        {
            if (GetCurrentRow())
            {
                mstr_active_button = "ch_out";
                dtp_indate.Enabled = true;
                dtp_out.Enabled = true;
                txt_intime.ReadOnly = false;
                //txt_outdate.ReadOnly = false;
                txt_outtime.ReadOnly = false;
            }

        }
        ////edited
    }
}