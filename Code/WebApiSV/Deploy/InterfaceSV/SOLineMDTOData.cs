



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 销售订单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class SOLineMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public SOLineMDTOData()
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
		public SOLineMDTOData(  System.String docLineNo  , System.String srcDocNo  , System.String srcDocLineNo  , System.String itemCode  , System.String lotCode  , System.String orderByQtyTU  , System.String requireDate  , System.String freeType  , System.String finallyPriceTC  , System.String whCode  , System.String customerItemNo  , System.String customerItemName  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String orderPriceTC  , System.String status  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.SrcDocNo = srcDocNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.ItemCode = itemCode;
			this.LotCode = lotCode;
			this.OrderByQtyTU = orderByQtyTU;
			this.RequireDate = requireDate;
			this.FreeType = freeType;
			this.FinallyPriceTC = finallyPriceTC;
			this.WhCode = whCode;
			this.CustomerItemNo = customerItemNo;
			this.CustomerItemName = customerItemName;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.OrderPriceTC = orderPriceTC;
			this.Status = status;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 销售订单行数据.Misc.行号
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
		/// 来源单据号
		/// 销售订单行数据.Misc.来源单据号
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
		/// 源单据行号
		/// 销售订单行数据.Misc.源单据行号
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
		/// 料号
		/// 销售订单行数据.Misc.料号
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
		/// 批号
		/// 销售订单行数据.Misc.批号
		/// </summary>
		private System.String m_lotCode ;
		[DataMember(IsRequired=false)]
		public System.String LotCode
		{
			get	
			{	
				return m_lotCode ;
			}
			set	
			{	
				m_lotCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 数量
		/// 销售订单行数据.Misc.数量
		/// </summary>
		private System.String m_orderByQtyTU ;
		[DataMember(IsRequired=false)]
		public System.String OrderByQtyTU
		{
			get	
			{	
				return m_orderByQtyTU ;
			}
			set	
			{	
				m_orderByQtyTU = value ;	
			}
		}
			
		

		/// <summary>
		/// 交期
		/// 销售订单行数据.Misc.交期
		/// </summary>
		private System.String m_requireDate ;
		[DataMember(IsRequired=false)]
		public System.String RequireDate
		{
			get	
			{	
				return m_requireDate ;
			}
			set	
			{	
				m_requireDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 免费品类型
		/// 销售订单行数据.Misc.免费品类型
		/// </summary>
		private System.String m_freeType ;
		[DataMember(IsRequired=false)]
		public System.String FreeType
		{
			get	
			{	
				return m_freeType ;
			}
			set	
			{	
				m_freeType = value ;	
			}
		}
			
		

		/// <summary>
		/// 最终价
		/// 销售订单行数据.Misc.最终价
		/// </summary>
		private System.String m_finallyPriceTC ;
		[DataMember(IsRequired=false)]
		public System.String FinallyPriceTC
		{
			get	
			{	
				return m_finallyPriceTC ;
			}
			set	
			{	
				m_finallyPriceTC = value ;	
			}
		}
			
		

		/// <summary>
		/// 存储地点
		/// 销售订单行数据.Misc.存储地点
		/// </summary>
		private System.String m_whCode ;
		[DataMember(IsRequired=false)]
		public System.String WhCode
		{
			get	
			{	
				return m_whCode ;
			}
			set	
			{	
				m_whCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 客户料号
		/// 销售订单行数据.Misc.客户料号
		/// </summary>
		private System.String m_customerItemNo ;
		[DataMember(IsRequired=false)]
		public System.String CustomerItemNo
		{
			get	
			{	
				return m_customerItemNo ;
			}
			set	
			{	
				m_customerItemNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 客户品名
		/// 销售订单行数据.Misc.客户品名
		/// </summary>
		private System.String m_customerItemName ;
		[DataMember(IsRequired=false)]
		public System.String CustomerItemName
		{
			get	
			{	
				return m_customerItemName ;
			}
			set	
			{	
				m_customerItemName = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 销售订单行数据.Misc.实体扩展字段集合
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
		/// 定价
		/// 销售订单行数据.Misc.定价
		/// </summary>
		private System.String m_orderPriceTC ;
		[DataMember(IsRequired=false)]
		public System.String OrderPriceTC
		{
			get	
			{	
				return m_orderPriceTC ;
			}
			set	
			{	
				m_orderPriceTC = value ;	
			}
		}
			
		

		/// <summary>
		/// 状态
		/// 销售订单行数据.Misc.状态
		/// </summary>
		private System.String m_status ;
		[DataMember(IsRequired=false)]
		public System.String Status
		{
			get	
			{	
				return m_status ;
			}
			set	
			{	
				m_status = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																														
		#endregion 
	} 	
}
