using System;
using System.Collections.Generic;
using System.Text;

namespace cc_attendance
{
    public class cls_atver
    {
        public cls_atver()
        {
        }
        public string ver = "10.4.2a";
        public string get_ver_des()
        {
            string ver_des = ver + ": Released on 2018-12-11 -Abnormality Resolving to provide a comment ";
            return ver_des;
        }
        public string att_ver_history()
        {
            string ver_his = " Up to 2010-06-07 \n" +
                                "ver 2.1a   - Correction in Emp allowances to select all emp from emp table\n" +
                                "           - Setting emp id from masterlist object\n" +
                                "ver 2.1b   - Payroll confirmation & restricting processing only for un confirmed records\n" +
                                "           - Pay Slip generation\n" +
                                "ver 2.2    - OT calculations based on stored procedures\n" +
                                "ver 2.2b   - Correction on the PAYE Calculaton\n" +
                                "ver 3.0    - Improved to handle multiple clockins\n" +
                                "ver 3.1    - Improved download data\n" +
                                "ver 3.2    - Improved multiple clockin confirmation\n" +
                                "ver 3.3    - Resolve abnormilities - form improved to\n" +
                                "               - Select all records when removing\n" +
                                "               - Time field modified to auto format when recorded\n" +
                                "                 The error encountered with changing the out time corrected" +
                                "           - Multi Clockin processing modified to \n" +
                                "              - summarise data as a separate activity\n" +
                                "              - provide more reports on downloaded clockins\n" +
                                "ver 3.4    - Not released\n" +
                                "ver 3.5 Released on 2010-06-29 to :\n" +
                                "     - Record time card entry\n" +
                                "     - Improvements to 'Confirm' process with multi clockin raw data\n" +
                                "ver 3.6  Released on 2010-07-22 with following improvements:\n" +
                                "     - Improvements to facilitate the Confirm and Summarise the multi clockins\n" +
                                "ver 3.7 Released on 2010-07-26 improvements to attendance register:\n" +
                                "ver 3.8 Released on 2010-07-29 with following improvements:\n" +
                                "        Facility to remove multiple non confirmed rows\n" +
                                "        summarising without download ID in the grid \n" +
                                "        Improvements to grouping logic in multi clocks\n" +
                                "        Removal of abnormality resolution and confirmation from summarised records\n" +
                                "        Facility to record time cards for both single and multiple colckins\n" +
                                "        Facility to re-process the non summarised multiple records\n" +
                                "ver 3.9 Released on 2010-08-03 with intime not replacing out \n" +
                                "developing 4.1(from 3.9a) with image uploading and direct downloading , employee status report." +
                                "ver 3.9a 2010-08-11 with Facility to indicate gender in the employee rec\n" +
                                    " Confirmation form with larger fonts\n" +///2011-03-22
                                "ver 3.9b 2011-03-02 with Inactive emplyees removed from allowance form\n" +
                                    " Employee form sorted by emplid, within active/inacive\n" +///2011-03-22
                                "ver 4.1 beta version, not released" +
                                "ver 4.3  Released on 2011-03-22 with following improvements:\n" +
                                    " Facility to store the employee image" +
                                    " Facility to download data directly from hardware\n" +
                                    " Report on employees to be made permanent \n" +
                                "ver 4.6a Released on 2011-05-26 with following improvements:\n" +
                                " Down load data for a selected date range" +
                                " Abesenteeism report, Employee Allownaces reports through emp rec and allowance\n" +
                                " Ability to change the un confirmed payroll with changing the variable allowance and dedxns" +
                                " Roster\n" +
                                " 5.0c Released in FEb 17 2012\n" +
                                "ver + 5.0e 2012-02-23 New reports for taking counts of bnormalities and Master data\n" +
                                "ver 5.0f - 2012-03-15  improvements to reports and the abnormality cecking\n" +
                                "ver 5.0g - 2012-03-20  improvements to reports and the abnormality cecking" +
                                "ver 5.0h - improvements to attendance confirmation\n" +
                                "ver 5.1a - inclusion of OT hour calculation into processing\n" +
                                "Released on 26th April 2012 - Inclusion of job cat, perm state and designation into the processed data\n" +
                                "5.1c - Released on 4th May to ignore duplicated depts in Pro att recs\n" +
                                "5.2  - Fixed an error which is in the Master Information forms, added new fields for adding opening balance and account details to the employee form. \n" +
                                "Also improvemnts to download data from text files which are downloaded from any attendance machine, \n Released on 2012-05-28" +
                                "5.3 Process Att records, getting the max duration, generate monthly summ sql corrected Facility to define settings for data read for each machine" +
                                "Released on 2012-08-14 - Added facility to insert the payment mode of employees \n" +
                                "7.0 - Added the facility to insert Roster data by using an Excel Sheet importing program " +
                                "Released on 2013-01-18." +
                                "7.0a - Released on 2013-01-24 - Roster import improved, Holiday cal improved" +
                                "7.2 Released on 2013-02-18 - Resolve abnormalities to search by employee ID " +
                                "7.3 - Modifications to time card feature, new facility to record DOB of employee" +
                                "7.4 - easy roster" +
                                "7.5 - Roster - to allow delete employees from a particular roster date, and re-set the confirmation status in rawdata" +
                                "7.7 - Released on 1st Aug 2014 - Improvement to employee master form - contact & email swapping\n" +
                                "8.3 - Released on 2016-08-01 -Improvements to downloads to select the settings file\n" +
                                "8.4 - Released on 2016-09-30 -Improvement to holiday types and selection of cover days \n" +
                                "8.5 - Released on 2016-12-14 -Extended the emp id length to have 15 characters \n" + "Modifications to log data extractor Version 3" +
                                "8.5a - Released on 2017-06-30 Restricts modification to salaries if not admin - interim solution " +
                                "8.6 - Released on 2017-08-02 Salary modification restriction to selected user\n NIC information calculator as a separate class object" +
                                "8.7 - Released on 2017-08-011 -AC121 Download option, 12 Character ID length through settings " +
                                "8.8 - Released on 2017-09-21 -User defined fields, Inout time CSV upload " +
                                "10.2 - Released on 2018-05-17 -resolve abnormalities, Data upload 10 ,12 digit issue,occ form " +
                                "10.4.2 - Released on 2018-11-14 -Data download with IN OUT mark and intelligent identification of int/out " +
                                "10.4.2a - Released on 2018-12-11 -Abnormality Resolving to provide a comment ";
 
                                     /*
                                     * "in version 4.5 Modify Payroll working details and keep state\n"+ 
                                     * "of payroll process.view emp image on Employee report and modify EPF report\n";
                                     */
            
            return ver_his;
        }
    }
}
