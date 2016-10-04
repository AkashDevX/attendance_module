using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_master;

namespace cc_attendance.att_frm_trnxn
{
    public partial class frm_regroup_multi : Form
    {
        private DBTransaction mstr_trnxn;

        public frm_regroup_multi()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            mstr_trnxn = new DBTransaction(LogIn.HR_Connection);
            lbl_des.Text = "This operation re-groups the shifts of  \n"
          + "the non summarised multiple clockin records\n"
           + "";
            lbl_progress.Text = "";
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_process_Click(object sender, EventArgs e)
        {
            int new_recseq = 0;
            //empId = empId.Trim();
            string sql = "SELECT DISTINCT mlt.emp_id FROM t00_01_multi_clockins mlt, m01_00employee emp  where confirmed in('0','1') and mlt.emp_id=emp.emp_id";
            Console.WriteLine(sql);
            DataTable dt = LogIn.HR_Connection.GetDataTable(sql);
            int totrows = dt.Rows.Count;
            prg_bar.Maximum = totrows;
            int i = 1;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lbl_progress.Text = "Processing..." + i.ToString() + " of " + totrows.ToString() + " Records";
                    lbl_progress.Refresh();
                    new_recseq = Cls_ConfMltDownData.update_multi_downloads(mstr_trnxn, dr["emp_id"].ToString());
                    Cls_settings.updateRecSeq(new_recseq, mstr_trnxn);
                    mstr_trnxn.executeTrnxn();
                    prg_bar.PerformStep();
                    i++;
                }
                MessageBox.Show("Record reprocessed successfully");
                i--;
                lbl_progress.Text = "Processed " + i.ToString() + " of " + totrows.ToString() + " Records";
                lbl_progress.Refresh();
            } 
        }
    }
}