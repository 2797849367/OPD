





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 修改预测订单行数量服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class UpdateFoLineQty
	{
	    #region Fields
		private System.String docNo;
		private System.String docLineNo;
		private System.String itemCode;
		private System.String num;
		private System.String shipPlanDate;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String status;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public UpdateFoLineQty()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单号	
		/// 修改预测订单行数量服务.Misc.单号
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
		/// 行号	
		/// 修改预测订单行数量服务.Misc.行号
		/// </summary>
		/// <value></value>
		public System.String DocLineNo
		{
			get
			{
				return this.docLineNo;
			}
			set
			{
				docLineNo = value;
			}
		}
		/// <summary>
		/// 料号	
		/// 修改预测订单行数量服务.Misc.料号
		/// </summary>
		/// <value></value>
		public System.String ItemCode
		{
			get
			{
				return this.itemCode;
			}
			set
			{
				itemCode = value;
			}
		}
		/// <summary>
		/// 数量	
		/// 修改预测订单行数量服务.Misc.数量
		/// </summary>
		/// <value></value>
		public System.String Num
		{
			get
			{
				return this.num;
			}
			set
			{
				num = value;
			}
		}
		/// <summary>
		/// 交期	
		/// 修改预测订单行数量服务.Misc.交期
		/// </summary>
		/// <value></value>
		public System.String ShipPlanDate
		{
			get
			{
				return this.shipPlanDate;
			}
			set
			{
				shipPlanDate = value;
			}
		}
		/// <summary>
		/// SrcID	
		/// 修改预测订单行数量服务.Misc.SrcID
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
		/// 修改预测订单行数量服务.Misc.实体扩展字段集合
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
		/// <summary>
		/// 状态	
		/// 修改预测订单行数量服务.Misc.状态
		/// </summary>
		/// <value></value>
		public System.String Status
		{
			get
			{
				return this.status;
			}
			set
			{
				status = value;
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
