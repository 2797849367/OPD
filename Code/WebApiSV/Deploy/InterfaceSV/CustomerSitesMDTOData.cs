



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 客户位置集合 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class CustomerSitesMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public CustomerSitesMDTOData()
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
		public CustomerSitesMDTOData(  System.String code  , System.String name  , System.String isShipTo  , System.String isBillTo  , System.String isClaim  , System.String isPayment  , System.String isContrast  , System.String tradeCurrencyCode  , System.String payCurrencyCode  , System.String taxScheduleCode  , System.String recervalTermCode  , System.String aRConfirmTermCode  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  )
		{
			initData();
			this.Code = code;
			this.Name = name;
			this.IsShipTo = isShipTo;
			this.IsBillTo = isBillTo;
			this.IsClaim = isClaim;
			this.IsPayment = isPayment;
			this.IsContrast = isContrast;
			this.TradeCurrencyCode = tradeCurrencyCode;
			this.PayCurrencyCode = payCurrencyCode;
			this.TaxScheduleCode = taxScheduleCode;
			this.RecervalTermCode = recervalTermCode;
			this.ARConfirmTermCode = aRConfirmTermCode;
			this.DescFlexFieldInfo = descFlexFieldInfo;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 客户位置编码
		/// 客户位置集合.Misc.客户位置编码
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
		/// 客户位置名称
		/// 客户位置集合.Misc.客户位置名称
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
		/// 是否收货位置
		/// 客户位置集合.Misc.是否收货位置
		/// </summary>
		private System.String m_isShipTo ;
		[DataMember(IsRequired=false)]
		public System.String IsShipTo
		{
			get	
			{	
				return m_isShipTo ;
			}
			set	
			{	
				m_isShipTo = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否开票位置
		/// 客户位置集合.Misc.是否开票位置
		/// </summary>
		private System.String m_isBillTo ;
		[DataMember(IsRequired=false)]
		public System.String IsBillTo
		{
			get	
			{	
				return m_isBillTo ;
			}
			set	
			{	
				m_isBillTo = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否索赔位置
		/// 客户位置集合.Misc.是否索赔位置
		/// </summary>
		private System.String m_isClaim ;
		[DataMember(IsRequired=false)]
		public System.String IsClaim
		{
			get	
			{	
				return m_isClaim ;
			}
			set	
			{	
				m_isClaim = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否付款位置
		/// 客户位置集合.Misc.是否付款位置
		/// </summary>
		private System.String m_isPayment ;
		[DataMember(IsRequired=false)]
		public System.String IsPayment
		{
			get	
			{	
				return m_isPayment ;
			}
			set	
			{	
				m_isPayment = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否对账单位置
		/// 客户位置集合.Misc.是否对账单位置
		/// </summary>
		private System.String m_isContrast ;
		[DataMember(IsRequired=false)]
		public System.String IsContrast
		{
			get	
			{	
				return m_isContrast ;
			}
			set	
			{	
				m_isContrast = value ;	
			}
		}
			
		

		/// <summary>
		/// 交易币种
		/// 客户位置集合.Misc.交易币种
		/// </summary>
		private System.String m_tradeCurrencyCode ;
		[DataMember(IsRequired=false)]
		public System.String TradeCurrencyCode
		{
			get	
			{	
				return m_tradeCurrencyCode ;
			}
			set	
			{	
				m_tradeCurrencyCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 付款币种
		/// 客户位置集合.Misc.付款币种
		/// </summary>
		private System.String m_payCurrencyCode ;
		[DataMember(IsRequired=false)]
		public System.String PayCurrencyCode
		{
			get	
			{	
				return m_payCurrencyCode ;
			}
			set	
			{	
				m_payCurrencyCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 税组合
		/// 客户位置集合.Misc.税组合
		/// </summary>
		private System.String m_taxScheduleCode ;
		[DataMember(IsRequired=false)]
		public System.String TaxScheduleCode
		{
			get	
			{	
				return m_taxScheduleCode ;
			}
			set	
			{	
				m_taxScheduleCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 收款条件
		/// 客户位置集合.Misc.收款条件
		/// </summary>
		private System.String m_recervalTermCode ;
		[DataMember(IsRequired=false)]
		public System.String RecervalTermCode
		{
			get	
			{	
				return m_recervalTermCode ;
			}
			set	
			{	
				m_recervalTermCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 立账条件
		/// 客户位置集合.Misc.立账条件
		/// </summary>
		private System.String m_aRConfirmTermCode ;
		[DataMember(IsRequired=false)]
		public System.String ARConfirmTermCode
		{
			get	
			{	
				return m_aRConfirmTermCode ;
			}
			set	
			{	
				m_aRConfirmTermCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 客户位置集合.Misc.实体扩展字段集合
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
