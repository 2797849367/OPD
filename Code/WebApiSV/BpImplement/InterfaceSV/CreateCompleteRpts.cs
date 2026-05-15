





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建完工报告服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateCompleteRpts
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String businessDate;
		private System.String handleDeptCode;
		private System.String handlePersonCode;
		private System.String memo;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String status;
		private System.String docNo;
		private System.String mO;
		private System.String lotCode;
		private System.String completeDate;
		private System.String completeQty;
		private System.String whCode;
		private System.String binCode;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateCompleteRpts()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 创建完工报告服务.Misc.单据类型编码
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
		/// 单据日期	
		/// 创建完工报告服务.Misc.单据日期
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
		/// 入库部门编码	
		/// 创建完工报告服务.Misc.入库部门编码
		/// </summary>
		/// <value></value>
		public System.String HandleDeptCode
		{
			get
			{
				return this.handleDeptCode;
			}
			set
			{
				handleDeptCode = value;
			}
		}
		/// <summary>
		/// 入库人编码	
		/// 创建完工报告服务.Misc.入库人编码
		/// </summary>
		/// <value></value>
		public System.String HandlePersonCode
		{
			get
			{
				return this.handlePersonCode;
			}
			set
			{
				handlePersonCode = value;
			}
		}
		/// <summary>
		/// 备注	
		/// 创建完工报告服务.Misc.备注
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
		/// 创建完工报告服务.Misc.SrcID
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
		/// 创建完工报告服务.Misc.实体扩展字段集合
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
		/// 创建完工报告服务.Misc.状态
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
		/// 单号	
		/// 创建完工报告服务.Misc.单号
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
		/// 生产订单号	
		/// 创建完工报告服务.Misc.生产订单号
		/// </summary>
		/// <value></value>
		public System.String MO
		{
			get
			{
				return this.mO;
			}
			set
			{
				mO = value;
			}
		}
		/// <summary>
		/// 批号	
		/// 创建完工报告服务.Misc.批号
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
		/// 完工日期	
		/// 创建完工报告服务.Misc.完工日期
		/// </summary>
		/// <value></value>
		public System.String CompleteDate
		{
			get
			{
				return this.completeDate;
			}
			set
			{
				completeDate = value;
			}
		}
		/// <summary>
		/// 完工数量	
		/// 创建完工报告服务.Misc.完工数量
		/// </summary>
		/// <value></value>
		public System.String CompleteQty
		{
			get
			{
				return this.completeQty;
			}
			set
			{
				completeQty = value;
			}
		}
		/// <summary>
		/// 存储地点编码	
		/// 创建完工报告服务.Misc.存储地点编码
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
		/// 库位编码	
		/// 创建完工报告服务.Misc.库位编码
		/// </summary>
		/// <value></value>
		public System.String BinCode
		{
			get
			{
				return this.binCode;
			}
			set
			{
				binCode = value;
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
