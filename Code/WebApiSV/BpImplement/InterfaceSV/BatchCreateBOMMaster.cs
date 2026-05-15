





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 批量创建BOM档案服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class BatchCreateBOMMaster
	{
	    #region Fields
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.BOMMasterMDTOData> data;
		private System.String isSendObj;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public BatchCreateBOMMaster()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 批量BOM档案信息	
		/// 批量创建BOM档案服务.Misc.批量BOM档案信息
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.BOMMasterMDTOData> Data
		{
			get
			{
				return this.data;
			}
			set
			{
				data = value;
			}
		}
		/// <summary>
		/// 是否下发	
		/// 批量创建BOM档案服务.Misc.是否下发
		/// </summary>
		/// <value></value>
		public System.String IsSendObj
		{
			get
			{
				return this.isSendObj;
			}
			set
			{
				isSendObj = value;
			}
		}
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Supported)]
		[Logger]
		[Authorize]
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> Do()
		{	
		    BaseStrategy selector = Select();	
				List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> result =  (List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData>)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
