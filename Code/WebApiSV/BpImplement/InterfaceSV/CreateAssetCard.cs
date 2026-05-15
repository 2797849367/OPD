





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增资产卡片服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateAssetCard
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String status;
		private System.String businessDate;
		private System.String startDate;
		private System.String assetCategoryCode;
		private System.String auditDeptCode;
		private System.String ownerDeptCode;
		private System.String ownerCode;
		private System.String qty;
		private System.String uOMCode;
		private System.String createDate;
		private System.String costWithoutTax;
		private System.String salvageType;
		private System.String salvageRatio;
		private System.String isDepreciate;
		private System.String depreciationMethod;
		private System.String useState;
		private System.String usedLifeYear;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String ownerOrgCode;
		private System.String dpBookCode;
		private System.String accumulateImpairment;
		private System.String assetLocation;
		private System.String usedLifePeriod;
		private System.String accumulateUsedPeriods;
		private System.String accumulateDepreciatedPeriods;
		private System.String itemCode;
		private System.String assetName;
		private System.String assetDescription;
		private System.String project;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateAssetCard()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增资产卡片服务.Misc.单据类型编码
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
		/// 新增资产卡片服务.Misc.单号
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
		/// 状态	
		/// 新增资产卡片服务.Misc.状态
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
		/// 单据日期	
		/// 新增资产卡片服务.Misc.单据日期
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
		/// 启用日期	
		/// 新增资产卡片服务.Misc.启用日期
		/// </summary>
		/// <value></value>
		public System.String StartDate
		{
			get
			{
				return this.startDate;
			}
			set
			{
				startDate = value;
			}
		}
		/// <summary>
		/// 资产类别编码	
		/// 新增资产卡片服务.Misc.资产类别编码
		/// </summary>
		/// <value></value>
		public System.String AssetCategoryCode
		{
			get
			{
				return this.assetCategoryCode;
			}
			set
			{
				assetCategoryCode = value;
			}
		}
		/// <summary>
		/// 资产核算部门编码	
		/// 新增资产卡片服务.Misc.资产核算部门编码
		/// </summary>
		/// <value></value>
		public System.String AuditDeptCode
		{
			get
			{
				return this.auditDeptCode;
			}
			set
			{
				auditDeptCode = value;
			}
		}
		/// <summary>
		/// 资产管理部门编码	
		/// 新增资产卡片服务.Misc.资产管理部门编码
		/// </summary>
		/// <value></value>
		public System.String OwnerDeptCode
		{
			get
			{
				return this.ownerDeptCode;
			}
			set
			{
				ownerDeptCode = value;
			}
		}
		/// <summary>
		/// 资产管理部门负责人编码	
		/// 新增资产卡片服务.Misc.资产管理部门负责人编码
		/// </summary>
		/// <value></value>
		public System.String OwnerCode
		{
			get
			{
				return this.ownerCode;
			}
			set
			{
				ownerCode = value;
			}
		}
		/// <summary>
		/// 资产数量	
		/// 新增资产卡片服务.Misc.资产数量
		/// </summary>
		/// <value></value>
		public System.String Qty
		{
			get
			{
				return this.qty;
			}
			set
			{
				qty = value;
			}
		}
		/// <summary>
		/// 单位编码	
		/// 新增资产卡片服务.Misc.单位编码
		/// </summary>
		/// <value></value>
		public System.String UOMCode
		{
			get
			{
				return this.uOMCode;
			}
			set
			{
				uOMCode = value;
			}
		}
		/// <summary>
		/// 建账日期	
		/// 新增资产卡片服务.Misc.建账日期
		/// </summary>
		/// <value></value>
		public System.String CreateDate
		{
			get
			{
				return this.createDate;
			}
			set
			{
				createDate = value;
			}
		}
		/// <summary>
		/// 未税成本	
		/// 新增资产卡片服务.Misc.未税成本
		/// </summary>
		/// <value></value>
		public System.String CostWithoutTax
		{
			get
			{
				return this.costWithoutTax;
			}
			set
			{
				costWithoutTax = value;
			}
		}
		/// <summary>
		/// 残值类型	
		/// 新增资产卡片服务.Misc.残值类型
		/// </summary>
		/// <value></value>
		public System.String SalvageType
		{
			get
			{
				return this.salvageType;
			}
			set
			{
				salvageType = value;
			}
		}
		/// <summary>
		/// 残值率	
		/// 新增资产卡片服务.Misc.残值率
		/// </summary>
		/// <value></value>
		public System.String SalvageRatio
		{
			get
			{
				return this.salvageRatio;
			}
			set
			{
				salvageRatio = value;
			}
		}
		/// <summary>
		/// 计提折旧	
		/// 新增资产卡片服务.Misc.计提折旧
		/// </summary>
		/// <value></value>
		public System.String IsDepreciate
		{
			get
			{
				return this.isDepreciate;
			}
			set
			{
				isDepreciate = value;
			}
		}
		/// <summary>
		/// 折旧方法	
		/// 新增资产卡片服务.Misc.折旧方法
		/// </summary>
		/// <value></value>
		public System.String DepreciationMethod
		{
			get
			{
				return this.depreciationMethod;
			}
			set
			{
				depreciationMethod = value;
			}
		}
		/// <summary>
		/// 使用状况	
		/// 新增资产卡片服务.Misc.使用状况
		/// </summary>
		/// <value></value>
		public System.String UseState
		{
			get
			{
				return this.useState;
			}
			set
			{
				useState = value;
			}
		}
		/// <summary>
		/// 使用年限	
		/// 新增资产卡片服务.Misc.使用年限
		/// </summary>
		/// <value></value>
		public System.String UsedLifeYear
		{
			get
			{
				return this.usedLifeYear;
			}
			set
			{
				usedLifeYear = value;
			}
		}
		/// <summary>
		/// SrcID	
		/// 新增资产卡片服务.Misc.SrcID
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
		/// 实体扩展字段数据集合	
		/// 新增资产卡片服务.Misc.实体扩展字段数据集合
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
		/// 货主组织编码	
		/// 新增资产卡片服务.Misc.货主组织编码
		/// </summary>
		/// <value></value>
		public System.String OwnerOrgCode
		{
			get
			{
				return this.ownerOrgCode;
			}
			set
			{
				ownerOrgCode = value;
			}
		}
		/// <summary>
		/// 折旧账簿编码	
		/// 新增资产卡片服务.Misc.折旧账簿编码
		/// </summary>
		/// <value></value>
		public System.String DpBookCode
		{
			get
			{
				return this.dpBookCode;
			}
			set
			{
				dpBookCode = value;
			}
		}
		/// <summary>
		/// 累计减值准备	
		/// 新增资产卡片服务.Misc.累计减值准备
		/// </summary>
		/// <value></value>
		public System.String AccumulateImpairment
		{
			get
			{
				return this.accumulateImpairment;
			}
			set
			{
				accumulateImpairment = value;
			}
		}
		/// <summary>
		/// 资产位置	
		/// 新增资产卡片服务.Misc.资产位置
		/// </summary>
		/// <value></value>
		public System.String AssetLocation
		{
			get
			{
				return this.assetLocation;
			}
			set
			{
				assetLocation = value;
			}
		}
		/// <summary>
		/// 使用期间数	
		/// 新增资产卡片服务.Misc.使用期间数
		/// </summary>
		/// <value></value>
		public System.String UsedLifePeriod
		{
			get
			{
				return this.usedLifePeriod;
			}
			set
			{
				usedLifePeriod = value;
			}
		}
		/// <summary>
		/// 累计使用期间数	
		/// 新增资产卡片服务.Misc.累计使用期间数
		/// </summary>
		/// <value></value>
		public System.String AccumulateUsedPeriods
		{
			get
			{
				return this.accumulateUsedPeriods;
			}
			set
			{
				accumulateUsedPeriods = value;
			}
		}
		/// <summary>
		/// 累计折旧期间数	
		/// 新增资产卡片服务.Misc.累计折旧期间数
		/// </summary>
		/// <value></value>
		public System.String AccumulateDepreciatedPeriods
		{
			get
			{
				return this.accumulateDepreciatedPeriods;
			}
			set
			{
				accumulateDepreciatedPeriods = value;
			}
		}
		/// <summary>
		/// 资产编号	
		/// 新增资产卡片服务.Misc.资产编号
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
		/// 资产名称	
		/// 新增资产卡片服务.Misc.资产名称
		/// </summary>
		/// <value></value>
		public System.String AssetName
		{
			get
			{
				return this.assetName;
			}
			set
			{
				assetName = value;
			}
		}
		/// <summary>
		/// 资产描述	
		/// 新增资产卡片服务.Misc.资产描述
		/// </summary>
		/// <value></value>
		public System.String AssetDescription
		{
			get
			{
				return this.assetDescription;
			}
			set
			{
				assetDescription = value;
			}
		}
		/// <summary>
		/// 项目	
		/// 新增资产卡片服务.Misc.项目
		/// </summary>
		/// <value></value>
		public System.String Project
		{
			get
			{
				return this.project;
			}
			set
			{
				project = value;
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
