








namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.IO;
	using System.ServiceModel;
	using System.Runtime.Serialization;
	using UFSoft.UBF;
	using UFSoft.UBF.Exceptions;
	using UFSoft.UBF.Util.Context;
	using UFSoft.UBF.Service;
	using UFSoft.UBF.Service.Base ;

    [System.ServiceModel.ServiceContractAttribute(Namespace = "http://www.UFIDA.org", Name="UFIDA.U9.Cust.HanYu.InterfaceLogBP.ISubmitDataBP")]
    public interface ISubmitDataBP
    {
		[ServiceKnownType(typeof(ApplicationContext))]
		[ServiceKnownType(typeof(PlatformContext))]
		[ServiceKnownType(typeof(ThreadContext))]
		[ServiceKnownType(typeof( UFSoft.UBF.Business.BusinessException))]
		[ServiceKnownType(typeof( UFSoft.UBF.Business.EntityNotExistException))]
		[ServiceKnownType(typeof( UFSoft.UBF.Business.AttributeInValidException))]
		[ServiceKnownType(typeof(UFSoft.UBF.Business.AttrsContainerException))]
		[ServiceKnownType(typeof(UFSoft.UBF.Exceptions.MessageBase))]
			[FaultContract(typeof(UFSoft.UBF.Service.ServiceLostException))]
		[FaultContract(typeof(UFSoft.UBF.Service.ServiceException))]
		[FaultContract(typeof(UFSoft.UBF.Service.ServiceExceptionDetail))]
		[FaultContract(typeof(ExceptionBase))]
		[FaultContract(typeof(Exception))]
		[OperationContract()]
		System.String Do(IContext context, out IList<MessageBase> outMessages ,System.Int64 entityID, System.String entityType, System.String currAction);
    }
	[Serializable]    
    public class SubmitDataBPProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ISubmitDataBP
    {
	#region Fields	
				private System.Int64 entityID ;
						private System.String entityType ;
						private System.String currAction ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 实体ID (该属性可为空,但有默认值)
		/// 提交数据服务.Misc.实体ID
		/// </summary>
		/// <value>System.Int64</value>
		public System.Int64 EntityID
		{
			get	
			{	
				return this.entityID;
			}

			set	
			{	
				this.entityID = value;	
			}
		}		
						

		/// <summary>
		/// 实体类型全名 (该属性可为空,且无默认值)
		/// 提交数据服务.Misc.实体类型全名
		/// </summary>
		/// <value>System.String</value>
		public System.String EntityType
		{
			get	
			{	
				return this.entityType;
			}

			set	
			{	
				this.entityType = value;	
			}
		}		
						

		/// <summary>
		/// 当前活动 (该属性可为空,且无默认值)
		/// 提交数据服务.Misc.当前活动
		/// </summary>
		/// <value>System.String</value>
		public System.String CurrAction
		{
			get	
			{	
				return this.currAction;
			}

			set	
			{	
				this.currAction = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public SubmitDataBPProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public System.String Do(string targetSite)
        {
  			InitKeyList() ;
			System.String result = (System.String)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ISubmitDataBP>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public System.String Do(long targetOrgId)
        {
  			InitKeyList() ;
			System.String result = (System.String)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ISubmitDataBP>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public System.String Do()
        {
  			InitKeyList() ;
 			System.String result = (System.String)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ISubmitDataBP>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ISubmitDataBP channel = oChannel as ISubmitDataBP;
            if (channel != null)
            {
				return channel.Do(context, out returnMsgs, entityID, entityType, currAction);
	    }
            return  null;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private System.String GetRealResult(System.String result)
		{

				return result ;
		}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
															
		}
		#endregion 

    }
}



