





namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建委外退料单 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreatePMRecedeIssueDoc
	{
	    #region Fields
		private System.String type;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreatePMRecedeIssueDoc()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 类型	
		/// 创建委外退料单.Misc.类型
		/// </summary>
		/// <value></value>
		public System.String Type
		{
			get
			{
				return this.type;
			}
			set
			{
				type = value;
			}
		}
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Required)]
		[Logger]
		[Authorize]
		public System.Int32 Do()
		{	
		    BaseStrategy selector = Select();	
				System.Int32 result =  (System.Int32)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
