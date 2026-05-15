



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 入库单单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class RcvRptDocLineMDOTData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RcvRptDocLineMDOTData()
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
		public RcvRptDocLineMDOTData(  System.String docLineNo  , System.String itemCode  , System.String lotCode  , System.String srcDocNo  , System.String srcDocLineNo  , System.String outputType  , System.String whCode  , System.String binCode  , System.String rcvQty  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String storageType  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.ItemCode = itemCode;
			this.LotCode = lotCode;
			this.SrcDocNo = srcDocNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.OutputType = outputType;
			this.WhCode = whCode;
			this.BinCode = binCode;
			this.RcvQty = rcvQty;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.StorageType = storageType;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 入库单单行数据.Misc.行号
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
		/// 料号
		/// 入库单单行数据.Misc.料号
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
		/// 入库单单行数据.Misc.批号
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
		/// 来源单据号
		/// 入库单单行数据.Misc.来源单据号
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
		/// 入库单单行数据.Misc.源单据行号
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
		/// 产出类型
		/// 入库单单行数据.Misc.产出类型
		/// </summary>
		private System.String m_outputType ;
		[DataMember(IsRequired=false)]
		public System.String OutputType
		{
			get	
			{	
				return m_outputType ;
			}
			set	
			{	
				m_outputType = value ;	
			}
		}
			
		

		/// <summary>
		/// 存储地点编码
		/// 入库单单行数据.Misc.存储地点编码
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
		/// 入库单单行数据.Misc.库位编码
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
		/// 入库数量
		/// 入库单单行数据.Misc.入库数量
		/// </summary>
		private System.String m_rcvQty ;
		[DataMember(IsRequired=false)]
		public System.String RcvQty
		{
			get	
			{	
				return m_rcvQty ;
			}
			set	
			{	
				m_rcvQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 入库单单行数据.Misc.备注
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
		/// 入库单单行数据.Misc.实体扩展字段集合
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
		/// 存储类型
		/// 入库单单行数据.Misc.存储类型
		/// </summary>
		private System.String m_storageType ;
		[DataMember(IsRequired=false)]
		public System.String StorageType
		{
			get	
			{	
				return m_storageType ;
			}
			set	
			{	
				m_storageType = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																								
		#endregion 
	} 	
}
