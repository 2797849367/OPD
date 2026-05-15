



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 退回处理单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class RMALineMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RMALineMDTOData()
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
		public RMALineMDTOData(  System.String docLineNo  , System.String srcDocNo  , System.String srcDocLineNo  , System.String itemCode  , System.String lotCode  , System.String applyQtyTU1  , System.String finallyPriceTC  , System.String whCode  , System.String binCode  , System.String remark  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String tradePath  , System.String freeType  , System.String orderPriceTC  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.SrcDocNo = srcDocNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.ItemCode = itemCode;
			this.LotCode = lotCode;
			this.ApplyQtyTU1 = applyQtyTU1;
			this.FinallyPriceTC = finallyPriceTC;
			this.WhCode = whCode;
			this.BinCode = binCode;
			this.Remark = remark;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.TradePath = tradePath;
			this.FreeType = freeType;
			this.OrderPriceTC = orderPriceTC;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 退回处理单行数据.Misc.行号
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
		/// 退回处理单行数据.Misc.来源单据号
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
		/// 退回处理单行数据.Misc.源单据行号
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
		/// 退回处理单行数据.Misc.料号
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
		/// 退回处理单行数据.Misc.批号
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
		/// 申请数量1
		/// 退回处理单行数据.Misc.申请数量1
		/// </summary>
		private System.String m_applyQtyTU1 ;
		[DataMember(IsRequired=false)]
		public System.String ApplyQtyTU1
		{
			get	
			{	
				return m_applyQtyTU1 ;
			}
			set	
			{	
				m_applyQtyTU1 = value ;	
			}
		}
			
		

		/// <summary>
		/// 最终价
		/// 退回处理单行数据.Misc.最终价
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
		/// 存储地点编码
		/// 退回处理单行数据.Misc.存储地点编码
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
		/// 库位编码
		/// 退回处理单行数据.Misc.库位编码
		/// </summary>
		private System.String m_binCode ;
		[DataMember(IsRequired=false)]
		public System.String BinCode
		{
			get	
			{	
				return m_binCode ;
			}
			set	
			{	
				m_binCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 退货说明
		/// 退回处理单行数据.Misc.退货说明
		/// </summary>
		private System.String m_remark ;
		[DataMember(IsRequired=false)]
		public System.String Remark
		{
			get	
			{	
				return m_remark ;
			}
			set	
			{	
				m_remark = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 退回处理单行数据.Misc.实体扩展字段集合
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
		/// 贸易路径
		/// 退回处理单行数据.Misc.贸易路径
		/// </summary>
		private System.String m_tradePath ;
		[DataMember(IsRequired=false)]
		public System.String TradePath
		{
			get	
			{	
				return m_tradePath ;
			}
			set	
			{	
				m_tradePath = value ;	
			}
		}
			
		

		/// <summary>
		/// 免费品类型
		/// 退回处理单行数据.Misc.免费品类型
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
		/// 定价
		/// 退回处理单行数据.Misc.定价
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
			
		#endregion	

		#region Multi_Fields
																												
		#endregion 
	} 	
}
