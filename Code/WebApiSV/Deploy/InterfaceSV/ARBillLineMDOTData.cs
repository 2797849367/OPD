



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 应收单表行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class ARBillLineMDOTData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public ARBillLineMDOTData()
		{
			initData();
		}
		private void initData()
		{
		
		
		
		
		
		
		
		
		
		
		
		
		

			//调用默认值初始化服务进行配置方式初始化
			UFSoft.UBF.Service.DTOService.InitConfigDefault(this);
		}
		[System.Runtime.Serialization.OnDeserializing]
		internal void OnDeserializing(System.Runtime.Serialization.StreamingContext context)
		{
			 initData();
		}
		#region Do SerializeKey -ForDTODataType
		//只为处理集合型EntityKey。原因集合型EntityKey由于使用臫的集合对象，无法实现数据共享.-UBF专用.
		public void DoSerializeKeyList(IDictionary dict)
		{
			if (dict == null ) dict = new Hashtable() ;
			if (dict[this] != null)
				return ;
			dict[this] = this;
	        	        	        	        	        	        	        			if (this.DescFlexFieldInfo != null) 
			{
				this.DescFlexFieldInfo.DoSerializeKeyList(dict);
			}
	        	        	        	        	        	        
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public ARBillLineMDOTData(  System.String docLineNo  , System.String srcDocLineNo  , System.String srcDocNo  , System.String itemCode  , System.String pUAmount  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String deptCode  , System.String operCode  , System.String taxPrice  , System.String money  , System.String invoiceDate  , System.String invoiceNum  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.SrcDocNo = srcDocNo;
			this.ItemCode = itemCode;
			this.PUAmount = pUAmount;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.DeptCode = deptCode;
			this.OperCode = operCode;
			this.TaxPrice = taxPrice;
			this.Money = money;
			this.InvoiceDate = invoiceDate;
			this.InvoiceNum = invoiceNum;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 应收单表行数据.Misc.行号
		/// </summary>
		private System.String m_docLineNo ;
		[DataMember(IsRequired=false)]
		public System.String DocLineNo
		{
			get	
			{	
				return m_docLineNo ;
			}
			set	
			{	
				m_docLineNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 源单据行号
		/// 应收单表行数据.Misc.源单据行号
		/// </summary>
		private System.String m_srcDocLineNo ;
		[DataMember(IsRequired=false)]
		public System.String SrcDocLineNo
		{
			get	
			{	
				return m_srcDocLineNo ;
			}
			set	
			{	
				m_srcDocLineNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 来源单据号
		/// 应收单表行数据.Misc.来源单据号
		/// </summary>
		private System.String m_srcDocNo ;
		[DataMember(IsRequired=false)]
		public System.String SrcDocNo
		{
			get	
			{	
				return m_srcDocNo ;
			}
			set	
			{	
				m_srcDocNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 料号
		/// 应收单表行数据.Misc.料号
		/// </summary>
		private System.String m_itemCode ;
		[DataMember(IsRequired=false)]
		public System.String ItemCode
		{
			get	
			{	
				return m_itemCode ;
			}
			set	
			{	
				m_itemCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 立账数量
		/// 应收单表行数据.Misc.立账数量
		/// </summary>
		private System.String m_pUAmount ;
		[DataMember(IsRequired=false)]
		public System.String PUAmount
		{
			get	
			{	
				return m_pUAmount ;
			}
			set	
			{	
				m_pUAmount = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 应收单表行数据.Misc.备注
		/// </summary>
		private System.String m_memo ;
		[DataMember(IsRequired=false)]
		public System.String Memo
		{
			get	
			{	
				return m_memo ;
			}
			set	
			{	
				m_memo = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 应收单表行数据.Misc.实体扩展字段集合
		/// </summary>
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData m_descFlexFieldInfo ;
		[DataMember(IsRequired=false)]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData DescFlexFieldInfo
		{
			get	
			{	
				return m_descFlexFieldInfo ;
			}
			set	
			{	
				m_descFlexFieldInfo = value ;	
			}
		}
			
		

		/// <summary>
		/// 部门编码
		/// 应收单表行数据.Misc.部门编码
		/// </summary>
		private System.String m_deptCode ;
		[DataMember(IsRequired=false)]
		public System.String DeptCode
		{
			get	
			{	
				return m_deptCode ;
			}
			set	
			{	
				m_deptCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 业务员编码
		/// 应收单表行数据.Misc.业务员编码
		/// </summary>
		private System.String m_operCode ;
		[DataMember(IsRequired=false)]
		public System.String OperCode
		{
			get	
			{	
				return m_operCode ;
			}
			set	
			{	
				m_operCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 含税单价
		/// 应收单表行数据.Misc.含税单价
		/// </summary>
		private System.String m_taxPrice ;
		[DataMember(IsRequired=false)]
		public System.String TaxPrice
		{
			get	
			{	
				return m_taxPrice ;
			}
			set	
			{	
				m_taxPrice = value ;	
			}
		}
			
		

		/// <summary>
		/// 金额
		/// 应收单表行数据.Misc.金额
		/// </summary>
		private System.String m_money ;
		[DataMember(IsRequired=false)]
		public System.String Money
		{
			get	
			{	
				return m_money ;
			}
			set	
			{	
				m_money = value ;	
			}
		}
			
		

		/// <summary>
		/// 发票日期
		/// 应收单表行数据.Misc.发票日期
		/// </summary>
		private System.String m_invoiceDate ;
		[DataMember(IsRequired=false)]
		public System.String InvoiceDate
		{
			get	
			{	
				return m_invoiceDate ;
			}
			set	
			{	
				m_invoiceDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 发票号
		/// 应收单表行数据.Misc.发票号
		/// </summary>
		private System.String m_invoiceNum ;
		[DataMember(IsRequired=false)]
		public System.String InvoiceNum
		{
			get	
			{	
				return m_invoiceNum ;
			}
			set	
			{	
				m_invoiceNum = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																										
		#endregion 
	} 	
}
