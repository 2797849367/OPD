



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 凭证分录数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class GLVoucherLsMDOTData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public GLVoucherLsMDOTData()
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
	        			if (this.AccountCombine != null) 
			{
				this.AccountCombine.DoSerializeKeyList(dict);
			}

		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public GLVoucherLsMDOTData(  System.String serialNo  , System.String accountCode  , System.String abstracts  , System.String accountedDr  , System.String accountedCr  , System.String enteredDr  , System.String enteredCr  , System.String amountDr  , System.String amountCr  , System.String projectCode  , System.String taskCode  , System.String incomeExpendItemCode  , System.String bankAccountCode  , System.String cashAccountCode  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , UFIDA.U9.Cust.HanYu.InterfaceSV.KeyFlexSegmentDTOData accountCombine  )
		{
			initData();
			this.SerialNo = serialNo;
			this.AccountCode = accountCode;
			this.Abstracts = abstracts;
			this.AccountedDr = accountedDr;
			this.AccountedCr = accountedCr;
			this.EnteredDr = enteredDr;
			this.EnteredCr = enteredCr;
			this.AmountDr = amountDr;
			this.AmountCr = amountCr;
			this.ProjectCode = projectCode;
			this.TaskCode = taskCode;
			this.IncomeExpendItemCode = incomeExpendItemCode;
			this.BankAccountCode = bankAccountCode;
			this.CashAccountCode = cashAccountCode;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.AccountCombine = accountCombine;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 凭证分录数据.Misc.行号
		/// </summary>
		private System.String m_serialNo ;
		[DataMember(IsRequired=false)]
		public System.String SerialNo
		{
			get	
			{	
				return m_serialNo ;
			}
			set	
			{	
				m_serialNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 会计科目
		/// 凭证分录数据.Misc.会计科目
		/// </summary>
		private System.String m_accountCode ;
		[DataMember(IsRequired=false)]
		public System.String AccountCode
		{
			get	
			{	
				return m_accountCode ;
			}
			set	
			{	
				m_accountCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 摘要
		/// 凭证分录数据.Misc.摘要
		/// </summary>
		private System.String m_abstracts ;
		[DataMember(IsRequired=false)]
		public System.String Abstracts
		{
			get	
			{	
				return m_abstracts ;
			}
			set	
			{	
				m_abstracts = value ;	
			}
		}
			
		

		/// <summary>
		/// 借方金额(本币)
		/// 凭证分录数据.Misc.借方金额(本币)
		/// </summary>
		private System.String m_accountedDr ;
		[DataMember(IsRequired=false)]
		public System.String AccountedDr
		{
			get	
			{	
				return m_accountedDr ;
			}
			set	
			{	
				m_accountedDr = value ;	
			}
		}
			
		

		/// <summary>
		/// 贷方金额(本币)
		/// 凭证分录数据.Misc.贷方金额(本币)
		/// </summary>
		private System.String m_accountedCr ;
		[DataMember(IsRequired=false)]
		public System.String AccountedCr
		{
			get	
			{	
				return m_accountedCr ;
			}
			set	
			{	
				m_accountedCr = value ;	
			}
		}
			
		

		/// <summary>
		/// 借方金额(原币)
		/// 凭证分录数据.Misc.借方金额(原币)
		/// </summary>
		private System.String m_enteredDr ;
		[DataMember(IsRequired=false)]
		public System.String EnteredDr
		{
			get	
			{	
				return m_enteredDr ;
			}
			set	
			{	
				m_enteredDr = value ;	
			}
		}
			
		

		/// <summary>
		/// 贷方金额(原币)
		/// 凭证分录数据.Misc.贷方金额(原币)
		/// </summary>
		private System.String m_enteredCr ;
		[DataMember(IsRequired=false)]
		public System.String EnteredCr
		{
			get	
			{	
				return m_enteredCr ;
			}
			set	
			{	
				m_enteredCr = value ;	
			}
		}
			
		

		/// <summary>
		/// 借方数量
		/// 凭证分录数据.Misc.借方数量
		/// </summary>
		private System.String m_amountDr ;
		[DataMember(IsRequired=false)]
		public System.String AmountDr
		{
			get	
			{	
				return m_amountDr ;
			}
			set	
			{	
				m_amountDr = value ;	
			}
		}
			
		

		/// <summary>
		/// 贷方数量
		/// 凭证分录数据.Misc.贷方数量
		/// </summary>
		private System.String m_amountCr ;
		[DataMember(IsRequired=false)]
		public System.String AmountCr
		{
			get	
			{	
				return m_amountCr ;
			}
			set	
			{	
				m_amountCr = value ;	
			}
		}
			
		

		/// <summary>
		/// 项目
		/// 凭证分录数据.Misc.项目
		/// </summary>
		private System.String m_projectCode ;
		[DataMember(IsRequired=false)]
		public System.String ProjectCode
		{
			get	
			{	
				return m_projectCode ;
			}
			set	
			{	
				m_projectCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 任务
		/// 凭证分录数据.Misc.任务
		/// </summary>
		private System.String m_taskCode ;
		[DataMember(IsRequired=false)]
		public System.String TaskCode
		{
			get	
			{	
				return m_taskCode ;
			}
			set	
			{	
				m_taskCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 收支项目
		/// 凭证分录数据.Misc.收支项目
		/// </summary>
		private System.String m_incomeExpendItemCode ;
		[DataMember(IsRequired=false)]
		public System.String IncomeExpendItemCode
		{
			get	
			{	
				return m_incomeExpendItemCode ;
			}
			set	
			{	
				m_incomeExpendItemCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 银行账号
		/// 凭证分录数据.Misc.银行账号
		/// </summary>
		private System.String m_bankAccountCode ;
		[DataMember(IsRequired=false)]
		public System.String BankAccountCode
		{
			get	
			{	
				return m_bankAccountCode ;
			}
			set	
			{	
				m_bankAccountCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 现金账号
		/// 凭证分录数据.Misc.现金账号
		/// </summary>
		private System.String m_cashAccountCode ;
		[DataMember(IsRequired=false)]
		public System.String CashAccountCode
		{
			get	
			{	
				return m_cashAccountCode ;
			}
			set	
			{	
				m_cashAccountCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 凭证分录数据.Misc.实体扩展字段集合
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
		/// 会计科目组合
		/// 凭证分录数据.Misc.会计科目组合
		/// </summary>
		private UFIDA.U9.Cust.HanYu.InterfaceSV.KeyFlexSegmentDTOData m_accountCombine ;
		[DataMember(IsRequired=false)]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.KeyFlexSegmentDTOData AccountCombine
		{
			get	
			{	
				return m_accountCombine ;
			}
			set	
			{	
				m_accountCombine = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																
		#endregion 
	} 	
}
