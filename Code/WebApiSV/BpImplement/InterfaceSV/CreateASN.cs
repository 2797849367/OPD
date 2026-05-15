





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 新增ASN订单服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateASN
	{
	    #region Fields
		private System.String docTypeCode;
		private System.String docNo;
		private System.String businessDate;
		private System.String status;
		private System.String supplierCode;
		private System.String memo;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.ASNLineMDTOData> lines;
		private System.String srcDocType;
		private System.String shipper;
		private System.String shipContact;
		private System.String shipDate;
		private System.String telNum;
		private System.String carNo;
		private System.String boxNo;
		private System.String planArriveDate;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateASN()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 单据类型编码	
		/// 新增ASN订单服务.Misc.单据类型编码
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
		/// 新增ASN订单服务.Misc.单号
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
		/// 新增ASN订单服务.Misc.单据日期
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
		/// 新增ASN订单服务.Misc.状态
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
		/// 供应商编码	
		/// 新增ASN订单服务.Misc.供应商编码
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
		/// 备注	
		/// 新增ASN订单服务.Misc.备注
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
		/// 新增ASN订单服务.Misc.SrcID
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
		/// 实体扩展字段数据集合	
		/// 新增ASN订单服务.Misc.实体扩展字段数据集合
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
		/// ASN订单行	
		/// 新增ASN订单服务.Misc.ASN订单行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ASNLineMDTOData> Lines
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
		/// 新增ASN订单服务.Misc.来源类别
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
		/// 承运人	
		/// 新增ASN订单服务.Misc.承运人
		/// </summary>
		/// <value></value>
		public System.String Shipper
		{
			get
			{
				return this.shipper;
			}
			set
			{
				shipper = value;
			}
		}
		/// <summary>
		/// 发货联系人	
		/// 新增ASN订单服务.Misc.发货联系人
		/// </summary>
		/// <value></value>
		public System.String ShipContact
		{
			get
			{
				return this.shipContact;
			}
			set
			{
				shipContact = value;
			}
		}
		/// <summary>
		/// 发货日期	
		/// 新增ASN订单服务.Misc.发货日期
		/// </summary>
		/// <value></value>
		public System.String ShipDate
		{
			get
			{
				return this.shipDate;
			}
			set
			{
				shipDate = value;
			}
		}
		/// <summary>
		/// 电话	
		/// 新增ASN订单服务.Misc.电话
		/// </summary>
		/// <value></value>
		public System.String TelNum
		{
			get
			{
				return this.telNum;
			}
			set
			{
				telNum = value;
			}
		}
		/// <summary>
		/// 车牌号码	
		/// 新增ASN订单服务.Misc.车牌号码
		/// </summary>
		/// <value></value>
		public System.String CarNo
		{
			get
			{
				return this.carNo;
			}
			set
			{
				carNo = value;
			}
		}
		/// <summary>
		/// 集装箱号	
		/// 新增ASN订单服务.Misc.集装箱号
		/// </summary>
		/// <value></value>
		public System.String BoxNo
		{
			get
			{
				return this.boxNo;
			}
			set
			{
				boxNo = value;
			}
		}
		/// <summary>
		/// 预计送达日期	
		/// 新增ASN订单服务.Misc.预计送达日期
		/// </summary>
		/// <value></value>
		public System.String PlanArriveDate
		{
			get
			{
				return this.planArriveDate;
			}
			set
			{
				planArriveDate = value;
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
