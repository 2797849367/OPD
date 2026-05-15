



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 值集值定义行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class DefineValuLineMDOTData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public DefineValuLineMDOTData()
		{
			initData();
		}
		private void initData()
		{
		
		
		
		
					IsEffective="1";
					EffectiveDate="2000-01-01";
					DisableDate="9999-12-31";
		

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
	        	        	        	        	        	        	        	        
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public DefineValuLineMDOTData(  System.String code  , System.String name  , System.String shortName  , System.String description  , System.String isEffective  , System.String effectiveDate  , System.String disableDate  , System.String dependantCode  )
		{
			initData();
			this.Code = code;
			this.Name = name;
			this.ShortName = shortName;
			this.Description = description;
			this.IsEffective = isEffective;
			this.EffectiveDate = effectiveDate;
			this.DisableDate = disableDate;
			this.DependantCode = dependantCode;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 编码
		/// 值集值定义行数据.Misc.编码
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
		/// 名称
		/// 值集值定义行数据.Misc.名称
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
		/// 简称
		/// 值集值定义行数据.Misc.简称
		/// </summary>
		private System.String m_shortName ;
		[DataMember(IsRequired=false)]
		public System.String ShortName
		{
			get	
			{	
				return m_shortName ;
			}
			set	
			{	
				m_shortName = value ;	
			}
		}
			
		

		/// <summary>
		/// 描述
		/// 值集值定义行数据.Misc.描述
		/// </summary>
		private System.String m_description ;
		[DataMember(IsRequired=false)]
		public System.String Description
		{
			get	
			{	
				return m_description ;
			}
			set	
			{	
				m_description = value ;	
			}
		}
			
		

		/// <summary>
		/// 生效
		/// 值集值定义行数据.Misc.生效
		/// </summary>
		private System.String m_isEffective ;
		[DataMember(IsRequired=false)]
		public System.String IsEffective
		{
			get	
			{	
				return m_isEffective ;
			}
			set	
			{	
				m_isEffective = value ;	
			}
		}
			
		

		/// <summary>
		/// 生效日期
		/// 值集值定义行数据.Misc.生效日期
		/// </summary>
		private System.String m_effectiveDate ;
		[DataMember(IsRequired=false)]
		public System.String EffectiveDate
		{
			get	
			{	
				return m_effectiveDate ;
			}
			set	
			{	
				m_effectiveDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 失效日期
		/// 值集值定义行数据.Misc.失效日期
		/// </summary>
		private System.String m_disableDate ;
		[DataMember(IsRequired=false)]
		public System.String DisableDate
		{
			get	
			{	
				return m_disableDate ;
			}
			set	
			{	
				m_disableDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 依赖值
		/// 值集值定义行数据.Misc.依赖值
		/// </summary>
		private System.String m_dependantCode ;
		[DataMember(IsRequired=false)]
		public System.String DependantCode
		{
			get	
			{	
				return m_dependantCode ;
			}
			set	
			{	
				m_dependantCode = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																
		#endregion 
	} 	
}
