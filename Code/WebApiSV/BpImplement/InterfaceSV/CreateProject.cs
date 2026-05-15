





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建项目档案服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateProject
	{
	    #region Fields
		private System.String code;
		private System.String name;
		private System.String projextMaster;
		private System.String department;
		private System.String customer;
		private System.String projectType;
		private System.String startDate;
		private System.String endDate;
		private System.String isEffective;
		private System.String effectiveDate;
		private System.String disableDate;
		private System.String currency;
		private System.String description;
		private System.String status;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String costORG;
		private System.String isAccepted;
		private System.String acceptDate;
		private System.String accepter;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateProject()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 项目编号	
		/// 创建项目档案服务.Misc.项目编号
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
		/// 项目名称	
		/// 创建项目档案服务.Misc.项目名称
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
		/// 项目经理编号	
		/// 创建项目档案服务.Misc.项目经理编号
		/// </summary>
		/// <value></value>
		public System.String ProjextMaster
		{
			get
			{
				return this.projextMaster;
			}
			set
			{
				projextMaster = value;
			}
		}
		/// <summary>
		/// 负责部门编号	
		/// 创建项目档案服务.Misc.负责部门编号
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
		/// 客户编号	
		/// 创建项目档案服务.Misc.客户编号
		/// </summary>
		/// <value></value>
		public System.String Customer
		{
			get
			{
				return this.customer;
			}
			set
			{
				customer = value;
			}
		}
		/// <summary>
		/// 项目分类	
		/// 创建项目档案服务.Misc.项目分类
		/// </summary>
		/// <value></value>
		public System.String ProjectType
		{
			get
			{
				return this.projectType;
			}
			set
			{
				projectType = value;
			}
		}
		/// <summary>
		/// 计划开始日期	
		/// 创建项目档案服务.Misc.计划开始日期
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
		/// 计划结束日期	
		/// 创建项目档案服务.Misc.计划结束日期
		/// </summary>
		/// <value></value>
		public System.String EndDate
		{
			get
			{
				return this.endDate;
			}
			set
			{
				endDate = value;
			}
		}
		/// <summary>
		/// 生效	
		/// 创建项目档案服务.Misc.生效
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
		/// 生效日期	
		/// 创建项目档案服务.Misc.生效日期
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
		/// 失效日期	
		/// 创建项目档案服务.Misc.失效日期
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
		/// 币种	
		/// 创建项目档案服务.Misc.币种
		/// </summary>
		/// <value></value>
		public System.String Currency
		{
			get
			{
				return this.currency;
			}
			set
			{
				currency = value;
			}
		}
		/// <summary>
		/// 描述	
		/// 创建项目档案服务.Misc.描述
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
		/// 创建项目档案服务.Misc.状态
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
		/// 创建项目档案服务.Misc.SrcID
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
		/// 创建项目档案服务.Misc.实体扩展字段集合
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
		/// 成本组织	
		/// 创建项目档案服务.Misc.成本组织
		/// </summary>
		/// <value></value>
		public System.String CostORG
		{
			get
			{
				return this.costORG;
			}
			set
			{
				costORG = value;
			}
		}
		/// <summary>
		/// 验收	
		/// 创建项目档案服务.Misc.验收
		/// </summary>
		/// <value></value>
		public System.String IsAccepted
		{
			get
			{
				return this.isAccepted;
			}
			set
			{
				isAccepted = value;
			}
		}
		/// <summary>
		/// 验收日期	
		/// 创建项目档案服务.Misc.验收日期
		/// </summary>
		/// <value></value>
		public System.String AcceptDate
		{
			get
			{
				return this.acceptDate;
			}
			set
			{
				acceptDate = value;
			}
		}
		/// <summary>
		/// 验收人	
		/// 创建项目档案服务.Misc.验收人
		/// </summary>
		/// <value></value>
		public System.String Accepter
		{
			get
			{
				return this.accepter;
			}
			set
			{
				accepter = value;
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
