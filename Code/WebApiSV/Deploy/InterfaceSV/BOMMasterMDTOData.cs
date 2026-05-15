



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 批量BOM档案信息 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class BOMMasterMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public BOMMasterMDTOData()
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
	        	        	        	        	        	        	        			if (this.Lines!=null)
			{
				foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData objdata in this.Lines)
				{
					objdata.DoSerializeKeyList(dict);
				}
			}
				        	        			if (this.DescFlexFieldInfo != null) 
			{
				this.DescFlexFieldInfo.DoSerializeKeyList(dict);
			}
	        	        	        	        			if (this.DegreePercents!=null)
			{
				foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.DegreePercentMDTOData objdata in this.DegreePercents)
				{
					objdata.DoSerializeKeyList(dict);
				}
			}
				        	        
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public BOMMasterMDTOData(  System.String itemCode  , System.String productUOM  , System.String alternateType  , System.String bOMVersionCode  , System.String effectiveDate  , System.String disableDate  , List<UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData> lines  , System.String srcID  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String lot  , System.String isPrimaryLot  , System.String isCostRoll  , List<UFIDA.U9.Cust.HanYu.InterfaceSV.DegreePercentMDTOData> degreePercents  , System.String isSendObj  , System.String status  )
		{
			initData();
			this.ItemCode = itemCode;
			this.ProductUOM = productUOM;
			this.AlternateType = alternateType;
			this.BOMVersionCode = bOMVersionCode;
			this.EffectiveDate = effectiveDate;
			this.DisableDate = disableDate;
			this.Lines = lines;
			this.SrcID = srcID;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.Lot = lot;
			this.IsPrimaryLot = isPrimaryLot;
			this.IsCostRoll = isCostRoll;
			this.DegreePercents = degreePercents;
			this.IsSendObj = isSendObj;
			this.Status = status;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 母件料号
		/// 批量BOM档案信息.Misc.母件料号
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
		/// 生产单位
		/// 批量BOM档案信息.Misc.生产单位
		/// </summary>
		private System.String m_productUOM ;
		[DataMember(IsRequired=false)]
		public System.String ProductUOM
		{
			get	
			{	
				return m_productUOM ;
			}
			set	
			{	
				m_productUOM = value ;	
			}
		}
			
		

		/// <summary>
		/// 生产目的（0：主制造，1：委外）
		/// 批量BOM档案信息.Misc.生产目的（0：主制造，1：委外）
		/// </summary>
		private System.String m_alternateType ;
		[DataMember(IsRequired=false)]
		public System.String AlternateType
		{
			get	
			{	
				return m_alternateType ;
			}
			set	
			{	
				m_alternateType = value ;	
			}
		}
			
		

		/// <summary>
		/// 版本号
		/// 批量BOM档案信息.Misc.版本号
		/// </summary>
		private System.String m_bOMVersionCode ;
		[DataMember(IsRequired=false)]
		public System.String BOMVersionCode
		{
			get	
			{	
				return m_bOMVersionCode ;
			}
			set	
			{	
				m_bOMVersionCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 生效日期
		/// 批量BOM档案信息.Misc.生效日期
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
		/// 批量BOM档案信息.Misc.失效日期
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
		/// 子件集合
		/// 批量BOM档案信息.Misc.子件集合
		/// </summary>
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData> m_lines ;
		[DataMember(IsRequired=false)]
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData> Lines
		{
			get	
			{	
				if (m_lines == null )
				{
					List<UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData> n_m_list = new List<UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData>() ;
					m_lines = n_m_list ;
				}
				return m_lines ;
			}
			set	
			{	
				m_lines = value ;	
			}
		}
			
		

		/// <summary>
		/// SrcID
		/// 批量BOM档案信息.Misc.SrcID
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
		/// 批量BOM档案信息.Misc.实体扩展字段集合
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
		/// 批量
		/// 批量BOM档案信息.Misc.批量
		/// </summary>
		private System.String m_lot ;
		[DataMember(IsRequired=false)]
		public System.String Lot
		{
			get	
			{	
				return m_lot ;
			}
			set	
			{	
				m_lot = value ;	
			}
		}
			
		

		/// <summary>
		/// 主批量
		/// 批量BOM档案信息.Misc.主批量
		/// </summary>
		private System.String m_isPrimaryLot ;
		[DataMember(IsRequired=false)]
		public System.String IsPrimaryLot
		{
			get	
			{	
				return m_isPrimaryLot ;
			}
			set	
			{	
				m_isPrimaryLot = value ;	
			}
		}
			
		

		/// <summary>
		/// 成本卷积默认
		/// 批量BOM档案信息.Misc.成本卷积默认
		/// </summary>
		private System.String m_isCostRoll ;
		[DataMember(IsRequired=false)]
		public System.String IsCostRoll
		{
			get	
			{	
				return m_isCostRoll ;
			}
			set	
			{	
				m_isCostRoll = value ;	
			}
		}
			
		

		/// <summary>
		/// 等级品产出比例
		/// 批量BOM档案信息.Misc.等级品产出比例
		/// </summary>
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.DegreePercentMDTOData> m_degreePercents ;
		[DataMember(IsRequired=false)]
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.DegreePercentMDTOData> DegreePercents
		{
			get	
			{	
				if (m_degreePercents == null )
				{
					List<UFIDA.U9.Cust.HanYu.InterfaceSV.DegreePercentMDTOData> n_m_list = new List<UFIDA.U9.Cust.HanYu.InterfaceSV.DegreePercentMDTOData>() ;
					m_degreePercents = n_m_list ;
				}
				return m_degreePercents ;
			}
			set	
			{	
				m_degreePercents = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否下发
		/// 批量BOM档案信息.Misc.是否下发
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
			
		

		/// <summary>
		/// 状态
		/// 批量BOM档案信息.Misc.状态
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
