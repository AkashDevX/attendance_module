using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
namespace cc_attendance.att_utility
{
   public  class Cls_att_Util_CheckInvalidchars
    {

        private static List<bool> lstTruFls = new List<bool>();
        private static string strInvalidChars =null;
        public static string SetInvalidChars
        {
            get { return Cls_att_Util_CheckInvalidchars.strInvalidChars; }
            set { Cls_att_Util_CheckInvalidchars.strInvalidChars = value; }
        }

              
        public static bool HasvalidChars(string strValue)
        {
           bool rtn_val = true;
           bool truFls = false;
           int intVal = 0;
           lstTruFls.Clear();
           try
           {

               if (SetInvalidChars == null)
               {
                   SetInvalidChars = "\\';,:-/#%&*^<>?\"][}{!~`+=|@)(";
               }
               char[] invalidCharArray = SetInvalidChars.ToCharArray();

               if (strValue != null)
               {
                   foreach (char c in invalidCharArray)
                   {

                       for (int i = 0; i < strValue.Length; i++)
                       {
                           intVal = 0;
                           intVal = strValue.IndexOf(c, i, strValue.Length - i);
                           if (intVal == -1)
                           {
                               truFls = true;
                               lstTruFls.Add(truFls);
                           }
                           else
                           {
                               truFls = false;
                               lstTruFls.Add(truFls);
                           }

                       }

                   }

                   for (int i = 0; i < lstTruFls.Count; i++)
                   {
                       if (lstTruFls[i] == false)
                       {
                           rtn_val = false;
                       }
                   }
             
                

               }
               else
               {
                   // MessageBox.Show("Error", "strValue is null please check", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                   rtn_val = false;
               }
           }
           catch (NullReferenceException ex)
           {
               // MessageBox.Show("Error", "strValue is null please check", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
               rtn_val = false;
           }
           catch (Exception ex)
           {
               //MessageBox.Show(ex.Message);
               rtn_val = false;
           }
           finally
           {
               Console.WriteLine("Finished");
           }
           return rtn_val;
        }
    }
}
