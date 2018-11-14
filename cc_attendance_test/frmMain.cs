using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using SSLib;
using SSLib.Classes;
using Settings;
using cc_attendance;
using cc_attendance.att_utility;
using cc_attendance.att_cls_master;
using cc_attendance.att_frm_master;
using cc_attendance.att_cls_trnxn;
using cc_attendance.att_frm_trnxn;
using System.Diagnostics;
using System.IO;
using H5H6DOWNLOAD;
using VBNETDLLSample;
using DB_Initializer;
using AttLogs;
using ZDC2911;
namespace cc_attendance_test
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class frmMain : System.Windows.Forms.Form
    {
        #region menustrip
        private ToolStripMenuItem frmCompanyToolStripMenuItem;
        private ToolStripMenuItem showToolStripMenuItem;
        private ToolStripMenuItem clearToolStripMenuItem;
        private ToolStripMenuItem test1;
        private ToolStripMenuItem shiftForJobsToolStripMenuItem;
        private ToolStripMenuItem destinationToolStripMenuItem;
        private ToolStripMenuItem workRuleToolStripMenuItem;
        private ToolStripMenuItem employeeToolStripMenuItem1;
        private ToolStripMenuItem shiftsToolStripMenuItem;
        private ToolStripMenuItem departmentToolStripMenuItem;
        private ToolStripMenuItem abnormalToolStripMenuItem;
        private ToolStripMenuItem shiftsandworkrule;
        private ToolStripSeparator toolStripSeparator1;
        private MenuStrip menuStrip1;
        #endregion

        private ToolStripMenuItem synchronizToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem versionToolStripMenuItem;
        private DBConnection mbltin;
        private ToolStripMenuItem trnxnToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripMenuItem downloadMultipleClockingDataToolStripMenuItem;
        private ToolStripMenuItem initialToolStripMenuItem;
        private ToolStripMenuItem confirmMultipleClockingDataToolStripMenuItem;
        private ToolStripMenuItem sumerizedAttendanceDataToolStripMenuItem;
        private ToolStripMenuItem timeCardsToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripSeparator toolStripSeparator7;
        private ToolStripMenuItem updateMultiToolStripMenuItem1;
    
        public DBConnection Bltincnxn { get { return mbltin; } }
        private cls_atver ver = new cls_atver();
        private HelpProvider helpProvider1;
        private ToolStripMenuItem employeeAllowancesToolStripMenuItem;
        private ToolStripMenuItem setUpToolStripMenuItem;
        private ToolStripMenuItem attendanceRecordsToolStripMenuItem;
        private ToolStripMenuItem downloadToolStripMenuItem2;
        private ToolStripMenuItem readDataFromTextFileToolStripMenuItem;
        private ToolStripMenuItem readDataFromHWToolStripMenuItem;
        private ToolStripMenuItem updateDBWithNewDataToolStripMenuItem;
        private ToolStripMenuItem extractAbnomToolStripMenuItem;
        private ToolStripMenuItem resolveAbnomalitiesToolStripMenuItem;
        private ToolStripMenuItem confirmAttendanceRecordsToolStripMenuItem1;
        private ToolStripMenuItem processAttendanceRecordsToolStripMenuItem;
        private ToolStripMenuItem processAttendanceMulticlocksToolStripMenuItem1;
        private ToolStripMenuItem reimburseLateHoursToolStripMenuItem;
        private ToolStripMenuItem generateMonthlySummaryToolStripMenuItem;
        private ToolStripMenuItem imeCardsToolStripMenuItem;
        private ToolStripMenuItem payrollToolStripMenuItem2;
        private ToolStripMenuItem holidayCalenderToolStripMenuItem;
        private ToolStripMenuItem dataDownloadToolStripMenuItem;
        private ToolStripMenuItem data_down_settings;
        private ToolStripMenuItem readDataFromH5H6ToolStripMenuItem;
        private ToolStripMenuItem electronictransfer;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem tool_remve_dup;
        private ToolStripMenuItem addActivitiesToolStripMenuItem;
        private ToolStripMenuItem addAnActivityToolStripMenuItem;
        private ToolStripMenuItem addAToolStripMenuItem;
        private ToolStripMenuItem readDataFromBL202ToolStripMenuItem;
        private ToolStripMenuItem easyRosterSetToolStrip;
        private ToolStripMenuItem bL2012ToolStripMenuItem;
        private ToolStripMenuItem bioMetricDeviceManagerToolStripMenuItem;
        private ToolStripMenuItem AC121;
        private ToolStripMenuItem uploadInoutCSVToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem schemaDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripSeparator toolStripSeparator8;
        private ToolStripMenuItem viewDashboardToolStripMenuItem1;
        private ToolStripMenuItem checkToolStripMenuItem;
        private ToolStripMenuItem testToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem5;
            
		public frmMain()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();
            set_sslib_logindata();
            this.Text = "Main Menu Attendance ver " + ver.ver;
            this.WindowState = FormWindowState.Maximized;
            helpProvider1.HelpNamespace = Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("help") + "help.chm";
            
		}
        private void set_sslib_logindata()
        {
            // connection
            System.Configuration.AppSettingsReader setreader = new System.Configuration.AppSettingsReader();
            string constring = (string)setreader.GetValue("HRcnxn", typeof(string));
            SSLib.Classes.LogIn.HR_Connection = new DBConnection(constring);
            SSLib.Classes.LogIn.Suite_Connection = new DBConnection(constring);

            constring = (string)setreader.GetValue("bultin_dbcnxn", typeof(string));
            mbltin = new DBConnection(constring);
            // user
            // this has to be set to suit the actual scenario based on the login
            SSLib.Classes.LogIn.mssuser_thisUser = new SSUser("aa", "admin", "tobefound", "aacode");
            //Console.WriteLine(SSLib.Classes.LogIn.mssuser_thisUser.AuthType);

        }

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
                //if (components != null) 
                //{
                //    components.Dispose();
                //}
			}
            base.Dispose(disposing); Application.Exit();
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.frmCompanyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.test1 = new System.Windows.Forms.ToolStripMenuItem();
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.departmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.destinationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeAllowancesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.shiftsandworkrule = new System.Windows.Forms.ToolStripMenuItem();
            this.shiftsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.workRuleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.shiftForJobsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.dataDownloadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.data_down_settings = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.addAnActivityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addActivitiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.schemaDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.viewDashboardToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.abnormalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.synchronizToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setUpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.attendanceRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.downloadToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.readDataFromTextFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readDataFromHWToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readDataFromH5H6ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readDataFromBL202ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bL2012ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AC121 = new System.Windows.Forms.ToolStripMenuItem();
            this.bioMetricDeviceManagerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateDBWithNewDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.extractAbnomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tool_remve_dup = new System.Windows.Forms.ToolStripMenuItem();
            this.resolveAbnomalitiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.confirmAttendanceRecordsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.processAttendanceRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reimburseLateHoursToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generateMonthlySummaryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imeCardsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uploadInoutCSVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.holidayCalenderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.easyRosterSetToolStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.versionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.trnxnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.downloadMultipleClockingDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.initialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.confirmMultipleClockingDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sumerizedAttendanceDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timeCardsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.updateMultiToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.processAttendanceMulticlocksToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // frmCompanyToolStripMenuItem
            // 
            this.frmCompanyToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.test1,
            this.showToolStripMenuItem,
            this.departmentToolStripMenuItem,
            this.destinationToolStripMenuItem,
            this.clearToolStripMenuItem,
            this.employeeToolStripMenuItem1,
            this.employeeAllowancesToolStripMenuItem,
            this.toolStripSeparator1,
            this.shiftsandworkrule,
            this.shiftsToolStripMenuItem,
            this.workRuleToolStripMenuItem,
            this.shiftForJobsToolStripMenuItem,
            this.toolStripMenuItem1,
            this.toolStripSeparator5,
            this.dataDownloadToolStripMenuItem,
            this.data_down_settings,
            this.toolStripSeparator3,
            this.toolStripMenuItem2,
            this.addAnActivityToolStripMenuItem,
            this.addAToolStripMenuItem,
            this.addActivitiesToolStripMenuItem,
            this.toolStripSeparator4,
            this.schemaDetailsToolStripMenuItem,
            this.toolStripSeparator8,
            this.viewDashboardToolStripMenuItem1,
            this.checkToolStripMenuItem});
            this.frmCompanyToolStripMenuItem.Name = "frmCompanyToolStripMenuItem";
            this.frmCompanyToolStripMenuItem.Size = new System.Drawing.Size(121, 20);
            this.frmCompanyToolStripMenuItem.Text = "Master Information";
            // 
            // test1
            // 
            this.test1.Name = "test1";
            this.test1.Size = new System.Drawing.Size(237, 22);
            this.test1.Text = "Attendance Machine";
            this.test1.Click += new System.EventHandler(this.attenMachineToolStripMenuItem_Click);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.CheckOnClick = true;
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.showToolStripMenuItem.Text = "Company";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.showToolStripMenuItem_Click);
            // 
            // departmentToolStripMenuItem
            // 
            this.departmentToolStripMenuItem.Name = "departmentToolStripMenuItem";
            this.departmentToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.departmentToolStripMenuItem.Text = "Department";
            this.departmentToolStripMenuItem.Click += new System.EventHandler(this.departmentToolStripMenuItem_Click);
            // 
            // destinationToolStripMenuItem
            // 
            this.destinationToolStripMenuItem.Name = "destinationToolStripMenuItem";
            this.destinationToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.destinationToolStripMenuItem.Text = "Designation";
            this.destinationToolStripMenuItem.Click += new System.EventHandler(this.destinationToolStripMenuItem_Click);
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.clearToolStripMenuItem.Text = "Job category";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // employeeToolStripMenuItem1
            // 
            this.employeeToolStripMenuItem1.Name = "employeeToolStripMenuItem1";
            this.employeeToolStripMenuItem1.Size = new System.Drawing.Size(237, 22);
            this.employeeToolStripMenuItem1.Text = "Employee";
            this.employeeToolStripMenuItem1.Click += new System.EventHandler(this.employeeToolStripMenuItem1_Click);
            // 
            // employeeAllowancesToolStripMenuItem
            // 
            this.employeeAllowancesToolStripMenuItem.Name = "employeeAllowancesToolStripMenuItem";
            this.employeeAllowancesToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.employeeAllowancesToolStripMenuItem.Text = "Employee Allowances";
            this.employeeAllowancesToolStripMenuItem.Click += new System.EventHandler(this.employeeAllowancesToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(234, 6);
            // 
            // shiftsandworkrule
            // 
            this.shiftsandworkrule.Name = "shiftsandworkrule";
            this.shiftsandworkrule.Size = new System.Drawing.Size(237, 22);
            this.shiftsandworkrule.Text = "Shifts and Work Rule";
            // 
            // shiftsToolStripMenuItem
            // 
            this.shiftsToolStripMenuItem.Name = "shiftsToolStripMenuItem";
            this.shiftsToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.shiftsToolStripMenuItem.Text = "     -    Shifts";
            this.shiftsToolStripMenuItem.Click += new System.EventHandler(this.shiftsToolStripMenuItem_Click);
            // 
            // workRuleToolStripMenuItem
            // 
            this.workRuleToolStripMenuItem.Name = "workRuleToolStripMenuItem";
            this.workRuleToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.workRuleToolStripMenuItem.Text = "     -   Work rule";
            this.workRuleToolStripMenuItem.Click += new System.EventHandler(this.workRuleToolStripMenuItem_Click);
            // 
            // shiftForJobsToolStripMenuItem
            // 
            this.shiftForJobsToolStripMenuItem.Name = "shiftForJobsToolStripMenuItem";
            this.shiftForJobsToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.shiftForJobsToolStripMenuItem.Text = "     -   Shift for jobs";
            this.shiftForJobsToolStripMenuItem.Click += new System.EventHandler(this.shiftForJobsToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(237, 22);
            this.toolStripMenuItem1.Text = "     -   Holiday Type";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click_1);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(234, 6);
            // 
            // dataDownloadToolStripMenuItem
            // 
            this.dataDownloadToolStripMenuItem.Name = "dataDownloadToolStripMenuItem";
            this.dataDownloadToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.dataDownloadToolStripMenuItem.Text = "Data Download";
            // 
            // data_down_settings
            // 
            this.data_down_settings.Name = "data_down_settings";
            this.data_down_settings.Size = new System.Drawing.Size(237, 22);
            this.data_down_settings.Text = "     -    Settings";
            this.data_down_settings.Click += new System.EventHandler(this.data_down_settings_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(234, 6);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(237, 22);
            this.toolStripMenuItem2.Text = "Schedule Activies";
            // 
            // addAnActivityToolStripMenuItem
            // 
            this.addAnActivityToolStripMenuItem.Name = "addAnActivityToolStripMenuItem";
            this.addAnActivityToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.addAnActivityToolStripMenuItem.Text = "     -    Add an activity";
            this.addAnActivityToolStripMenuItem.Click += new System.EventHandler(this.addAnActivityToolStripMenuItem_Click);
            // 
            // addAToolStripMenuItem
            // 
            this.addAToolStripMenuItem.Name = "addAToolStripMenuItem";
            this.addAToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.addAToolStripMenuItem.Text = "     -    Add a recipient";
            this.addAToolStripMenuItem.Click += new System.EventHandler(this.addAToolStripMenuItem_Click);
            // 
            // addActivitiesToolStripMenuItem
            // 
            this.addActivitiesToolStripMenuItem.Name = "addActivitiesToolStripMenuItem";
            this.addActivitiesToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.addActivitiesToolStripMenuItem.Text = "     -    Set Recipient For Activity";
            this.addActivitiesToolStripMenuItem.Click += new System.EventHandler(this.addActivitiesToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(234, 6);
            // 
            // schemaDetailsToolStripMenuItem
            // 
            this.schemaDetailsToolStripMenuItem.Name = "schemaDetailsToolStripMenuItem";
            this.schemaDetailsToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.schemaDetailsToolStripMenuItem.Text = "Define New Fields";
            this.schemaDetailsToolStripMenuItem.Click += new System.EventHandler(this.schemaDetailsToolStripMenuItem_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(234, 6);
            // 
            // viewDashboardToolStripMenuItem1
            // 
            this.viewDashboardToolStripMenuItem1.Name = "viewDashboardToolStripMenuItem1";
            this.viewDashboardToolStripMenuItem1.Size = new System.Drawing.Size(237, 22);
            this.viewDashboardToolStripMenuItem1.Text = "View Dashboard";
            this.viewDashboardToolStripMenuItem1.Click += new System.EventHandler(this.viewDashboardToolStripMenuItem1_Click);
            // 
            // checkToolStripMenuItem
            // 
            this.checkToolStripMenuItem.Name = "checkToolStripMenuItem";
            this.checkToolStripMenuItem.Size = new System.Drawing.Size(237, 22);
            this.checkToolStripMenuItem.Text = "Check";
            this.checkToolStripMenuItem.Click += new System.EventHandler(this.checkToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.frmCompanyToolStripMenuItem,
            this.abnormalToolStripMenuItem,
            this.versionToolStripMenuItem,
            this.toolStripMenuItem5,
            this.trnxnToolStripMenuItem,
            this.testToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(834, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // abnormalToolStripMenuItem
            // 
            this.abnormalToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.synchronizToolStripMenuItem,
            this.setUpToolStripMenuItem,
            this.attendanceRecordsToolStripMenuItem,
            this.payrollToolStripMenuItem2,
            this.easyRosterSetToolStrip});
            this.abnormalToolStripMenuItem.Name = "abnormalToolStripMenuItem";
            this.abnormalToolStripMenuItem.Size = new System.Drawing.Size(106, 20);
            this.abnormalToolStripMenuItem.Text = "Secured Settings";
            this.abnormalToolStripMenuItem.Click += new System.EventHandler(this.abnormalToolStripMenuItem_Click);
            // 
            // synchronizToolStripMenuItem
            // 
            this.synchronizToolStripMenuItem.Name = "synchronizToolStripMenuItem";
            this.synchronizToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.synchronizToolStripMenuItem.Text = "Synchronize";
            this.synchronizToolStripMenuItem.Click += new System.EventHandler(this.synchronizToolStripMenuItem_Click);
            // 
            // setUpToolStripMenuItem
            // 
            this.setUpToolStripMenuItem.Name = "setUpToolStripMenuItem";
            this.setUpToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.setUpToolStripMenuItem.Text = "Set up Roster";
            this.setUpToolStripMenuItem.Click += new System.EventHandler(this.setUpToolStripMenuItem_Click);
            // 
            // attendanceRecordsToolStripMenuItem
            // 
            this.attendanceRecordsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.downloadToolStripMenuItem2,
            this.updateDBWithNewDataToolStripMenuItem,
            this.extractAbnomToolStripMenuItem,
            this.tool_remve_dup,
            this.resolveAbnomalitiesToolStripMenuItem,
            this.confirmAttendanceRecordsToolStripMenuItem1,
            this.processAttendanceRecordsToolStripMenuItem,
            this.reimburseLateHoursToolStripMenuItem,
            this.generateMonthlySummaryToolStripMenuItem,
            this.imeCardsToolStripMenuItem,
            this.uploadInoutCSVToolStripMenuItem});
            this.attendanceRecordsToolStripMenuItem.Name = "attendanceRecordsToolStripMenuItem";
            this.attendanceRecordsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.attendanceRecordsToolStripMenuItem.Text = "Attendance Records";
            this.attendanceRecordsToolStripMenuItem.Click += new System.EventHandler(this.attendanceRecordsToolStripMenuItem_Click);
            // 
            // downloadToolStripMenuItem2
            // 
            this.downloadToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.readDataFromTextFileToolStripMenuItem,
            this.readDataFromHWToolStripMenuItem,
            this.readDataFromH5H6ToolStripMenuItem,
            this.readDataFromBL202ToolStripMenuItem,
            this.bL2012ToolStripMenuItem,
            this.AC121,
            this.bioMetricDeviceManagerToolStripMenuItem});
            this.downloadToolStripMenuItem2.Name = "downloadToolStripMenuItem2";
            this.downloadToolStripMenuItem2.Size = new System.Drawing.Size(224, 22);
            this.downloadToolStripMenuItem2.Text = "Download";
            // 
            // readDataFromTextFileToolStripMenuItem
            // 
            this.readDataFromTextFileToolStripMenuItem.Name = "readDataFromTextFileToolStripMenuItem";
            this.readDataFromTextFileToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.readDataFromTextFileToolStripMenuItem.Text = "Read data From Text File";
            this.readDataFromTextFileToolStripMenuItem.Click += new System.EventHandler(this.readDataFromTextFileToolStripMenuItem_Click);
            // 
            // readDataFromHWToolStripMenuItem
            // 
            this.readDataFromHWToolStripMenuItem.Name = "readDataFromHWToolStripMenuItem";
            this.readDataFromHWToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.readDataFromHWToolStripMenuItem.Text = "Read Data From HW B680";
            this.readDataFromHWToolStripMenuItem.Click += new System.EventHandler(this.readDataFromHWToolStripMenuItem_Click);
            // 
            // readDataFromH5H6ToolStripMenuItem
            // 
            this.readDataFromH5H6ToolStripMenuItem.Name = "readDataFromH5H6ToolStripMenuItem";
            this.readDataFromH5H6ToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.readDataFromH5H6ToolStripMenuItem.Text = "Read Data From HW H5/H6";
            this.readDataFromH5H6ToolStripMenuItem.Click += new System.EventHandler(this.readDataFromH5H6ToolStripMenuItem_Click);
            // 
            // readDataFromBL202ToolStripMenuItem
            // 
            this.readDataFromBL202ToolStripMenuItem.Name = "readDataFromBL202ToolStripMenuItem";
            this.readDataFromBL202ToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.readDataFromBL202ToolStripMenuItem.Text = "Read Data From BL202";
            this.readDataFromBL202ToolStripMenuItem.Click += new System.EventHandler(this.readDataFromBL202ToolStripMenuItem_Click);
            // 
            // bL2012ToolStripMenuItem
            // 
            this.bL2012ToolStripMenuItem.Name = "bL2012ToolStripMenuItem";
            this.bL2012ToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.bL2012ToolStripMenuItem.Text = "Read Data From BL201";
            this.bL2012ToolStripMenuItem.Click += new System.EventHandler(this.bL2012ToolStripMenuItem_Click);
            // 
            // AC121
            // 
            this.AC121.Name = "AC121";
            this.AC121.Size = new System.Drawing.Size(219, 22);
            this.AC121.Text = "Read Data From AC121";
            this.AC121.Click += new System.EventHandler(this.AC121_Click);
            // 
            // bioMetricDeviceManagerToolStripMenuItem
            // 
            this.bioMetricDeviceManagerToolStripMenuItem.Name = "bioMetricDeviceManagerToolStripMenuItem";
            this.bioMetricDeviceManagerToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.bioMetricDeviceManagerToolStripMenuItem.Text = "Bio Metric Device Manager";
            this.bioMetricDeviceManagerToolStripMenuItem.Click += new System.EventHandler(this.bioMetricDeviceManagerToolStripMenuItem_Click);
            // 
            // updateDBWithNewDataToolStripMenuItem
            // 
            this.updateDBWithNewDataToolStripMenuItem.Name = "updateDBWithNewDataToolStripMenuItem";
            this.updateDBWithNewDataToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.updateDBWithNewDataToolStripMenuItem.Text = "Update DB with new data";
            this.updateDBWithNewDataToolStripMenuItem.Click += new System.EventHandler(this.updateDBWithNewDataToolStripMenuItem_Click);
            // 
            // extractAbnomToolStripMenuItem
            // 
            this.extractAbnomToolStripMenuItem.Name = "extractAbnomToolStripMenuItem";
            this.extractAbnomToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.extractAbnomToolStripMenuItem.Text = "Extract Abnomalities";
            this.extractAbnomToolStripMenuItem.Click += new System.EventHandler(this.extractAbnomToolStripMenuItem_Click);
            // 
            // tool_remve_dup
            // 
            this.tool_remve_dup.Name = "tool_remve_dup";
            this.tool_remve_dup.Size = new System.Drawing.Size(224, 22);
            this.tool_remve_dup.Text = "Remove Duplicate";
            this.tool_remve_dup.Click += new System.EventHandler(this.tool_remve_dup_Click);
            // 
            // resolveAbnomalitiesToolStripMenuItem
            // 
            this.resolveAbnomalitiesToolStripMenuItem.Name = "resolveAbnomalitiesToolStripMenuItem";
            this.resolveAbnomalitiesToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.resolveAbnomalitiesToolStripMenuItem.Text = "Resolve Abnomalities";
            this.resolveAbnomalitiesToolStripMenuItem.Click += new System.EventHandler(this.resolveAbnomalitiesToolStripMenuItem_Click);
            // 
            // confirmAttendanceRecordsToolStripMenuItem1
            // 
            this.confirmAttendanceRecordsToolStripMenuItem1.Name = "confirmAttendanceRecordsToolStripMenuItem1";
            this.confirmAttendanceRecordsToolStripMenuItem1.Size = new System.Drawing.Size(224, 22);
            this.confirmAttendanceRecordsToolStripMenuItem1.Text = "Confirm Attendance records";
            this.confirmAttendanceRecordsToolStripMenuItem1.Click += new System.EventHandler(this.confirmAttendanceRecordsToolStripMenuItem1_Click);
            // 
            // processAttendanceRecordsToolStripMenuItem
            // 
            this.processAttendanceRecordsToolStripMenuItem.Name = "processAttendanceRecordsToolStripMenuItem";
            this.processAttendanceRecordsToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.processAttendanceRecordsToolStripMenuItem.Text = "Process Attendance Records";
            this.processAttendanceRecordsToolStripMenuItem.Click += new System.EventHandler(this.processAttendanceRecordsToolStripMenuItem_Click);
            // 
            // reimburseLateHoursToolStripMenuItem
            // 
            this.reimburseLateHoursToolStripMenuItem.Name = "reimburseLateHoursToolStripMenuItem";
            this.reimburseLateHoursToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.reimburseLateHoursToolStripMenuItem.Text = "Reimburse Late Hours";
            this.reimburseLateHoursToolStripMenuItem.Click += new System.EventHandler(this.reimburseLateHoursToolStripMenuItem_Click);
            // 
            // generateMonthlySummaryToolStripMenuItem
            // 
            this.generateMonthlySummaryToolStripMenuItem.Name = "generateMonthlySummaryToolStripMenuItem";
            this.generateMonthlySummaryToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.generateMonthlySummaryToolStripMenuItem.Text = "Generate Monthly Summary";
            this.generateMonthlySummaryToolStripMenuItem.Click += new System.EventHandler(this.generateMonthlySummaryToolStripMenuItem_Click);
            // 
            // imeCardsToolStripMenuItem
            // 
            this.imeCardsToolStripMenuItem.Name = "imeCardsToolStripMenuItem";
            this.imeCardsToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.imeCardsToolStripMenuItem.Text = "Time Cards";
            this.imeCardsToolStripMenuItem.Click += new System.EventHandler(this.imeCardsToolStripMenuItem_Click);
            // 
            // uploadInoutCSVToolStripMenuItem
            // 
            this.uploadInoutCSVToolStripMenuItem.Name = "uploadInoutCSVToolStripMenuItem";
            this.uploadInoutCSVToolStripMenuItem.Size = new System.Drawing.Size(224, 22);
            this.uploadInoutCSVToolStripMenuItem.Text = "Upload Inout CSV";
            this.uploadInoutCSVToolStripMenuItem.Click += new System.EventHandler(this.uploadInoutCSVToolStripMenuItem_Click);
            // 
            // payrollToolStripMenuItem2
            // 
            this.payrollToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.holidayCalenderToolStripMenuItem});
            this.payrollToolStripMenuItem2.Name = "payrollToolStripMenuItem2";
            this.payrollToolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.payrollToolStripMenuItem2.Text = "Payroll";
            // 
            // holidayCalenderToolStripMenuItem
            // 
            this.holidayCalenderToolStripMenuItem.Name = "holidayCalenderToolStripMenuItem";
            this.holidayCalenderToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.holidayCalenderToolStripMenuItem.Text = "Holiday Calender";
            this.holidayCalenderToolStripMenuItem.Click += new System.EventHandler(this.holidayCalenderToolStripMenuItem_Click);
            // 
            // easyRosterSetToolStrip
            // 
            this.easyRosterSetToolStrip.Name = "easyRosterSetToolStrip";
            this.easyRosterSetToolStrip.Size = new System.Drawing.Size(180, 22);
            this.easyRosterSetToolStrip.Text = "Easy Roster Setup";
            this.easyRosterSetToolStrip.Click += new System.EventHandler(this.easyRosterSetToolStrip_Click);
            // 
            // versionToolStripMenuItem
            // 
            this.versionToolStripMenuItem.Name = "versionToolStripMenuItem";
            this.versionToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.versionToolStripMenuItem.Text = "Version";
            this.versionToolStripMenuItem.Click += new System.EventHandler(this.versionToolStripMenuItem_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(44, 20);
            this.toolStripMenuItem5.Text = "Help";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // trnxnToolStripMenuItem
            // 
            this.trnxnToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator6,
            this.downloadMultipleClockingDataToolStripMenuItem,
            this.initialToolStripMenuItem,
            this.confirmMultipleClockingDataToolStripMenuItem,
            this.sumerizedAttendanceDataToolStripMenuItem,
            this.timeCardsToolStripMenuItem,
            this.toolStripMenuItem4,
            this.toolStripSeparator7,
            this.updateMultiToolStripMenuItem1,
            this.processAttendanceMulticlocksToolStripMenuItem1});
            this.trnxnToolStripMenuItem.Name = "trnxnToolStripMenuItem";
            this.trnxnToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.trnxnToolStripMenuItem.Text = "Multi Clock";
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(247, 6);
            // 
            // downloadMultipleClockingDataToolStripMenuItem
            // 
            this.downloadMultipleClockingDataToolStripMenuItem.Name = "downloadMultipleClockingDataToolStripMenuItem";
            this.downloadMultipleClockingDataToolStripMenuItem.Size = new System.Drawing.Size(250, 22);
            this.downloadMultipleClockingDataToolStripMenuItem.Text = "Download Multiple Clock In Data";
            this.downloadMultipleClockingDataToolStripMenuItem.Click += new System.EventHandler(this.downloadMultipleClockingDataToolStripMenuItem_Click);
            // 
            // initialToolStripMenuItem
            // 
            this.initialToolStripMenuItem.Name = "initialToolStripMenuItem";
            this.initialToolStripMenuItem.Size = new System.Drawing.Size(250, 22);
            this.initialToolStripMenuItem.Text = "List Multi Clockin Data";
            this.initialToolStripMenuItem.Click += new System.EventHandler(this.initialToolStripMenuItem_Click);
            // 
            // confirmMultipleClockingDataToolStripMenuItem
            // 
            this.confirmMultipleClockingDataToolStripMenuItem.Name = "confirmMultipleClockingDataToolStripMenuItem";
            this.confirmMultipleClockingDataToolStripMenuItem.Size = new System.Drawing.Size(250, 22);
            this.confirmMultipleClockingDataToolStripMenuItem.Text = "Resolve Multiple Clockin Data";
            this.confirmMultipleClockingDataToolStripMenuItem.Click += new System.EventHandler(this.confirmMultipleClockingDataToolStripMenuItem_Click);
            // 
            // sumerizedAttendanceDataToolStripMenuItem
            // 
            this.sumerizedAttendanceDataToolStripMenuItem.Name = "sumerizedAttendanceDataToolStripMenuItem";
            this.sumerizedAttendanceDataToolStripMenuItem.Size = new System.Drawing.Size(250, 22);
            this.sumerizedAttendanceDataToolStripMenuItem.Text = "Summarize Multi Clockin Data";
            this.sumerizedAttendanceDataToolStripMenuItem.Click += new System.EventHandler(this.sumerizedAttendanceDataToolStripMenuItem_Click);
            // 
            // timeCardsToolStripMenuItem
            // 
            this.timeCardsToolStripMenuItem.Name = "timeCardsToolStripMenuItem";
            this.timeCardsToolStripMenuItem.Size = new System.Drawing.Size(250, 22);
            this.timeCardsToolStripMenuItem.Text = "Time Cards - Multi Clockins";
            this.timeCardsToolStripMenuItem.Click += new System.EventHandler(this.timeCardsToolStripMenuItem_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(250, 22);
            this.toolStripMenuItem4.Text = "Re-group multi clockins";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(247, 6);
            // 
            // updateMultiToolStripMenuItem1
            // 
            this.updateMultiToolStripMenuItem1.Name = "updateMultiToolStripMenuItem1";
            this.updateMultiToolStripMenuItem1.Size = new System.Drawing.Size(250, 22);
            this.updateMultiToolStripMenuItem1.Text = "Update Multi";
            this.updateMultiToolStripMenuItem1.Click += new System.EventHandler(this.updateMultiToolStripMenuItem1_Click);
            // 
            // processAttendanceMulticlocksToolStripMenuItem1
            // 
            this.processAttendanceMulticlocksToolStripMenuItem1.Name = "processAttendanceMulticlocksToolStripMenuItem1";
            this.processAttendanceMulticlocksToolStripMenuItem1.Size = new System.Drawing.Size(250, 22);
            this.processAttendanceMulticlocksToolStripMenuItem1.Text = "Process Attendance - Multiclocks";
            this.processAttendanceMulticlocksToolStripMenuItem1.Click += new System.EventHandler(this.processAttendanceMulticlocksToolStripMenuItem1_Click);
            // 
            // helpProvider1
            // 
            this.helpProvider1.HelpNamespace = "";
            // 
            // testToolStripMenuItem
            // 
            this.testToolStripMenuItem.Name = "testToolStripMenuItem";
            this.testToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.testToolStripMenuItem.Text = "Test";
            this.testToolStripMenuItem.Click += new System.EventHandler(this.testToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(834, 575);
            this.Controls.Add(this.menuStrip1);
            this.HelpButton = true;
            this.helpProvider1.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.TableOfContents);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.helpProvider1.SetShowHelp(this, true);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Menu attv2.1a";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
        //static void Main() 
        //{
        //    Application.Run(new frmMain ());
        //}

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cls_employee emp = cls_employee.Get_EmployeeByID("e001"); 
            MessageBox.Show(emp._Description);
            
        }

        private void getCompanyByIdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_Company comp = new Cls_Company();
            comp = Cls_Company.getCompanyById("C001");
            MessageBox.Show(comp._Description);
        }

        private void getCompanyByNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_Company comp = new Cls_Company();
            comp = Cls_Company.getCompanyByName("cat");
            MessageBox.Show(comp._Code+""+comp._Address1);
        }

        private void getAllCompanyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_Company[] comp = Cls_Company.getAllCompany();
            foreach (Cls_Company d in comp)
            {
                MessageBox.Show(d._Description);
            }
        }

        private void getcatagoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_JobCategory job = Cls_JobCategory.getCategoryById("C001");
            MessageBox.Show(job._Name);

            
        }

        private void getCategoryIdByShiftidToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_JobCategory[] job = Cls_JobCategory.getCategoryByShiftId("2");
            foreach (Cls_JobCategory d in job)
            {
                MessageBox.Show(d._Name);
            }
        }

        private void getCategoryByNmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_JobCategory job = Cls_JobCategory.getCategoryByName("apple");
            MessageBox.Show(job._Description);
        }

        private void getMachineByIdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_AttendanceMachine att = Cls_AttendanceMachine.getMachineById("1");
            MessageBox.Show(att._Description);
        }

        private void getMachinByNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_AttendanceMachine att = Cls_AttendanceMachine.getMachinByName("aerae");
            MessageBox.Show(att._Description);
        }

        private void getAllMachineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_AttendanceMachine[] att = Cls_AttendanceMachine.getAllMachine();
            foreach (Cls_AttendanceMachine d in att)
            {
                MessageBox.Show(d._Description);
            }
        }

        private void getsqlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_att_download_hdr down = new Cls_att_download_hdr();
            down._Machine_id = "m001";
            down.CreateDownldProperties();
            MessageBox.Show(down.showSQL()); 
        }



        private void getinsertsqlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_shiftinajob_category mshift = new Cls_shiftinajob_category();
            mshift._JobcategoryId = "001";
            mshift._ShiftInJobCategory = "002";
            mshift.insertShiftForJob(new DBTransaction(LogIn.HR_Connection));
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMast_02Company mcon = new frmMast_02Company();
            mcon.MdiParent = this;
            mcon.Show();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMast_04Job_category mjob = new FrmMast_04Job_category();
            mjob.MdiParent = this;
            mjob.Show();
        }

        private void attenMachineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMast_03Attendance_Machine matten = new frmMast_03Attendance_Machine();
            matten.MdiParent = this;
            matten.Show();
        }

        private void shiftForJobsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_shiftsforjobs mjob = new frm_shiftsforjobs();
            mjob.MdiParent = this;
            mjob.Show();
        }

        private void destinationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMast_05Designation mdesc = new frmMast_05Designation();
            mdesc.MdiParent = this;
            mdesc.Show();
        }

        private void workRuleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMast_06WorkRule mwrule = new frmMast_06WorkRule();
            mwrule.MdiParent = this;
            mwrule.Show();
        }

        private void employeeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmMast_01Employee memp = new FrmMast_01Employee();
            memp.MdiParent = this;
            memp.bltinTrnxn = new DBTransaction(this.Bltincnxn);
            memp.Show();
        }

        private void shiftsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Shifts mshift = new Frm_Shifts();
            mshift.MdiParent = this;
            mshift.Show();
        }

        private void departmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMast_02Department mdepa = new FrmMast_02Department();
            mdepa.MdiParent = this;
            mdepa.bltinTrnxn = new DBTransaction(this.Bltincnxn);
            mdepa.Show();
        }

        private void clssettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_settings s = Cls_settings.Get_Setting("a");
            if (s != null)
            { MessageBox.Show(s._SettingId); }
            else
            { MessageBox.Show("No"); }
            
        }

        private void getemployeeToolStripMenuItem_Click(object sender, EventArgs e)
        {

            foreach (cls_employee emp in cls_employee.Get_AllEmployees())
            {
                MessageBox.Show(emp._Description);
            }
        }

        private void getEmpByDeptIdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (cls_employee emp in cls_employee.Get_EmployeesByDept("D001"))
            {
                MessageBox.Show(emp._Description);
            }
        }

        private void downloadDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cls_att_download_data cls_dwnl = new Cls_att_download_data();
            bool get=cls_dwnl.GetDataFromTextFile();
            if (get)
            { MessageBox.Show("DONE !!!"); }
        }

        private void processAttendanceRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_process_attendance_records f_patt = new Frm_process_attendance_records();
            f_patt.MdiParent = this;
            f_patt.Show();
        }

        private void resolveAbnormalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void analyseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_analyse_dnlds s_analyse = new frm_analyse_dnlds();
            //Frm_analyze_record s_analyse = new Frm_analyze_record();
            s_analyse.MdiParent = this;
            s_analyse.Text = "Analyse Downloaded Data";
            s_analyse.Report_name = "rpt_Analize.rpt";
            s_analyse.XSD_Name = "AnalizeRpt.xsd";
            s_analyse.Procedure_name = "";
            s_analyse.Show();

        }

        private void downloadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_download_data f_down = new Frm_download_data();
            f_down.MdiParent = this;
            f_down.defcnxn = this.Bltincnxn;
            f_down.allowMulticlocking = false;//multiclocking
            f_down.Show();
        }

        private void generateSummmaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void generateMonthlySummaryToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Frm_gen_monthly_summary f_sum = new Frm_gen_monthly_summary();
            f_sum.MdiParent = this;
            f_sum.Show();
        }

        private void confirmAttendanceRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_conferm_Att_data f_confirm = new frm_conferm_Att_data();
            f_confirm.MdiParent = this;
            f_confirm.Show();
        }

        private void recordTimeCardsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fr_record_timecards f_rec_time = new Fr_record_timecards();
            f_rec_time.MdiParent = this;
            f_rec_time.Show();
        }

        private void payrollToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm_rpt_pyrl r_pay = new frm_rpt_pyrl();
            //r_pay.MdiParent = this;
            //r_pay.Text = "Monthly Payroll";
            //r_pay.Report_name = "rpt_payroll.rpt";
            //r_pay.XSD_Name = "payroll.xsd";
            //r_pay.Procedure_name = "sp_payroll";
            //r_pay.Show();
        }

        private void payslipToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Frm_payslip f_slip = new Frm_payslip();
            //f_slip.MdiParent = this;
            //f_slip.Report_name = "rpt_paySlip_wrkg.rpt";
            //f_slip.XSD_Name = "paySlip.xsd";
            //f_slip.Procedure_name = "sp_paySlip_wrkg";
            //f_slip.ConfSetfor_Report = "reports_pyrl";
            //f_slip.ConfSetfor_DS = "ds_pyrl";
            //f_slip.Show();
        }

        private void ePFScheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //ePFSheduleToolStripMenuItem
            Frm_epf f_epf = new Frm_epf();
            f_epf.MdiParent = this;
            f_epf.Show();
        }

        private void eTFScheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_etf f_etf = new Frm_etf();
            f_etf.MdiParent = this;
            f_etf.Show();
        }

        private void latestAbnormalitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_latest_ab_report mlatest = new frm_latest_ab_report();
            mlatest.MdiParent = this;
            mlatest.XSD_Name = "AnalizeRpt.xsd";
            mlatest.Report_name = "rpt_Analize.rpt";
            mlatest.Procedure_name = "";
            mlatest.set_parameters();
            mlatest.Show();
        }

        private void monthlySummarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm_rpt_genMonthly_sum mMonthsum = new frm_rpt_genMonthly_sum();
            //mMonthsum.MdiParent = this;
            //mMonthsum.Show();
            ////MessageBox.Show("Unwanted report");
        }

        private void emp_list_Click(object sender, EventArgs e)
        {
          /*  att_rpt_emplist atrpt = new att_rpt_emplist();
            atrpt.MdiParent = this;
            atrpt.Text = "Employee List";
            atrpt.Report_name = "rpt_emplist.rpt";
            atrpt.XSD_Name = "ds_emplist.xsd";
            atrpt.Procedure_name = "sp_employee_list";
            atrpt.Show();*/
        }

        private void synchronizToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // frm_att_sync m_sync = new frm_att_sync();
           // m_sync.BuiltInCon = this.Bltincnxn;
           // m_sync.MdiParent = this;
            //m_sync.Show();
        }

        private void getEmpByDeptIdToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            getEmpByDeptIdToolStripMenuItem_Click(sender, e);
        }

        private void attendanceRegisterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*frm_rpt_attreg frmreg = new frm_rpt_attreg();
            frmreg.MdiParent = this;
            frmreg.ReportTitle = "Attendance Register";
            frmreg.Text = "Attendance Register";
            frmreg.Report_name = "rpt_atreg.rpt";
            frmreg.XSD_Name = "ds_attreg.xsd";
            frmreg.Procedure_name = "sp_att_list";
            frmreg.Show();*/
        }

        private void RPT_ATANA_Click(object sender, EventArgs e)
        {
            /*frm_rpt_attreg frmatana = new frm_rpt_attreg();
            frmatana.MdiParent = this;
            frmatana.ReportTitle = "Attendance Analysis";
            frmatana.Text = "Attendance Analysis";
            frmatana.Report_name = "rpt_attana.rpt";
            frmatana.XSD_Name = "ds_attana.xsd";
            frmatana.Procedure_name = "sp_att_analysis";
            frmatana.ShowStatus = false;
            frmatana.Show();*/
        }

        private void processPayrollToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("in Payroll");
            //frm_proc_payroll f_pyrl = new frm_proc_payroll();
            //f_pyrl.MdiParent = this;
            //f_pyrl.Show();
        }

        private void RPT_PYCLC_Click(object sender, EventArgs e)
        {
            /*frm_rpt_attreg frm_pycalc = new frm_rpt_attreg();
            frm_pycalc.MdiParent = this;
            frm_pycalc.ReportTitle = "Payroll Workings";
            frm_pycalc.Text = "Payroll Workings";
            frm_pycalc.ConfSetfor_Report = "reports_pyrl";
            frm_pycalc.ConfSetfor_DS = "ds_pyrl";
            frm_pycalc.Report_name = "rpt_pyrl_wrkg.rpt";
            frm_pycalc.XSD_Name = "ds_pyrl_wrkg.xsd";
            frm_pycalc.Procedure_name = "sp_pyrl_wrkg";
            frm_pycalc.ShowStatus = false;
            frm_pycalc.Show();*/
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmMast_07Holiday frmHoloiday = new frmMast_07Holiday();
            frmHoloiday.MdiParent = this;
            frmHoloiday.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("in Payroll");

            //frm_emp_allowances frmEmpAllow = new frm_emp_allowances();
            //frmEmpAllow.MdiParent = this;
            //frmEmpAllow.Show();
        }

        private void ePFSheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm_emp_epf frmEpf = new frm_emp_epf();
            //frmEpf.MdiParent = this;
            //frmEpf.Text = "EPF Shedule";
            //frmEpf.ReportTitle = "";
            //frmEpf.ConfSetfor_Report = "reports_pyrl";
            //frmEpf.ConfSetfor_DS = "ds_pyrl";
            //frmEpf.Report_name = "rpt_pyrl_emp_epf.rpt";
            //frmEpf.XSD_Name = "ds_pyrl_emp_epf.xsd";
            //frmEpf.Procedure_name = "sp_epf_shedule";
            //frmEpf.spEPFTotalName = "sp_epf_shedule_tot";
            //frmEpf.StartPosition = FormStartPosition.CenterScreen;
            //frmEpf.Show();
        }

        private void eTFSheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm_emp_epf frmEpf = new frm_emp_epf();
            //frmEpf.MdiParent = this;
            //frmEpf.Text = "ETF Shedule";
            //frmEpf.ReportTitle = "ETF Shedule";
            //frmEpf.ConfSetfor_Report = "reports_pyrl";
            //frmEpf.ConfSetfor_DS = "ds_pyrl";
            //frmEpf.Report_name = "rpt_pyrl_emp_etf.rpt";
            //frmEpf.XSD_Name = "ds_pyrl_emp_etf.xsd";
            //frmEpf.Procedure_name = "sp_etf_shedule";
            //frmEpf.spETFTotalName = "sp_etf_shedule_tot";
            //frmEpf.StartPosition = FormStartPosition.CenterParent;
            //frmEpf.Show();
        }

        private void versionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(ver.get_ver_des());
        }

        private void calculateOTDOTToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("in Payroll");
            //frm_calc_ot frmCalcOt = new frm_calc_ot();
            //frmCalcOt.MdiParent = this;
            //frmCalcOt.Show();
        }

        private void reimbursHoursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("in Payroll");
            //frm_Reimburs_hours frm_reimb = new frm_Reimburs_hours();
            //frm_reimb.MdiParent = this;
            //frm_reimb.Show();
        }

        private void downloadMultipleClockingDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_download_data f_down_multi = new Frm_download_data();
            f_down_multi.MdiParent = this;
            f_down_multi.defcnxn = this.Bltincnxn;
            f_down_multi.allowMulticlocking = true;//multiclocking
            f_down_multi.Show();
        }

        private void confirmMultipleClockingDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_ConfMltDownData f_conf_mltData = new frm_ConfMltDownData();
            f_conf_mltData.MdiParent = this;
            f_conf_mltData.Show();
        }

        private void initialToolStripMenuItem_Click(object sender, EventArgs e)
        {
           /* frm_rpt_Multi_Clock_Row_Data frmMltData = new frm_rpt_Multi_Clock_Row_Data();
            frmMltData.MdiParent = this;
            frmMltData.ReportTitle = "Attendance Data - Multiple Clockin";
            frmMltData.ConfSetfor_Report = "reports_att";
            frmMltData.ConfSetfor_DS = "ds_att";
            frmMltData.Report_name = "rpt_multi_atreg.rpt";
            frmMltData.XSD_Name = "ds_multi_atreg.xsd";
            frmMltData.Procedure_name = "sp_att_multi_atreg";
            frmMltData.StartPosition = FormStartPosition.CenterScreen;
            frmMltData.Show();*/
        }

        private void updatemultiToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void sumerizedAttendanceDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_summerizeData frmSum = new frm_summerizeData();
            frmSum.MdiParent = this;
            frmSum.Show();
        }

        private void processAttendanceMulticlocksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_process_attendance_records f_mpatt = new Frm_process_attendance_records();
            f_mpatt._withMultiClockin = true;
            f_mpatt.Text = "Process Attendance of multiple clockins";
            f_mpatt.MdiParent = this;
            f_mpatt.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            frm_regroup_multi freg = new frm_regroup_multi();
            freg.MdiParent = this;
            freg.Show();
        }

        private void timeCardsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fr_record_timecards f_rec_timemlti = new Fr_record_timecards();
            f_rec_timemlti.Text = "Time cards for Multiple clockin solution";
            f_rec_timemlti._withMultiClock = true;
            f_rec_timemlti.MdiParent = this;
            f_rec_timemlti.Show();
        }

        private void dataDiwnloadEXEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDownld downld = new frmDownld();
            downld.MdiParent = this;
            downld.Show();
        }

        

        private void rosterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewRoster _objRoster = new frmNewRoster();
            _objRoster.MdiParent = this;
            _objRoster.Show();
        }

        

        private void modifyMonthlyPayrollToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("in Payroll");

           
        }

        private void updateMultiToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DBTransaction dbtr = new DBTransaction(LogIn.HR_Connection);
            cc_attendance.att_cls_master.Cls_ConfMltDownData.update_multi_downloads(dbtr);
            MessageBox.Show("OK.");        
        }

        
        private void downloadToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm_dwnld_textfile f_txtdown = new frm_dwnld_textfile();
            f_txtdown.MdiParent = this;
            f_txtdown.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Application.StartupPath + Cls_attn_utility_methods.Get_config_setting("help")+"help.chm"); 
        }

        private void adsentNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

        }

        private void employeeAllowancesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("in Payroll");
            
        }

        private void employeesListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*att_rpt_emplist atrpt = new att_rpt_emplist();
            atrpt.MdiParent = this;
            atrpt.Text = "Employee List";
            atrpt.Report_name = "rpt_emplist.rpt";
            atrpt.XSD_Name = "ds_emplist.xsd";
            atrpt.Procedure_name = "sp_employee_list";
            atrpt.Show();*/
        }

        private void setUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewRoster _objRoster = new frmNewRoster();
            _objRoster.MdiParent = this;
            _objRoster.Show();
        }

        private void readDataFromTextFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_dwnld_textfile f_txtdown = new frm_dwnld_textfile();
            f_txtdown.MdiParent = this;
            f_txtdown.Show();
            //ProcessStartInfo psi = new ProcessStartInfo();
            //psi.FileName = "CC_Downloader.exe";
            //psi.WorkingDirectory = Environment.CurrentDirectory;
            //Process proc = Process.Start(psi);
        }

        private void readDataFromHWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDownld downld = new frmDownld();
            downld.MdiParent = this;
            downld.Show();
        }

        private void updateDBWithNewDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_download_data f_down = new Frm_download_data();
            f_down.MdiParent = this;
            f_down.defcnxn = this.Bltincnxn;
            f_down.allowMulticlocking = false;//multiclocking
            f_down.Show();
        }

        private void extractAbnomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_analyse_dnlds s_analyse = new frm_analyse_dnlds();
            s_analyse.MdiParent = this;
            s_analyse.Text = "Analyse Downloaded Data";
            s_analyse.Report_name = "rpt_Analize.rpt";
            s_analyse.XSD_Name = "AnalizeRpt.xsd";
            s_analyse.Procedure_name = "";
            s_analyse.Show();

        }

        private void resolveAbnomalitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_resolve_abnms f_ab = new Frm_resolve_abnms();
            f_ab.MdiParent = this;
            f_ab.Show();
        }

        private void confirmAttendanceRecordsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
            frm_confm_att_bysel f_confsel = new frm_confm_att_bysel();
            f_confsel.MdiParent = this;
            f_confsel.Show();
        }

        private void processAttendanceRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_process_attendance_records f_patt = new Frm_process_attendance_records();
            f_patt.MdiParent = this;
            f_patt.Show();
        }

        private void processAttendanceMulticlocksToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Frm_process_attendance_records f_mpatt = new Frm_process_attendance_records();
            f_mpatt._withMultiClockin = true;
            f_mpatt.Text = "Process Attendance of multiple clockins";
            f_mpatt.MdiParent = this;
            f_mpatt.Show();
        }

        private void reimburseLateHoursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("in payroll");
        }

        private void generateMonthlySummaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_gen_monthly_summary f_sum = new Frm_gen_monthly_summary();
            f_sum.MdiParent = this;
            f_sum.Show();
        }

        private void imeCardsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fr_record_timecards f_rec_time = new Fr_record_timecards();
            f_rec_time.MdiParent = this;
            f_rec_time.Show();
        }

        private void holidayCalenderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMast_07Holiday frmHoloiday = new frmMast_07Holiday();
            frmHoloiday.MdiParent = this;
            frmHoloiday.Show();
        }

        private void data_down_settings_Click(object sender, EventArgs e)
        {
            Frm_TxtDownSett frm_txtDown = new Frm_TxtDownSett();
            frm_txtDown.MdiParent = this;
            frm_txtDown.Show();
        }

        private void readDataFromH5H6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            H5H6DOWNLOAD.frmMain frm_H5H6down = new H5H6DOWNLOAD.frmMain();
            frm_H5H6down.Icon = this.Icon;
            frm_H5H6down.MdiParent = this;
            frm_H5H6down.Show();
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            Frm_holidayType frmHol = new Frm_holidayType();
            frmHol.MdiParent = this;
            frmHol.Show();
        }

        private void tool_remve_dup_Click(object sender, EventArgs e)
        {
            Frm_Initializer frmInit = new Frm_Initializer();
            frmInit.MdiParent = this;
            frmInit.Show();
        }

        private void addActivitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_actvt_recipient frmRecpnt = new Frm_actvt_recipient();
            frmRecpnt.MdiParent = this;
            frmRecpnt.Show();
        }

        private void addAnActivityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Add_Activity frmActivty = new Frm_Add_Activity();
            frmActivty.MdiParent = this;
            frmActivty.Show();
        }

        private void addAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Recipient frmRecipient = new Frm_Recipient();
            frmRecipient.MdiParent = this;
            frmRecipient.Show();
        }

        private void readDataFromBL202ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AttLogsMain attDown = new AttLogsMain();
            attDown.MdiParent = this;
            attDown.Show();
        }

        private void easyRosterSetToolStrip_Click(object sender, EventArgs e)
        {
            Frm_EasyRosterSetup roster = new Frm_EasyRosterSetup();
            roster.MdiParent = this;
            roster.Show();
        }

        private void bL2012ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AttLogsMain_BL201 frm_bl201 = new AttLogsMain_BL201();
            frm_bl201.MdiParent = this;
            frm_bl201.Show();
        }

        private void bioMetricDeviceManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AttLogs.FrmAccess frm_acc = new FrmAccess();
            frm_acc.MdiParent = this;
            frm_acc.Show();
            //AttLogs.
        }

        private void AC121_Click(object sender, EventArgs e)
        {
            ZDC2911.frmDownloadAttendance_ZDC2911 frm_dnld = new frmDownloadAttendance_ZDC2911();
            frm_dnld.MdiParent = this;
            frm_dnld.Show();
        }

        private void uploadInoutCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_upload_IO_records_CSV upIO = new Frm_upload_IO_records_CSV();
            upIO.MdiParent = this;
            upIO.Show();
        }

        private void schemaDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_schema_details schDet = new frm_schema_details();
            schDet.MdiParent = this;
            schDet.Show();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            //backPanel.Size = this.MaximumSize;
        }

        private void viewDashboardToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm_dashboard dashboard = new frm_dashboard();
            dashboard.MdiParent = this;
            dashboard.Show();
        }

        private void abnormalToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void checkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_occ dashboard = new frm_occ();
            dashboard.MdiParent = this;
            dashboard.Show();
        }

        private void attendanceRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            string sql = "DECLARE @vvv int EXEC sp_dnld_GetMatchingIn" + "'0000000005'," + "'2016-07-18'," + "'14:00',@vvv OUTPUT";
            string x = LogIn.HR_Connection.GetSingleValue(sql);
            Console.WriteLine("output is "+x);
        }
    }
}
