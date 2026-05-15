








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

    [System.ServiceModel.ServiceContractAttribute(Namespace = "http://www.UFIDA.org", Name="UFIDA.U9.Cust.HanYu.InterfaceLogBP.ICreatecInterfaceLogBP")]
    public interface ICreatecInterfaceLogBP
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
		System.Int64 Do(IContext context, out IList<MessageBase> outMessages ,UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData date);
    }
	[Serializable]    
    public class CreatecInterfaceLogBPProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ICreatecInterfaceLogBP
    {
	#region Fields	
				private UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData date ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 接口日志数据 (该属性可为空,且无默认值)
		/// 创建接口日志服务.Misc.接口日志数据
		/// </summary>
		/// <value>UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData</value>
		public UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData Date
		{
			get	
			{	
				return this.date;
			}

			set	
			{	
				this.date = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreatecInterfaceLogBPProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public System.Int64 Do(string targetSite)
        {
  			InitKeyList() ;
			System.Int64 result = (System.Int64)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ICreatecInterfaceLogBP>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public System.Int64 Do(long targetOrgId)
        {
  			InitKeyList() ;
			System.Int64 result = (System.Int64)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ICreatecInterfaceLogBP>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public System.Int64 Do()
        {
  			InitKeyList() ;
 			System.Int64 result = (System.Int64)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.ICreatecInterfaceLogBP>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreatecInterfaceLogBP channel = oChannel as ICreatecInterfaceLogBP;
            if (channel != null)
            {
				return channel.Do(context, out returnMsgs, date);
	    }
            return  (System.Int64)0;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private System.Int64 GetRealResult(System.Int64 result)
		{

				return result ;
		}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
						{
				if (Date != null)
				{
					Date.DoSerializeKeyList(dict);
				}
			}
		
		}
		#endregion 

    }
}



