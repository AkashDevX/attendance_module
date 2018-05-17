using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SSLib;
using SSLib.Classes;
using cc_attendance.att_cls_adm_setting;

namespace cc_attendance.att_frm_master
{
    public partial class DatabaseUpdations : Form
    {
        DBTransaction Trnxn;
        Cls_EmpIdUpdation updateObj;
       
        public DatabaseUpdations()
        {
            InitializeComponent();
            Trnxn = new DBTransaction(LogIn.HR_Connection);
            updateObj=new Cls_EmpIdUpdation();
        }

        
        public void clearContent()
        {
            txtSig.Text = "";
            txtPwd.Text = "";
        }
       

        private void DatabaseUpdations_Load(object sender, EventArgs e)
        {
            txtKey.Text=Cls_EmpIdUpdation.retriveKey();
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (txtPwd.Text.Trim().Equals("cc"))
            {
                if (txtSig.Text.Trim().Length>0)
                {
                    if (updateObj.updateSignature(txtSig.Text))
                    {
                        clearContent();
                        MessageBox.Show("Signature Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Signature Updation Error Occured!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Enter A Valid Key !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                MessageBox.Show("Password Wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

      

       
       
    }
}