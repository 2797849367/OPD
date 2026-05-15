





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建供应商档案服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateSupplier
	{
	    #region Fields
		private System.String code;
		private System.String name;
		private System.String shortName;
		private System.String category;
		private System.String department;
		private System.String purchaser;
		private System.String searchCode;
		private System.String corpUnifyCode;
		private System.String status;
		private System.String tradeCurrency;
		private System.String payCurrency;
		private System.String taxSchedule;
		private System.String stateTaxNo;
		private System.String isEffective;
		private System.String effectiveDate;
		private System.String disableDate;
		private System.String paymentTerm;
		private System.String aPConfirmTerm;
		private System.String receiptRule;
		private System.String isSendObj;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.SupplierSitesMDTOData> lines;
		private System.String isTaxPrice;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateSupplier()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 供应商编码	
		/// 创建供应商档案服务.Misc.供应商编码
		/// </summary>
		/// <value></value>
		public System.String Code
		{
			get
			{
				return this.code;
			}
			set
			{
				code = value;
			}
		}
		/// <summary>
		/// 供应商名称	
		/// 创建供应商档案服务.Misc.供应商名称
		/// </summary>
		/// <value></value>
		public System.String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				name = value;
			}
		}
		/// <summary>
		/// 供应商简称	
		/// 创建供应商档案服务.Misc.供应商简称
		/// </summary>
		/// <value></value>
		public System.String ShortName
		{
			get
			{
				return this.shortName;
			}
			set
			{
				shortName = value;
			}
		}
		/// <summary>
		/// 分类	
		/// 创建供应商档案服务.Misc.分类
		/// </summary>
		/// <value></value>
		public System.String Category
		{
			get
			{
				return this.category;
			}
			set
			{
				category = value;
			}
		}
		/// <summary>
		/// 部门	
		/// 创建供应商档案服务.Misc.部门
		/// </summary>
		/// <value></value>
		public System.String Department
		{
			get
			{
				return this.department;
			}
			set
			{
				department = value;
			}
		}
		/// <summary>
		/// 业务员	
		/// 创建供应商档案服务.Misc.业务员
		/// </summary>
		/// <value></value>
		public System.String Purchaser
		{
			get
			{
				return this.purchaser;
			}
			set
			{
				purchaser = value;
			}
		}
		/// <summary>
		/// 搜索码	
		/// 创建供应商档案服务.Misc.搜索码
		/// </summary>
		/// <value></value>
		public System.String SearchCode
		{
			get
			{
				return this.searchCode;
			}
			set
			{
				searchCode = value;
			}
		}
		/// <summary>
		/// 工商注册码	
		/// 创建供应商档案服务.Misc.工商注册码
		/// </summary>
		/// <value></value>
		public System.String CorpUnifyCode
		{
			get
			{
				return this.corpUnifyCode;
			}
			set
			{
				corpUnifyCode = value;
			}
		}
		/// <summary>
		/// 状态	
		/// 创建供应商档案服务.Misc.状态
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
		/// 交易币种	
		/// 创建供应商档案服务.Misc.交易币种
		/// </summary>
		/// <value></value>
		public System.String TradeCurrency
		{
			get
			{
				return this.tradeCurrency;
			}
			set
			{
				tradeCurrency = value;
			}
		}
		/// <summary>
		/// 收款币种	
		/// 创建供应商档案服务.Misc.收款币种
		/// </summary>
		/// <value></value>
		public System.String PayCurrency
		{
			get
			{
				return this.payCurrency;
			}
			set
			{
				payCurrency = value;
			}
		}
		/// <summary>
		/// 税组合	
		/// 创建供应商档案服务.Misc.税组合
		/// </summary>
		/// <value></value>
		public System.String TaxSchedule
		{
			get
			{
				return this.taxSchedule;
			}
			set
			{
				taxSchedule = value;
			}
		}
		/// <summary>
		/// 纳税人识别号	
		/// 创建供应商档案服务.Misc.纳税人识别号
		/// </summary>
		/// <value></value>
		public System.String StateTaxNo
		{
			get
			{
				return this.stateTaxNo;
			}
			set
			{
				stateTaxNo = value;
			}
		}
		/// <summary>
		/// 是否生效	
		/// 创建供应商档案服务.Misc.是否生效
		/// </summary>
		/// <value></value>
		public System.String IsEffective
		{
			get
			{
				return this.isEffective;
			}
			set
			{
				isEffective = value;
			}
		}
		/// <summary>
		/// 生效时间	
		/// 创建供应商档案服务.Misc.生效时间
		/// </summary>
		/// <value></value>
		public System.String EffectiveDate
		{
			get
			{
				return this.effectiveDate;
			}
			set
			{
				effectiveDate = value;
			}
		}
		/// <summary>
		/// 失效时间	
		/// 创建供应商档案服务.Misc.失效时间
		/// </summary>
		/// <value></value>
		public System.String DisableDate
		{
			get
			{
				return this.disableDate;
			}
			set
			{
				disableDate = value;
			}
		}
		/// <summary>
		/// 付款条件	
		/// 创建供应商档案服务.Misc.付款条件
		/// </summary>
		/// <value></value>
		public System.String PaymentTerm
		{
			get
			{
				return this.paymentTerm;
			}
			set
			{
				paymentTerm = value;
			}
		}
		/// <summary>
		/// 立账条件	
		/// 创建供应商档案服务.Misc.立账条件
		/// </summary>
		/// <value></value>
		public System.String APConfirmTerm
		{
			get
			{
				return this.aPConfirmTerm;
			}
			set
			{
				aPConfirmTerm = value;
			}
		}
		/// <summary>
		/// 收货原则	
		/// 创建供应商档案服务.Misc.收货原则
		/// </summary>
		/// <value></value>
		public System.String ReceiptRule
		{
			get
			{
				return this.receiptRule;
			}
			set
			{
				receiptRule = value;
			}
		}
		/// <summary>
		/// 是否下发	
		/// 创建供应商档案服务.Misc.是否下发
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
		/// <summary>
		/// SrcID	
		/// 创建供应商档案服务.Misc.SrcID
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
		/// 创建供应商档案服务.Misc.实体扩展字段集合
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
		/// 供应商位置集合	
		/// 创建供应商档案服务.Misc.供应商位置集合
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.SupplierSitesMDTOData> Lines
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
		/// 创建供应商档案服务.Misc.价格含税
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
