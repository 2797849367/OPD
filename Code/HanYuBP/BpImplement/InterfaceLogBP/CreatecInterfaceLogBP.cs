





namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建接口日志服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreatecInterfaceLogBP
	{
	    #region Fields
		private UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData date;
		
	    #endregion
		
	    #region constructor
		public CreatecInterfaceLogBP()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 接口日志数据	
		/// 创建接口日志服务.Misc.接口日志数据
		/// </summary>
		/// <value></value>
		public UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData Date
		{
			get
			{
				return this.date;
			}
			set
			{
				date = value;
			}
		}
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Supported)]
		[Logger]
		[Authorize]
		public System.Int64 Do()
		{	
		    BaseStrategy selector = Select();	
				System.Int64 result =  (System.Int64)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
