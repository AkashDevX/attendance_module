using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using cc_attendance.att_cls_master;

namespace cc_attendance.att_frm_reports
{
    public partial class att_rpt_emplist : Form
    {
        private bool sal_conf = false;
        public bool Show_salary { get { return sal_conf; } set { sal_conf = value; } }
        public att_rpt_emplist()
        {
            InitializeComponent();
            init_controls();
        }
        private void init_controls()
        {
            if (sal_conf)
            {
                txt_sal_from.Visible = false; txt_sal_to.Visible = false;
                lbl_salfrom.Visible = false; lbl_salto.Visible = false;
            }
            dtp_recfrom.Value = new att_utility.create_date(1, 1, 1900).newdate;
            dtp_recto.Value = DateTime.Today;
            load_combos();
        }
        #region load combos
        private void load_combos()
        {
            load_companies();
            load_depts();
            load_designations();
            load_jobcategories();
        }
        private void load_companies()
        {
            cmb_comp.Items.AddRange(Cls_Company.getAllCompany());
            cmb_comp.DisplayMember = "_Description";
            cmb_comp.ValueMember = "_Code";
        }
        private void load_depts()
        {
            cmb_dep.Items.AddRange(Cls_Department.AllGetDepartments());
            cmb_dep.DisplayMember = "_Description";
            cmb_dep.ValueMember = "_Code";
        }
        private void load_designations()
        {
            cmb_des.Items.AddRange(Cls_Designation.GetAllDesignations());
            cmb_des.DisplayMember = "_Description";
            cmb_des.ValueMember = "_Code";
        }
        private void load_jobcategories()
        {

            cmb_job.Items.AddRange(Cls_JobCategory.Get_All_Category());
            cmb_job.DisplayMember = "_Description";
            cmb_job.ValueMember = "_Code";
        }
        #endregion load combos
        private void btn_view_Click(object sender, EventArgs e)
        {

        }

        private void txt_sal_from_KeyPress(object sender, KeyPressEventArgs e)
        {
           cls_Events.AllowNumbers(e);
        }

        private void txt_sal_to_KeyPress(object sender, KeyPressEventArgs e)
        {
            cls_Events.AllowNumbers(e);
        }

        

        
    }
}