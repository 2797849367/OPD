





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增产品包装信息服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateProductPackagingMain
	{
	    #region Fields
		private System.String itemCode;
		private System.String uomCode;
		private System.String weight;
		private System.String status;
		private System.String memo;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String srcID;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.ProductPackagingLineData> lines;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateProductPackagingMain()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 料号	
		/// 新增产品包装信息服务.Misc.料号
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
		/// 单位编号	
		/// 新增产品包装信息服务.Misc.单位编号
		/// </summary>
		/// <value></value>
		public System.String UomCode
		{
			get
			{
				return this.uomCode;
			}
			set
			{
				uomCode = value;
			}
		}
		/// <summary>
		/// 单位净重	
		/// 新增产品包装信息服务.Misc.单位净重
		/// </summary>
		/// <value></value>
		public System.String Weight
		{
			get
			{
				return this.weight;
			}
			set
			{
				weight = value;
			}
		}
		/// <summary>
		/// 状态	
		/// 新增产品包装信息服务.Misc.状态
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
		/// <summary>
		/// 备注	
		/// 新增产品包装信息服务.Misc.备注
		/// </summary>
		/// <value></value>
		public System.String Memo
		{
			get
			{
				return this.memo;
			}
			set
			{
				memo = value;
			}
		}
		/// <summary>
		/// 实体扩展字段集合	
		/// 新增产品包装信息服务.Misc.实体扩展字段集合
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
		/// SrcID	
		/// 新增产品包装信息服务.Misc.SrcID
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
		/// 产品包装信息行	
		/// 新增产品包装信息服务.Misc.产品包装信息行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ProductPackagingLineData> Lines
		{
			get
			{
				return this.lines;
			}
			set
			{
				lines = value;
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
