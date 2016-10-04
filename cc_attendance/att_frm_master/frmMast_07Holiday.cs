using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib.Classes;
using SSLib.Forms;
using SSLib;
using cc_attendance.att_cls_master;
using cc_attendance.att_utility;
using System.Drawing.Printing;


namespace cc_attendance.att_frm_master
{
    public partial class frmMast_07Holiday : FormDBMasterV02
    {

        #region Private Variables
        private DBTransaction Trnxn;
        private DataSet ds = new DataSet();
        private DataRow[] currentRows;
        private cls_holiday clsHoli= new cls_holiday();
        private cls_holiday obj_ref = new cls_holiday();
        private bool validUpdate = false;
        private int selRows=0;
        private string err_msg="";
        private PrintDocument prd = new PrintDocument();
        #endregion
        
        public frmMast_07Holiday():base(LogIn.HR_Connection)
        {
            InitializeComponent();
            this.MaximizeBox = false;
            base.lst_masterlist.Hide();
            initDataGrid();
            //dgv_holidays.Hide();
            dtpMonth.CustomFormat = "dd MMMM yyyy";
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            createTable();
            lblDate.Hide();
            lblDiscription.Hide();
            lblDuration.Hide();
            cmbDiscription.Hide();
            lblHolidayCategory.Hide();
            cmbCategory.Hide();
            txtDuration.Hide();
            dtpMonth.Hide();
            dtpMonth.Enabled = false;
            cmbDiscription.Enabled = false;
            txtDuration.Enabled = false;
            dgv_holidays.AllowUserToAddRows = false;
            dgv_holidays.AllowUserToDeleteRows = false;
            btnDelete.Enabled = true;
            FillDiscription();
            HolCat h = new HolCat();
            cmbCategory.Items.Add(h.getItemById("COM"));
            cmbCategory.Items.Add(h.getItemById("CVR"));
            cmbCategory.Items.Add(h.getItemById("STD"));

            
        }
        private void createTable(){
            ds.Tables.Add("Holidays");
            ds.Tables["Holidays"].Columns.Add("select", typeof(bool));
            //ds.Tables["Holidays"].Columns.Add("Month", typeof(string));
            ds.Tables["Holidays"].Columns.Add("Date", typeof(string));
            ds.Tables["Holidays"].Columns.Add("Duration", typeof(string));
            ds.Tables["Holidays"].Columns.Add("Discription", typeof(string));
            ds.Tables["Holidays"].Columns.Add("Category", typeof(string));

        }

        public DBTransaction _Trnxn
        {
            set { Trnxn = value; }
            get { return Trnxn; }
        }

        #region protected overides

