





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 单据状态回传服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class DocRetFromMRP
	{
	    #region Fields
		private System.String docClass;
		private System.String docNo;
		private System.String approvalStatus;
		private System.String approvalMsg;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String approvedBy;
		private System.String approvedOn;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public DocRetFromMRP()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据种类	
		/// 单据状态回传服务.Misc.单据种类
		/// </summary>
		/// <value></value>
		public System.String DocClass
		{
			get
			{
				return this.docClass;
			}
			set
			{
				docClass = value;
			}
		}
		/// <summary>
		/// 单号	
		/// 单据状态回传服务.Misc.单号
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
		/// 审核状态	
		/// 单据状态回传服务.Misc.审核状态
		/// </summary>
		/// <value></value>
		public System.String ApprovalStatus
		{
			get
			{
				return this.approvalStatus;
			}
			set
			{
				approvalStatus = value;
			}
		}
		/// <summary>
		/// 审核信息	
		/// 单据状态回传服务.Misc.审核信息
		/// </summary>
		/// <value></value>
		public System.String ApprovalMsg
		{
			get
			{
				return this.approvalMsg;
			}
			set
			{
				approvalMsg = value;
			}
		}
		/// <summary>
		/// SrcID	
		/// 单据状态回传服务.Misc.SrcID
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
		/// 单据状态回传服务.Misc.实体扩展字段集合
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
		/// 审核人	
		/// 单据状态回传服务.Misc.审核人
		/// </summary>
		/// <value></value>
		public System.String ApprovedBy
		{
			get
			{
				return this.approvedBy;
			}
			set
			{
				approvedBy = value;
			}
		}
		/// <summary>
		/// 审核日期	
		/// 单据状态回传服务.Misc.审核日期
		/// </summary>
		/// <value></value>
		public System.String ApprovedOn
		{
			get
			{
				return this.approvedOn;
			}
			set
			{
				approvedOn = value;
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
