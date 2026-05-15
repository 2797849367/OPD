



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	/// <summary>
	/// 接口日志数据 DTO :自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Name = "UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData", Namespace = "http://www.UFIDA.org/EntityData",IsReference=true)]
	[Serializable]
	[KnownType("GetKnownTypes")]
	public partial class InterfaceLogDataData : UFSoft.UBF.Business.DataTransObjectBase
	{
		public static IList<Type> GetKnownTypes()
        {
            IList<Type> knownTypes = new List<Type>();
                                                                                                                                                                                                                                                       
            knownTypes.Add(typeof(UFSoft.UBF.Util.Data.MultiLangDataDict));
            return knownTypes;
        }
		/// <summary>
		/// Default Constructor
		/// </summary>
		public InterfaceLogDataData()
		{
			initData();
		}
		private void initData()
		{
		
		
		
		
					InterfaceType= 0; 
				
		
		
		
		
		
		
		
		
		
					DealCount= 0; 
				
		
					ID= 0; 
		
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
		public InterfaceLogDataData(  System.String entCode  , System.String cultureName  , System.String orgCode  , System.String userCode  , System.Int32 interfaceType  , System.String sourceSystem  , System.String targetSystem  , System.String queueName  , System.String interfaceCode  , System.String interfaceName  , System.String interfaceUrl  , System.String interfaceDesc  , System.String dataJson  , System.String isDeal  , System.DateTime dealTime  , System.Int32 dealCount  , System.String dealMsg  , System.String failMsg  , System.Int64 iD  )
		{
			initData();
			this.EntCode = entCode;
			this.CultureName = cultureName;
			this.OrgCode = orgCode;
			this.UserCode = userCode;
			this.InterfaceType = interfaceType;
			this.SourceSystem = sourceSystem;
			this.TargetSystem = targetSystem;
			this.QueueName = queueName;
			this.InterfaceCode = interfaceCode;
			this.InterfaceName = interfaceName;
			this.InterfaceUrl = interfaceUrl;
			this.InterfaceDesc = interfaceDesc;
			this.DataJson = dataJson;
			this.IsDeal = isDeal;
			this.DealTime = dealTime;
			this.DealCount = dealCount;
			this.DealMsg = dealMsg;
			this.FailMsg = failMsg;
			this.ID = iD;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 企业编号
		/// 接口日志数据.Misc.企业编号
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_entCode ;
		public System.String EntCode
		{
			get	
			{	
				return m_entCode ;
			}
			set	
			{	
				m_entCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 系统语言
		/// 接口日志数据.Misc.系统语言
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_cultureName ;
		public System.String CultureName
		{
			get	
			{	
				return m_cultureName ;
			}
			set	
			{	
				m_cultureName = value ;	
			}
		}
			
		

		/// <summary>
		/// 组织编号
		/// 接口日志数据.Misc.组织编号
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_orgCode ;
		public System.String OrgCode
		{
			get	
			{	
				return m_orgCode ;
			}
			set	
			{	
				m_orgCode = value ;	
			}
		}
			
		

		/// <summary>
		/// U9用户编号
		/// 接口日志数据.Misc.U9用户编号
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_userCode ;
		public System.String UserCode
		{
			get	
			{	
				return m_userCode ;
			}
			set	
			{	
				m_userCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 接口操作类型
		/// 接口日志数据.Misc.接口操作类型
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.Int32 m_interfaceType ;
		public System.Int32 InterfaceType
		{
			get	
			{	
				return m_interfaceType ;
			}
			set	
			{	
				m_interfaceType = value ;	
			}
		}
			
		

		/// <summary>
		/// 来源系统
		/// 接口日志数据.Misc.来源系统
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_sourceSystem ;
		public System.String SourceSystem
		{
			get	
			{	
				return m_sourceSystem ;
			}
			set	
			{	
				m_sourceSystem = value ;	
			}
		}
			
		

		/// <summary>
		/// 目标系统
		/// 接口日志数据.Misc.目标系统
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_targetSystem ;
		public System.String TargetSystem
		{
			get	
			{	
				return m_targetSystem ;
			}
			set	
			{	
				m_targetSystem = value ;	
			}
		}
			
		

		/// <summary>
		/// 队列名称
		/// 接口日志数据.Misc.队列名称
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_queueName ;
		public System.String QueueName
		{
			get	
			{	
				return m_queueName ;
			}
			set	
			{	
				m_queueName = value ;	
			}
		}
			
		

		/// <summary>
		/// 接口编码
		/// 接口日志数据.Misc.接口编码
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_interfaceCode ;
		public System.String InterfaceCode
		{
			get	
			{	
				return m_interfaceCode ;
			}
			set	
			{	
				m_interfaceCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 接口名称
		/// 接口日志数据.Misc.接口名称
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_interfaceName ;
		public System.String InterfaceName
		{
			get	
			{	
				return m_interfaceName ;
			}
			set	
			{	
				m_interfaceName = value ;	
			}
		}
			
		

		/// <summary>
		/// 接口URL
		/// 接口日志数据.Misc.接口URL
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_interfaceUrl ;
		public System.String InterfaceUrl
		{
			get	
			{	
				return m_interfaceUrl ;
			}
			set	
			{	
				m_interfaceUrl = value ;	
			}
		}
			
		

		/// <summary>
		/// 接口描述
		/// 接口日志数据.Misc.接口描述
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_interfaceDesc ;
		public System.String InterfaceDesc
		{
			get	
			{	
				return m_interfaceDesc ;
			}
			set	
			{	
				m_interfaceDesc = value ;	
			}
		}
			
		

		/// <summary>
		/// 接口JSON数据串
		/// 接口日志数据.Misc.接口JSON数据串
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_dataJson ;
		public System.String DataJson
		{
			get	
			{	
				return m_dataJson ;
			}
			set	
			{	
				m_dataJson = value ;	
			}
		}
			
		

		/// <summary>
		/// 是否已处理
		/// 接口日志数据.Misc.是否已处理
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_isDeal ;
		public System.String IsDeal
		{
			get	
			{	
				return m_isDeal ;
			}
			set	
			{	
				m_isDeal = value ;	
			}
		}
			
		

		/// <summary>
		/// 处理时间
		/// 接口日志数据.Misc.处理时间
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.DateTime m_dealTime ;
		public System.DateTime DealTime
		{
			get	
			{	
				return m_dealTime ;
			}
			set	
			{	
				m_dealTime = value ;	
			}
		}
			
		

		/// <summary>
		/// 处理次数
		/// 接口日志数据.Misc.处理次数
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.Int32 m_dealCount ;
		public System.Int32 DealCount
		{
			get	
			{	
				return m_dealCount ;
			}
			set	
			{	
				m_dealCount = value ;	
			}
		}
			
		

		/// <summary>
		/// 处理结果
		/// 接口日志数据.Misc.处理结果
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_dealMsg ;
		public System.String DealMsg
		{
			get	
			{	
				return m_dealMsg ;
			}
			set	
			{	
				m_dealMsg = value ;	
			}
		}
			
		

		/// <summary>
		/// 失败原因
		/// 接口日志数据.Misc.失败原因
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.String m_failMsg ;
		public System.String FailMsg
		{
			get	
			{	
				return m_failMsg ;
			}
			set	
			{	
				m_failMsg = value ;	
			}
		}
			
		

		/// <summary>
		/// ID
		/// 接口日志数据.Misc.ID
		/// </summary>
		[DataMember(IsRequired=false)]
		private System.Int64 m_iD ;
		public System.Int64 ID
		{
			get	
			{	
				return m_iD ;
			}
			set	
			{	
				m_iD = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																						
		#endregion 
	} 	
}

	
