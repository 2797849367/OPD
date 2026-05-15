





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增请购单服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreatePR
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String businessDate;
		private System.String tCCode;
		private System.String purOperCode;
		private System.String purDeptCode;
		private System.String srcDocType;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.PRLineMDTOData> lines;
		private System.String memo;
		private System.String srcID;
		private System.String status;
		private System.String docNo;
		private System.String aCCode;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreatePR()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增请购单服务.Misc.单据类型编码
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
		/// 新增请购单服务.Misc.单据日期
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
		/// 交易币编码	
		/// 新增请购单服务.Misc.交易币编码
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
		/// 需求人员编码	
		/// 新增请购单服务.Misc.需求人员编码
		/// </summary>
		/// <value></value>
		public System.String PurOperCode
		{
			get
			{
				return this.purOperCode;
			}
			set
			{
				purOperCode = value;
			}
		}
		/// <summary>
		/// 需求部门编码	
		/// 新增请购单服务.Misc.需求部门编码
		/// </summary>
		/// <value></value>
		public System.String PurDeptCode
		{
			get
			{
				return this.purDeptCode;
			}
			set
			{
				purDeptCode = value;
			}
		}
		/// <summary>
		/// 来源类别	
		/// 新增请购单服务.Misc.来源类别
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
		/// 请购单行	
		/// 新增请购单服务.Misc.请购单行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.PRLineMDTOData> Lines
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
		/// 备注	
		/// 新增请购单服务.Misc.备注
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
		/// 新增请购单服务.Misc.SrcID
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
		/// 状态	
		/// 新增请购单服务.Misc.状态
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
		/// 新增请购单服务.Misc.单号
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
		/// 核币编码	
		/// 新增请购单服务.Misc.核币编码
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
		/// 实体扩展字段集合	
		/// 新增请购单服务.Misc.实体扩展字段集合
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
