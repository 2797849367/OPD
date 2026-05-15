



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 产品包装信息行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class ProductPackagingLineData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public ProductPackagingLineData()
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
		public ProductPackagingLineData(  System.String docLineNo  , System.String packagingCode  , System.String packagingName  , System.String packagingSpecs  , System.String storeQty  , System.String pageQty  , System.String zhanBanQty  , System.String storeWeight  , System.String pageWeight  , System.String weight  , System.String grossWeight  , System.String length  , System.String width  , System.String height  , System.String pageVoluem  , System.String isDefult  , System.String isUse  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.PackagingCode = packagingCode;
			this.PackagingName = packagingName;
			this.PackagingSpecs = packagingSpecs;
			this.StoreQty = storeQty;
			this.PageQty = pageQty;
			this.ZhanBanQty = zhanBanQty;
			this.StoreWeight = storeWeight;
			this.PageWeight = pageWeight;
			this.Weight = weight;
			this.GrossWeight = grossWeight;
			this.Length = length;
			this.Width = width;
			this.Height = height;
			this.PageVoluem = pageVoluem;
			this.IsDefult = isDefult;
			this.IsUse = isUse;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 产品包装信息行数据.Misc.行号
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
		/// 包装编码
		/// 产品包装信息行数据.Misc.包装编码
		/// </summary>
		private System.String m_packagingCode ;
		[DataMember(IsRequired=false)]
		public System.String PackagingCode
		{
			get	
			{	
				return m_packagingCode ;
			}
			set	
			{	
				m_packagingCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 包装名称
		/// 产品包装信息行数据.Misc.包装名称
		/// </summary>
		private System.String m_packagingName ;
		[DataMember(IsRequired=false)]
		public System.String PackagingName
		{
			get	
			{	
				return m_packagingName ;
			}
			set	
			{	
				m_packagingName = value ;	
			}
		}
			
		

		/// <summary>
		/// 包装规格
		/// 产品包装信息行数据.Misc.包装规格
		/// </summary>
		private System.String m_packagingSpecs ;
		[DataMember(IsRequired=false)]
		public System.String PackagingSpecs
		{
			get	
			{	
				return m_packagingSpecs ;
			}
			set	
			{	
				m_packagingSpecs = value ;	
			}
		}
			
		

		/// <summary>
		/// 内包装含商品数
		/// 产品包装信息行数据.Misc.内包装含商品数
		/// </summary>
		private System.String m_storeQty ;
		[DataMember(IsRequired=false)]
		public System.String StoreQty
		{
			get	
			{	
				return m_storeQty ;
			}
			set	
			{	
				m_storeQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 外包装含内包装数
		/// 产品包装信息行数据.Misc.外包装含内包装数
		/// </summary>
		private System.String m_pageQty ;
		[DataMember(IsRequired=false)]
		public System.String PageQty
		{
			get	
			{	
				return m_pageQty ;
			}
			set	
			{	
				m_pageQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 栈板装箱数
		/// 产品包装信息行数据.Misc.栈板装箱数
		/// </summary>
		private System.String m_zhanBanQty ;
		[DataMember(IsRequired=false)]
		public System.String ZhanBanQty
		{
			get	
			{	
				return m_zhanBanQty ;
			}
			set	
			{	
				m_zhanBanQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 内包装重量
		/// 产品包装信息行数据.Misc.内包装重量
		/// </summary>
		private System.String m_storeWeight ;
		[DataMember(IsRequired=false)]
		public System.String StoreWeight
		{
			get	
			{	
				return m_storeWeight ;
			}
			set	
			{	
				m_storeWeight = value ;	
			}
		}
			
		

		/// <summary>
		/// 外包装重量
		/// 产品包装信息行数据.Misc.外包装重量
		/// </summary>
		private System.String m_pageWeight ;
		[DataMember(IsRequired=false)]
		public System.String PageWeight
		{
			get	
			{	
				return m_pageWeight ;
			}
			set	
			{	
				m_pageWeight = value ;	
			}
		}
			
		

		/// <summary>
		/// 净重
		/// 产品包装信息行数据.Misc.净重
		/// </summary>
		private System.String m_weight ;
		[DataMember(IsRequired=false)]
		public System.String Weight
		{
			get	
			{	
				return m_weight ;
			}
			set	
			{	
				m_weight = value ;	
			}
		}
			
		

		/// <summary>
		/// 毛重
		/// 产品包装信息行数据.Misc.毛重
		/// </summary>
		private System.String m_grossWeight ;
		[DataMember(IsRequired=false)]
		public System.String GrossWeight
		{
			get	
			{	
				return m_grossWeight ;
			}
			set	
			{	
				m_grossWeight = value ;	
			}
		}
			
		

		/// <summary>
		/// 长
		/// 产品包装信息行数据.Misc.长
		/// </summary>
		private System.String m_length ;
		[DataMember(IsRequired=false)]
		public System.String Length
		{
			get	
			{	
				return m_length ;
			}
			set	
			{	
				m_length = value ;	
			}
		}
			
		

		/// <summary>
		/// 宽
		/// 产品包装信息行数据.Misc.宽
		/// </summary>
		private System.String m_width ;
		[DataMember(IsRequired=false)]
		public System.String Width
		{
			get	
			{	
				return m_width ;
			}
			set	
			{	
				m_width = value ;	
			}
		}
			
		

		/// <summary>
		/// 高
		/// 产品包装信息行数据.Misc.高
		/// </summary>
		private System.String m_height ;
		[DataMember(IsRequired=false)]
		public System.String Height
		{
			get	
			{	
				return m_height ;
			}
			set	
			{	
				m_height = value ;	
			}
		}
			
		

		/// <summary>
		/// 外包装体积
		/// 产品包装信息行数据.Misc.外包装体积
		/// </summary>
		private System.String m_pageVoluem ;
		[DataMember(IsRequired=false)]
		public System.String PageVoluem
		{
			get	
			{	
				return m_pageVoluem ;
			}
			set	
			{	
				m_pageVoluem = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否默认
		/// 产品包装信息行数据.Misc.是否默认
		/// </summary>
		private System.String m_isDefult ;
		[DataMember(IsRequired=false)]
		public System.String IsDefult
		{
			get	
			{	
				return m_isDefult ;
			}
			set	
			{	
				m_isDefult = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否有效
		/// 产品包装信息行数据.Misc.是否有效
		/// </summary>
		private System.String m_isUse ;
		[DataMember(IsRequired=false)]
		public System.String IsUse
		{
			get	
			{	
				return m_isUse ;
			}
			set	
			{	
				m_isUse = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 产品包装信息行数据.Misc.备注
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
		/// 产品包装信息行数据.Misc.实体扩展字段集合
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
