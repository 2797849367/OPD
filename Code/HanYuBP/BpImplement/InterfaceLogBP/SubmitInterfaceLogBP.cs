





namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 提交接口日志服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class SubmitInterfaceLogBP
	{
	    #region Fields
		private List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData> date;
		
	    #endregion
		
	    #region constructor
		public SubmitInterfaceLogBP()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 日志数据	
		/// 提交接口日志服务.Misc.日志数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData> Date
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
		public System.String Do()
		{	
		    BaseStrategy selector = Select();	
				System.String result =  (System.String)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
