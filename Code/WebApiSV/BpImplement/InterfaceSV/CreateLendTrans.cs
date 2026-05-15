





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建库存借出单服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateLendTrans
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String status;
		private System.String businessDate;
		private System.String lendObject;
		private System.String handlePsn;
		private System.String whMan;
		private System.String memo;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.LendLineMDOTData> lines;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateLendTrans()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 创建库存借出单服务.Misc.单据类型编码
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
		/// 创建库存借出单服务.Misc.单号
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
		/// 创建库存借出单服务.Misc.状态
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
		/// 创建库存借出单服务.Misc.单据日期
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
		/// 借出对象	
		/// 创建库存借出单服务.Misc.借出对象
		/// </summary>
		/// <value></value>
		public System.String LendObject
		{
			get
			{
				return this.lendObject;
			}
			set
			{
				lendObject = value;
			}
		}
		/// <summary>
		/// 经手人	
		/// 创建库存借出单服务.Misc.经手人
		/// </summary>
		/// <value></value>
		public System.String HandlePsn
		{
			get
			{
				return this.handlePsn;
			}
			set
			{
				handlePsn = value;
			}
		}
		/// <summary>
		/// 库管员	
		/// 创建库存借出单服务.Misc.库管员
		/// </summary>
		/// <value></value>
		public System.String WhMan
		{
			get
			{
				return this.whMan;
			}
			set
			{
				whMan = value;
			}
		}
		/// <summary>
		/// 备注	
		/// 创建库存借出单服务.Misc.备注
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
		/// 创建库存借出单服务.Misc.SrcID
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
		/// 创建库存借出单服务.Misc.实体扩展字段集合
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
		/// 库存借出单行数据	
		/// 创建库存借出单服务.Misc.库存借出单行数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.LendLineMDOTData> Lines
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
