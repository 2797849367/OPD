





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增收款单服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateRecBillHead
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String businessDate;
		private System.String status;
		private System.String receiver;
		private System.String rC;
		private System.String recObjType;
		private System.String cust;
		private System.String supp;
		private System.String dept;
		private System.String transactor;
		private System.String memo;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> lines;
		private System.String postPeriod;
		private System.String suppSite;
		private System.String custSite;
		private System.String recDate;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateRecBillHead()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增收款单服务.Misc.单据类型编码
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
		/// 新增收款单服务.Misc.单号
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
		/// 新增收款单服务.Misc.单据日期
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
		/// 状态	
		/// 新增收款单服务.Misc.状态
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
		/// 收款员	
		/// 新增收款单服务.Misc.收款员
		/// </summary>
		/// <value></value>
		public System.String Receiver
		{
			get
			{
				return this.receiver;
			}
			set
			{
				receiver = value;
			}
		}
		/// <summary>
		/// 收款币种	
		/// 新增收款单服务.Misc.收款币种
		/// </summary>
		/// <value></value>
		public System.String RC
		{
			get
			{
				return this.rC;
			}
			set
			{
				rC = value;
			}
		}
		/// <summary>
		/// 收款对象【客户 0,供应商 1】	
		/// 新增收款单服务.Misc.收款对象【客户 0,供应商 1】
		/// </summary>
		/// <value></value>
		public System.String RecObjType
		{
			get
			{
				return this.recObjType;
			}
			set
			{
				recObjType = value;
			}
		}
		/// <summary>
		/// 客户	
		/// 新增收款单服务.Misc.客户
		/// </summary>
		/// <value></value>
		public System.String Cust
		{
			get
			{
				return this.cust;
			}
			set
			{
				cust = value;
			}
		}
		/// <summary>
		/// 供应商	
		/// 新增收款单服务.Misc.供应商
		/// </summary>
		/// <value></value>
		public System.String Supp
		{
			get
			{
				return this.supp;
			}
			set
			{
				supp = value;
			}
		}
		/// <summary>
		/// 部门	
		/// 新增收款单服务.Misc.部门
		/// </summary>
		/// <value></value>
		public System.String Dept
		{
			get
			{
				return this.dept;
			}
			set
			{
				dept = value;
			}
		}
		/// <summary>
		/// 业务员	
		/// 新增收款单服务.Misc.业务员
		/// </summary>
		/// <value></value>
		public System.String Transactor
		{
			get
			{
				return this.transactor;
			}
			set
			{
				transactor = value;
			}
		}
		/// <summary>
		/// 备注	
		/// 新增收款单服务.Misc.备注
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
		/// 新增收款单服务.Misc.SrcID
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
		/// 新增收款单服务.Misc.实体扩展字段集合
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
		/// 收款单表行	
		/// 新增收款单服务.Misc.收款单表行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> Lines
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
		/// 记账期间	
		/// 新增收款单服务.Misc.记账期间
		/// </summary>
		/// <value></value>
		public System.String PostPeriod
		{
			get
			{
				return this.postPeriod;
			}
			set
			{
				postPeriod = value;
			}
		}
		/// <summary>
		/// 供应商位置	
		/// 新增收款单服务.Misc.供应商位置
		/// </summary>
		/// <value></value>
		public System.String SuppSite
		{
			get
			{
				return this.suppSite;
			}
			set
			{
				suppSite = value;
			}
		}
		/// <summary>
		/// 客户位置	
		/// 新增收款单服务.Misc.客户位置
		/// </summary>
		/// <value></value>
		public System.String CustSite
		{
			get
			{
				return this.custSite;
			}
			set
			{
				custSite = value;
			}
		}
		/// <summary>
		/// 收款日期	
		/// 新增收款单服务.Misc.收款日期
		/// </summary>
		/// <value></value>
		public System.String RecDate
		{
			get
			{
				return this.recDate;
			}
			set
			{
				recDate = value;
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
