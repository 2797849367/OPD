



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 借出还入单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class LendBackLineMDOTData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public LendBackLineMDOTData()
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
		public LendBackLineMDOTData(  System.String docLineNo  , System.String itemCode  , System.String srcDocLineNo  , System.String lotCode  , System.String storeUOMQty  , System.String whCode  , System.String binCode  , System.String costPrice  , System.String costMny  , System.String isZeroCost  , System.String whManCode  , System.String customer  , System.String supplier  , System.String handlePsn  , System.String handleDept  , System.String project  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.ItemCode = itemCode;
			this.SrcDocLineNo = srcDocLineNo;
			this.LotCode = lotCode;
			this.StoreUOMQty = storeUOMQty;
			this.WhCode = whCode;
			this.BinCode = binCode;
			this.CostPrice = costPrice;
			this.CostMny = costMny;
			this.IsZeroCost = isZeroCost;
			this.WhManCode = whManCode;
			this.Customer = customer;
			this.Supplier = supplier;
			this.HandlePsn = handlePsn;
			this.HandleDept = handleDept;
			this.Project = project;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 借出还入单行数据.Misc.行号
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
		/// 借出还入单行数据.Misc.料号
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
		/// 源单据行号
		/// 借出还入单行数据.Misc.源单据行号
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
		/// 批号
		/// 借出还入单行数据.Misc.批号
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
		/// 库存数量
		/// 借出还入单行数据.Misc.库存数量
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
		/// 存储地点编码
		/// 借出还入单行数据.Misc.存储地点编码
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
		/// 借出还入单行数据.Misc.库位编码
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
		/// 单价
		/// 借出还入单行数据.Misc.单价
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
		/// 借出还入单行数据.Misc.成本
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
		/// 零成本
		/// 借出还入单行数据.Misc.零成本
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
		/// 库管员编码
		/// 借出还入单行数据.Misc.库管员编码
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
		/// 客户
		/// 借出还入单行数据.Misc.客户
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
		/// 供应商
		/// 借出还入单行数据.Misc.供应商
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
		/// 借出还入单行数据.Misc.经手人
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
		/// 借出还入单行数据.Misc.经手部门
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
		/// 项目
		/// 借出还入单行数据.Misc.项目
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
		/// 备注
		/// 借出还入单行数据.Misc.备注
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
		/// 借出还入单行数据.Misc.实体扩展字段集合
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
			
		#endregion	

		#region Multi_Fields
																																				
		#endregion 
	} 	
}
