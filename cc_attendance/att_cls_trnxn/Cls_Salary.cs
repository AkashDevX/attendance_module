using System;
using System.Collections.Generic;
using System.Text;
using SSLib.Classes;
using SSLib;
using System.Data;
using cc_attendance.att_utility;

namespace cc_attendance.att_cls_trnxn
{
    class Cls_Salary
    {
        public bool allow_sal_edit()
        {
            bool allowed_to_modify = false;
            string auth = Cls_attn_utility_methods.get_setting_value("SLRY_EDIT", LogIn.HR_Connection);

            if (auth == null)
            {
                allowed_to_modify = true;
            }
            else
            {
                string[] auth_users = auth.Split('|');
                if (auth_users.Length == 0 || auth_users[0] == "")
                {
                    allowed_to_modify = true;
                }
                else
                {
                    foreach (string i in auth_users)
                    {
                        Console.WriteLine(i);
                        if (LogIn.mssuser_thisUser.AuthType == i)
                        {
                            allowed_to_modify = true;
                            break;
                        }

                    }
                }
            }
            Console.WriteLine(auth);

            return allowed_to_modify;
        }
    }
}