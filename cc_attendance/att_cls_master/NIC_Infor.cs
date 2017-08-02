using System;
using System.Collections.Generic;
using System.Text;

namespace cc_attendance.att_cls_master
{
    public class NIC_Infor
    {
        int[] daysInMonth = new int[12];

        private int mYear = 0;

        public int Year
        {
            get { return mYear; }
            set { mYear = value; }
        }

        private Int64 mDay;
        public Int64 MDay
        {
            get { return mDay; }
            set { mDay = value; }
        }

        private int mMonth;
        public int Month
        {
            get { return mMonth; }
            set { mMonth = value; }
        }
        private bool mbl_leapyear;
        public bool LeapYear
        {
            get { return mbl_leapyear; }
            set { mbl_leapyear = value; }
        }

        private bool IsLeapYear(int pYear)
        {
            mbl_leapyear = (pYear % 4 == 0);
            return mbl_leapyear;
        }

        private void GetDaysInMonth()
        {
            daysInMonth = new int[] { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            if (IsLeapYear(Year))
                daysInMonth[1] = 29;
        }

        private bool SetDayMonYear(Int64 date)
        {
            GetDaysInMonth();
            bool valid = true;
            int sum = 0, prvSum = 0; mMonth = 0;
            if ((LeapYear && date <= 366) || (!LeapYear && date <= 365))
            {
                foreach (int i in daysInMonth)
                {
                    sum += i;
                    mMonth++;
                    if (sum >= date)
                    {
                        break;
                    }
                    prvSum += i;

                }
                mDay = date - prvSum;
            }
            else
            { valid = false; }
            return valid;
        }

        public string[] Check_NIC_10(string NICNo)
        {
            string dateOfBirth = string.Empty;
            string gender = string.Empty;
            string[] result = null;
            Int64 date = 0;

            NICNo = NICNo.Substring(0, 9);
            bool isNumeric = Int64.TryParse(NICNo, out date);
            if (isNumeric)
            {
                string year = null;
                int yr = int.Parse(NICNo.Substring(0, 2));
                if (yr >= 40 && yr <= 99)
                    year = "19" + yr.ToString("D2");
                else if (yr >= 00 && yr <= 39)
                    year = "20" + yr.ToString("D2");

                Year = int.Parse(year);

                NICNo = NICNo.Substring(2, 3);
                date = int.Parse(NICNo);

                if (date > 500)
                {
                    gender = "Female";
                    date = date - 500;
                }
                else
                    gender = "Male";

                if (SetDayMonYear(date))
                {
                    dateOfBirth = mMonth + "/" + mDay + "/" + Year.ToString();
                    result = new string[] { dateOfBirth, gender };
                }


            }
            return result;
        }

        public string[] Check_NIC_12(string NICNo)
        {
            string dateOfBirth = string.Empty;
            string gender = string.Empty;
            string[] result = null;
            Int64 date = 0;

            NICNo = NICNo.Substring(0, 11);
            bool isNumeric = Int64.TryParse(NICNo, out date);
            if (isNumeric)
            {
                Year = int.Parse(NICNo.Substring(0, 4));

                NICNo = NICNo.Substring(4, 3);
                date = int.Parse(NICNo);

                if (date > 500)
                {
                    gender = "Female";
                    date = date - 500;
                }
                else
                    gender = "Male";

                if (SetDayMonYear(date))
                {
                    dateOfBirth = mMonth + "/" + mDay + "/" + Year.ToString();
                    result = new string[] { dateOfBirth, gender };
                }
            }
            return result;
        }
    }
}

