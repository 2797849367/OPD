



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 子件集合 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class BOMComponentMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public BOMComponentMDTOData()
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
	        			if (this.BOMMasterMDTO != null) 
			{
				this.BOMMasterMDTO.DoSerializeKeyList(dict);
			}
	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        			if (this.DescFlexFieldInfo != null) 
			{
				this.DescFlexFieldInfo.DoSerializeKeyList(dict);
			}
	        			if (this.PositionLine!=null)
			{
				foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.PositionMDTOData objdata in this.PositionLine)
				{
					objdata.DoSerializeKeyList(dict);
				}
			}
				        			if (this.ScalarScrapLine!=null)
			{
				foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.ScalarScrapMDTOData objdata in this.ScalarScrapLine)
				{
					objdata.DoSerializeKeyList(dict);
				}
			}
			
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public BOMComponentMDTOData(  UFIDA.U9.Cust.HanYu.InterfaceSV.BOMMasterMDTOData bOMMasterMDTO  , System.String sequence  , System.String operationNum  , System.String itemCode  , System.String usageQtyType  , System.String usageQty  , System.String parentQty  , System.String scrapType  , System.String issueStyle  , System.String supplyStyle  , System.String timeUOM  , System.String componentType  , System.String costElementCode  , System.String subcontractItemSrc  , System.String consignProcessItemSrc  , System.String costPercent  , System.String remark  , System.String issueUOMCode  , System.String fixedScrap  , System.String scrap  , System.String isEffective  , System.String effectiveDate  , System.String disableDate  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , List<UFIDA.U9.Cust.HanYu.InterfaceSV.PositionMDTOData> positionLine  , List<UFIDA.U9.Cust.HanYu.InterfaceSV.ScalarScrapMDTOData> scalarScrapLine  )
		{
			initData();
			this.BOMMasterMDTO = bOMMasterMDTO;
			this.Sequence = sequence;
			this.OperationNum = operationNum;
			this.ItemCode = itemCode;
			this.UsageQtyType = usageQtyType;
			this.UsageQty = usageQty;
			this.ParentQty = parentQty;
			this.ScrapType = scrapType;
			this.IssueStyle = issueStyle;
			this.SupplyStyle = supplyStyle;
			this.TimeUOM = timeUOM;
			this.ComponentType = componentType;
			this.CostElementCode = costElementCode;
			this.SubcontractItemSrc = subcontractItemSrc;
			this.ConsignProcessItemSrc = consignProcessItemSrc;
			this.CostPercent = costPercent;
			this.Remark = remark;
			this.IssueUOMCode = issueUOMCode;
			this.FixedScrap = fixedScrap;
			this.Scrap = scrap;
			this.IsEffective = isEffective;
			this.EffectiveDate = effectiveDate;
			this.DisableDate = disableDate;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.PositionLine = positionLine;
			this.ScalarScrapLine = scalarScrapLine;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 批量BOM档案信息
		/// 子件集合.Misc.批量BOM档案信息
		/// </summary>
		private UFIDA.U9.Cust.HanYu.InterfaceSV.BOMMasterMDTOData m_bOMMasterMDTO ;
		[DataMember(IsRequired=false)]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.BOMMasterMDTOData BOMMasterMDTO
		{
			get	
			{	
				return m_bOMMasterMDTO ;
			}
			set	
			{	
				m_bOMMasterMDTO = value ;	
			}
		}
			
		

		/// <summary>
		/// 子件项次（序号）
		/// 子件集合.Misc.子件项次（序号）
		/// </summary>
		private System.String m_sequence ;
		[DataMember(IsRequired=false)]
		public System.String Sequence
		{
			get	
			{	
				return m_sequence ;
			}
			set	
			{	
				m_sequence = value ;	
			}
		}
			
		

		/// <summary>
		/// 工序号
		/// 子件集合.Misc.工序号
		/// </summary>
		private System.String m_operationNum ;
		[DataMember(IsRequired=false)]
		public System.String OperationNum
		{
			get	
			{	
				return m_operationNum ;
			}
			set	
			{	
				m_operationNum = value ;	
			}
		}
			
		

		/// <summary>
		/// 子件料号
		/// 子件集合.Misc.子件料号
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
		/// 用量类型（0：固定用量,1：变动，2：批量）
		/// 子件集合.Misc.用量类型（0：固定用量,1：变动，2：批量）
		/// </summary>
		private System.String m_usageQtyType ;
		[DataMember(IsRequired=false)]
		public System.String UsageQtyType
		{
			get	
			{	
				return m_usageQtyType ;
			}
			set	
			{	
				m_usageQtyType = value ;	
			}
		}
			
		

		/// <summary>
		/// 用量
		/// 子件集合.Misc.用量
		/// </summary>
		private System.String m_usageQty ;
		[DataMember(IsRequired=false)]
		public System.String UsageQty
		{
			get	
			{	
				return m_usageQty ;
			}
			set	
			{	
				m_usageQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 母件底数
		/// 子件集合.Misc.母件底数
		/// </summary>
		private System.String m_parentQty ;
		[DataMember(IsRequired=false)]
		public System.String ParentQty
		{
			get	
			{	
				return m_parentQty ;
			}
			set	
			{	
				m_parentQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 损耗类型（0：单一，1：阶梯）
		/// 子件集合.Misc.损耗类型（0：单一，1：阶梯）
		/// </summary>
		private System.String m_scrapType ;
		[DataMember(IsRequired=false)]
		public System.String ScrapType
		{
			get	
			{	
				return m_scrapType ;
			}
			set	
			{	
				m_scrapType = value ;	
			}
		}
			
		

		/// <summary>
		/// 发料方式（0：推式；1：工序倒冲；2：完工倒冲；3开工倒冲；4：不发料）
		/// 子件集合.Misc.发料方式（0：推式；1：工序倒冲；2：完工倒冲；3开工倒冲；4：不发料）
		/// </summary>
		private System.String m_issueStyle ;
		[DataMember(IsRequired=false)]
		public System.String IssueStyle
		{
			get	
			{	
				return m_issueStyle ;
			}
			set	
			{	
				m_issueStyle = value ;	
			}
		}
			
		

		/// <summary>
		/// 供应方式（0： 生产组织  ；1： 指定组织  ；2： 委外商 ）
		/// 子件集合.Misc.供应方式（0： 生产组织  ；1： 指定组织  ；2： 委外商 ）
		/// </summary>
		private System.String m_supplyStyle ;
		[DataMember(IsRequired=false)]
		public System.String SupplyStyle
		{
			get	
			{	
				return m_supplyStyle ;
			}
			set	
			{	
				m_supplyStyle = value ;	
			}
		}
			
		

		/// <summary>
		/// 时间单位
		/// 子件集合.Misc.时间单位
		/// </summary>
		private System.String m_timeUOM ;
		[DataMember(IsRequired=false)]
		public System.String TimeUOM
		{
			get	
			{	
				return m_timeUOM ;
			}
			set	
			{	
				m_timeUOM = value ;	
			}
		}
			
		

		/// <summary>
		/// 子项类型（0：标准；1：替换；2：替代）
		/// 子件集合.Misc.子项类型（0：标准；1：替换；2：替代）
		/// </summary>
		private System.String m_componentType ;
		[DataMember(IsRequired=false)]
		public System.String ComponentType
		{
			get	
			{	
				return m_componentType ;
			}
			set	
			{	
				m_componentType = value ;	
			}
		}
			
		

		/// <summary>
		/// 成本要素编码
		/// 子件集合.Misc.成本要素编码
		/// </summary>
		private System.String m_costElementCode ;
		[DataMember(IsRequired=false)]
		public System.String CostElementCode
		{
			get	
			{	
				return m_costElementCode ;
			}
			set	
			{	
				m_costElementCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 委外料品来源（0：我方供货;1: 对方供货;2 我方备料;）
		/// 子件集合.Misc.委外料品来源（0：我方供货;1: 对方供货;2 我方备料;）
		/// </summary>
		private System.String m_subcontractItemSrc ;
		[DataMember(IsRequired=false)]
		public System.String SubcontractItemSrc
		{
			get	
			{	
				return m_subcontractItemSrc ;
			}
			set	
			{	
				m_subcontractItemSrc = value ;	
			}
		}
			
		

		/// <summary>
		/// 委托加工备料来源 （0： 受托方供料;1:  委托方带料(制造业);2 受托方领料;3 委托方带料(加工贸易);）
		/// 子件集合.Misc.委托加工备料来源 （0： 受托方供料;1:  委托方带料(制造业);2 受托方领料;3 委托方带料(加工贸易);）
		/// </summary>
		private System.String m_consignProcessItemSrc ;
		[DataMember(IsRequired=false)]
		public System.String ConsignProcessItemSrc
		{
			get	
			{	
				return m_consignProcessItemSrc ;
			}
			set	
			{	
				m_consignProcessItemSrc = value ;	
			}
		}
			
		

		/// <summary>
		/// 成本百分比
		/// 子件集合.Misc.成本百分比
		/// </summary>
		private System.String m_costPercent ;
		[DataMember(IsRequired=false)]
		public System.String CostPercent
		{
			get	
			{	
				return m_costPercent ;
			}
			set	
			{	
				m_costPercent = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 子件集合.Misc.备注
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
		/// 用量单位
		/// 子件集合.Misc.用量单位
		/// </summary>
		private System.String m_issueUOMCode ;
		[DataMember(IsRequired=false)]
		public System.String IssueUOMCode
		{
			get	
			{	
				return m_issueUOMCode ;
			}
			set	
			{	
				m_issueUOMCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 固定损耗
		/// 子件集合.Misc.固定损耗
		/// </summary>
		private System.String m_fixedScrap ;
		[DataMember(IsRequired=false)]
		public System.String FixedScrap
		{
			get	
			{	
				return m_fixedScrap ;
			}
			set	
			{	
				m_fixedScrap = value ;	
			}
		}
			
		

		/// <summary>
		/// 变动损耗
		/// 子件集合.Misc.变动损耗
		/// </summary>
		private System.String m_scrap ;
		[DataMember(IsRequired=false)]
		public System.String Scrap
		{
			get	
			{	
				return m_scrap ;
			}
			set	
			{	
				m_scrap = value ;	
			}
		}
			
		

		/// <summary>
		/// 生效
		/// 子件集合.Misc.生效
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
		/// 生效日期
		/// 子件集合.Misc.生效日期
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
		/// 失效日期
		/// 子件集合.Misc.失效日期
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
		/// 实体扩展字段集合
		/// 子件集合.Misc.实体扩展字段集合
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
		/// 插件位置
		/// 子件集合.Misc.插件位置
		/// </summary>
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.PositionMDTOData> m_positionLine ;
		[DataMember(IsRequired=false)]
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.PositionMDTOData> PositionLine
		{
			get	
			{	
				if (m_positionLine == null )
				{
					List<UFIDA.U9.Cust.HanYu.InterfaceSV.PositionMDTOData> n_m_list = new List<UFIDA.U9.Cust.HanYu.InterfaceSV.PositionMDTOData>() ;
					m_positionLine = n_m_list ;
				}
				return m_positionLine ;
			}
			set	
			{	
				m_positionLine = value ;	
			}
		}
			
		

		/// <summary>
		/// 阶梯损耗集合
		/// 子件集合.Misc.阶梯损耗集合
		/// </summary>
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.ScalarScrapMDTOData> m_scalarScrapLine ;
		[DataMember(IsRequired=false)]
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ScalarScrapMDTOData> ScalarScrapLine
		{
			get	
			{	
				if (m_scalarScrapLine == null )
				{
					List<UFIDA.U9.Cust.HanYu.InterfaceSV.ScalarScrapMDTOData> n_m_list = new List<UFIDA.U9.Cust.HanYu.InterfaceSV.ScalarScrapMDTOData>() ;
					m_scalarScrapLine = n_m_list ;
				}
				return m_scalarScrapLine ;
			}
			set	
			{	
				m_scalarScrapLine = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																																				
		#endregion 
	} 	
}
