





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增杂发单服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateMiscShip
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String businessDate;
		private System.String memo;
		private System.String srcDocType;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String srcID;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.MiscShipLDTOData> lines;
		private System.String status;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateMiscShip()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增杂发单服务.Misc.单据类型编码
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
		/// 新增杂发单服务.Misc.单号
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
		/// 新增杂发单服务.Misc.单据日期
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
		/// 备注	
		/// 新增杂发单服务.Misc.备注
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
		/// 来源单据类型	
		/// 新增杂发单服务.Misc.来源单据类型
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
		/// 实体扩展字段集合	
		/// 新增杂发单服务.Misc.实体扩展字段集合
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
		/// 新增杂发单服务.Misc.SrcID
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
		/// 杂发单行	
		/// 新增杂发单服务.Misc.杂发单行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.MiscShipLDTOData> Lines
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
		/// 状态	
		/// 新增杂发单服务.Misc.状态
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
