





namespace UFIDA.U9.Cust.HanYu.CreateBaseSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建供应商档案 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateSupplier
	{
	    #region Fields
		private System.String type;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateSupplier()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 属性	
		/// 创建供应商档案.Misc.属性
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
