





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增应付单表服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateAPBillHead
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String businessDate;
		private System.String supplierCode;
		private System.String supplierSiteCode;
		private System.String invoiceNum;
		private System.String invoiceDate;
		private System.String receiveInvoiceDate;
		private System.String aCCode;
		private System.String accrueDate;
		private System.String accrueTerm;
		private System.String memo;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String status;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> lines;
		private System.String taxFreeLicense;
		private System.String bizOrg;
		private System.String settleOrg;
		private System.String matchLayer;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateAPBillHead()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增应付单表服务.Misc.单据类型编码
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
		/// 新增应付单表服务.Misc.单号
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
		/// 新增应付单表服务.Misc.单据日期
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
		/// 供应商编码	
		/// 新增应付单表服务.Misc.供应商编码
		/// </summary>
		/// <value></value>
		public System.String SupplierCode
		{
			get
			{
				return this.supplierCode;
			}
			set
			{
				supplierCode = value;
			}
		}
		/// <summary>
		/// 供应商位置编码	
		/// 新增应付单表服务.Misc.供应商位置编码
		/// </summary>
		/// <value></value>
		public System.String SupplierSiteCode
		{
			get
			{
				return this.supplierSiteCode;
			}
			set
			{
				supplierSiteCode = value;
			}
		}
		/// <summary>
		/// 发票号	
		/// 新增应付单表服务.Misc.发票号
		/// </summary>
		/// <value></value>
		public System.String InvoiceNum
		{
			get
			{
				return this.invoiceNum;
			}
			set
			{
				invoiceNum = value;
			}
		}
		/// <summary>
		/// 发票日期	
		/// 新增应付单表服务.Misc.发票日期
		/// </summary>
		/// <value></value>
		public System.String InvoiceDate
		{
			get
			{
				return this.invoiceDate;
			}
			set
			{
				invoiceDate = value;
			}
		}
		/// <summary>
		/// 收票日期	
		/// 新增应付单表服务.Misc.收票日期
		/// </summary>
		/// <value></value>
		public System.String ReceiveInvoiceDate
		{
			get
			{
				return this.receiveInvoiceDate;
			}
			set
			{
				receiveInvoiceDate = value;
			}
		}
		/// <summary>
		/// 核币编码	
		/// 新增应付单表服务.Misc.核币编码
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
		/// 立账日期	
		/// 新增应付单表服务.Misc.立账日期
		/// </summary>
		/// <value></value>
		public System.String AccrueDate
		{
			get
			{
				return this.accrueDate;
			}
			set
			{
				accrueDate = value;
			}
		}
		/// <summary>
		/// 立账条件	
		/// 新增应付单表服务.Misc.立账条件
		/// </summary>
		/// <value></value>
		public System.String AccrueTerm
		{
			get
			{
				return this.accrueTerm;
			}
			set
			{
				accrueTerm = value;
			}
		}
		/// <summary>
		/// 备注	
		/// 新增应付单表服务.Misc.备注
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
		/// 新增应付单表服务.Misc.SrcID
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
		/// 新增应付单表服务.Misc.实体扩展字段集合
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
		/// 新增应付单表服务.Misc.状态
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
		/// 应付单表行数据	
		/// 新增应付单表服务.Misc.应付单表行数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> Lines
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
		/// 免税证号	
		/// 新增应付单表服务.Misc.免税证号
		/// </summary>
		/// <value></value>
		public System.String TaxFreeLicense
		{
			get
			{
				return this.taxFreeLicense;
			}
			set
			{
				taxFreeLicense = value;
			}
		}
		/// <summary>
		/// 业务组织	
		/// 新增应付单表服务.Misc.业务组织
		/// </summary>
		/// <value></value>
		public System.String BizOrg
		{
			get
			{
				return this.bizOrg;
			}
			set
			{
				bizOrg = value;
			}
		}
		/// <summary>
		/// 结算组织	
		/// 新增应付单表服务.Misc.结算组织
		/// </summary>
		/// <value></value>
		public System.String SettleOrg
		{
			get
			{
				return this.settleOrg;
			}
			set
			{
				settleOrg = value;
			}
		}
		/// <summary>
		/// 匹配层级	
		/// 新增应付单表服务.Misc.匹配层级
		/// </summary>
		/// <value></value>
		public System.String MatchLayer
		{
			get
			{
				return this.matchLayer;
			}
			set
			{
				matchLayer = value;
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
