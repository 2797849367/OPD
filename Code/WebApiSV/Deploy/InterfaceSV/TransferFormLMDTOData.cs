



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 料品形态转换单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class TransferFormLMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public TransferFormLMDTOData()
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
	        	        			if (this.TransferFormSLs!=null)
			{
				foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.TransferFormSLMDTOData objdata in this.TransferFormSLs)
				{
					objdata.DoSerializeKeyList(dict);
				}
			}
				        
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public TransferFormLMDTOData(  System.String docLineNo  , System.String itemCode  , System.String lotCode  , System.String storeUOMQty  , System.String whCode  , System.String binCode  , System.String costPrice  , System.String ownerOrg  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String whMan  , List<UFIDA.U9.Cust.HanYu.InterfaceSV.TransferFormSLMDTOData> transferFormSLs  , System.String transferFormType  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.ItemCode = itemCode;
			this.LotCode = lotCode;
			this.StoreUOMQty = storeUOMQty;
			this.WhCode = whCode;
			this.BinCode = binCode;
			this.CostPrice = costPrice;
			this.OwnerOrg = ownerOrg;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.WhMan = whMan;
			this.TransferFormSLs = transferFormSLs;
			this.TransferFormType = transferFormType;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 料品形态转换单行数据.Misc.行号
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
		/// 料品形态转换单行数据.Misc.料号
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
		/// 批号
		/// 料品形态转换单行数据.Misc.批号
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
		/// 数量
		/// 料品形态转换单行数据.Misc.数量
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
		/// 料品形态转换单行数据.Misc.存储地点编码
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
		/// 料品形态转换单行数据.Misc.库位编码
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
		/// 料品形态转换单行数据.Misc.单价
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
		/// 货主组织	
		/// 料品形态转换单行数据.Misc.货主组织	
		/// </summary>
		private System.String m_ownerOrg ;
		[DataMember(IsRequired=false)]
		public System.String OwnerOrg
		{
			get	
			{	
				return m_ownerOrg ;
			}
			set	
			{	
				m_ownerOrg = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 料品形态转换单行数据.Misc.备注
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
		/// 料品形态转换单行数据.Misc.实体扩展字段集合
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
		/// 库管员编码
		/// 料品形态转换单行数据.Misc.库管员编码
		/// </summary>
		private System.String m_whMan ;
		[DataMember(IsRequired=false)]
		public System.String WhMan
		{
			get	
			{	
				return m_whMan ;
			}
			set	
			{	
				m_whMan = value ;	
			}
		}
			
		

		/// <summary>
		/// 料品形态转换单子行
		/// 料品形态转换单行数据.Misc.料品形态转换单子行
		/// </summary>
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.TransferFormSLMDTOData> m_transferFormSLs ;
		[DataMember(IsRequired=false)]
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.TransferFormSLMDTOData> TransferFormSLs
		{
			get	
			{	
				if (m_transferFormSLs == null )
				{
					List<UFIDA.U9.Cust.HanYu.InterfaceSV.TransferFormSLMDTOData> n_m_list = new List<UFIDA.U9.Cust.HanYu.InterfaceSV.TransferFormSLMDTOData>() ;
					m_transferFormSLs = n_m_list ;
				}
				return m_transferFormSLs ;
			}
			set	
			{	
				m_transferFormSLs = value ;	
			}
		}
			
		

		/// <summary>
		/// 转换类别
		/// 料品形态转换单行数据.Misc.转换类别
		/// </summary>
		private System.String m_transferFormType ;
		[DataMember(IsRequired=false)]
		public System.String TransferFormType
		{
			get	
			{	
				return m_transferFormType ;
			}
			set	
			{	
				m_transferFormType = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																										
		#endregion 
	} 	
}
