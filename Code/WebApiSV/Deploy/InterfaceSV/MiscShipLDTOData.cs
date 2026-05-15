



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 杂发单行 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class MiscShipLDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public MiscShipLDTOData()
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
		public MiscShipLDTOData(  System.String docLineNo  , System.String itemCode  , System.String storeUOMQty  , System.String whCode  , System.String costPrice  , System.String costMny  , System.String benefitPsnCode  , System.String benefitDeptCode  , System.String whManCode  , System.String isZeroCost  , System.String isMFG  , System.String benefitProject  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String lotCode  , System.String srcDocNo  , System.String srcDocLineNo  , System.String binCode  , System.String moDocNo  , System.String ownerOrg  , System.String benefitOrg  , System.String benefitWh  , System.String benefitOwnerOrg  , System.String manufacturerInfo  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.ItemCode = itemCode;
			this.StoreUOMQty = storeUOMQty;
			this.WhCode = whCode;
			this.CostPrice = costPrice;
			this.CostMny = costMny;
			this.BenefitPsnCode = benefitPsnCode;
			this.BenefitDeptCode = benefitDeptCode;
			this.WhManCode = whManCode;
			this.IsZeroCost = isZeroCost;
			this.IsMFG = isMFG;
			this.BenefitProject = benefitProject;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.LotCode = lotCode;
			this.SrcDocNo = srcDocNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.BinCode = binCode;
			this.MoDocNo = moDocNo;
			this.OwnerOrg = ownerOrg;
			this.BenefitOrg = benefitOrg;
			this.BenefitWh = benefitWh;
			this.BenefitOwnerOrg = benefitOwnerOrg;
			this.ManufacturerInfo = manufacturerInfo;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 杂发单行.Misc.行号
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
		/// 杂发单行.Misc.料号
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
		/// 库存数量
		/// 杂发单行.Misc.库存数量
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
		/// 杂发单行.Misc.存储地点编码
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
		/// 单价
		/// 杂发单行.Misc.单价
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
		/// 成本
		/// 杂发单行.Misc.成本
		/// </summary>
		private System.String m_costMny ;
		[DataMember(IsRequired=false)]
		public System.String CostMny
		{
			get	
			{	
				return m_costMny ;
			}
			set	
			{	
				m_costMny = value ;	
			}
		}
			
		

		/// <summary>
		/// 受益人编码
		/// 杂发单行.Misc.受益人编码
		/// </summary>
		private System.String m_benefitPsnCode ;
		[DataMember(IsRequired=false)]
		public System.String BenefitPsnCode
		{
			get	
			{	
				return m_benefitPsnCode ;
			}
			set	
			{	
				m_benefitPsnCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 受益部门编码
		/// 杂发单行.Misc.受益部门编码
		/// </summary>
		private System.String m_benefitDeptCode ;
		[DataMember(IsRequired=false)]
		public System.String BenefitDeptCode
		{
			get	
			{	
				return m_benefitDeptCode ;
			}
			set	
			{	
				m_benefitDeptCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 库管员编码
		/// 杂发单行.Misc.库管员编码
		/// </summary>
		private System.String m_whManCode ;
		[DataMember(IsRequired=false)]
		public System.String WhManCode
		{
			get	
			{	
				return m_whManCode ;
			}
			set	
			{	
				m_whManCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 零成本
		/// 杂发单行.Misc.零成本
		/// </summary>
		private System.String m_isZeroCost ;
		[DataMember(IsRequired=false)]
		public System.String IsZeroCost
		{
			get	
			{	
				return m_isZeroCost ;
			}
			set	
			{	
				m_isZeroCost = value ;	
			}
		}
			
		

		/// <summary>
		/// 生产相关
		/// 杂发单行.Misc.生产相关
		/// </summary>
		private System.String m_isMFG ;
		[DataMember(IsRequired=false)]
		public System.String IsMFG
		{
			get	
			{	
				return m_isMFG ;
			}
			set	
			{	
				m_isMFG = value ;	
			}
		}
			
		

		/// <summary>
		/// 受益项目编码
		/// 杂发单行.Misc.受益项目编码
		/// </summary>
		private System.String m_benefitProject ;
		[DataMember(IsRequired=false)]
		public System.String BenefitProject
		{
			get	
			{	
				return m_benefitProject ;
			}
			set	
			{	
				m_benefitProject = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 杂发单行.Misc.备注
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
		/// 杂发单行.Misc.实体扩展字段集合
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
		/// 批号
		/// 杂发单行.Misc.批号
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
		/// 来源单据号
		/// 杂发单行.Misc.来源单据号
		/// </summary>
		private System.String m_srcDocNo ;
		[DataMember(IsRequired=false)]
		public System.String SrcDocNo
		{
			get	
			{	
				return m_srcDocNo ;
			}
			set	
			{	
				m_srcDocNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 源单据行号
		/// 杂发单行.Misc.源单据行号
		/// </summary>
		private System.String m_srcDocLineNo ;
		[DataMember(IsRequired=false)]
		public System.String SrcDocLineNo
		{
			get	
			{	
				return m_srcDocLineNo ;
			}
			set	
			{	
				m_srcDocLineNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 库位编码
		/// 杂发单行.Misc.库位编码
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
		/// 生产订单号
		/// 杂发单行.Misc.生产订单号
		/// </summary>
		private System.String m_moDocNo ;
		[DataMember(IsRequired=false)]
		public System.String MoDocNo
		{
			get	
			{	
				return m_moDocNo ;
			}
			set	
			{	
				m_moDocNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 货主组织编码
		/// 杂发单行.Misc.货主组织编码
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
		/// 受益组织编码
		/// 杂发单行.Misc.受益组织编码
		/// </summary>
		private System.String m_benefitOrg ;
		[DataMember(IsRequired=false)]
		public System.String BenefitOrg
		{
			get	
			{	
				return m_benefitOrg ;
			}
			set	
			{	
				m_benefitOrg = value ;	
			}
		}
			
		

		/// <summary>
		/// 受益存储地点编码
		/// 杂发单行.Misc.受益存储地点编码
		/// </summary>
		private System.String m_benefitWh ;
		[DataMember(IsRequired=false)]
		public System.String BenefitWh
		{
			get	
			{	
				return m_benefitWh ;
			}
			set	
			{	
				m_benefitWh = value ;	
			}
		}
			
		

		/// <summary>
		/// 受益货主组织
		/// 杂发单行.Misc.受益货主组织
		/// </summary>
		private System.String m_benefitOwnerOrg ;
		[DataMember(IsRequired=false)]
		public System.String BenefitOwnerOrg
		{
			get	
			{	
				return m_benefitOwnerOrg ;
			}
			set	
			{	
				m_benefitOwnerOrg = value ;	
			}
		}
			
		

		/// <summary>
		/// 厂牌
		/// 杂发单行.Misc.厂牌
		/// </summary>
		private System.String m_manufacturerInfo ;
		[DataMember(IsRequired=false)]
		public System.String ManufacturerInfo
		{
			get	
			{	
				return m_manufacturerInfo ;
			}
			set	
			{	
				m_manufacturerInfo = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																																
		#endregion 
	} 	
}
