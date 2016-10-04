using System;
using SSLib;

namespace cc_attendance.att_cls_master
{
	public interface ifc_masterobject
	{
		#region  Common Signatures
		bool Valid(bool ToInsert);
		bool Equals(object obj);
		void Insert(DBTransaction TrnxnName);
		void Update(string sqlstmt, DBTransaction TrnxnName);
		void Delete(DBTransaction TrnxnName);
		string ToString();
		bool Has_Trnxn(); 
		#endregion

		#region Properties
		string _Code { get;set;}
		string _Description { get;set; }
		#endregion
	}
}