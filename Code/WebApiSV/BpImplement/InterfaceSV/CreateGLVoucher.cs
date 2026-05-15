





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增会计凭证服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateGLVoucher
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String voucherDisplayCode;
		private System.String createDate;
		private System.String status;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.GLVoucherLsMDOTData> lines;
		private System.String currency;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateGLVoucher()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增会计凭证服务.Misc.单据类型编码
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
		/// 凭证号	
		/// 新增会计凭证服务.Misc.凭证号
		/// </summary>
		/// <value></value>
		public System.String VoucherDisplayCode
		{
			get
			{
				return this.voucherDisplayCode;
			}
			set
			{
				voucherDisplayCode = value;
			}
		}
		/// <summary>
		/// 制单日期	
		/// 新增会计凭证服务.Misc.制单日期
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
		/// 状态	
		/// 新增会计凭证服务.Misc.状态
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
		/// 新增会计凭证服务.Misc.SrcID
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
		/// 新增会计凭证服务.Misc.实体扩展字段集合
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
		/// 凭证分录数据	
		/// 新增会计凭证服务.Misc.凭证分录数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.GLVoucherLsMDOTData> Lines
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
		/// 币种	
		/// 新增会计凭证服务.Misc.币种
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
