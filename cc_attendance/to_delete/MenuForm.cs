using SSLib;
using System;
using Settings;
using System.Data;
using SSLib.Classes;
using System.Drawing;
using SSLib.UserControls;
using System.Collections;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using Inventory.FrmMast_02;
using Inventory.FrmReports;
using Inventory.ClsReports;
using Inventory.Administration;
using SFM;

using Inventory.Forms_03InventoryTransaction;


namespace Sedna_buty_main
{	
	public class RosethMain : System.Windows.Forms.Form
	{
		private System.ComponentModel.IContainer components;
		
		public DBConnection con;

		private ModuleCyber moduleInventory= null;
		private ModuleCyber moduleFO= null;
		private	ModuleCyber moduleHelp=null;
		private System.Windows.Forms.StatusBarPanel statusBarPanel1;
		private System.Windows.Forms.StatusBarPanel statusBarPanel2;
		private SSLib.StatusBarCyber statusBarCyber1;

		private Bitmap mdiBackground = null;

		private ModuleViewCyber moduleViewMain;
		private System.Windows.Forms.Timer timerLoadTime;
		private DateTime m_dt;
		private System.Windows.Forms.Button buttonCyberExit;
		private System.Threading.Thread t = null;	

		#region Constructor & Dispose & Menu Creation
		public RosethMain()
		{
			InitializeComponent();			
			
			this.Text = "Sedna for Beauty Industry";			
			
			moduleViewMain = new ModuleViewCyber();
			
			EventHandler moduleChangeHandler = new EventHandler(this.Module_Changed);

			this.Controls.Add(moduleViewMain);
			m_dt = DateTime.Now;
			moduleViewMain.Location = new Point(0, 0);
			moduleViewMain.ModuleChangeHandler = moduleChangeHandler;			
			
			try
			{
				mdiBackground = new System.Drawing.Bitmap(XMLParser.GetMdiBackground());				
				//The Actual Image is set under Windows Form Designer generated code
				this.BackgroundImage = mdiBackground;
			}
			catch(Exception ex)
			{
				Console.WriteLine(ex.StackTrace);
			}


			#region Create tab for Front Office
			moduleFO= new ModuleCyber();
			moduleFO.TextEnglish = "Front Office";
			moduleViewMain.AddModule(moduleFO); 
			#endregion
			#region Create tab for Inventory
			moduleInventory= new ModuleCyber();
			moduleInventory.TextEnglish = "Inventory";
			moduleViewMain.AddModule(moduleInventory); 
			#endregion
			#region Create tab for Help
			moduleHelp	= new ModuleCyber();
			moduleHelp.TextEnglish = "Help";
			//moduleViewMain.AddModule(moduleHelp); 
			#endregion
			#region Create tab for Administration
			ModuleCyber moduleAdmin	= new ModuleCyber();
			moduleAdmin.TextEnglish = "Administration";
			moduleViewMain.AddModule(moduleAdmin); 
			#endregion
			#region Sales Sub Section - under Front Office
			MenuCyber menuSales = new MenuCyber();
			menuSales.TextEnglish = "Sales";
			moduleFO.AddMenu(menuSales);

			#region Customers
			MenuItemCyber menuItemcus = new MenuItemCyber();
			menuItemcus.TextEnglish= "Customers";
			menuSales.AddMenuItem(menuItemcus);
			menuItemcus.Click +=new EventHandler(menuItemcus_Click);
			#endregion
			
			#region Invoices
			MenuItemCyber menuIteminvoice = new MenuItemCyber();
			menuIteminvoice.TextEnglish= "Invoices";
			menuSales.AddMenuItem(menuIteminvoice);
			menuIteminvoice.Click +=new EventHandler(menuIteminvoice_Click);
			#endregion
			
			
			#region Sales Reports Sub Section - Under Front Office
			MenuCyber mnuslrpts = new MenuCyber();
			mnuslrpts.TextEnglish = "Sales Reports";
			moduleFO.AddMenu(mnuslrpts);

			#region Collection by Mode
			MenuItemCyber mnuclxnmode = new MenuItemCyber();
			mnuclxnmode.TextEnglish= "Collection By Mode";
			mnuslrpts.AddMenuItem(mnuclxnmode);
			mnuclxnmode.Click +=new EventHandler(mnuclxnmode_Click);
			#endregion
			#region Customer Record
			MenuItemCyber mnucusrec = new MenuItemCyber();
			mnucusrec.TextEnglish= "History Card";
			mnuslrpts.AddMenuItem(mnucusrec);
			mnucusrec.Click +=new EventHandler(mnucusrec_Click);
			#endregion
			#region Sales By Employee
			//mnuslbyemp_Click
			//Front Office > Sales Reports > Sales By Employee
			MenuItemCyber mnuslbyemp = new MenuItemCyber();
			mnuslbyemp.TextEnglish= "Sales By Employee";
			mnuslrpts.AddMenuItem(mnuslbyemp);
			mnuslbyemp.Click +=new EventHandler(mnuslbyemp_Click);
			#endregion
			#region Sales By Customer
			//mnuslbyemp_Click
			//Front Office > Sales Reports > Sales By Employee
			MenuItemCyber mnuslbycus = new MenuItemCyber();
			mnuslbycus.TextEnglish= "Sales By Customer";
			mnuslrpts.AddMenuItem(mnuslbycus);
			mnuslbycus.Click +=new EventHandler(mnuslbycus_Click);
			#endregion
			#region Sales By Item
			//mnuslbyemp_Click
			//Front Office > Sales Reports > Sales By Item
			MenuItemCyber mnuslbyitm = new MenuItemCyber();
			mnuslbyitm.TextEnglish= "Sales By Item";
			mnuslrpts.AddMenuItem(mnuslbyitm);
			mnuslbyitm.Click +=new EventHandler(mnuslbyitm_Click);
			#endregion			
			#region Sales Ledger
			//mnuslbyemp_Click
			//Front Office > Sales Reports > Sales Ledger
			MenuItemCyber mnuslsldgr = new MenuItemCyber();
			mnuslsldgr.TextEnglish= "Sales Ledger";
			mnuslrpts.AddMenuItem(mnuslsldgr);
			mnuslsldgr.Click +=new EventHandler(mnuslsldgr_Click);
			#endregion			
			#region Tax
			//mnutax_Click
			//Front Office > Sales Reports > Tax Report
			MenuItemCyber mnutax = new MenuItemCyber();
			mnutax.TextEnglish= "Tax Report";
			mnuslrpts.AddMenuItem(mnutax);
			mnutax.Click +=new EventHandler(mnutax_Click);
			#endregion			
			#endregion
			#endregion
			
			#region Master Data Sub Section (under Inventory Tab)
			MenuCyber menuMasterData = new MenuCyber();
			menuMasterData.TextEnglish = "Master Data";
			moduleInventory.AddMenu(menuMasterData);

			#region Supplier
			MenuItemCyber menuItemSupplier = new MenuItemCyber();
			menuItemSupplier.TextEnglish= "Supplier";

			menuMasterData.AddMenuItem(menuItemSupplier);

			menuItemSupplier.Click +=new EventHandler(menuItemSupplier_Click);
			#endregion	

			#region Retail Item
			MenuItemCyber menuItemItem = new MenuItemCyber();
			menuItemItem.TextEnglish= "Retail Items";

			menuMasterData.AddMenuItem(menuItemItem);
			
			menuItemItem.Click += new EventHandler(menuItemItem_Click);
			#endregion	
			
			#region Service Item
			MenuItemCyber menuItemsvc = new MenuItemCyber();
			menuItemsvc.TextEnglish= "Services";

			menuMasterData.AddMenuItem(menuItemsvc);
			
			menuItemsvc.Click += new EventHandler(menuItemsvc_Click);
			#endregion				
			#region Location
			MenuItemCyber menuItemLocation = new MenuItemCyber();
			menuItemLocation.TextEnglish= "Location";

			menuMasterData.AddMenuItem(menuItemLocation);

			menuItemLocation.Click += new EventHandler(menuItemLocation_Click);
			#endregion	

			#endregion			

			#region Stores Sub Section (under Inventory Tab) 
			MenuCyber menuStores = new MenuCyber();
			menuStores.TextEnglish = "Stores";
			moduleInventory.AddMenu(menuStores);

			#region GRNs	
			MenuItemCyber menuItemGRN = new MenuItemCyber();
			menuItemGRN.TextEnglish= "GRN";

			menuStores.AddMenuItem(menuItemGRN);
			menuItemGRN.Click += new EventHandler(this.menuItemCyberGRN_Click);
			#endregion	

			#region Issues for Sale
			MenuItemCyber menuItemIssforSale = new MenuItemCyber();
			menuItemIssforSale.TextEnglish= "Issues";

			menuStores.AddMenuItem(menuItemIssforSale);
			menuItemIssforSale.Click += new EventHandler(this.menuItemIssforSale_Click);
			#endregion	

			#region Transfers
			MenuItemCyber menuItemTransfer = new MenuItemCyber();
			menuItemTransfer.TextEnglish= "Transfers";

			menuStores.AddMenuItem(menuItemTransfer);
			menuItemTransfer.Click += new EventHandler(this.menuItemTransfer_Click);
			#endregion	

			#region Consumption
			MenuItemCyber menuItemConsumption = new MenuItemCyber();
			menuItemConsumption.TextEnglish= "Consumption";

			menuStores.AddMenuItem(menuItemConsumption);
			menuItemConsumption.Click += new EventHandler(this.menuItemConsumption_Click);
			#endregion	

			#region Sales Returns
			MenuItemCyber menuItemSR = new MenuItemCyber();
			menuItemSR.TextEnglish= "Sales Returns";

			menuStores.AddMenuItem(menuItemSR);
			menuItemSR.Click += new EventHandler(this.menuItemSR_Click);
			#endregion	

			#region Supplier Returns
			MenuItemCyber menuItemSupRet = new MenuItemCyber();
			menuItemSupRet.TextEnglish= "Supplier Returns";

			menuStores.AddMenuItem(menuItemSupRet);
			menuItemSupRet.Click += new EventHandler(this.menuItemSupRet_Click);
			#endregion	

			#region Adjustments +
			MenuItemCyber menuItemADJPlus = new MenuItemCyber();
			menuItemADJPlus.TextEnglish= "Adjustments +";

			menuStores.AddMenuItem(menuItemADJPlus);
			menuItemADJPlus.Click += new EventHandler(this.menuItemADJPlus_Click);

			#endregion	

			#region Adjustments -
			MenuItemCyber menuItemADJMinus = new MenuItemCyber();
			menuItemADJMinus.TextEnglish= "Adjustments -";

			menuStores.AddMenuItem(menuItemADJMinus);
			menuItemADJMinus.Click += new EventHandler(menuItemADJMinus_Click);
			#endregion	

			#region Scraps
			MenuItemCyber menuItemScraps = new MenuItemCyber();
			menuItemScraps.TextEnglish= "Scraps";

			menuStores.AddMenuItem(menuItemScraps);
			menuItemScraps.Click +=new EventHandler(menuItemScraps_Click);
			#endregion	

			#endregion

				

			#region Settings Sub Section (under Inventory Tab)
			MenuCyber menuSettings = new MenuCyber();
			menuSettings.TextEnglish = "Settings";
			moduleInventory.AddMenu(menuSettings);

			#region System Settings
			MenuItemCyber menuItemSystemSetting = new MenuItemCyber();
			menuItemSystemSetting.TextEnglish= "System Settings";

			//menuSettings.AddMenuItem(menuItemSystemSetting);
			menuItemSystemSetting.Click += new EventHandler(menuItemSystemSetting_Click);
			#endregion	

			#region Inventory Opening Balances
			MenuItemCyber menuItemInvOB = new MenuItemCyber();
			menuItemInvOB.TextEnglish= "Inventory Opening Balances";

			menuSettings.AddMenuItem(menuItemInvOB);
			menuItemInvOB.Click += new EventHandler(menuItemInvOB_Click);
			#endregion			

			#endregion			

			#region Reports	Sub Section (under Inventory Tab)
			MenuCyber menuReports= new MenuCyber();
			menuReports.TextEnglish = "Reports";
			moduleInventory.AddMenu(menuReports);

			#region Re-Order Level Report
			MenuItemCyber menuItemReOdrLvl = new MenuItemCyber();
			menuItemReOdrLvl.TextEnglish= "Re-Order Level Report";

			menuReports.AddMenuItem(menuItemReOdrLvl);
			menuItemReOdrLvl.Click += new EventHandler(menuItemReOdrLvl_Click);
			#endregion	

			#region Stock In Hand Report
			MenuItemCyber menuItemStInHand = new MenuItemCyber();
			menuItemStInHand.TextEnglish= "Stock In Hand Report";

			menuReports.AddMenuItem(menuItemStInHand);

			menuItemStInHand.Click +=new EventHandler(menuItemStInHand_Click);
			#endregion			

			#region Trasaction by Item - (Bin Card) Report
			MenuItemCyber menuItemTransIt = new MenuItemCyber();
			menuItemTransIt.TextEnglish= "Trasaction by Item(Bin Card)";

			menuReports.AddMenuItem(menuItemTransIt);
			menuItemTransIt.Click +=new EventHandler(menuItemTransIt_Click);
			#endregion			

			#region Expiring Items Report
			MenuItemCyber menuItemExItem = new MenuItemCyber();
			menuItemExItem.TextEnglish= "Expiring Items Report";

			menuReports.AddMenuItem(menuItemExItem);
			menuItemExItem.Click +=new EventHandler(menuItemExItem_Click);
			#endregion			
			#region Items Pricing History
			MenuItemCyber menuItemPricing = new MenuItemCyber();
			menuItemPricing.TextEnglish= "Item Pricing";

			menuReports.AddMenuItem(menuItemPricing);
			menuItemPricing.Click +=new EventHandler(menuItemPricing_Click);
			#endregion	
			#region Contacts List
			MenuItemCyber menuItemSTVal = new MenuItemCyber();
			menuItemSTVal.TextEnglish= "Contacts List";

			menuReports.AddMenuItem(menuItemSTVal);
			menuItemSTVal.Click += new EventHandler(menuItemSTVal_Click);
			#endregion			

			#region Items List 
			MenuItemCyber menuItemItList = new MenuItemCyber();
			menuItemItList.TextEnglish= "Item List";

			menuReports.AddMenuItem(menuItemItList);
			menuItemItList.Click+=new EventHandler(menuItemItList_Click);
			#endregion			

			#region Transaction Listing
			MenuItemCyber menuItemTransATrail = new MenuItemCyber();
			menuItemTransATrail.TextEnglish= "Transaction Listing";//Transaction Audit Trail Report

			menuReports.AddMenuItem(menuItemTransATrail);
			menuItemTransATrail.Click += new EventHandler(menuItemTransATrail_Click);
			#endregion				

			#endregion			

			#region Settings Sub Section (under Administration Tab)
			MenuCyber menusettings = new MenuCyber();
			menusettings.TextEnglish = "Admin Settings";
			moduleAdmin.AddMenu(menusettings);

			#region Users Settings
			/*MenuCyber menuUserSetting = new MenuCyber();
			menuUserSetting.TextEnglish= "Users Settings";

			menuAdmin.AddMenu(menuUserSetting);

			 MenuItemCyber menuItemAccLvlSecu = new MenuItemCyber();
			 menuItemAccLvlSecu.TextEnglish ="Access Levels and Security";
			 menuUserSetting.AddMenuItem(menuItemAccLvlSecu);
			 menuItemAccLvlSecu.Click +=new EventHandler(menuItemAccLvlSecu_Click);
 
			 MenuItemCyber menuItemUsers = new MenuItemCyber();
			 menuItemUsers.TextEnglish = "Users";
			 menuUserSetting.AddMenuItem(menuItemUsers);
			 menuItemUsers.Click += new EventHandler(menuItemUsers_Click);*/
			 
			
			#endregion	

			#region Backup DB
			MenuItemCyber menuDatabaseBack = new MenuItemCyber();
			menuDatabaseBack.TextEnglish= "Backup DB";
			menusettings.AddMenuItem(menuDatabaseBack);
			menuDatabaseBack.Click += new EventHandler(menuDatabaseBack_Click);
			#endregion
			#region Init DB
			MenuItemCyber menuInitPro = new MenuItemCyber();
			menuInitPro.TextEnglish= "Init DB";
			menusettings.AddMenuItem(menuInitPro);
			menuInitPro.Click += new EventHandler(menuInitPro_Click);
			#endregion	

			#endregion			

			/*this.WindowState = WindowProperties.GetWindowState() == FormWindowState.Maximized.ToString() ? FormWindowState.Maximized : (WindowProperties.GetWindowState() == FormWindowState.Normal.ToString() ? FormWindowState.Normal : FormWindowState.Minimized);*/
			this.Size = WindowProperties.GetWindowSize();
			this.Location = WindowProperties.GetWindowLocation();			
			this.DockPadding.Left = 0;
		}
		
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}
		#endregion
		#region Form Events
		private void RosethMain_VisibleChanged(object sender, System.EventArgs e)
		{
			if (this.Visible)
			{
				t = new System.Threading.Thread(new System.Threading.ThreadStart(IterateModules));
				t.Priority = System.Threading.ThreadPriority.Lowest;			
				t.Start();
				this.statusBarCyber1.CyberText = "Setting the menu accessibility for the user " + LogIn.mssuser_thisUser.UserName + ".";
			}
		}

