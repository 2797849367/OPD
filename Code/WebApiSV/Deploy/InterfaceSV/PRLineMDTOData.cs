



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 请购单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class PRLineMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public PRLineMDTOData()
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
		public PRLineMDTOData(  System.String docLineNo  , System.String srcDocNo  , System.String srcDocLineNo  , System.String itemCode  , System.String reqQtyTU  , System.String suggestedPrice  , System.String project  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String whCode  , System.String requiredDeliveryDate  , System.String memo  , System.String suggestedSupplier  , System.String itemName  , System.String purOperCode  , System.String purDeptCode  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.SrcDocNo = srcDocNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.ItemCode = itemCode;
			this.ReqQtyTU = reqQtyTU;
			this.SuggestedPrice = suggestedPrice;
			this.Project = project;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.WhCode = whCode;
			this.RequiredDeliveryDate = requiredDeliveryDate;
			this.Memo = memo;
			this.SuggestedSupplier = suggestedSupplier;
			this.ItemName = itemName;
			this.PurOperCode = purOperCode;
			this.PurDeptCode = purDeptCode;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 请购单行数据.Misc.行号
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
		/// 请购单行数据.Misc.来源单据号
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
		/// 请购单行数据.Misc.源单据行号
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
		/// 请购单行数据.Misc.料号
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
		/// 需求数量1
		/// 请购单行数据.Misc.需求数量1
		/// </summary>
		private System.String m_reqQtyTU ;
		[DataMember(IsRequired=false)]
		public System.String ReqQtyTU
		{
			get	
			{	
				return m_reqQtyTU ;
			}
			set	
			{	
				m_reqQtyTU = value ;	
			}
		}
			
		

		/// <summary>
		/// 建议价格
		/// 请购单行数据.Misc.建议价格
		/// </summary>
		private System.String m_suggestedPrice ;
		[DataMember(IsRequired=false)]
		public System.String SuggestedPrice
		{
			get	
			{	
				return m_suggestedPrice ;
			}
			set	
			{	
				m_suggestedPrice = value ;	
			}
		}
			
		

		/// <summary>
		/// 项目编码
		/// 请购单行数据.Misc.项目编码
		/// </summary>
		private System.String m_project ;
		[DataMember(IsRequired=false)]
		public System.String Project
		{
			get	
			{	
				return m_project ;
			}
			set	
			{	
				m_project = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 请购单行数据.Misc.实体扩展字段集合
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
		/// 存储地点编码
		/// 请购单行数据.Misc.存储地点编码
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
		/// 要求交货日期
		/// 请购单行数据.Misc.要求交货日期
		/// </summary>
		private System.String m_requiredDeliveryDate ;
		[DataMember(IsRequired=false)]
		public System.String RequiredDeliveryDate
		{
			get	
			{	
				return m_requiredDeliveryDate ;
			}
			set	
			{	
				m_requiredDeliveryDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 请购单行数据.Misc.备注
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
		/// 建议供应商
		/// 请购单行数据.Misc.建议供应商
		/// </summary>
		private System.String m_suggestedSupplier ;
		[DataMember(IsRequired=false)]
		public System.String SuggestedSupplier
		{
			get	
			{	
				return m_suggestedSupplier ;
			}
			set	
			{	
				m_suggestedSupplier = value ;	
			}
		}
			
		

		/// <summary>
		/// 品名
		/// 请购单行数据.Misc.品名
		/// </summary>
		private System.String m_itemName ;
		[DataMember(IsRequired=false)]
		public System.String ItemName
		{
			get	
			{	
				return m_itemName ;
			}
			set	
			{	
				m_itemName = value ;	
			}
		}
			
		

		/// <summary>
		/// 需求人员编码
		/// 请购单行数据.Misc.需求人员编码
		/// </summary>
		private System.String m_purOperCode ;
		[DataMember(IsRequired=false)]
		public System.String PurOperCode
		{
			get	
			{	
				return m_purOperCode ;
			}
			set	
			{	
				m_purOperCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 需求部门编码
		/// 请购单行数据.Misc.需求部门编码
		/// </summary>
		private System.String m_purDeptCode ;
		[DataMember(IsRequired=false)]
		public System.String PurDeptCode
		{
			get	
			{	
				return m_purDeptCode ;
			}
			set	
			{	
				m_purDeptCode = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																														
		#endregion 
	} 	
}
