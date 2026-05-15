





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增销售订单服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateSO
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String businessDate;
		private System.String status;
		private System.String customerCode;
		private System.String tCCode;
		private System.String aCCode;
		private System.String operCode;
		private System.String deptCode;
		private System.String srcDocType;
		private System.String customerPONo;
		private System.String tradePathCode;
		private System.String memo;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> lines;
		private System.String isTaxPrice;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateSO()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增销售订单服务.Misc.单据类型编码
		/// </summary>
		/// <value></value>
		public System.String DocTypeCode
		{
			get
			{
				return this.docTypeCode;
			}
			set
			{
				docTypeCode = value;
			}
		}
		/// <summary>
		/// 单号	
		/// 新增销售订单服务.Misc.单号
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
		/// 单据日期	
		/// 新增销售订单服务.Misc.单据日期
		/// </summary>
		/// <value></value>
		public System.String BusinessDate
		{
			get
			{
				return this.businessDate;
			}
			set
			{
				businessDate = value;
			}
		}
		/// <summary>
		/// 状态	
		/// 新增销售订单服务.Misc.状态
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
		/// 客户编码	
		/// 新增销售订单服务.Misc.客户编码
		/// </summary>
		/// <value></value>
		public System.String CustomerCode
		{
			get
			{
				return this.customerCode;
			}
			set
			{
				customerCode = value;
			}
		}
		/// <summary>
		/// 交易币编码	
		/// 新增销售订单服务.Misc.交易币编码
		/// </summary>
		/// <value></value>
		public System.String TCCode
		{
			get
			{
				return this.tCCode;
			}
			set
			{
				tCCode = value;
			}
		}
		/// <summary>
		/// 核币编码	
		/// 新增销售订单服务.Misc.核币编码
		/// </summary>
		/// <value></value>
		public System.String ACCode
		{
			get
			{
				return this.aCCode;
			}
			set
			{
				aCCode = value;
			}
		}
		/// <summary>
		/// 业务员编码	
		/// 新增销售订单服务.Misc.业务员编码
		/// </summary>
		/// <value></value>
		public System.String OperCode
		{
			get
			{
				return this.operCode;
			}
			set
			{
				operCode = value;
			}
		}
		/// <summary>
		/// 部门编码	
		/// 新增销售订单服务.Misc.部门编码
		/// </summary>
		/// <value></value>
		public System.String DeptCode
		{
			get
			{
				return this.deptCode;
			}
			set
			{
				deptCode = value;
			}
		}
		/// <summary>
		/// 来源类别	
		/// 新增销售订单服务.Misc.来源类别
		/// </summary>
		/// <value></value>
		public System.String SrcDocType
		{
			get
			{
				return this.srcDocType;
			}
			set
			{
				srcDocType = value;
			}
		}
		/// <summary>
		/// 客户采购订单号	
		/// 新增销售订单服务.Misc.客户采购订单号
		/// </summary>
		/// <value></value>
		public System.String CustomerPONo
		{
			get
			{
				return this.customerPONo;
			}
			set
			{
				customerPONo = value;
			}
		}
		/// <summary>
		/// 贸易路径	
		/// 新增销售订单服务.Misc.贸易路径
		/// </summary>
		/// <value></value>
		public System.String TradePathCode
		{
			get
			{
				return this.tradePathCode;
			}
			set
			{
				tradePathCode = value;
			}
		}
		/// <summary>
		/// 备注	
		/// 新增销售订单服务.Misc.备注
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
		/// SrcID	
		/// 新增销售订单服务.Misc.SrcID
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
		/// 新增销售订单服务.Misc.实体扩展字段集合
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
		/// 销售订单行	
		/// 新增销售订单服务.Misc.销售订单行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> Lines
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
		/// <summary>
		/// 价格含税	
		/// 新增销售订单服务.Misc.价格含税
		/// </summary>
		/// <value></value>
		public System.String IsTaxPrice
		{
			get
			{
				return this.isTaxPrice;
			}
			set
			{
				isTaxPrice = value;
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
