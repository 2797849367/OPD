



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 调出单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class TransferOutLineMDOTData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public TransferOutLineMDOTData()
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
		public TransferOutLineMDOTData(  System.String docLineNo  , System.String itemCode  , System.String storeUOMQty  , System.String transInWhCode  , System.String costPrice  , System.String costMny  , System.String whManCode  , System.String isZeroCost  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String lotCode  , System.String srcDocNo  , System.String srcDocLineNo  , System.String transInBinCode  , System.String transInOrg  , System.String transOutWhCode  , System.String transOutBinCode  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.ItemCode = itemCode;
			this.StoreUOMQty = storeUOMQty;
			this.TransInWhCode = transInWhCode;
			this.CostPrice = costPrice;
			this.CostMny = costMny;
			this.WhManCode = whManCode;
			this.IsZeroCost = isZeroCost;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.LotCode = lotCode;
			this.SrcDocNo = srcDocNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.TransInBinCode = transInBinCode;
			this.TransInOrg = transInOrg;
			this.TransOutWhCode = transOutWhCode;
			this.TransOutBinCode = transOutBinCode;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 调出单行数据.Misc.行号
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
		/// 调出单行数据.Misc.料号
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
		/// 库存数量
		/// 调出单行数据.Misc.库存数量
		/// </summary>
		private System.String m_storeUOMQty ;
		[DataMember(IsRequired=false)]
		public System.String StoreUOMQty
		{
			get	
			{	
				return m_storeUOMQty ;
			}
			set	
			{	
				m_storeUOMQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 调入存储地点编码
		/// 调出单行数据.Misc.调入存储地点编码
		/// </summary>
		private System.String m_transInWhCode ;
		[DataMember(IsRequired=false)]
		public System.String TransInWhCode
		{
			get	
			{	
				return m_transInWhCode ;
			}
			set	
			{	
				m_transInWhCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 单价
		/// 调出单行数据.Misc.单价
		/// </summary>
		private System.String m_costPrice ;
		[DataMember(IsRequired=false)]
		public System.String CostPrice
		{
			get	
			{	
				return m_costPrice ;
			}
			set	
			{	
				m_costPrice = value ;	
			}
		}
			
		

		/// <summary>
		/// 成本
		/// 调出单行数据.Misc.成本
		/// </summary>
		private System.String m_costMny ;
		[DataMember(IsRequired=false)]
		public System.String CostMny
		{
			get	
			{	
				return m_costMny ;
			}
			set	
			{	
				m_costMny = value ;	
			}
		}
			
		

		/// <summary>
		/// 库管员编码
		/// 调出单行数据.Misc.库管员编码
		/// </summary>
		private System.String m_whManCode ;
		[DataMember(IsRequired=false)]
		public System.String WhManCode
		{
			get	
			{	
				return m_whManCode ;
			}
			set	
			{	
				m_whManCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 零成本
		/// 调出单行数据.Misc.零成本
		/// </summary>
		private System.String m_isZeroCost ;
		[DataMember(IsRequired=false)]
		public System.String IsZeroCost
		{
			get	
			{	
				return m_isZeroCost ;
			}
			set	
			{	
				m_isZeroCost = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 调出单行数据.Misc.备注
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
		/// 调出单行数据.Misc.实体扩展字段集合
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
		/// 批号
		/// 调出单行数据.Misc.批号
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
		/// 调出单行数据.Misc.来源单据号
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
		/// 调出单行数据.Misc.源单据行号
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
		/// 调入库位编码
		/// 调出单行数据.Misc.调入库位编码
		/// </summary>
		private System.String m_transInBinCode ;
		[DataMember(IsRequired=false)]
		public System.String TransInBinCode
		{
			get	
			{	
				return m_transInBinCode ;
			}
			set	
			{	
				m_transInBinCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 调入组织编码
		/// 调出单行数据.Misc.调入组织编码
		/// </summary>
		private System.String m_transInOrg ;
		[DataMember(IsRequired=false)]
		public System.String TransInOrg
		{
			get	
			{	
				return m_transInOrg ;
			}
			set	
			{	
				m_transInOrg = value ;	
			}
		}
			
		

		/// <summary>
		/// 调出存储地点编码
		/// 调出单行数据.Misc.调出存储地点编码
		/// </summary>
		private System.String m_transOutWhCode ;
		[DataMember(IsRequired=false)]
		public System.String TransOutWhCode
		{
			get	
			{	
				return m_transOutWhCode ;
			}
			set	
			{	
				m_transOutWhCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 调出库位编码
		/// 调出单行数据.Misc.调出库位编码
		/// </summary>
		private System.String m_transOutBinCode ;
		[DataMember(IsRequired=false)]
		public System.String TransOutBinCode
		{
			get	
			{	
				return m_transOutBinCode ;
			}
			set	
			{	
				m_transOutBinCode = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																		
		#endregion 
	} 	
}
