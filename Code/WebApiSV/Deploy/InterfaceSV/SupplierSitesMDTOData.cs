



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 供应商位置集合 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class SupplierSitesMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public SupplierSitesMDTOData()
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
		public SupplierSitesMDTOData(  System.String code  , System.String name  , System.String isBillTo  , System.String isClaim  , System.String isContrast  , System.String isInquire  , System.String isRemit  , System.String isShipTo  , System.String tradeCurrencyCode  , System.String checkCurrencyCode  , System.String taxScheduleCode  , System.String paymentTermCode  , System.String aPConfirmTermCode  , System.String receiptRuleCode  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  )
		{
			initData();
			this.Code = code;
			this.Name = name;
			this.IsBillTo = isBillTo;
			this.IsClaim = isClaim;
			this.IsContrast = isContrast;
			this.IsInquire = isInquire;
			this.IsRemit = isRemit;
			this.IsShipTo = isShipTo;
			this.TradeCurrencyCode = tradeCurrencyCode;
			this.CheckCurrencyCode = checkCurrencyCode;
			this.TaxScheduleCode = taxScheduleCode;
			this.PaymentTermCode = paymentTermCode;
			this.APConfirmTermCode = aPConfirmTermCode;
			this.ReceiptRuleCode = receiptRuleCode;
			this.DescFlexFieldInfo = descFlexFieldInfo;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 供应商位置编码
		/// 供应商位置集合.Misc.供应商位置编码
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
		/// 供应商位置名称
		/// 供应商位置集合.Misc.供应商位置名称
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
		/// 开票位置
		/// 供应商位置集合.Misc.开票位置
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
		/// 索赔位置
		/// 供应商位置集合.Misc.索赔位置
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
		/// 对账单位置
		/// 供应商位置集合.Misc.对账单位置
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
		/// 询价位置
		/// 供应商位置集合.Misc.询价位置
		/// </summary>
		private System.String m_isInquire ;
		[DataMember(IsRequired=false)]
		public System.String IsInquire
		{
			get	
			{	
				return m_isInquire ;
			}
			set	
			{	
				m_isInquire = value ;	
			}
		}
			
		

		/// <summary>
		/// 汇款位置
		/// 供应商位置集合.Misc.汇款位置
		/// </summary>
		private System.String m_isRemit ;
		[DataMember(IsRequired=false)]
		public System.String IsRemit
		{
			get	
			{	
				return m_isRemit ;
			}
			set	
			{	
				m_isRemit = value ;	
			}
		}
			
		

		/// <summary>
		/// 出货位置
		/// 供应商位置集合.Misc.出货位置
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
		/// 交易币种
		/// 供应商位置集合.Misc.交易币种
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
		/// 供应商位置集合.Misc.付款币种
		/// </summary>
		private System.String m_checkCurrencyCode ;
		[DataMember(IsRequired=false)]
		public System.String CheckCurrencyCode
		{
			get	
			{	
				return m_checkCurrencyCode ;
			}
			set	
			{	
				m_checkCurrencyCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 税组合
		/// 供应商位置集合.Misc.税组合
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
		/// 付款条件
		/// 供应商位置集合.Misc.付款条件
		/// </summary>
		private System.String m_paymentTermCode ;
		[DataMember(IsRequired=false)]
		public System.String PaymentTermCode
		{
			get	
			{	
				return m_paymentTermCode ;
			}
			set	
			{	
				m_paymentTermCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 立账条件
		/// 供应商位置集合.Misc.立账条件
		/// </summary>
		private System.String m_aPConfirmTermCode ;
		[DataMember(IsRequired=false)]
		public System.String APConfirmTermCode
		{
			get	
			{	
				return m_aPConfirmTermCode ;
			}
			set	
			{	
				m_aPConfirmTermCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 收货原则
		/// 供应商位置集合.Misc.收货原则
		/// </summary>
		private System.String m_receiptRuleCode ;
		[DataMember(IsRequired=false)]
		public System.String ReceiptRuleCode
		{
			get	
			{	
				return m_receiptRuleCode ;
			}
			set	
			{	
				m_receiptRuleCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 供应商位置集合.Misc.实体扩展字段集合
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
