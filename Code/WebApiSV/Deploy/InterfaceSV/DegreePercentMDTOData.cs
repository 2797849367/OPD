



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 等级品产出比例 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class DegreePercentMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public DegreePercentMDTOData()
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
	        	        	        	        	        	        
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public DegreePercentMDTOData(  UFIDA.U9.Cust.HanYu.InterfaceSV.BOMMasterMDTOData bOMMasterMDTO  , System.String lineNum  , System.String productType  , System.String itemCode  , System.String uOMCode  , System.String forecastQty  , System.String costPercent  )
		{
			initData();
			this.BOMMasterMDTO = bOMMasterMDTO;
			this.LineNum = lineNum;
			this.ProductType = productType;
			this.ItemCode = itemCode;
			this.UOMCode = uOMCode;
			this.ForecastQty = forecastQty;
			this.CostPercent = costPercent;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 批量BOM档案信息
		/// 等级品产出比例.Misc.批量BOM档案信息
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
		/// 行号
		/// 等级品产出比例.Misc.行号
		/// </summary>
		private System.String m_lineNum ;
		[DataMember(IsRequired=false)]
		public System.String LineNum
		{
			get	
			{	
				return m_lineNum ;
			}
			set	
			{	
				m_lineNum = value ;	
			}
		}
			
		

		/// <summary>
		/// 产出类型
		/// 等级品产出比例.Misc.产出类型
		/// </summary>
		private System.String m_productType ;
		[DataMember(IsRequired=false)]
		public System.String ProductType
		{
			get	
			{	
				return m_productType ;
			}
			set	
			{	
				m_productType = value ;	
			}
		}
			
		

		/// <summary>
		/// 料品号
		/// 等级品产出比例.Misc.料品号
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
		/// 单位号
		/// 等级品产出比例.Misc.单位号
		/// </summary>
		private System.String m_uOMCode ;
		[DataMember(IsRequired=false)]
		public System.String UOMCode
		{
			get	
			{	
				return m_uOMCode ;
			}
			set	
			{	
				m_uOMCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 产出数量
		/// 等级品产出比例.Misc.产出数量
		/// </summary>
		private System.String m_forecastQty ;
		[DataMember(IsRequired=false)]
		public System.String ForecastQty
		{
			get	
			{	
				return m_forecastQty ;
			}
			set	
			{	
				m_forecastQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 成本产出比例
		/// 等级品产出比例.Misc.成本产出比例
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
			
		#endregion	

		#region Multi_Fields
														
		#endregion 
	} 	
}
