



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 批量料品档案信息 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class ItemMasterMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public ItemMasterMDTOData()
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
		public ItemMasterMDTOData(  System.String code  , System.String mainItemCategory  , System.String name  , System.String sPECS  , System.String code1  , System.String inventoryUOM  , System.String isEffective  , System.String disableDate  , System.String effectiveDate  , System.String description  , System.String status  , System.String srcID  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String itemFormAttribute  , System.String assetCategory  , System.String costCategory  , System.String creditCategory  , System.String mRPCategory  , System.String priceCategory  , System.String productionCategory  , System.String purchaseCategory  , System.String saleCategory  , System.String isSendObj  )
		{
			initData();
			this.Code = code;
			this.MainItemCategory = mainItemCategory;
			this.Name = name;
			this.SPECS = sPECS;
			this.Code1 = code1;
			this.InventoryUOM = inventoryUOM;
			this.IsEffective = isEffective;
			this.DisableDate = disableDate;
			this.EffectiveDate = effectiveDate;
			this.Description = description;
			this.Status = status;
			this.SrcID = srcID;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.ItemFormAttribute = itemFormAttribute;
			this.AssetCategory = assetCategory;
			this.CostCategory = costCategory;
			this.CreditCategory = creditCategory;
			this.MRPCategory = mRPCategory;
			this.PriceCategory = priceCategory;
			this.ProductionCategory = productionCategory;
			this.PurchaseCategory = purchaseCategory;
			this.SaleCategory = saleCategory;
			this.IsSendObj = isSendObj;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 料品编号
		/// 批量料品档案信息.Misc.料品编号
		/// </summary>
		private System.String m_code ;
		[DataMember(IsRequired=false)]
		public System.String Code
		{
			get	
			{	
				return m_code ;
			}
			set	
			{	
				m_code = value ;	
			}
		}
			
		

		/// <summary>
		/// 主分类编码
		/// 批量料品档案信息.Misc.主分类编码
		/// </summary>
		private System.String m_mainItemCategory ;
		[DataMember(IsRequired=false)]
		public System.String MainItemCategory
		{
			get	
			{	
				return m_mainItemCategory ;
			}
			set	
			{	
				m_mainItemCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 料品名称
		/// 批量料品档案信息.Misc.料品名称
		/// </summary>
		private System.String m_name ;
		[DataMember(IsRequired=false)]
		public System.String Name
		{
			get	
			{	
				return m_name ;
			}
			set	
			{	
				m_name = value ;	
			}
		}
			
		

		/// <summary>
		/// 规格型号
		/// 批量料品档案信息.Misc.规格型号
		/// </summary>
		private System.String m_sPECS ;
		[DataMember(IsRequired=false)]
		public System.String SPECS
		{
			get	
			{	
				return m_sPECS ;
			}
			set	
			{	
				m_sPECS = value ;	
			}
		}
			
		

		/// <summary>
		/// 参考料号
		/// 批量料品档案信息.Misc.参考料号
		/// </summary>
		private System.String m_code1 ;
		[DataMember(IsRequired=false)]
		public System.String Code1
		{
			get	
			{	
				return m_code1 ;
			}
			set	
			{	
				m_code1 = value ;	
			}
		}
			
		

		/// <summary>
		/// 基本单位编码
		/// 批量料品档案信息.Misc.基本单位编码
		/// </summary>
		private System.String m_inventoryUOM ;
		[DataMember(IsRequired=false)]
		public System.String InventoryUOM
		{
			get	
			{	
				return m_inventoryUOM ;
			}
			set	
			{	
				m_inventoryUOM = value ;	
			}
		}
			
		

		/// <summary>
		/// 生效
		/// 批量料品档案信息.Misc.生效
		/// </summary>
		private System.String m_isEffective ;
		[DataMember(IsRequired=false)]
		public System.String IsEffective
		{
			get	
			{	
				return m_isEffective ;
			}
			set	
			{	
				m_isEffective = value ;	
			}
		}
			
		

		/// <summary>
		/// 失效日期
		/// 批量料品档案信息.Misc.失效日期
		/// </summary>
		private System.String m_disableDate ;
		[DataMember(IsRequired=false)]
		public System.String DisableDate
		{
			get	
			{	
				return m_disableDate ;
			}
			set	
			{	
				m_disableDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 生效日期
		/// 批量料品档案信息.Misc.生效日期
		/// </summary>
		private System.String m_effectiveDate ;
		[DataMember(IsRequired=false)]
		public System.String EffectiveDate
		{
			get	
			{	
				return m_effectiveDate ;
			}
			set	
			{	
				m_effectiveDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 描述
		/// 批量料品档案信息.Misc.描述
		/// </summary>
		private System.String m_description ;
		[DataMember(IsRequired=false)]
		public System.String Description
		{
			get	
			{	
				return m_description ;
			}
			set	
			{	
				m_description = value ;	
			}
		}
			
		

		/// <summary>
		/// 状态
		/// 批量料品档案信息.Misc.状态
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
			
		

		/// <summary>
		/// SrcID
		/// 批量料品档案信息.Misc.SrcID
		/// </summary>
		private System.String m_srcID ;
		[DataMember(IsRequired=false)]
		public System.String SrcID
		{
			get	
			{	
				return m_srcID ;
			}
			set	
			{	
				m_srcID = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 批量料品档案信息.Misc.实体扩展字段集合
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
		/// 料品形态属性
		/// 批量料品档案信息.Misc.料品形态属性
		/// </summary>
		private System.String m_itemFormAttribute ;
		[DataMember(IsRequired=false)]
		public System.String ItemFormAttribute
		{
			get	
			{	
				return m_itemFormAttribute ;
			}
			set	
			{	
				m_itemFormAttribute = value ;	
			}
		}
			
		

		/// <summary>
		/// 财务分类编码
		/// 批量料品档案信息.Misc.财务分类编码
		/// </summary>
		private System.String m_assetCategory ;
		[DataMember(IsRequired=false)]
		public System.String AssetCategory
		{
			get	
			{	
				return m_assetCategory ;
			}
			set	
			{	
				m_assetCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 成本分类编码
		/// 批量料品档案信息.Misc.成本分类编码
		/// </summary>
		private System.String m_costCategory ;
		[DataMember(IsRequired=false)]
		public System.String CostCategory
		{
			get	
			{	
				return m_costCategory ;
			}
			set	
			{	
				m_costCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 信用分类编码
		/// 批量料品档案信息.Misc.信用分类编码
		/// </summary>
		private System.String m_creditCategory ;
		[DataMember(IsRequired=false)]
		public System.String CreditCategory
		{
			get	
			{	
				return m_creditCategory ;
			}
			set	
			{	
				m_creditCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// MRP分类编码
		/// 批量料品档案信息.Misc.MRP分类编码
		/// </summary>
		private System.String m_mRPCategory ;
		[DataMember(IsRequired=false)]
		public System.String MRPCategory
		{
			get	
			{	
				return m_mRPCategory ;
			}
			set	
			{	
				m_mRPCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 价格分类编码
		/// 批量料品档案信息.Misc.价格分类编码
		/// </summary>
		private System.String m_priceCategory ;
		[DataMember(IsRequired=false)]
		public System.String PriceCategory
		{
			get	
			{	
				return m_priceCategory ;
			}
			set	
			{	
				m_priceCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 生产分类编码
		/// 批量料品档案信息.Misc.生产分类编码
		/// </summary>
		private System.String m_productionCategory ;
		[DataMember(IsRequired=false)]
		public System.String ProductionCategory
		{
			get	
			{	
				return m_productionCategory ;
			}
			set	
			{	
				m_productionCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 采购分类编码
		/// 批量料品档案信息.Misc.采购分类编码
		/// </summary>
		private System.String m_purchaseCategory ;
		[DataMember(IsRequired=false)]
		public System.String PurchaseCategory
		{
			get	
			{	
				return m_purchaseCategory ;
			}
			set	
			{	
				m_purchaseCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 销售分类编码
		/// 批量料品档案信息.Misc.销售分类编码
		/// </summary>
		private System.String m_saleCategory ;
		[DataMember(IsRequired=false)]
		public System.String SaleCategory
		{
			get	
			{	
				return m_saleCategory ;
			}
			set	
			{	
				m_saleCategory = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否下发
		/// 批量料品档案信息.Misc.是否下发
		/// </summary>
		private System.String m_isSendObj ;
		[DataMember(IsRequired=false)]
		public System.String IsSendObj
		{
			get	
			{	
				return m_isSendObj ;
			}
			set	
			{	
				m_isSendObj = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																														
		#endregion 
	} 	
}