		private void RosethMain_Load(object sender, System.EventArgs e)
		{		
		}

		private void Module_Changed(object sender, EventArgs e)
		{			
			if(((ModuleTitleCyber)sender).Name.StartsWith("Inventory"))
			{
				LogIn.current_ModDBConnection = LogIn.SFM_Connection;
				statusBarCyber1.CyberText = "Current Connection Changed to \'Inventory\'";
			}
			if (((ModuleTitleCyber)sender).Name.StartsWith("Help"))
			{
				LogIn.current_ModDBConnection = LogIn.SRM_Connection;
				statusBarCyber1.CyberText = "Current Connection Changed to \'Help\'";
			}			
		}

		private void statusBarCyber1_Load(object sender, System.EventArgs e)
		{		
		}

		private void RosethMain_SizeChanged(object sender, System.EventArgs e)
		{
			ResizeBackground();
			buttonCyberExit.Location = new Point(this.Width - this.buttonCyberExit.Width - 13, 5);
		}
		
		#endregion
		#region click events for programs
		#region click events - Front Office Section
		#region Sales
		//Front Office > Sales > Customers
		private void menuItemcus_Click(object sender, EventArgs e)
		{
			if(((Control)sender).Enabled)
			{
				
				//FrmMast_02SupplierEntry frm_cus = new FrmMast_02SupplierEntry();
//				FrmMast_02CustomerEntry frm_cus = new FrmMast_02CustomerEntry();
//				frm_cus.MdiParent = this;
//				frm_cus.Show();
			}
		}
		//Front Office > Sales > Invoices
		private void menuIteminvoice_Click(object sender, EventArgs e)
		{
			
//			frm03_01InvIntePLBased invpl = new frm03_01InvIntePLBased("CHG");
//			invpl.TrnxnType = "INV";
//			invpl.DocumentType = "INPL";
//			invpl.MenuOption = "mnufoinv";
//			invpl.MdiParent = this;
//			invpl.init();
//			invpl.Show();

		}	
		#region Sales Reports
		//Front Office > Sales Reports > Collection By Mode
		private void mnuclxnmode_Click(object sender, EventArgs e)
		{
//			frm_clxn tmp_clxn = new frm_clxn();
//			tmp_clxn.MdiParent = this;
//			tmp_clxn.Show();
		}