        protected override string GetListsqlstmt()
        {
            return "SELECT cal_yymm AS Code, '' AS Description FROM s02_00holiday_calendar GROUP BY cal_yymm ORDER BY  cal_yymm DESC";
        }
        protected override string SearchString()
        {
            string sqlstmt = "SELECT cal_yymm AS Code, '' AS Description "
                + "FROM s02_00holiday_calendar WHERE cal_date LIKE '%" + this.txtSrchCode.Text + "%' AND "
                + "hol_des LIKE '%" + this.txtSrchDesc.Text + "%' group by cal_yymm";
            return sqlstmt;
        }
        protected override void FillData()
        {
            if(base.lst_masterlist.SelectedItems.Count != 0 && base.lst_masterlist.SelectedItem !=null)
            {
                base.FillData();
                string month = lst_masterlist.SelectedItem.ToString();
                string yymm = month.Remove(month.IndexOf('\t'));
                fill_grid(yymm);
            }
        }
        #endregion
        private void fill_grid(string yymm)
        {
           // lblMonth.Text = "Holidays on " + base.lst_masterlist.SelectedItem.ToString();
            lblMonth.Text = "Holidays on " + yymm;
            ds.Tables["Holidays"].Clear();
            dgv_holidays.Show();
            HolCat hc = new HolCat();
            Holiday[] holidays = cls_holiday.GetHolidaysByMonts(yymm);
            for (int i = 0; i < holidays.Length; i++)
            {
                Holiday h = holidays[i];
                ds.Tables["Holidays"].Rows.Add();
                ds.Tables["Holidays"].Rows[i]["select"] = false;
                //ds.Tables["Holidays"].Rows[i]["Month"] = h.month;
                ds.Tables["Holidays"].Rows[i]["Date"] = h.date.ToString();
                ds.Tables["Holidays"].Rows[i]["Duration"] = h.duration;
                ds.Tables["Holidays"].Rows[i]["Discription"] = h.discription;
                ds.Tables["Holidays"].Rows[i]["Category"] = hc.getItemById(h.holCategory).Des;
            }
            dgv_holidays.DataSource = ds.Tables["Holidays"];
        }
        void initDataGrid()
        {
           
            DataGridViewCheckBoxColumn check = new DataGridViewCheckBoxColumn();
            check.HeaderText="";
            check.DataPropertyName = "select";
            check.Width = 32;
            dgv_holidays.Columns.Add(check);

            DataGridViewTextBoxColumn txtCol = new DataGridViewTextBoxColumn();
            //txtCol.HeaderText = "Month";
            //txtCol.DataPropertyName = "Month";
            //txtCol.ReadOnly = true;
            //txtCol.Width = 105;
            //dgv_holidays.Columns.Add(txtCol);

            txtCol = new DataGridViewTextBoxColumn();
            txtCol.HeaderText = "Date";
            txtCol.DataPropertyName = "Date";
            txtCol.ReadOnly = true;
            txtCol.Width = 105;
            dgv_holidays.Columns.Add(txtCol);

            txtCol = new DataGridViewTextBoxColumn();
            txtCol.HeaderText = "Duration";
            txtCol.DataPropertyName = "Duration";
            txtCol.ReadOnly = true;
            txtCol.Width = 105;
            dgv_holidays.Columns.Add(txtCol);

            txtCol = new DataGridViewTextBoxColumn();
            txtCol.HeaderText = "Discription";
            txtCol.DataPropertyName = "Discription";
            txtCol.ReadOnly = true;
            txtCol.Width = 105;
            dgv_holidays.Columns.Add(txtCol);

            txtCol = new DataGridViewTextBoxColumn();
            txtCol.HeaderText = "Category";
            txtCol.DataPropertyName = "Category";
            txtCol.ReadOnly = true;
            txtCol.Width = 107;
            dgv_holidays.Columns.Add(txtCol);
        }

        /*
            *                 DateTime tmp_date = new create_date(1, 1, 1999).newdate.Date;
                if (dr["hire_date"].ToString().Trim().Length != 0)
                {tmp_date = DateTime.Parse(dr["hire_date"].ToString()).Date; }

            * */
        protected override void Save(object sender, EventArgs e)
        {

            string yymm = dtpMonth.Value.Year.ToString() + "-" + dtpMonth.Value.Month.ToString().PadLeft(2, '0');
            cls_holiday clsHoli = new cls_holiday();
            if (FormMode == "NEW")
            {
                err_msg = "";
                if (valid_data() )//&& validUpdate==false
                {
                    // save
                    string month = dtpMonth.Text;
                    string date = dtpMonth.Value.Date.ToString();
                    string sql = "INSERT INTO [s02_00holiday_calendar]([cal_yymm], [cal_date], [hol_duration], [hol_des], [holiday_cat])"
                    + "VALUES('" + yymm + "','" + dtpMonth.Value + "','" +
                    txtDuration.Text + "','" + ((Cls_HolidayType)cmbDiscription.SelectedItem)._Code + "','" + ((HolCat)cmbCategory.SelectedItem).Id + "')";
                    //clsHoli.Insert(this._Trnxn);
                    this._Trnxn.addSqlstmt(sql);
                    UnlockFields(false);
                    ExecuteTrnxn("TRTSS", "TRSU");
                    fill_grid(yymm);
                }
                else
                {
                    cls_Error.ErrorMrssageBox("MISC", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, LogIn.HR_Connection, err_msg);
                }

               
            }
            else if (FormMode == "EDIT" && validUpdate == true)
            {
                if (valid_data())
                {
                    string date = dtpMonth.Value.ToShortDateString();
                    string sql = "UPDATE s02_00holiday_calendar SET hol_duration='" + txtDuration.Text + "', hol_des='" + ((Cls_HolidayType)cmbDiscription.SelectedItem)._Code + "', holiday_cat='" + ((HolCat)cmbCategory.SelectedItem).Id + "' WHERE cal_yymm='" + yymm + "' and cal_date='" + dtpMonth.Value.ToShortDateString() + "'";
                    //clsHoli.Update(sql, this._Trnxn);
                    this._Trnxn.addSqlstmt(sql);
                    ExecuteTrnxn("TRTSS", "TRSU");
                    btnSave.Enabled = false;
                    UnlockFields(false);
                    FillData();
                }
                else
                {
                    return;
                }
            }
        }
       

