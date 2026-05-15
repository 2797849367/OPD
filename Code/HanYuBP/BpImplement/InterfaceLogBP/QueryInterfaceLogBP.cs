





namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 查询接口日志服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class QueryInterfaceLogBP
	{
	    #region Fields
		private UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData queryData;
		
	    #endregion
		
	    #region constructor
		public QueryInterfaceLogBP()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 查询日志数据	
		/// 查询接口日志服务.Misc.查询日志数据
		/// </summary>
		/// <value></value>
		public UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData QueryData
		{
			get
			{
				return this.queryData;
			}
			set
			{
				queryData = value;
			}
		}
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Supported)]
		[Logger]
		[Authorize]
		public List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData> Do()
		{	
		    BaseStrategy selector = Select();	
				List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData> result =  (List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData>)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