		//mnucusrec_Click
		//Front Office > Sales Reports > History Card
		private void mnucusrec_Click(object sender, EventArgs e)
		{
//			frm_cusrec tmp_cusrec = new frm_cusrec();
//			tmp_cusrec.MdiParent = this;
//			tmp_cusrec.Show();
		}
		//mnuslbyemp_Click
		//Front Office > Sales Reports > Sales By Employee
		private void mnuslbyemp_Click(object sender, EventArgs e)
		{
//			frm_slsbysel tmp_slsbysel = new frm_slsbysel("EMP");
//			tmp_slsbysel.MdiParent = this;
//			tmp_slsbysel.Show();
		}
		//mnuslbycus_Click
		//Front Office > Sales Reports > Sales By Customer
		private void mnuslbycus_Click(object sender, EventArgs e)
		{
//			frm_slsbysel tmp_slsbycus = new frm_slsbysel("CUS");
//			tmp_slsbycus.MdiParent = this;
//			tmp_slsbycus.Show();
		}
		//mnuslbyitm_Click
		//Front Office > Sales Reports > Sales by Item 
		private void mnuslbyitm_Click(object sender, EventArgs e)
		{
//			frm_slsbysel tmp_slsbyitm = new frm_slsbysel("ITM");
//			tmp_slsbyitm.MdiParent = this;
//			tmp_slsbyitm.Show();
			
		}
		//mnuslsldgr_Click
		//Front Office > Sales Reports > Sales Ledger 
		private void mnuslsldgr_Click(object sender, EventArgs e)
		{

//			frm_slsledger tmp_slsled = new frm_slsledger();
//			tmp_slsled.MdiParent = this;
//			tmp_slsled.Show();
		}
		//mnutax_Click
		//Front Office > Sales Reports > Tax Report
		private void mnutax_Click(object sender, EventArgs e)
		{

//			frm_tax tmp_tx = new frm_tax();
//			tmp_tx.MdiParent = this;
//			tmp_tx.Show();
		}
		#endregion
		#endregion
		#endregion
		#region Master Data 