        protected override void Delete()
        {
            if (selRows > 0)
            {
                if (MessageBox.Show("You are about to permenantly delete the selected holiday record(s) from the database.\n"
            + "Are you sure? ", "Cofirm", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.Yes)
                {
                    DataRow Dr = null;
                    for (int i = 0; i < selRows; i++)
                    {
                        Dr = currentRows[i];
                        if (Dr != null)
                        {
                            string sql = "DELETE s02_00holiday_calendar WHERE cal_date='" + DateTime.Parse(Dr["Date"].ToString()) + "'";
                            //clsHoli.Delete(this.Trnxn);
                            this._Trnxn.addSqlstmt(sql);
                        }
                    }
                    ExecuteTrnxn("TRTDS", "TRDU");
                    FillData();
                }
            }
        }

        private void txtDuration_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == 8 || e.KeyChar == 46)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        protected override void EnabletoCreateNew()
        {
            base.EnabletoCreateNew();
            ClearForm();
            UnlockFields(true);
        }
        
        protected override void EnableToEdit()
        {
            base.EnableToEdit();
            UnlockFields(true);

        }
        protected override void UnlockFields(bool unLock)
        {
            base.UnlockFields(unLock);
            if (unLock==true)
            {
                dtpMonth.Show();
                txtDuration.Show();
                cmbDiscription.Show();
                cmbCategory.Show();
                dtpMonth.Enabled = true;
                txtDuration.Enabled = true;
                cmbDiscription.Enabled = true;
                cmbCategory.Enabled = true;
                lblDate.Visible = true;
                lblDuration.Visible = true;
                lblDiscription.Visible = true;
                lblHolidayCategory.Visible = true;
                btnSave.Enabled = true;
            }
            else
            {
                dtpMonth.Hide();
                txtDuration.Hide();
                cmbDiscription.Hide();
                cmbCategory.Hide();
                dtpMonth.Enabled = false;
                txtDuration.Enabled = false;
                cmbDiscription.Enabled = false;
                cmbCategory.Enabled = false;
                lblDate.Visible = false;
                lblDuration.Visible = false;
                lblDiscription.Visible = false;
                lblHolidayCategory.Visible = false;
                btnSave.Enabled = false;
            }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            dtpMonth.Value = DateTime.Today;
            txtDuration.Text = "0.0";
            cmbDiscription.SelectedIndex = -1; 
            cmbCategory.SelectedIndex = -1;
            txtSrchCode.Clear();
            txtSrchDesc.Clear();
            validUpdate = false;


        }

        private void ExecuteTrnxn(string Sucess, string Failuer)
        {
            bool sucess = false;
            sucess = this.Trnxn.executeTrnxn();
            if (sucess)
            {
                cls_Error.ErrorMrssageBox(Sucess, "Successfully Executed", MessageBoxButtons.OK, MessageBoxIcon.Information, LogIn.HR_Connection);
                this.Saved = true;
                this.ClearForm();
            }
            else
            {
               cls_Error.ErrorMrssageBox(Failuer, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning, LogIn.HR_Connection, Trnxn.TrnxnError);
            }
        }

        private void getCurrentRows()
        {
            dgv_holidays.EndEdit();
            selRows = 0;
            int numRows = ds.Tables["Holidays"].Rows.Count;
            if (numRows > 0)
            {
                currentRows = new DataRow[numRows];
                for (int i = 0; i < numRows; i++)
                {
                    DataRow dr = ds.Tables["Holidays"].Rows[i];
                    if (bool.Parse(dr["select"].ToString()) == true)
                    {
                        currentRows[selRows] = dr;
                        selRows++;
                    }
                }
            }
        }

