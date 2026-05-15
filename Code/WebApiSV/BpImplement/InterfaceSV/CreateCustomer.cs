





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建客户档案服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateCustomer
	{
	    #region Fields
		private System.String code;
		private System.String department;
		private System.String name;
		private System.String shortName;
		private System.String customerCategory;
		private System.String saleser;
		private System.String searchCode;
		private System.String status;
		private System.String isCreditCheck;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String isEffective;
		private System.String effectiveDate;
		private System.String disableDate;
		private System.String tradeCurrency;
		private System.String payCurrency;
		private System.String taxSchedule;
		private System.String shippmentRule;
		private System.String recervalTerm;
		private System.String aRConfirmTerm;
		private System.String supplySource;
		private System.String defaultContact;
		private System.String priceListCode;
		private System.String whCode;
		private System.String stateTaxNo;
		private System.String isSendObj;
		private System.String corpUnifyCode;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> lines;
		private System.String isTaxPrice;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateCustomer()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 客户编号	
		/// 创建客户档案服务.Misc.客户编号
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
		/// 部门	
		/// 创建客户档案服务.Misc.部门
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
		/// 客户名称	
		/// 创建客户档案服务.Misc.客户名称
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
		/// 简称	
		/// 创建客户档案服务.Misc.简称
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
		/// 客户分类	
		/// 创建客户档案服务.Misc.客户分类
		/// </summary>
		/// <value></value>
		public System.String CustomerCategory
		{
			get
			{
				return this.customerCategory;
			}
			set
			{
				customerCategory = value;
			}
		}
		/// <summary>
		/// 业务员	
		/// 创建客户档案服务.Misc.业务员
		/// </summary>
		/// <value></value>
		public System.String Saleser
		{
			get
			{
				return this.saleser;
			}
			set
			{
				saleser = value;
			}
		}
		/// <summary>
		/// 搜索码	
		/// 创建客户档案服务.Misc.搜索码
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
		/// 状态	
		/// 创建客户档案服务.Misc.状态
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
		/// 信用检查	
		/// 创建客户档案服务.Misc.信用检查
		/// </summary>
		/// <value></value>
		public System.String IsCreditCheck
		{
			get
			{
				return this.isCreditCheck;
			}
			set
			{
				isCreditCheck = value;
			}
		}
		/// <summary>
		/// SrcID	
		/// 创建客户档案服务.Misc.SrcID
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
		/// 创建客户档案服务.Misc.实体扩展字段集合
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
		/// 是否生效	
		/// 创建客户档案服务.Misc.是否生效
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
		/// 创建客户档案服务.Misc.生效时间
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
		/// 创建客户档案服务.Misc.失效时间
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
		/// 交易币种	
		/// 创建客户档案服务.Misc.交易币种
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
		/// 创建客户档案服务.Misc.收款币种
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
		/// 创建客户档案服务.Misc.税组合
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
		/// 出货原则	
		/// 创建客户档案服务.Misc.出货原则
		/// </summary>
		/// <value></value>
		public System.String ShippmentRule
		{
			get
			{
				return this.shippmentRule;
			}
			set
			{
				shippmentRule = value;
			}
		}
		/// <summary>
		/// 收款条件	
		/// 创建客户档案服务.Misc.收款条件
		/// </summary>
		/// <value></value>
		public System.String RecervalTerm
		{
			get
			{
				return this.recervalTerm;
			}
			set
			{
				recervalTerm = value;
			}
		}
		/// <summary>
		/// 立账条件	
		/// 创建客户档案服务.Misc.立账条件
		/// </summary>
		/// <value></value>
		public System.String ARConfirmTerm
		{
			get
			{
				return this.aRConfirmTerm;
			}
			set
			{
				aRConfirmTerm = value;
			}
		}
		/// <summary>
		/// 供应来源	
		/// 创建客户档案服务.Misc.供应来源
		/// </summary>
		/// <value></value>
		public System.String SupplySource
		{
			get
			{
				return this.supplySource;
			}
			set
			{
				supplySource = value;
			}
		}
		/// <summary>
		/// 联系对象	
		/// 创建客户档案服务.Misc.联系对象
		/// </summary>
		/// <value></value>
		public System.String DefaultContact
		{
			get
			{
				return this.defaultContact;
			}
			set
			{
				defaultContact = value;
			}
		}
		/// <summary>
		/// 价目表编码	
		/// 创建客户档案服务.Misc.价目表编码
		/// </summary>
		/// <value></value>
		public System.String PriceListCode
		{
			get
			{
				return this.priceListCode;
			}
			set
			{
				priceListCode = value;
			}
		}
		/// <summary>
		/// 存储地点	
		/// 创建客户档案服务.Misc.存储地点
		/// </summary>
		/// <value></value>
		public System.String WhCode
		{
			get
			{
				return this.whCode;
			}
			set
			{
				whCode = value;
			}
		}
		/// <summary>
		/// 纳税人识别号	
		/// 创建客户档案服务.Misc.纳税人识别号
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
		/// 是否下发	
		/// 创建客户档案服务.Misc.是否下发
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
		/// 工商注册码	
		/// 创建客户档案服务.Misc.工商注册码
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
		/// 客户位置集合	
		/// 创建客户档案服务.Misc.客户位置集合
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> Lines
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
		/// 创建客户档案服务.Misc.价格含税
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
