



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 阶梯损耗集合 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class ScalarScrapMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public ScalarScrapMDTOData()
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
	        	        	        	        	        	        			if (this.BOMComponentMDTO != null) 
			{
				this.BOMComponentMDTO.DoSerializeKeyList(dict);
			}

		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public ScalarScrapMDTOData(  System.String lineNum  , System.String fromUsageQty  , System.String toUsageQty  , System.String fixedScrap  , System.String scrap  , UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData bOMComponentMDTO  )
		{
			initData();
			this.LineNum = lineNum;
			this.FromUsageQty = fromUsageQty;
			this.ToUsageQty = toUsageQty;
			this.FixedScrap = fixedScrap;
			this.Scrap = scrap;
			this.BOMComponentMDTO = bOMComponentMDTO;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 阶梯损耗集合.Misc.行号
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
		/// 从用量
		/// 阶梯损耗集合.Misc.从用量
		/// </summary>
		private System.String m_fromUsageQty ;
		[DataMember(IsRequired=false)]
		public System.String FromUsageQty
		{
			get	
			{	
				return m_fromUsageQty ;
			}
			set	
			{	
				m_fromUsageQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 到用量
		/// 阶梯损耗集合.Misc.到用量
		/// </summary>
		private System.String m_toUsageQty ;
		[DataMember(IsRequired=false)]
		public System.String ToUsageQty
		{
			get	
			{	
				return m_toUsageQty ;
			}
			set	
			{	
				m_toUsageQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 固定损耗
		/// 阶梯损耗集合.Misc.固定损耗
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
		/// 阶梯损耗集合.Misc.变动损耗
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
		/// 子件集合
		/// 阶梯损耗集合.Misc.子件集合
		/// </summary>
		private UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData m_bOMComponentMDTO ;
		[DataMember(IsRequired=false)]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData BOMComponentMDTO
		{
			get	
			{	
				return m_bOMComponentMDTO ;
			}
			set	
			{	
				m_bOMComponentMDTO = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
												
		#endregion 
	} 	
}
