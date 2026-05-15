





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建料品档案服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateItemMaster
	{
	    #region Fields
		private System.String code;
		private System.String mainItemCategory;
		private System.String name;
		private System.String sPECS;
		private System.String code1;
		private System.String inventoryUOM;
		private System.String isEffective;
		private System.String disableDate;
		private System.String effectiveDate;
		private System.String description;
		private System.String status;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String itemFormAttribute;
		private System.String isSendObj;
		private System.String assetCategory;
		private System.String costCategory;
		private System.String creditCategory;
		private System.String mRPCategory;
		private System.String priceCategory;
		private System.String productionCategory;
		private System.String purchaseCategory;
		private System.String saleCategory;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateItemMaster()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 料品编号	
		/// 创建料品档案服务.Misc.料品编号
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
		/// 主分类编码	
		/// 创建料品档案服务.Misc.主分类编码
		/// </summary>
		/// <value></value>
		public System.String MainItemCategory
		{
			get
			{
				return this.mainItemCategory;
			}
			set
			{
				mainItemCategory = value;
			}
		}
		/// <summary>
		/// 料品名称	
		/// 创建料品档案服务.Misc.料品名称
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
		/// 规格型号	
		/// 创建料品档案服务.Misc.规格型号
		/// </summary>
		/// <value></value>
		public System.String SPECS
		{
			get
			{
				return this.sPECS;
			}
			set
			{
				sPECS = value;
			}
		}
		/// <summary>
		/// 参考料号	
		/// 创建料品档案服务.Misc.参考料号
		/// </summary>
		/// <value></value>
		public System.String Code1
		{
			get
			{
				return this.code1;
			}
			set
			{
				code1 = value;
			}
		}
		/// <summary>
		/// 基本单位编码	
		/// 创建料品档案服务.Misc.基本单位编码
		/// </summary>
		/// <value></value>
		public System.String InventoryUOM
		{
			get
			{
				return this.inventoryUOM;
			}
			set
			{
				inventoryUOM = value;
			}
		}
		/// <summary>
		/// 生效	
		/// 创建料品档案服务.Misc.生效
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
		/// 失效日期	
		/// 创建料品档案服务.Misc.失效日期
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
		/// 生效日期	
		/// 创建料品档案服务.Misc.生效日期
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
		/// 描述	
		/// 创建料品档案服务.Misc.描述
		/// </summary>
		/// <value></value>
		public System.String Description
		{
			get
			{
				return this.description;
			}
			set
			{
				description = value;
			}
		}
		/// <summary>
		/// 状态	
		/// 创建料品档案服务.Misc.状态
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
		/// SrcID	
		/// 创建料品档案服务.Misc.SrcID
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
		/// 创建料品档案服务.Misc.实体扩展字段集合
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
		/// 料品形态属性	
		/// 创建料品档案服务.Misc.料品形态属性
		/// </summary>
		/// <value></value>
		public System.String ItemFormAttribute
		{
			get
			{
				return this.itemFormAttribute;
			}
			set
			{
				itemFormAttribute = value;
			}
		}
		/// <summary>
		/// 是否下发	
		/// 创建料品档案服务.Misc.是否下发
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
		/// 财务分类编码	
		/// 创建料品档案服务.Misc.财务分类编码
		/// </summary>
		/// <value></value>
		public System.String AssetCategory
		{
			get
			{
				return this.assetCategory;
			}
			set
			{
				assetCategory = value;
			}
		}
		/// <summary>
		/// 成本分类编码	
		/// 创建料品档案服务.Misc.成本分类编码
		/// </summary>
		/// <value></value>
		public System.String CostCategory
		{
			get
			{
				return this.costCategory;
			}
			set
			{
				costCategory = value;
			}
		}
		/// <summary>
		/// 信用分类编码	
		/// 创建料品档案服务.Misc.信用分类编码
		/// </summary>
		/// <value></value>
		public System.String CreditCategory
		{
			get
			{
				return this.creditCategory;
			}
			set
			{
				creditCategory = value;
			}
		}
		/// <summary>
		/// MRP分类编码	
		/// 创建料品档案服务.Misc.MRP分类编码
		/// </summary>
		/// <value></value>
		public System.String MRPCategory
		{
			get
			{
				return this.mRPCategory;
			}
			set
			{
				mRPCategory = value;
			}
		}
		/// <summary>
		/// 价格分类编码	
		/// 创建料品档案服务.Misc.价格分类编码
		/// </summary>
		/// <value></value>
		public System.String PriceCategory
		{
			get
			{
				return this.priceCategory;
			}
			set
			{
				priceCategory = value;
			}
		}
		/// <summary>
		/// 生产分类编码	
		/// 创建料品档案服务.Misc.生产分类编码
		/// </summary>
		/// <value></value>
		public System.String ProductionCategory
		{
			get
			{
				return this.productionCategory;
			}
			set
			{
				productionCategory = value;
			}
		}
		/// <summary>
		/// 采购分类编码	
		/// 创建料品档案服务.Misc.采购分类编码
		/// </summary>
		/// <value></value>
		public System.String PurchaseCategory
		{
			get
			{
				return this.purchaseCategory;
			}
			set
			{
				purchaseCategory = value;
			}
		}
		/// <summary>
		/// 销售分类编码	
		/// 创建料品档案服务.Misc.销售分类编码
		/// </summary>
		/// <value></value>
		public System.String SaleCategory
		{
			get
			{
				return this.saleCategory;
			}
			set
			{
				saleCategory = value;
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
