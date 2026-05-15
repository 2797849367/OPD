





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 应收单挂起服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class ARBillHold
	{
	    #region Fields
		private System.String docNo;
		private System.String holdDate;
		private System.String holdMode;
		private System.String holdMoney;
		private System.String holdType;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public ARBillHold()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 挂起单号	
		/// 应收单挂起服务.Misc.挂起单号
		/// </summary>
		/// <value></value>
		public System.String DocNo
		{
			get
			{
				return this.docNo;
			}
			set
			{
				docNo = value;
			}
		}
		/// <summary>
		/// 挂起日期	
		/// 应收单挂起服务.Misc.挂起日期
		/// </summary>
		/// <value></value>
		public System.String HoldDate
		{
			get
			{
				return this.holdDate;
			}
			set
			{
				holdDate = value;
			}
		}
		/// <summary>
		/// 挂起方式	
		/// 应收单挂起服务.Misc.挂起方式
		/// </summary>
		/// <value></value>
		public System.String HoldMode
		{
			get
			{
				return this.holdMode;
			}
			set
			{
				holdMode = value;
			}
		}
		/// <summary>
		/// 挂起总金额	
		/// 应收单挂起服务.Misc.挂起总金额
		/// </summary>
		/// <value></value>
		public System.String HoldMoney
		{
			get
			{
				return this.holdMoney;
			}
			set
			{
				holdMoney = value;
			}
		}
		/// <summary>
		/// 挂起类型	
		/// 应收单挂起服务.Misc.挂起类型
		/// </summary>
		/// <value></value>
		public System.String HoldType
		{
			get
			{
				return this.holdType;
			}
			set
			{
				holdType = value;
			}
		}
		/// <summary>
		/// Src1ID	
		/// 应收单挂起服务.Misc.Src1ID
		/// </summary>
		/// <value></value>
		public System.String SrcID
		{
			get
			{
				return this.srcID;
			}
			set
			{
				srcID = value;
			}
		}
		/// <summary>
		/// 实体扩展字段集合	
		/// 应收单挂起服务.Misc.实体扩展字段集合
		/// </summary>
		/// <value></value>
		public UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData DescFlexFieldInfo
		{
			get
			{
				return this.descFlexFieldInfo;
			}
			set
			{
				descFlexFieldInfo = value;
			}
		}
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Supported)]
		[Logger]
		[Authorize]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
		{	
		    BaseStrategy selector = Select();	
				UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result =  (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
