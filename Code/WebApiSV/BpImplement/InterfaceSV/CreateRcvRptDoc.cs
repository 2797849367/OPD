





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建入库单服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateRcvRptDoc
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String status;
		private System.String businessDate;
		private System.String direction;
		private System.String rcvDep;
		private System.String rcvPerson;
		private System.String actualRcvTime;
		private System.String memo;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvRptDocLineMDOTData> lines;
		private System.String srcDocType;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateRcvRptDoc()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 创建入库单服务.Misc.单据类型编码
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
		/// 创建入库单服务.Misc.单号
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
		/// 创建入库单服务.Misc.状态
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
		/// 创建入库单服务.Misc.单据日期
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
		/// 收发类型	
		/// 创建入库单服务.Misc.收发类型
		/// </summary>
		/// <value></value>
		public System.String Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				direction = value;
			}
		}
		/// <summary>
		/// 入库部门	
		/// 创建入库单服务.Misc.入库部门
		/// </summary>
		/// <value></value>
		public System.String RcvDep
		{
			get
			{
				return this.rcvDep;
			}
			set
			{
				rcvDep = value;
			}
		}
		/// <summary>
		/// 入库人	
		/// 创建入库单服务.Misc.入库人
		/// </summary>
		/// <value></value>
		public System.String RcvPerson
		{
			get
			{
				return this.rcvPerson;
			}
			set
			{
				rcvPerson = value;
			}
		}
		/// <summary>
		/// 入库时间	
		/// 创建入库单服务.Misc.入库时间
		/// </summary>
		/// <value></value>
		public System.String ActualRcvTime
		{
			get
			{
				return this.actualRcvTime;
			}
			set
			{
				actualRcvTime = value;
			}
		}
		/// <summary>
		/// 备注	
		/// 创建入库单服务.Misc.备注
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
		/// 创建入库单服务.Misc.SrcID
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
		/// 创建入库单服务.Misc.实体扩展字段集合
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
		/// 入库单单行数据	
		/// 创建入库单服务.Misc.入库单单行数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvRptDocLineMDOTData> Lines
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
		/// 来源类别	
		/// 创建入库单服务.Misc.来源类别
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