        private void FillDiscription()
        {
            Cls_HolidayType[] objHol = Cls_HolidayType.GetAllHolidayTypes();
            cmbDiscription.Items.AddRange(objHol);
            cmbDiscription.DisplayMember = "_Description";
            cmbDiscription.ValueMember = "_Code";
            cmbDiscription.SelectedIndex = -1;
        }

        protected override void toolBar1_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
        {
            if (e.Button.ImageIndex == 1)
            {
                SetModes(true,"EDIT",false,false);
                getCurrentRows();
              
                    if (selRows != 1 && selRows != 0)
                    {
                        MessageBox.Show("Please select only one record to edit", "Edit Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        validUpdate = false;
                        UnlockFields(false);
                    }
                    else if (selRows == 1)
                    {
                        dgv_holidays.EndEdit();
                        validUpdate = true;
                        UnlockFields(true);

                        DataRow dr = currentRows[0];
                        dtpMonth.Value = DateTime.Parse(dr["Date"].ToString());
                        dtpMonth.Enabled = false;
                        txtDuration.Text = dr["Duration"].ToString();
                        cmbDiscription.Text = dr["Discription"].ToString();
                        int index = -1;
                        foreach (Object ca in cmbDiscription.Items)
                        {
                            if (((Cls_HolidayType)ca)._Description.Equals(dr["Discription"].ToString()))
                            {
                                index = cmbDiscription.Items.IndexOf(ca);
                            }
                        }
                        cmbDiscription.SelectedIndex = index;
                        //HolCat h = new HolCat();
                        cmbCategory.Text = dr["Category"].ToString();
                    }
                    else if (selRows == 0)
                    {
                        MessageBox.Show("Please select a holiday item to edit", "Edit Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        validUpdate = false;
                        UnlockFields(false);
                    }
               
            }
            else if (e.Button.ImageIndex == 3)
            {
                getCurrentRows();
                Delete();
            }
            else
            {
                validUpdate = false;
                base.toolBar1_ButtonClick(sender, e);

            }
        }

        private bool valid_data()
        {
            string sql = "SELECT cal_date FROM s02_00holiday_calendar WHERE cal_date ='" + dtpMonth.Value + "'";
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            err_msg = ""; bool valid = true;
            if (validUpdate == false)
            {
                if (dt.Rows.Count > 0)
                {
                    err_msg += "This date (" + dtpMonth.Value.ToShortDateString() + ")\nis already already declared a holiday.\n";
                    valid = false;
                }
            }
            if (txtDuration.Text.ToString().Trim().Length == 0) { txtDuration.Text = "0"; }

                float duration = float.Parse(txtDuration.Text);
                if (duration == 0 || duration > 1)
                {
                    err_msg += "Invalid holiday duration\n";
                    txtDuration.Focus();
                    valid = false;
                }
                if (cmbDiscription.SelectedIndex <= -1 )
                {
                    err_msg += "Please enter description\n";
                    cmbDiscription.Focus();
                    valid = false;
                }

                if (cmbCategory.SelectedIndex <= -1)
                {
                    err_msg += "Please enter category\n";
                    cmbCategory.Focus();
                    valid = false;
                }
            return valid;
        }

    }

    public class HolCat
    {
        List<HolCat> holCats = new List<HolCat>();
        public HolCat() { addItems(); }
        public HolCat(string id, string des)
        {
            this._id = id;
            this._des = des;
        }
        private string _id;

        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _des;

        public string Des
        {
            get { return _des; }
            set { _des = value; }
        }

        public override string ToString()
        {
            return _des;
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        private void addItems()
        {
            holCats.Add(new HolCat("COM", "Company Holiday"));
            holCats.Add(new HolCat("CVR", "Covering Day"));
            holCats.Add(new HolCat("STD", "Standard Holiday"));
        }

        public HolCat getItemById(string id)
        {
            HolCat holCat = null;
            foreach (HolCat h in holCats)
            {
                if (h.Id == id)
                {
                    holCat = h;
                }
            }
            return holCat;
        }
    }
}