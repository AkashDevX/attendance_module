using System;

namespace cc_attendance.att_utility
{
	/// <summary>
	/// Summary description for create_date.
	/// </summary>
	public class create_date
	{
		private DateTime mdt_date;
		public DateTime newdate{get{return mdt_date;}}
		/// <summary>
		/// Creates and returns the date in correct format based on the parameters set
		/// </summary>
		/// <param name="dd">Day as integer</param>
		/// <param name="mm">Month a value between 1 and 12</param>
		/// <param name="yy">Year as a four digit integer</param>
		public create_date(int dd, int mm, int yy)
		{
			string mdtdatey = yy.ToString();
			string mdtdatem= mm.ToString(); if(mdtdatem.Length<2){mdtdatem = "0"+mdtdatem;}
			string mdtdated = dd.ToString(); if(mdtdated.Length<2){mdtdated = "0"+mdtdated;}

			string strdate = ""; DateTime finaldate = System.DateTime.Today;
			System.IFormatProvider frmt = new System.Globalization.CultureInfo("en-US",true);
			try
			{
				strdate = mdtdated.ToString()+"/"+mdtdatem.ToString()+"/"+mdtdatey.ToString();
				finaldate = DateTime.ParseExact(strdate,"dd/MM/yyyy",frmt);
			}
			catch (Exception e1)
			{
				try 
				{
					Console.WriteLine(e1.Message);
					strdate = mdtdated+"-"+mdtdatem+"-"+mdtdatey;
					finaldate = DateTime.ParseExact(strdate,"dd-MM-yyyy",frmt);
					Console.WriteLine(finaldate.ToString());
					Console.WriteLine("ok");
				}
				catch (Exception e2)
				{
					Console.WriteLine(e2.Message);
				}
			}
			mdt_date= finaldate;
		}

	}
}