		//(Inventory > Master Data > Supplier)
		private void menuItemSupplier_Click(object sender, EventArgs e)
		{
//			if(((Control)sender).Enabled)
//			{
//				FrmMast_02SupplierEntry f= new FrmMast_02SupplierEntry();			
//				f.MdiParent = this;				
//				f.Show();				
//			}
		}
		
		//(Inventory > Master Data > Retail Items)
		private void menuItemItem_Click(object sender, EventArgs e)
		{
			if(((Control)sender).Enabled)
			{
				FrmMast_01FGEntry f= new FrmMast_01FGEntry();
				f.MdiParent = this;				
				f.Show();
			}
		}
		//(Inventory > Master Data > Service Items)
		private void menuItemsvc_Click(object sender, EventArgs e)
		{
			if(((Control)sender).Enabled)
			{
				MessageBox.Show("Service Items");
				//	FrmMast_01FGEntry f= new FrmMast_01FGEntry();
				//	f.MdiParent = this;				
				//	f.Show();
			}
		}

		//(Inventory > Master Data > Location)
		private void menuItemLocation_Click(object sender, EventArgs e)
		{
//			frm03_01InvIntePLBased invpl = new frm03_01InvIntePLBased("CHG");

		}
		#endregion		
		#region Stores Transactions
		//(Inventory > Stores > GRN)
		private void menuItemCyberGRN_Click(object sender, EventArgs e)
		{
			if(((Control)sender).Enabled)
			{

//				frm03_InvStkMvmnt frm_GRN = new frm03_InvStkMvmnt();
//				frm_GRN.TrnxnType = "GRN";
//				frm_GRN.DocumentType = "GRN";
//				frm_GRN.MenuOption = "mnugrn";				
//				frm_GRN.MdiParent = this;
//				frm_GRN.init();
//				//Getting the Respective Document Name
//				frm_GRN.Text= frm_GRN.GetDocumentName("GRN");
//				frm_GRN.Show();
			}
		}
		//(Inventory > Stores > Issues)
		private void menuItemIssforSale_Click(object sender,EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
//				frm03_InvStkMvmnt frm_IsSale= new frm03_InvStkMvmnt();
//				frm_IsSale.TrnxnType = "ISN";
//				frm_IsSale.DocumentType = "ISN";
//				frm_IsSale.MenuOption="mnissues";
//				frm_IsSale.MdiParent = this;
//				frm_IsSale.init();
//				frm_IsSale.Text = frm_IsSale.GetDocumentName("ISN");
//				frm_IsSale.Show();
			}
		}
		//(Inventory > Stores > Transfers)
		private void menuItemTransfer_Click(object sender,EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
//				frm03_InvStkTransfer frm_Transfer=new frm03_InvStkTransfer();
//				frm_Transfer.TrnxnType = "TFR";
//				frm_Transfer.DocumentType = "TFR";
//				frm_Transfer.MenuOption="mnutfr";				
//				frm_Transfer.MdiParent = this;
//				frm_Transfer.init();
//				frm_Transfer.Text = frm_Transfer.GetDocumentName("TFR");
//				frm_Transfer.Show();
			}
		}
		//(Inventory > Stores > Consumption)
		private void menuItemConsumption_Click(object send6‹Z²ventArgs e)
		{
			if (((Control)sender).Enabled)
			{				
				frm03_InvStkMvmnt frm_Consumption= new frm03_InvStkMvmnt();	
				frm_Consumption.TrnxnType = "CON";
				frm_Consumption.DocumentType = "CON";				
				frm_Consumption.MenuOption="mnuitemcon";				
				frm_Consumption.MdiParent = this;
				frm_Consumption.init();
				frm_Consumption.Text = frm_Consumption.GetDocumentName("CON");
				frm_Consumption.Show();
			}
		}

		//(Inventory > Stores > Sales Return)
		private void menuItemSR_Click(object sender,EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				frm03_InvStkMvmnt frm_SR = new frm03_InvStkMvmnt();
				frm_SR.TrnxnType = "SLRTN";
				frm_SR.DocumentType = "SLRTN";				
				frm_SR.MdiParent = this;
				frm_SR.MenuOption ="mnuslrtn";
				frm_SR.init();
				frm_SR.Text = "Sales Returns"+frm_SR.GetDocumentName("SLRTN");
				frm_SR.Show();
			}
		}

		//(Inventory > Stores > Supplier Return)
		private void menuItemSupRet_Click(object sender,EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				frm03_InvStkMvmnt frm_SUPRet= new frm03_InvStkMvmnt();
				frm_SUPRet.TrnxnType = "SPRTN";
				frm_SUPRet.DocumentType = "SPRTN";				
				frm_SUPRet.MdiParent = this;
				frm_SUPRet.MenuOption="mnusuprtn";	
				frm_SUPRet.init();
				frm_SUPRet.Text = frm_SUPRet.GetDocumentName("SPRTN");
				frm_SUPRet.Show();
			}
		}
		// (Inventory > Stores > Adjustments +)
		private void menuItemADJPlus_Click(object sender,EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				frm03_InvStkMvmnt frm_ADJP = new frm03_InvStkMvmnt();
				frm_ADJP.TrnxnType = "ADJ+";
				frm_ADJP.DocumentType = "ADJ+";				
				frm_ADJP.MenuOption="mnuadjp";				
				frm_ADJP.MdiParent = this;
				frm_ADJP.init();
				frm_ADJP.Text = frm_ADJP.GetDocumentName("ADJ+");
				frm_ADJP.Show();
			}
		}

		// (Inventory > Stores > Adjustments -)
		private void menuItemADJMinus_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				frm03_InvStkMvmnt frm_ADJM= new frm03_InvStkMvmnt();
				frm_ADJM.TrnxnType = "ADJ-";
				frm_ADJM.DocumentType = "ADJ-";				
				frm_ADJM.MenuOption="mnuadjm";				
				frm_ADJM.MdiParent = this;
				frm_ADJM.init();
				frm_ADJM.Text = frm_ADJM.GetDocumentName("ADJ-");
				frm_ADJM.Show();
			}
		}
		// (Inventory > Stores > Scraps)
		private void menuItemScraps_Click(object sender, EventArgs e)
		{
			if(((Control)sender).Enabled)
			{
				frm03_InvStkMvmnt frm_Scrap= new frm03_InvStkMvmnt();
				frm_Scrap.TrnxnType = "SCR";
				frm_Scrap.DocumentType = "SCR";
				frm_Scrap.MdiParent = this;
				frm_Scrap.MenuOption = "mnuscr";
				frm_Scrap.init();			
				frm_Scrap.Text = frm_Scrap.GetDocumentName("SCR");
				frm_Scrap.Show();
			}
		}
		#endregion
		#region Settings includes OB
		//(Inventory > Administration > Users Settings > Access Levels and Security)
		private void menuItemAccLvlSecu_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
