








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

    [System.ServiceModel.ServiceContractAttribute(Namespace = "http://www.UFIDA.org", Name="UFIDA.U9.Cust.HanYu.InterfaceLogBP.IQueryInterfaceLogBP")]
    public interface IQueryInterfaceLogBP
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
		List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> Do(IContext context, out IList<MessageBase> outMessages ,UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData queryData);
    }
	[Serializable]    
    public class QueryInterfaceLogBPProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.IQueryInterfaceLogBP
    {
	#region Fields	
				private UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData queryData ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 查询日志数据 (该属性可为空,且无默认值)
		/// 查询接口日志服务.Misc.查询日志数据
		/// </summary>
		/// <value>UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData</value>
		public UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData QueryData
		{
			get	
			{	
				return this.queryData;
			}

			set	
			{	
				this.queryData = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public QueryInterfaceLogBPProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> Do(string targetSite)
        {
  			InitKeyList() ;
			List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> result = (List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData>)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.IQueryInterfaceLogBP>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> Do(long targetOrgId)
        {
  			InitKeyList() ;
			List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> result = (List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData>)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.IQueryInterfaceLogBP>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> Do()
        {
  			InitKeyList() ;
 			List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> result = (List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData>)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.IQueryInterfaceLogBP>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            IQueryInterfaceLogBP channel = oChannel as IQueryInterfaceLogBP;
            if (channel != null)
            {
				return channel.Do(context, out returnMsgs, queryData);
	    }
            return  null;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> GetRealResult(List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> result)
		{
								return result ;
			}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
						{
				if (QueryData != null)
				{
					QueryData.DoSerializeKeyList(dict);
				}
			}
		
		}
		#endregion 

    }
}



