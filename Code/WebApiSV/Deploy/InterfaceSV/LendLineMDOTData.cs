



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 库存借出单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class LendLineMDOTData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public LendLineMDOTData()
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
		public LendLineMDOTData(  System.String docLineNo  , System.String itemCode  , System.String storeUOMQty  , System.String costPrice  , System.String costMny  , System.String whManCode  , System.String isZeroCost  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String lotCode  , System.String whCode  , System.String binCode  , System.String planRebackDate  , System.String supplier  , System.String handlePsn  , System.String handleDept  , System.String customer  , System.String project  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.ItemCode = itemCode;
			this.StoreUOMQty = storeUOMQty;
			this.CostPrice = costPrice;
			this.CostMny = costMny;
			this.WhManCode = whManCode;
			this.IsZeroCost = isZeroCost;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.LotCode = lotCode;
			this.WhCode = whCode;
			this.BinCode = binCode;
			this.PlanRebackDate = planRebackDate;
			this.Supplier = supplier;
			this.HandlePsn = handlePsn;
			this.HandleDept = handleDept;
			this.Customer = customer;
			this.Project = project;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 库存借出单行数据.Misc.行号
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
		/// 库存借出单行数据.Misc.料号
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
		/// 库存借出单行数据.Misc.库存数量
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
		/// 单价
		/// 库存借出单行数据.Misc.单价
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
		/// 库存借出单行数据.Misc.成本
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
		/// 库存借出单行数据.Misc.库管员编码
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
		/// 库存借出单行数据.Misc.零成本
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
		/// 库存借出单行数据.Misc.备注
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
		/// 库存借出单行数据.Misc.实体扩展字段集合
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
		/// 库存借出单行数据.Misc.批号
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
		/// 存储地点编码
		/// 库存借出单行数据.Misc.存储地点编码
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
		/// 库存借出单行数据.Misc.库位编码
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
		/// 计划归还日
		/// 库存借出单行数据.Misc.计划归还日
		/// </summary>
		private System.String m_planRebackDate ;
		[DataMember(IsRequired=false)]
		public System.String PlanRebackDate
		{
			get	
			{	
				return m_planRebackDate ;
			}
			set	
			{	
				m_planRebackDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 供应商
		/// 库存借出单行数据.Misc.供应商
		/// </summary>
		private System.String m_supplier ;
		[DataMember(IsRequired=false)]
		public System.String Supplier
		{
			get	
			{	
				return m_supplier ;
			}
			set	
			{	
				m_supplier = value ;	
			}
		}
			
		

		/// <summary>
		/// 经手人
		/// 库存借出单行数据.Misc.经手人
		/// </summary>
		private System.String m_handlePsn ;
		[DataMember(IsRequired=false)]
		public System.String HandlePsn
		{
			get	
			{	
				return m_handlePsn ;
			}
			set	
			{	
				m_handlePsn = value ;	
			}
		}
			
		

		/// <summary>
		/// 经手部门
		/// 库存借出单行数据.Misc.经手部门
		/// </summary>
		private System.String m_handleDept ;
		[DataMember(IsRequired=false)]
		public System.String HandleDept
		{
			get	
			{	
				return m_handleDept ;
			}
			set	
			{	
				m_handleDept = value ;	
			}
		}
			
		

		/// <summary>
		/// 客户
		/// 库存借出单行数据.Misc.客户
		/// </summary>
		private System.String m_customer ;
		[DataMember(IsRequired=false)]
		public System.String Customer
		{
			get	
			{	
				return m_customer ;
			}
			set	
			{	
				m_customer = value ;	
			}
		}
			
		

		/// <summary>
		/// 项目
		/// 库存借出单行数据.Misc.项目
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
			
		#endregion	

		#region Multi_Fields
																																				
		#endregion 
	} 	
}
