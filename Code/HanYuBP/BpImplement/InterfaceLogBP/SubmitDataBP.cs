





namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 提交数据服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class SubmitDataBP
	{
	    #region Fields
		private System.Int64 entityID;
		private System.String entityType;
		private System.String currAction;
		
	    #endregion
		
	    #region constructor
		public SubmitDataBP()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 实体ID	
		/// 提交数据服务.Misc.实体ID
		/// </summary>
		/// <value></value>
		public System.Int64 EntityID
		{
			get
			{
				return this.entityID;
			}
			set
			{
				entityID = value;
			}
		}
		/// <summary>
		/// 实体类型全名	
		/// 提交数据服务.Misc.实体类型全名
		/// </summary>
		/// <value></value>
		public System.String EntityType
		{
			get
			{
				return this.entityType;
			}
			set
			{
				entityType = value;
			}
		}
		/// <summary>
		/// 当前活动	
		/// 提交数据服务.Misc.当前活动
		/// </summary>
		/// <value></value>
		public System.String CurrAction
		{
			get
			{
				return this.currAction;
			}
			set
			{
				currAction = value;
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
