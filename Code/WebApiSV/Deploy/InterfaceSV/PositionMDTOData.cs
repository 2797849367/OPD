



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 插件位置集合 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class PositionMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public PositionMDTOData()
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
		public PositionMDTOData(  System.String positionName  , System.String usageQty  , UFIDA.U9.Cust.HanYu.InterfaceSV.BOMComponentMDTOData bOMComponentMDTO  )
		{
			initData();
			this.PositionName = positionName;
			this.UsageQty = usageQty;
			this.BOMComponentMDTO = bOMComponentMDTO;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 插件位置
		/// 插件位置集合.Misc.插件位置
		/// </summary>
		private System.String m_positionName ;
		[DataMember(IsRequired=false)]
		public System.String PositionName
		{
			get	
			{	
				return m_positionName ;
			}
			set	
			{	
				m_positionName = value ;	
			}
		}
			
		

		/// <summary>
		/// 用量
		/// 插件位置集合.Misc.用量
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
		/// 子件集合
		/// 插件位置集合.Misc.子件集合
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
