





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 修改集值集定义服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class UpdateDefineValue
	{
	    #region Fields
		private System.String code;
		private System.String name;
		private System.String validateType;
		private System.String isEffective;
		private System.String effectiveDate;
		private System.String disableDate;
		private System.String srcID;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> lines;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public UpdateDefineValue()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 编码	
		/// 修改集值集定义服务.Misc.编码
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
		/// 名称	
		/// 修改集值集定义服务.Misc.名称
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
		/// 类型	
		/// 修改集值集定义服务.Misc.类型
		/// </summary>
		/// <value></value>
		public System.String ValidateType
		{
			get
			{
				return this.validateType;
			}
			set
			{
				validateType = value;
			}
		}
		/// <summary>
		/// 生效	
		/// 修改集值集定义服务.Misc.生效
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
		/// 修改集值集定义服务.Misc.生效日期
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
		/// 修改集值集定义服务.Misc.失效日期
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
		/// SrcID	
		/// 修改集值集定义服务.Misc.SrcID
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
		/// 值集值定义行数据	
		/// 修改集值集定义服务.Misc.值集值定义行数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> Lines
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
