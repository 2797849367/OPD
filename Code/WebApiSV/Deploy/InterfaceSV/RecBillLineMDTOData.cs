



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 收款单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class RecBillLineMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RecBillLineMDTOData()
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
		public RecBillLineMDTOData(  System.String docLineNo  , System.String settlementMethod  , System.String noteNo  , System.String money  , System.String settlementFee  , System.String recBkAccount  , System.String recBkSubAccount  , System.String cashAccount  , System.String tradeDate  , System.String recProperty  , System.String project  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.SettlementMethod = settlementMethod;
			this.NoteNo = noteNo;
			this.Money = money;
			this.SettlementFee = settlementFee;
			this.RecBkAccount = recBkAccount;
			this.RecBkSubAccount = recBkSubAccount;
			this.CashAccount = cashAccount;
			this.TradeDate = tradeDate;
			this.RecProperty = recProperty;
			this.Project = project;
			this.DescFlexFieldInfo = descFlexFieldInfo;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 收款单行数据.Misc.行号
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
		/// 结算方式
		/// 收款单行数据.Misc.结算方式
		/// </summary>
		private System.String m_settlementMethod ;
		[DataMember(IsRequired=false)]
		public System.String SettlementMethod
		{
			get	
			{	
				return m_settlementMethod ;
			}
			set	
			{	
				m_settlementMethod = value ;	
			}
		}
			
		

		/// <summary>
		/// 票据号
		/// 收款单行数据.Misc.票据号
		/// </summary>
		private System.String m_noteNo ;
		[DataMember(IsRequired=false)]
		public System.String NoteNo
		{
			get	
			{	
				return m_noteNo ;
			}
			set	
			{	
				m_noteNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 金额
		/// 收款单行数据.Misc.金额
		/// </summary>
		private System.String m_money ;
		[DataMember(IsRequired=false)]
		public System.String Money
		{
			get	
			{	
				return m_money ;
			}
			set	
			{	
				m_money = value ;	
			}
		}
			
		

		/// <summary>
		/// 手续费
		/// 收款单行数据.Misc.手续费
		/// </summary>
		private System.String m_settlementFee ;
		[DataMember(IsRequired=false)]
		public System.String SettlementFee
		{
			get	
			{	
				return m_settlementFee ;
			}
			set	
			{	
				m_settlementFee = value ;	
			}
		}
			
		

		/// <summary>
		/// 账号
		/// 收款单行数据.Misc.账号
		/// </summary>
		private System.String m_recBkAccount ;
		[DataMember(IsRequired=false)]
		public System.String RecBkAccount
		{
			get	
			{	
				return m_recBkAccount ;
			}
			set	
			{	
				m_recBkAccount = value ;	
			}
		}
			
		

		/// <summary>
		/// 子账号
		/// 收款单行数据.Misc.子账号
		/// </summary>
		private System.String m_recBkSubAccount ;
		[DataMember(IsRequired=false)]
		public System.String RecBkSubAccount
		{
			get	
			{	
				return m_recBkSubAccount ;
			}
			set	
			{	
				m_recBkSubAccount = value ;	
			}
		}
			
		

		/// <summary>
		/// 现金账号
		/// 收款单行数据.Misc.现金账号
		/// </summary>
		private System.String m_cashAccount ;
		[DataMember(IsRequired=false)]
		public System.String CashAccount
		{
			get	
			{	
				return m_cashAccount ;
			}
			set	
			{	
				m_cashAccount = value ;	
			}
		}
			
		

		/// <summary>
		/// 回单日期
		/// 收款单行数据.Misc.回单日期
		/// </summary>
		private System.String m_tradeDate ;
		[DataMember(IsRequired=false)]
		public System.String TradeDate
		{
			get	
			{	
				return m_tradeDate ;
			}
			set	
			{	
				m_tradeDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 用途【标准 0,保证金 1,预收款 3,杂项 6】
		/// 收款单行数据.Misc.用途【标准 0,保证金 1,预收款 3,杂项 6】
		/// </summary>
		private System.String m_recProperty ;
		[DataMember(IsRequired=false)]
		public System.String RecProperty
		{
			get	
			{	
				return m_recProperty ;
			}
			set	
			{	
				m_recProperty = value ;	
			}
		}
			
		

		/// <summary>
		/// 项目
		/// 收款单行数据.Misc.项目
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
		/// 实体扩展字段集合
		/// 收款单行数据.Misc.实体扩展字段集合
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