//				admin_frmUserGroups f = new admin_frmUserGroups();
//				f.MdiParent = this;
//				f.Show();
			}
		}

		//(Inventory > Administration > Users Settings > Users)
		private void menuItemUsers_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
//				admin_frmCreateUsers f = new admin_frmCreateUsers();
//				f.MdiParent = this;
//				f.Show();
			}
		}
		//(Inventory > Administration > Database Backup)
		private void menuDatabaseBack_Click(object sender, EventArgs e)
		{
			
			if (((Control)sender).Enabled)
			{
				admin_frmBackup f = new admin_frmBackup();
				f.MdiParent = this;
				f.Show();
			}
		}
		// Inventory > Administration > Database Settings > Init Database
		private void menuInitPro_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				DialogResult confirmdel = MessageBox.Show("All user created stored procedures and Views will be deleted. \n Do you want to continue?","Warning",MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
				if(confirmdel == DialogResult.Yes)
				{
					init_db mini = new init_db();
					mini.remove_procedures();
					confirmdel = MessageBox.Show("Stored Procedures Deleted Successfully. \n Do you want to delete views?","Warning",MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
					if(confirmdel == DialogResult.Yes)
					{
						mini.remove_views();
						MessageBox.Show("All views deleted successfully");
					}
				}
			}
		}
		
		//(Inventory > Settings > System Settings)
		private void menuItemSystemSetting_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				MessageBox.Show("System Settings");
			}
		}

		//(Inventory > Settings > Inventory Openning Balances)
		private void menuItemInvOB_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				frm03_InvStkMvmnt frm_OB = new frm03_InvStkMvmnt();
				frm_OB.TrnxnType = "OB";
				frm_OB.DocumentType = "OB";
				frm_OB.MenuOption="mnuob";
				frm_OB.MdiParent = this;
				frm_OB.init();
				frm_OB.Text= frm_OB.GetDocumentName("OB");
				frm_OB.Show();
			}
		}
		#endregion
		#region Report options
		//(Inventory > Reports > Re-Order Level Report)
		private void menuItemReOdrLvl_Click(object sender, EventArgs e)
		{
			if(((Control)sender).Enabled)
			{
				Cls_ROL rol_rptAll = new Cls_ROL();
				rol_rptAll.GetAllItemROL("%", "%");
			}
		}
		
		//(Inventory > Reports > Stock In Hand Report)
		private void menuItemStInHand_Click(object sender, EventArgs e)
		{
			if(((Control)sender).Enabled)
			{
				frmItWStock f = new frmItWStock();
				f.MdiParent = this;				
				f.Show();
			}
		}

		//(Inventory > Reports > Trasaction by Item - (Bin Card) Report )
		private void menuItemTransIt_Click(object sender,EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				frmItBinCard f = new frmItBinCard();
				f.MdiParent = this;
				f.Show();
			}
		}


		//(Inventory > Reports > Inventory > Reports > Expiring Items Report )
		private void menuItemExItem_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				frmStRptExpr f = new frmStRptExpr();
				f.MdiParent = this;
				f.Show();
			}
		}
		//menuItemPricing_Click
		//(Inventory > Reports > Item Pricing )
		private void menuItemPricing_Click(object sender, EventArgs e)
		{
			if (((Control)sender).Enabled)
			{
				
				frmItPrices itp = new frmItPrices();
				itp.MdiParent = this;
				itp.Show();
			}
		}
		//(Inventory > Reports > Contacts List)
		private void menuItemSTVal_Click(object sender, EventArgs e)
		{	
			if (((Control)sender).Enabled)
			{
				frmitemlist frm_itmcontact = new frmitemlist();
				frm_itmcontact.listingtype = "CONTACTS";
				frm_itmcontact.MdiParent = this;
				frm_itmcontact.Show();
			}	
		}
		//( Inventory > Reports > Item List )
		private void menuItemItList_Click(object sender, EventArgs e)
		{	
			if (((Control)sender).Enabled)
			{
				frmitemlist frm_itmlist = new frmitemlist();
				frm_itmlist.listingtype = "ITEM";
				frm_itmlist.MdiParent = this;
				frm_itmlist.Show();
			}	
		}
		
		//( Inventory > Reports > Transaction Listing )
		private void menuItemTransATrail_Click(object sender, EventArgs e)
		{
			frm_AuditTrail f = new frm_AuditTrail();
			f.MdiParent = this;
			f.Show();
		}

		
		private void timerLoadTime_Tick(object sender, System.EventArgs e)
		{
			TimeSpan ts = DateTime.Now.Subtract(m_dt);
			this.statusBarCyber1.CyberText = "Application Started. Load Time: " + ts.Hours + ":" + ts.Minutes + "." + ts.Seconds;
		}		
		private void buttonCyberExit_Click(object sender, System.EventArgs e)
		{
			if (MessageBox.Show(this,"Exit The Inventory Solution ?","Inventory Management Solution",MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==  DialogResult.Yes)
			{
				Application.Exit();
			}          
		}

		#endregion
		#endregion
		#region Methods
		public void ResizeBackground()
		{
			this.moduleViewMain.Height = this.Size.Height;
			if(this.WindowState != FormWindowState.Minimized)
			{
				try
				{
					this.BackgroundImage = new Bitmap(this.mdiBackground, new Size(this.Width , this.Height));
				}
				catch(Exception ex)
				{
					Console.WriteLine(ex.StackTrace);		
				}		
			}
		}

		private void IterateMenu(Control ctrl)
		{
			IEnumerator ienume = ctrl.Controls.GetEnumerator();
			while(ienume.MoveNext())
			{
				if(ienume.Current.GetType().Name.Equals("MenuItemCyber"))
				{
					if(((MenuItemCyber)ienume.Current).Name.StartsWith("Help"))
					{
						((MenuItemCyber)ienume.Current).Enabled = true;
					}
					else
					{
						DBConnection con = LogIn.SRM_Connection;
						DataRow row = con.GetSingleRow("SELECT * FROM USR_Menu WHERE  Menu_MDI_Index='" + ((MenuItemCyber)ienume.Current).Name + "'");  					
						if(row != null)
						{
							string sql = "SELECT * FROM USR_Menu_Access_Details WHERE  Menu_NAV_Index='" + row["Menu_NAV_Index"].ToString().Trim() + "' AND Access_Level_Code='" + LogIn.UserLevel + "'";
							DataRow dr =con.GetSingleRow(sql);  					
							((MenuItemCyber)ienume.Current).Enabled = (dr!= null);
							System.Threading.Thread.Sleep(10);								
						}						
					}
					this.statusBarCyber1.Progress = this.statusBarCyber1.Progress + 1;							
				}
				else if(ienume.Current.GetType().Name.Equals("MenuCyber"))
				{
					IterateMenu((Control)ienume.Current);
				}
			}
		}

		private void IterateModules()
		{
			this.statusBarCyber1.ShowProgress(true);
			IEnumerator ienume = this.moduleViewMain.Controls.GetEnumerator();
			while(ienume.MoveNext())
			{
				if(ienume.Current.GetType().Name.Equals("ModuleCyber"))
				{
					IterateMenu((Control)ienume.Current);					
				}
			}			
			this.statusBarCyber1.Progress = 69;
			System.Threading.Thread.Sleep(200);
			this.statusBarCyber1.Progress = 90;
			System.Threading.Thread.Sleep(200);
			this.statusBarCyber1.Progress = 99;
			System.Threading.Thread.Sleep(200);
			this.statusBarCyber1.ShowProgress(false);
		}
		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics dc = e.Graphics;
			dc.SmoothingMode = SmoothingMode.HighQuality;
			LinearGradientBrush backgroundBrush = new LinearGradientBrush(new Rectangle(new Point(0, 0), this.Size), ColorPalette.FormBackColor1, ColorPalette.FormBackColor2, LinearGradientMode.Horizontal);
			dc.FillRectangle(backgroundBrush, new Rectangle(new Point(0, 0), this.Size));
			base.OnPaint (e);
		}

		
		#endregion
		#region Windows Form Designer generated code
		
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(RosethMain));
			this.statusBarPanel1 = new System.Windows.Forms.StatusBarPanel();
			this.statusBarPanel2 = new System.Windows.Forms.StatusBarPanel();
			this.statusBarCyber1 = new SSLib.StatusBarCyber();
			this.timerLoadTime = new System.Windows.Forms.Timer(this.components);
			this.buttonCyberExit = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.statusBarPanel1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.statusBarPanel2)).BeginInit();
			this.SuspendLayout();
			// 
			// statusBarPanel1
			// 
			this.statusBarPanel1.Text = "statusBarPanel1";
			// 
			// statusBarPanel2
			// 
			this.statusBarPanel2.Text = "statusBarPanel2";
			// 
			// statusBarCyber1
			// 
			this.statusBarCyber1.CyberText = "";
			this.statusBarCyber1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.statusBarCyber1.Location = new System.Drawing.Point(0, 309);
			this.statusBarCyber1.Name = "statusBarCyber1";
			this.statusBarCyber1.Progress = 0;
			this.statusBarCyber1.Size = new System.Drawing.Size(658, 16);
			this.statusBarCyber1.TabIndex = 1;
			this.statusBarCyber1.Load += new System.EventHandler(this.statusBarCyber1_Load);
			// 
			// timerLoadTime
			// 
			this.timerLoadTime.Enabled = true;
			this.timerLoadTime.Interval = 1000;
			this.timerLoadTime.Tick += new System.EventHandler(this.timerLoadTime_Tick);
			// 
			// buttonCyberExit
			// 
			this.buttonCyberExit.BackColor = System.Drawing.Color.FromArgb(((System.Byte)(250)), ((System.Byte)(240)), ((System.Byte)(200)));
			this.buttonCyberExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonCyberExit.Location = new System.Drawing.Point(566, 44);
			this.buttonCyberExit.Name = "buttonCyberExit";
			this.buttonCyberExit.Size = new System.Drawing.Size(72, 24);
			this.buttonCyberExit.TabIndex = 7;
			this.buttonCyberExit.Text = "&Exit";
			this.buttonCyberExit.Click += new System.EventHandler(this.buttonCyberExit_Click);
			// 
			// RosethMain
			// 
			this.AccessibleRole = System.Windows.Forms.AccessibleRole.MenuBar;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(658, 325);
			this.Controls.Add(this.buttonCyberExit);
			this.Controls.Add(this.statusBarCyber1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.IsMdiContainer = true;
			this.Name = "RosethMain";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "RosethMain";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.SizeChanged += new System.EventHandler(this.RosethMain_SizeChanged);
			this.Load += new System.EventHandler(this.RosethMain_Load);
			this.VisibleChanged += new System.EventHandler(this.RosethMain_VisibleChanged);
			((System.ComponentModel.ISupportInitialize)(this.statusBarPanel1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.statusBarPanel2)).EndInit();
			this.ResumeLayout(false);

		}
		#endregion
	}
}
