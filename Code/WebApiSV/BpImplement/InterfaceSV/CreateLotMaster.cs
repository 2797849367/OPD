





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建批号主档服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateLotMaster
	{
	    #region Fields
		private System.String usingOrg;
		private System.String itemCode;
		private System.String lotCode;
		private System.String lotCodingRule;
		private System.String wHCode;
		private System.String supplierCode;
		private System.String validDate;
		private System.String effectiveDatetime;
		private System.String invalidTime;
		private System.String customerCode;
		private System.String description;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String srcID;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateLotMaster()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 使用组织	
		/// 创建批号主档服务.Misc.使用组织
		/// </summary>
		/// <value></value>
		public System.String UsingOrg
		{
			get
			{
				return this.usingOrg;
			}
			set
			{
				usingOrg = value;
			}
		}
		/// <summary>
		/// 料号	
		/// 创建批号主档服务.Misc.料号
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
		/// 批号	
		/// 创建批号主档服务.Misc.批号
		/// </summary>
		/// <value></value>
		public System.String LotCode
		{
			get
			{
				return this.lotCode;
			}
			set
			{
				lotCode = value;
			}
		}
		/// <summary>
		/// 编码原则	
		/// 创建批号主档服务.Misc.编码原则
		/// </summary>
		/// <value></value>
		public System.String LotCodingRule
		{
			get
			{
				return this.lotCodingRule;
			}
			set
			{
				lotCodingRule = value;
			}
		}
		/// <summary>
		/// 存储地点编码	
		/// 创建批号主档服务.Misc.存储地点编码
		/// </summary>
		/// <value></value>
		public System.String WHCode
		{
			get
			{
				return this.wHCode;
			}
			set
			{
				wHCode = value;
			}
		}
		/// <summary>
		/// 供应商编码	
		/// 创建批号主档服务.Misc.供应商编码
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
		/// 有效期天数	
		/// 创建批号主档服务.Misc.有效期天数
		/// </summary>
		/// <value></value>
		public System.String ValidDate
		{
			get
			{
				return this.validDate;
			}
			set
			{
				validDate = value;
			}
		}
		/// <summary>
		/// 生效日期	
		/// 创建批号主档服务.Misc.生效日期
		/// </summary>
		/// <value></value>
		public System.String EffectiveDatetime
		{
			get
			{
				return this.effectiveDatetime;
			}
			set
			{
				effectiveDatetime = value;
			}
		}
		/// <summary>
		/// 失效日期	
		/// 创建批号主档服务.Misc.失效日期
		/// </summary>
		/// <value></value>
		public System.String InvalidTime
		{
			get
			{
				return this.invalidTime;
			}
			set
			{
				invalidTime = value;
			}
		}
		/// <summary>
		/// 客户编码	
		/// 创建批号主档服务.Misc.客户编码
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
		/// 描述	
		/// 创建批号主档服务.Misc.描述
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
		/// 实体扩展字段数据集合	
		/// 创建批号主档服务.Misc.实体扩展字段数据集合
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
		/// 创建批号主档服务.Misc.SrcID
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
